using FlexConMan.ConferenceService.Controllers;
using FlexConMan.ConferenceService.Data;
using FlexConMan.ConferenceService.Models;
using FlexConMan.Shared.Contracts.DTOs;
using FluentAssertions;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using Moq;
using Xunit;

namespace FlexConMan.ConferenceService.Tests.Controllers;

public class ConferencesControllerTests : IDisposable
{
    private readonly ConferenceDbContext _context;
    private readonly Mock<ILogger<ConferencesController>> _loggerMock;
    private readonly ConferencesController _controller;

    public ConferencesControllerTests()
    {
        var options = new DbContextOptionsBuilder<ConferenceDbContext>()
            .UseInMemoryDatabase(databaseName: Guid.NewGuid().ToString())
            .Options;

        _context = new ConferenceDbContext(options);
        _loggerMock = new Mock<ILogger<ConferencesController>>();

        _controller = new ConferencesController(_context, _loggerMock.Object);
    }

    public void Dispose()
    {
        _context.Database.EnsureDeleted();
        _context.Dispose();
    }

    [Fact]
    public async Task GetConferences_ReturnsAllConferences()
    {
        // Arrange
        _context.Conferences.AddRange(
            new Conference { CcId = 1, Name = "Conference 1", DateFrom = DateTime.Today, DateTo = DateTime.Today.AddDays(3) },
            new Conference { CcId = 1, Name = "Conference 2", DateFrom = DateTime.Today, DateTo = DateTime.Today.AddDays(3) }
        );
        await _context.SaveChangesAsync();

        // Act
        var result = await _controller.GetConferences();

        // Assert
        var okResult = result.Result.Should().BeOfType<OkObjectResult>().Subject;
        var conferences = okResult.Value.Should().BeAssignableTo<IEnumerable<ConferenceDto>>().Subject;
        conferences.Should().HaveCount(2);
    }

    [Fact]
    public async Task GetConferences_WithNoData_ReturnsEmptyList()
    {
        // Act
        var result = await _controller.GetConferences();

        // Assert
        var okResult = result.Result.Should().BeOfType<OkObjectResult>().Subject;
        var conferences = okResult.Value.Should().BeAssignableTo<IEnumerable<ConferenceDto>>().Subject;
        conferences.Should().BeEmpty();
    }

    [Fact]
    public async Task GetConference_WithValidId_ReturnsConference()
    {
        // Arrange
        var conference = new Conference
        {
            CcId = 1,
            Name = "Test Conference",
            DateFrom = new DateTime(2025, 6, 1),
            DateTo = new DateTime(2025, 6, 5)
        };
        _context.Conferences.Add(conference);
        await _context.SaveChangesAsync();

        // Act
        var result = await _controller.GetConference(conference.ConferenceId);

        // Assert
        var okResult = result.Result.Should().BeOfType<OkObjectResult>().Subject;
        var dto = okResult.Value.Should().BeOfType<ConferenceDto>().Subject;
        dto.Name.Should().Be("Test Conference");
        dto.DateFrom.Should().Be(new DateTime(2025, 6, 1));
    }

    [Fact]
    public async Task GetConference_WithInvalidId_ReturnsNotFound()
    {
        // Act
        var result = await _controller.GetConference(999);

        // Assert
        result.Result.Should().BeOfType<NotFoundObjectResult>();
    }

    [Fact]
    public async Task GetConference_IncludesSessions()
    {
        // Arrange
        var presentation = new Presentation { Title = "Test Talk", Speaker = "John Doe" };
        var contingent = new Contingent(100, 50);
        _context.Presentations.Add(presentation);
        _context.Contingents.Add(contingent);
        await _context.SaveChangesAsync();

        var conference = new Conference
        {
            CcId = 1,
            Name = "Test Conference",
            DateFrom = new DateTime(2025, 6, 1),
            DateTo = new DateTime(2025, 6, 5)
        };
        conference.Sessions.Add(new Session
        {
            RoomId = 1,
            PreId = presentation.PreId,
            ContingentId = contingent.ContingentId,
            Datetime = new DateTime(2025, 6, 2, 10, 0, 0)
        });
        _context.Conferences.Add(conference);
        await _context.SaveChangesAsync();

        // Act
        var result = await _controller.GetConference(conference.ConferenceId);

        // Assert
        var okResult = result.Result.Should().BeOfType<OkObjectResult>().Subject;
        var dto = okResult.Value.Should().BeOfType<ConferenceDto>().Subject;
        dto.Sessions.Should().HaveCount(1);
        dto.Sessions!.First().PresentationTitle.Should().Be("Test Talk");
    }

