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

public class PresentationsControllerTests : IDisposable
{
    private readonly ConferenceDbContext _context;
    private readonly Mock<ILogger<PresentationsController>> _loggerMock;
    private readonly PresentationsController _controller;

    public PresentationsControllerTests()
    {
        var options = new DbContextOptionsBuilder<ConferenceDbContext>()
            .UseInMemoryDatabase(databaseName: Guid.NewGuid().ToString())
            .Options;

        _context = new ConferenceDbContext(options);
        _loggerMock = new Mock<ILogger<PresentationsController>>();

        _controller = new PresentationsController(_context, _loggerMock.Object);
    }

    public void Dispose()
    {
        _context.Database.EnsureDeleted();
        _context.Dispose();
    }

    [Fact]
    public async Task GetPresentations_ReturnsAllPresentations()
    {
        // Arrange
        _context.Presentations.AddRange(
            new Presentation { Title = "Talk 1", Speaker = "Speaker 1" },
            new Presentation { Title = "Talk 2", Speaker = "Speaker 2" }
        );
        await _context.SaveChangesAsync();

        // Act
        var result = await _controller.GetPresentations();

        // Assert
        var okResult = result.Result.Should().BeOfType<OkObjectResult>().Subject;
        var presentations = okResult.Value.Should().BeAssignableTo<IEnumerable<PresentationDto>>().Subject;
        presentations.Should().HaveCount(2);
    }

    [Fact]
    public async Task GetPresentation_WithValidId_ReturnsPresentation()
    {
        // Arrange
        var presentation = new Presentation { Title = "Test Talk", Speaker = "John Doe" };
        _context.Presentations.Add(presentation);
        await _context.SaveChangesAsync();

        // Act
        var result = await _controller.GetPresentation(presentation.PreId);

        // Assert
        var okResult = result.Result.Should().BeOfType<OkObjectResult>().Subject;
        var dto = okResult.Value.Should().BeOfType<PresentationDto>().Subject;
        dto.Title.Should().Be("Test Talk");
        dto.Speaker.Should().Be("John Doe");
    }

    [Fact]
    public async Task GetPresentation_WithInvalidId_ReturnsNotFound()
    {
        // Act
        var result = await _controller.GetPresentation(999);

        // Assert
        result.Result.Should().BeOfType<NotFoundObjectResult>();
    }

    [Fact]
    public async Task CreatePresentation_WithValidData_ReturnsCreated()
    {
        // Arrange
        var request = new CreatePresentationRequest("New Talk", "Jane Doe");

        // Act
        var result = await _controller.CreatePresentation(request);

        // Assert
        var createdResult = result.Result.Should().BeOfType<CreatedAtActionResult>().Subject;
        var dto = createdResult.Value.Should().BeOfType<PresentationDto>().Subject;
        dto.Title.Should().Be("New Talk");
        dto.Speaker.Should().Be("Jane Doe");

        var saved = await _context.Presentations.FirstAsync();
        saved.Title.Should().Be("New Talk");
    }

    [Fact]
    public async Task CreatePresentation_WithNullSpeaker_ReturnsCreated()
    {
        // Arrange
        var request = new CreatePresentationRequest("Talk Without Speaker", null);

        // Act
        var result = await _controller.CreatePresentation(request);

        // Assert
        var createdResult = result.Result.Should().BeOfType<CreatedAtActionResult>().Subject;
        var dto = createdResult.Value.Should().BeOfType<PresentationDto>().Subject;
        dto.Title.Should().Be("Talk Without Speaker");
        dto.Speaker.Should().BeNull();
    }

    [Fact]
    public async Task UpdatePresentation_WithValidId_ReturnsUpdated()
    {
        // Arrange
        var presentation = new Presentation { Title = "Old Title", Speaker = "Old Speaker" };
        _context.Presentations.Add(presentation);
        await _context.SaveChangesAsync();

        var request = new UpdatePresentationRequest("New Title", "New Speaker");

        // Act
        var result = await _controller.UpdatePresentation(presentation.PreId, request);

        // Assert
        var okResult = result.Result.Should().BeOfType<OkObjectResult>().Subject;
        var dto = okResult.Value.Should().BeOfType<PresentationDto>().Subject;
        dto.Title.Should().Be("New Title");
        dto.Speaker.Should().Be("New Speaker");
    }

    [Fact]
    public async Task UpdatePresentation_WithInvalidId_ReturnsNotFound()
    {
        // Arrange
        var request = new UpdatePresentationRequest("Title", "Speaker");

        // Act
        var result = await _controller.UpdatePresentation(999, request);

        // Assert
        result.Result.Should().BeOfType<NotFoundObjectResult>();
    }

    [Fact]
    public async Task DeletePresentation_WithValidId_ReturnsNoContent()
    {
        // Arrange
        var presentation = new Presentation { Title = "To Delete", Speaker = "Speaker" };
        _context.Presentations.Add(presentation);
        await _context.SaveChangesAsync();

        // Act
        var result = await _controller.DeletePresentation(presentation.PreId);

        // Assert
        result.Should().BeOfType<NoContentResult>();
        _context.Presentations.Should().BeEmpty();
    }

    [Fact]
    public async Task DeletePresentation_WithInvalidId_ReturnsNotFound()
    {
        // Act
        var result = await _controller.DeletePresentation(999);

        // Assert
        result.Should().BeOfType<NotFoundObjectResult>();
    }

    [Fact]
    public async Task DeletePresentation_WithAssociatedSessions_ReturnsBadRequest()
    {
        // Arrange
        var presentation = new Presentation { Title = "With Sessions", Speaker = "Speaker" };
        var contingent = new Contingent(100, 50);
        var conference = new Conference
        {
            CcId = 1,
            Name = "Conference",
            DateFrom = DateTime.Today,
            DateTo = DateTime.Today.AddDays(3)
        };
        _context.Presentations.Add(presentation);
        _context.Contingents.Add(contingent);
        _context.Conferences.Add(conference);
        await _context.SaveChangesAsync();

        var session = new Session
        {
            ConferenceId = conference.ConferenceId,
            RoomId = 1,
            PreId = presentation.PreId,
            ContingentId = contingent.ContingentId,
            Datetime = DateTime.Today.AddDays(1)
        };
        _context.Sessions.Add(session);
        await _context.SaveChangesAsync();

        // Act
        var result = await _controller.DeletePresentation(presentation.PreId);

        // Assert
        result.Should().BeOfType<BadRequestObjectResult>();
        _context.Presentations.Should().NotBeEmpty();
    }
}
