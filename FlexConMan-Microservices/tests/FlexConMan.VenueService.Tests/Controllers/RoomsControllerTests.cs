using FlexConMan.Shared.Contracts.DTOs;
using FlexConMan.Shared.Contracts.Events;
using FlexConMan.Shared.Infrastructure.Messaging;
using FlexConMan.VenueService.Controllers;
using FlexConMan.VenueService.Data;
using FlexConMan.VenueService.Models;
using FluentAssertions;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using Moq;
using Xunit;

namespace FlexConMan.VenueService.Tests.Controllers;

public class RoomsControllerTests : IDisposable
{
    private readonly VenueDbContext _context;
    private readonly Mock<IMessageBus> _messageBusMock;
    private readonly Mock<ILogger<RoomsController>> _loggerMock;
    private readonly RoomsController _controller;

    public RoomsControllerTests()
    {
        var options = new DbContextOptionsBuilder<VenueDbContext>()
            .UseInMemoryDatabase(databaseName: Guid.NewGuid().ToString())
            .Options;

        _context = new VenueDbContext(options);
        _messageBusMock = new Mock<IMessageBus>();
        _loggerMock = new Mock<ILogger<RoomsController>>();

        _controller = new RoomsController(
            _context,
            _messageBusMock.Object,
            _loggerMock.Object);
    }

    public void Dispose()
    {
        _context.Database.EnsureDeleted();
        _context.Dispose();
    }

    [Fact]
    public async Task GetRooms_ReturnsAllRooms()
    {
        // Arrange
        var center = new ConferenceCenter { Name = "Center", City = "City", Email = "test@test.com" };
        center.Rooms.Add(new Room { Name = "Room 1", NumberOfSeats = 100 });
        center.Rooms.Add(new Room { Name = "Room 2", NumberOfSeats = 200 });
        _context.ConferenceCenters.Add(center);
        await _context.SaveChangesAsync();

        // Act
        var result = await _controller.GetRooms(null);

        // Assert
        var okResult = result.Result.Should().BeOfType<OkObjectResult>().Subject;
        var rooms = okResult.Value.Should().BeAssignableTo<IEnumerable<RoomDto>>().Subject;
        rooms.Should().HaveCount(2);
    }

    [Fact]
    public async Task GetRooms_WithCcIdFilter_ReturnsFilteredRooms()
    {
        // Arrange
        var center1 = new ConferenceCenter { Name = "Center 1", City = "City", Email = "test1@test.com" };
        center1.Rooms.Add(new Room { Name = "Room 1", NumberOfSeats = 100 });
        var center2 = new ConferenceCenter { Name = "Center 2", City = "City", Email = "test2@test.com" };
        center2.Rooms.Add(new Room { Name = "Room 2", NumberOfSeats = 200 });
        _context.ConferenceCenters.AddRange(center1, center2);
        await _context.SaveChangesAsync();

        // Act
        var result = await _controller.GetRooms(center1.CcId);

        // Assert
        var okResult = result.Result.Should().BeOfType<OkObjectResult>().Subject;
        var rooms = okResult.Value.Should().BeAssignableTo<IEnumerable<RoomDto>>().Subject;
        rooms.Should().HaveCount(1);
        rooms.First().Name.Should().Be("Room 1");
    }

    [Fact]
    public async Task GetRoom_WithValidId_ReturnsRoom()
    {
        // Arrange
        var center = new ConferenceCenter { Name = "Center", City = "City", Email = "test@test.com" };
        var room = new Room { Name = "Test Room", NumberOfSeats = 150 };
        center.Rooms.Add(room);
        _context.ConferenceCenters.Add(center);
        await _context.SaveChangesAsync();

        // Act
        var result = await _controller.GetRoom(room.RoomId);

        // Assert
        var okResult = result.Result.Should().BeOfType<OkObjectResult>().Subject;
        var dto = okResult.Value.Should().BeOfType<RoomDto>().Subject;
        dto.Name.Should().Be("Test Room");
        dto.NumberOfSeats.Should().Be(150);
        dto.ConferenceCenterName.Should().Be("Center");
    }

    [Fact]
    public async Task GetRoom_WithInvalidId_ReturnsNotFound()
    {
        // Act
        var result = await _controller.GetRoom(999);

        // Assert
        result.Result.Should().BeOfType<NotFoundObjectResult>();
    }