    [Fact]
    public async Task CreateConference_WithValidData_ReturnsCreated()
    {
        // Arrange
        var request = new CreateConferenceRequest(
            1,
            "New Conference",
            new DateTime(2025, 7, 1),
            new DateTime(2025, 7, 5)
        );

        // Act
        var result = await _controller.CreateConference(request);

        // Assert
        var createdResult = result.Result.Should().BeOfType<CreatedAtActionResult>().Subject;
        var dto = createdResult.Value.Should().BeOfType<ConferenceDto>().Subject;
        dto.Name.Should().Be("New Conference");

        var saved = await _context.Conferences.FirstAsync();
        saved.Name.Should().Be("New Conference");
    }

    [Fact]
    public async Task UpdateConference_WithValidId_ReturnsUpdated()
    {
        // Arrange
        var conference = new Conference
        {
            CcId = 1,
            Name = "Old Name",
            DateFrom = new DateTime(2025, 6, 1),
            DateTo = new DateTime(2025, 6, 5)
        };
        _context.Conferences.Add(conference);
        await _context.SaveChangesAsync();

        var request = new UpdateConferenceRequest(
            "New Name",
            new DateTime(2025, 7, 1),
            new DateTime(2025, 7, 10)
        );

        // Act
        var result = await _controller.UpdateConference(conference.ConferenceId, request);

        // Assert
        var okResult = result.Result.Should().BeOfType<OkObjectResult>().Subject;
        var dto = okResult.Value.Should().BeOfType<ConferenceDto>().Subject;
        dto.Name.Should().Be("New Name");
        dto.DateFrom.Should().Be(new DateTime(2025, 7, 1));
    }

    [Fact]
    public async Task UpdateConference_WithInvalidId_ReturnsNotFound()
    {
        // Arrange
        var request = new UpdateConferenceRequest("Name", DateTime.Today, DateTime.Today.AddDays(1));

        // Act
        var result = await _controller.UpdateConference(999, request);

        // Assert
        result.Result.Should().BeOfType<NotFoundObjectResult>();
    }

    [Fact]
    public async Task DeleteConference_WithValidId_ReturnsNoContent()
    {
        // Arrange
        var conference = new Conference
        {
            CcId = 1,
            Name = "To Delete",
            DateFrom = DateTime.Today,
            DateTo = DateTime.Today.AddDays(1)
        };
        _context.Conferences.Add(conference);
        await _context.SaveChangesAsync();

        // Act
        var result = await _controller.DeleteConference(conference.ConferenceId);

        // Assert
        result.Should().BeOfType<NoContentResult>();
        _context.Conferences.Should().BeEmpty();
    }

    [Fact]
    public async Task DeleteConference_WithInvalidId_ReturnsNotFound()
    {
        // Act
        var result = await _controller.DeleteConference(999);

        // Assert
        result.Should().BeOfType<NotFoundObjectResult>();
    }

    [Fact]
    public async Task GetConferenceSessions_WithValidId_ReturnsSessions()
    {
        // Arrange
        var presentation = new Presentation { Title = "Talk 1", Speaker = "Speaker 1" };
        var contingent = new Contingent(100, 50);
        _context.Presentations.Add(presentation);
        _context.Contingents.Add(contingent);
        await _context.SaveChangesAsync();

        var conference = new Conference
        {
            CcId = 1,
            Name = "Conference",
            DateFrom = DateTime.Today,
            DateTo = DateTime.Today.AddDays(3)
        };
        conference.Sessions.Add(new Session
        {
            RoomId = 1,
            PreId = presentation.PreId,
            ContingentId = contingent.ContingentId,
            Datetime = DateTime.Today.AddDays(1)
        });
        _context.Conferences.Add(conference);
        await _context.SaveChangesAsync();

        // Act
        var result = await _controller.GetConferenceSessions(conference.ConferenceId);

        // Assert
        var okResult = result.Result.Should().BeOfType<OkObjectResult>().Subject;
        var sessions = okResult.Value.Should().BeAssignableTo<IEnumerable<SessionDto>>().Subject;
        sessions.Should().HaveCount(1);
    }

    [Fact]
    public async Task GetConferenceSessions_WithInvalidId_ReturnsNotFound()
    {
        // Act
        var result = await _controller.GetConferenceSessions(999);

        // Assert
        result.Result.Should().BeOfType<NotFoundObjectResult>();
    }
}
