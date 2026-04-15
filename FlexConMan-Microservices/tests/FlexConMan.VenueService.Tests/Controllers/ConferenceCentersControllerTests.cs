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

public class ConferenceCentersControllerTests : IDisposable
{
    private readonly VenueDbContext _context;
    private readonly Mock<IMessageBus> _messageBusMock;
    private readonly Mock<ILogger<ConferenceCentersController>> _loggerMock;
    private readonly ConferenceCentersController _controller;

    public ConferenceCentersControllerTests()
    {
        var options = new DbContextOptionsBuilder<VenueDbContext>()
            .UseInMemoryDatabase(databaseName: Guid.NewGuid().ToString())
            .Options;

        _context = new VenueDbContext(options);
        _messageBusMock = new Mock<IMessageBus>();
        _loggerMock = new Mock<ILogger<ConferenceCentersController>>();

        _controller = new ConferenceCentersController(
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
    public async Task GetConferenceCenters_ReturnsAllCenters()
    {
        // Arrange
        _context.ConferenceCenters.AddRange(
            new ConferenceCenter { Name = "Center 1", City = "City 1", Email = "center1@test.com" },
            new ConferenceCenter { Name = "Center 2", City = "City 2", Email = "center2@test.com" }
        );
        await _context.SaveChangesAsync();

        // Act
        var result = await _controller.GetConferenceCenters();

        // Assert
        var okResult = result.Result.Should().BeOfType<OkObjectResult>().Subject;
        var centers = okResult.Value.Should().BeAssignableTo<IEnumerable<ConferenceCenterDto>>().Subject;
        centers.Should().HaveCount(2);
    }

    [Fact]
    public async Task GetConferenceCenters_WithNoData_ReturnsEmptyList()
    {
        // Act
        var result = await _controller.GetConferenceCenters();

        // Assert
        var okResult = result.Result.Should().BeOfType<OkObjectResult>().Subject;
        var centers = okResult.Value.Should().BeAssignableTo<IEnumerable<ConferenceCenterDto>>().Subject;
        centers.Should().BeEmpty();
    }

    [Fact]
    public async Task GetConferenceCenter_WithValidId_ReturnsCenter()
    {
        // Arrange
        var center = new ConferenceCenter { Name = "Test Center", City = "Test City", Email = "test@test.com" };
        _context.ConferenceCenters.Add(center);
        await _context.SaveChangesAsync();

        // Act
        var result = await _controller.GetConferenceCenter(center.CcId);

        // Assert
        var okResult = result.Result.Should().BeOfType<OkObjectResult>().Subject;
        var dto = okResult.Value.Should().BeOfType<ConferenceCenterDto>().Subject;
        dto.Name.Should().Be("Test Center");
        dto.City.Should().Be("Test City");
    }

    [Fact]
    public async Task GetConferenceCenter_WithInvalidId_ReturnsNotFound()
    {
        // Act
        var result = await _controller.GetConferenceCenter(999);

        // Assert
        result.Result.Should().BeOfType<NotFoundObjectResult>();
    }

    [Fact]
    public async Task CreateConferenceCenter_WithValidData_ReturnsCreated()
    {
        // Arrange
        var request = new CreateConferenceCenterRequest("New Center", "New City", "new@test.com");

        // Act
        var result = await _controller.CreateConferenceCenter(request);

        // Assert
        var createdResult = result.Result.Should().BeOfType<CreatedAtActionResult>().Subject;
        var dto = createdResult.Value.Should().BeOfType<ConferenceCenterDto>().Subject;
        dto.Name.Should().Be("New Center");
        dto.City.Should().Be("New City");
        dto.Email.Should().Be("new@test.com");

        // Verify persisted
        var saved = await _context.ConferenceCenters.FirstAsync();
        saved.Name.Should().Be("New Center");
    }

    [Fact]
    public async Task UpdateConferenceCenter_WithValidId_ReturnsUpdated()
    {
        // Arrange
        var center = new ConferenceCenter { Name = "Old Name", City = "Old City", Email = "old@test.com" };
        _context.ConferenceCenters.Add(center);
        await _context.SaveChangesAsync();

        var request = new UpdateConferenceCenterRequest("New Name", "New City", "new@test.com");

        // Act
        var result = await _controller.UpdateConferenceCenter(center.CcId, request);

        // Assert
        var okResult = result.Result.Should().BeOfType<OkObjectResult>().Subject;
        var dto = okResult.Value.Should().BeOfType<ConferenceCenterDto>().Subject;
        dto.Name.Should().Be("New Name");
        dto.City.Should().Be("New City");
    }

    [Fact]
    public async Task UpdateConferenceCenter_WithInvalidId_ReturnsNotFound()
    {
        // Arrange
        var request = new UpdateConferenceCenterRequest("Name", "City", "email@test.com");

        // Act
        var result = await _controller.UpdateConferenceCenter(999, request);

        // Assert
        result.Result.Should().BeOfType<NotFoundObjectResult>();
    }

    [Fact]
    public async Task DeleteConferenceCenter_WithValidId_ReturnsNoContent()
    {
        // Arrange
        var center = new ConferenceCenter { Name = "To Delete", City = "City", Email = "delete@test.com" };
        _context.ConferenceCenters.Add(center);
        await _context.SaveChangesAsync();

        // Act
        var result = await _controller.DeleteConferenceCenter(center.CcId);

        // Assert
        result.Should().BeOfType<NoContentResult>();
        _context.ConferenceCenters.Should().BeEmpty();
        _messageBusMock.Verify(x => x.PublishAsync(It.IsAny<ConferenceCenterDeletedEvent>(), default), Times.Once);
    }

    [Fact]
    public async Task DeleteConferenceCenter_WithInvalidId_ReturnsNotFound()
    {
        // Act
        var result = await _controller.DeleteConferenceCenter(999);

        // Assert
        result.Should().BeOfType<NotFoundObjectResult>();
    }

    [Fact]
    public async Task GetRoomsForConferenceCenter_WithValidId_ReturnsRooms()
    {
        // Arrange
        var center = new ConferenceCenter { Name = "Center", City = "City", Email = "center@test.com" };
        center.Rooms.Add(new Room { Name = "Room 1", NumberOfSeats = 100 });
        center.Rooms.Add(new Room { Name = "Room 2", NumberOfSeats = 50 });
        _context.ConferenceCenters.Add(center);
        await _context.SaveChangesAsync();

        // Act
        var result = await _controller.GetRoomsForConferenceCenter(center.CcId);

        // Assert
        var okResult = result.Result.Should().BeOfType<OkObjectResult>().Subject;
        var rooms = okResult.Value.Should().BeAssignableTo<IEnumerable<RoomDto>>().Subject;
        rooms.Should().HaveCount(2);
    }

    [Fact]
    public async Task GetRoomsForConferenceCenter_WithInvalidId_ReturnsNotFound()
    {
        // Act
        var result = await _controller.GetRoomsForConferenceCenter(999);

        // Assert
        result.Result.Should().BeOfType<NotFoundObjectResult>();
    }
}