    [Fact]
    public async Task CreateRoom_WithValidData_ReturnsCreated()
    {
        // Arrange
        var center = new ConferenceCenter { Name = "Center", City = "City", Email = "test@test.com" };
        _context.ConferenceCenters.Add(center);
        await _context.SaveChangesAsync();

        var request = new CreateRoomRequest(center.CcId, "New Room", 250);

        // Act
        var result = await _controller.CreateRoom(request);

        // Assert
        var createdResult = result.Result.Should().BeOfType<CreatedAtActionResult>().Subject;
        var dto = createdResult.Value.Should().BeOfType<RoomDto>().Subject;
        dto.Name.Should().Be("New Room");
        dto.NumberOfSeats.Should().Be(250);

        _messageBusMock.Verify(x => x.PublishAsync(It.IsAny<RoomCreatedEvent>(), default), Times.Once);
    }

    [Fact]
    public async Task CreateRoom_WithInvalidCcId_ReturnsBadRequest()
    {
        // Arrange
        var request = new CreateRoomRequest(999, "New Room", 250);

        // Act
        var result = await _controller.CreateRoom(request);

        // Assert
        result.Result.Should().BeOfType<BadRequestObjectResult>();
    }

    [Fact]
    public async Task UpdateRoom_WithValidId_ReturnsUpdated()
    {
        // Arrange
        var center = new ConferenceCenter { Name = "Center", City = "City", Email = "test@test.com" };
        var room = new Room { Name = "Old Name", NumberOfSeats = 100 };
        center.Rooms.Add(room);
        _context.ConferenceCenters.Add(center);
        await _context.SaveChangesAsync();

        var request = new UpdateRoomRequest("New Name", 200);

        // Act
        var result = await _controller.UpdateRoom(room.RoomId, request);

        // Assert
        var okResult = result.Result.Should().BeOfType<OkObjectResult>().Subject;
        var dto = okResult.Value.Should().BeOfType<RoomDto>().Subject;
        dto.Name.Should().Be("New Name");
        dto.NumberOfSeats.Should().Be(200);

        // Should publish both RoomUpdated and RoomCapacityChanged events
        _messageBusMock.Verify(x => x.PublishAsync(It.IsAny<RoomUpdatedEvent>(), default), Times.Once);
        _messageBusMock.Verify(x => x.PublishAsync(It.IsAny<RoomCapacityChangedEvent>(), default), Times.Once);
    }

    [Fact]
    public async Task UpdateRoom_WithSameCapacity_DoesNotPublishCapacityChangedEvent()
    {
        // Arrange
        var center = new ConferenceCenter { Name = "Center", City = "City", Email = "test@test.com" };
        var room = new Room { Name = "Old Name", NumberOfSeats = 100 };
        center.Rooms.Add(room);
        _context.ConferenceCenters.Add(center);
        await _context.SaveChangesAsync();

        var request = new UpdateRoomRequest("New Name", 100); // Same capacity

        // Act
        var result = await _controller.UpdateRoom(room.RoomId, request);

        // Assert
        result.Result.Should().BeOfType<OkObjectResult>();
        _messageBusMock.Verify(x => x.PublishAsync(It.IsAny<RoomUpdatedEvent>(), default), Times.Once);
        _messageBusMock.Verify(x => x.PublishAsync(It.IsAny<RoomCapacityChangedEvent>(), default), Times.Never);
    }

    [Fact]
    public async Task UpdateRoom_WithInvalidId_ReturnsNotFound()
    {
        // Arrange
        var request = new UpdateRoomRequest("Name", 100);

        // Act
        var result = await _controller.UpdateRoom(999, request);

        // Assert
        result.Result.Should().BeOfType<NotFoundObjectResult>();
    }

    [Fact]
    public async Task DeleteRoom_WithValidId_ReturnsNoContent()
    {
        // Arrange
        var center = new ConferenceCenter { Name = "Center", City = "City", Email = "test@test.com" };
        var room = new Room { Name = "To Delete", NumberOfSeats = 100 };
        center.Rooms.Add(room);
        _context.ConferenceCenters.Add(center);
        await _context.SaveChangesAsync();

        var roomId = room.RoomId;

        // Act
        var result = await _controller.DeleteRoom(roomId);

        // Assert
        result.Should().BeOfType<NoContentResult>();
        _context.Rooms.Should().BeEmpty();
        _messageBusMock.Verify(x => x.PublishAsync(It.IsAny<RoomDeletedEvent>(), default), Times.Once);
    }

    [Fact]
    public async Task DeleteRoom_WithInvalidId_ReturnsNotFound()
    {
        // Act
        var result = await _controller.DeleteRoom(999);

        // Assert
        result.Should().BeOfType<NotFoundObjectResult>();
    }
}
