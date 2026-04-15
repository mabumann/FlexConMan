using System.Security.Claims;
using FlexConMan.Shared.Contracts.DTOs;
using FlexConMan.Shared.Contracts.Events;
using FlexConMan.Shared.Infrastructure.Messaging;
using FlexConMan.TicketingService.Controllers;
using FlexConMan.TicketingService.Data;
using FlexConMan.TicketingService.Models;
using FlexConMan.TicketingService.Services;
using FluentAssertions;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using Moq;
using Xunit;

namespace FlexConMan.TicketingService.Tests.Controllers;

public class TicketsControllerTests : IDisposable
{
    private readonly TicketingDbContext _context;
    private readonly Mock<IConferenceServiceClient> _conferenceClientMock;
    private readonly Mock<IMessageBus> _messageBusMock;
    private readonly Mock<ILogger<TicketsController>> _loggerMock;
    private readonly TicketsController _controller;

    public TicketsControllerTests()
    {
        var options = new DbContextOptionsBuilder<TicketingDbContext>()
            .UseInMemoryDatabase(databaseName: Guid.NewGuid().ToString())
            .Options;

        _context = new TicketingDbContext(options);
        _conferenceClientMock = new Mock<IConferenceServiceClient>();
        _messageBusMock = new Mock<IMessageBus>();
        _loggerMock = new Mock<ILogger<TicketsController>>();

        _controller = new TicketsController(
            _context,
            _conferenceClientMock.Object,
            _messageBusMock.Object,
            _loggerMock.Object);
    }

    public void Dispose()
    {
        _context.Database.EnsureDeleted();
        _context.Dispose();
    }

    private void SetupUser(string userId, bool isAdmin = false)
    {
        var claims = new List<Claim>
        {
            new(ClaimTypes.NameIdentifier, userId)
        };
        if (isAdmin)
        {
            claims.Add(new Claim(ClaimTypes.Role, "ADMIN"));
        }

        var identity = new ClaimsIdentity(claims, "TestAuth");
        var claimsPrincipal = new ClaimsPrincipal(identity);

        _controller.ControllerContext = new ControllerContext
        {
            HttpContext = new DefaultHttpContext { User = claimsPrincipal }
        };
    }

    [Fact]
    public async Task GetTickets_RegularUser_ReturnsOnlyOwnTickets()
    {
        // Arrange
        SetupUser("user-1");

        _context.Tickets.AddRange(
            new Ticket { CustomerId = "user-1", SessionId = 1 },
            new Ticket { CustomerId = "user-1", SessionId = 2 },
            new Ticket { CustomerId = "user-2", SessionId = 1 }
        );
        await _context.SaveChangesAsync();

        _conferenceClientMock.Setup(x => x.GetSessionAsync(It.IsAny<int>(), default))
            .ReturnsAsync(new SessionDto(1, 1, 1, 1, 1, DateTime.Now, "Conference", "Room", "Talk", "Speaker", 50, 50));

        // Act
        var result = await _controller.GetTickets();

        // Assert
        var okResult = result.Result.Should().BeOfType<OkObjectResult>().Subject;
        var tickets = okResult.Value.Should().BeAssignableTo<IEnumerable<TicketDto>>().Subject;
        tickets.Should().HaveCount(2);
        tickets.Should().AllSatisfy(t => t.CustomerId.Should().Be("user-1"));
    }

    [Fact]
    public async Task GetTickets_AdminUser_ReturnsAllTickets()
    {
        // Arrange
        SetupUser("admin-1", isAdmin: true);

        _context.Tickets.AddRange(
            new Ticket { CustomerId = "user-1", SessionId = 1 },
            new Ticket { CustomerId = "user-2", SessionId = 1 },
            new Ticket { CustomerId = "user-3", SessionId = 2 }
        );
        await _context.SaveChangesAsync();

        _conferenceClientMock.Setup(x => x.GetSessionAsync(It.IsAny<int>(), default))
            .ReturnsAsync(new SessionDto(1, 1, 1, 1, 1, DateTime.Now, "Conference", "Room", "Talk", "Speaker", 50, 50));

        // Act
        var result = await _controller.GetTickets();

        // Assert
        var okResult = result.Result.Should().BeOfType<OkObjectResult>().Subject;
        var tickets = okResult.Value.Should().BeAssignableTo<IEnumerable<TicketDto>>().Subject;
        tickets.Should().HaveCount(3);
    }

    [Fact]
    public async Task GetTicket_WithValidId_ReturnsTicket()
    {
        // Arrange
        SetupUser("user-1");

        var ticket = new Ticket { CustomerId = "user-1", SessionId = 1 };
        _context.Tickets.Add(ticket);
        await _context.SaveChangesAsync();

        // Act
        var result = await _controller.GetTicket(ticket.OrderId);

        // Assert
        var okResult = result.Result.Should().BeOfType<OkObjectResult>().Subject;
        var dto = okResult.Value.Should().BeOfType<TicketDto>().Subject;
        dto.SessionId.Should().Be(1);
    }

    [Fact]
    public async Task GetTicket_WithInvalidId_ReturnsNotFound()
    {
        // Arrange
        SetupUser("user-1");

        // Act
        var result = await _controller.GetTicket(999);

        // Assert
        result.Result.Should().BeOfType<NotFoundObjectResult>();
    }

    [Fact]
    public async Task GetTicket_OtherUsersTicket_ReturnsForbid()
    {
        // Arrange
        SetupUser("user-1");

        var ticket = new Ticket { CustomerId = "user-2", SessionId = 1 };
        _context.Tickets.Add(ticket);
        await _context.SaveChangesAsync();

        // Act
        var result = await _controller.GetTicket(ticket.OrderId);

        // Assert
        result.Result.Should().BeOfType<ForbidResult>();
    }

    [Fact]
    public async Task GetTicket_AdminCanViewOtherUsersTicket()
    {
        // Arrange
        SetupUser("admin-1", isAdmin: true);

        var ticket = new Ticket { CustomerId = "user-2", SessionId = 1 };
        _context.Tickets.Add(ticket);
        await _context.SaveChangesAsync();

        // Act
        var result = await _controller.GetTicket(ticket.OrderId);

        // Assert
        result.Result.Should().BeOfType<OkObjectResult>();
    }

    [Fact]
    public async Task PurchaseTickets_WithValidData_ReturnsSuccess()
    {
        // Arrange
        SetupUser("user-1");

        var session = new SessionDto(1, 1, 1, 1, 1, DateTime.Now, "Conference", "Room", "Talk", "Speaker", 50, 50);
        var contingent = new ContingentDto(1, 50, 50);

        _conferenceClientMock.Setup(x => x.GetSessionAsync(1, default))
            .ReturnsAsync(session);
        _conferenceClientMock.Setup(x => x.GetContingentAsync(1, default))
            .ReturnsAsync(contingent);
        _conferenceClientMock.Setup(x => x.ReserveContingentAsync(1, "ONLINE", 2, default))
            .ReturnsAsync(new ContingentDto(1, 48, 48));

        var request = new PurchaseTicketsRequest(1, 2, "ONLINE");

        // Act
        var result = await _controller.PurchaseTickets(request);

        // Assert
        var okResult = result.Result.Should().BeOfType<OkObjectResult>().Subject;
        var response = okResult.Value.Should().BeOfType<PurchaseTicketsResponse>().Subject;
        response.Success.Should().BeTrue();
        response.Tickets.Should().HaveCount(2);

        _context.Tickets.Should().HaveCount(2);
        _messageBusMock.Verify(x => x.PublishAsync(It.IsAny<TicketPurchasedEvent>(), default), Times.Once);
    }

    [Fact]
    public async Task PurchaseTickets_WithExistingTickets_ReturnsBadRequest()
    {
        // Arrange
        SetupUser("user-1");

        _context.Tickets.Add(new Ticket { CustomerId = "user-1", SessionId = 1 });
        await _context.SaveChangesAsync();

        var request = new PurchaseTicketsRequest(1, 2, "ONLINE");

        // Act
        var result = await _controller.PurchaseTickets(request);

        // Assert
        var badResult = result.Result.Should().BeOfType<BadRequestObjectResult>().Subject;
        var response = badResult.Value.Should().BeOfType<PurchaseTicketsResponse>().Subject;
        response.Success.Should().BeFalse();
        response.Message.Should().Contain("already have tickets");
    }

    [Fact]
    public async Task PurchaseTickets_WithZeroTickets_ReturnsBadRequest()
    {
        // Arrange
        SetupUser("user-1");

        var request = new PurchaseTicketsRequest(1, 0, "ONLINE");

        // Act
        var result = await _controller.PurchaseTickets(request);

        // Assert
        var badResult = result.Result.Should().BeOfType<BadRequestObjectResult>().Subject;
        var response = badResult.Value.Should().BeOfType<PurchaseTicketsResponse>().Subject;
        response.Success.Should().BeFalse();
        response.Message.Should().Contain("greater than 0");
    }

    [Fact]
    public async Task PurchaseTickets_SessionNotFound_ReturnsBadRequest()
    {
        // Arrange
        SetupUser("user-1");

        _conferenceClientMock.Setup(x => x.GetSessionAsync(1, default))
            .ReturnsAsync((SessionDto?)null);

        var request = new PurchaseTicketsRequest(1, 2, "ONLINE");

        // Act
        var result = await _controller.PurchaseTickets(request);

        // Assert
        var badResult = result.Result.Should().BeOfType<BadRequestObjectResult>().Subject;
        var response = badResult.Value.Should().BeOfType<PurchaseTicketsResponse>().Subject;
        response.Success.Should().BeFalse();
        response.Message.Should().Contain("Session not found");
    }

    [Fact]
    public async Task PurchaseTickets_NotEnoughTickets_ReturnsBadRequest()
    {
        // Arrange
        SetupUser("user-1");

        var session = new SessionDto(1, 1, 1, 1, 1, DateTime.Now, "Conference", "Room", "Talk", "Speaker", 1, 1);
        var contingent = new ContingentDto(1, 1, 1);

        _conferenceClientMock.Setup(x => x.GetSessionAsync(1, default))
            .ReturnsAsync(session);
        _conferenceClientMock.Setup(x => x.GetContingentAsync(1, default))
            .ReturnsAsync(contingent);

        var request = new PurchaseTicketsRequest(1, 10, "ONLINE");

        // Act
        var result = await _controller.PurchaseTickets(request);

        // Assert
        var badResult = result.Result.Should().BeOfType<BadRequestObjectResult>().Subject;
        var response = badResult.Value.Should().BeOfType<PurchaseTicketsResponse>().Subject;
        response.Success.Should().BeFalse();
        response.Message.Should().Contain("Not enough tickets");
    }

    [Fact]
    public async Task GetPurchaseStatus_WithValidCorrelationId_ReturnsStatus()
    {
        // Arrange
        SetupUser("user-1");

        var correlationId = Guid.NewGuid();
        var pending = new PendingPurchase
        {
            CorrelationId = correlationId,
            CustomerId = "user-1",
            SessionId = 1,
            TicketCount = 2,
            Status = "PENDING",
            Message = "Processing"
        };
        _context.PendingPurchases.Add(pending);
        await _context.SaveChangesAsync();

        // Act
        var result = await _controller.GetPurchaseStatus(correlationId);

        // Assert
        var okResult = result.Result.Should().BeOfType<OkObjectResult>().Subject;
        var response = okResult.Value.Should().BeOfType<PurchaseStatusResponse>().Subject;
        response.Status.Should().Be("PENDING");
    }

    [Fact]
    public async Task GetPurchaseStatus_WithInvalidCorrelationId_ReturnsNotFound()
    {
        // Arrange
        SetupUser("user-1");

        // Act
        var result = await _controller.GetPurchaseStatus(Guid.NewGuid());

        // Assert
        result.Result.Should().BeOfType<NotFoundObjectResult>();
    }

    [Fact]
    public async Task GetPurchaseStatus_OtherUsersPurchase_ReturnsForbid()
    {
        // Arrange
        SetupUser("user-1");

        var correlationId = Guid.NewGuid();
        var pending = new PendingPurchase
        {
            CorrelationId = correlationId,
            CustomerId = "user-2",
            SessionId = 1,
            TicketCount = 2,
            Status = "PENDING",
            Message = "Processing"
        };
        _context.PendingPurchases.Add(pending);
        await _context.SaveChangesAsync();

        // Act
        var result = await _controller.GetPurchaseStatus(correlationId);

        // Assert
        result.Result.Should().BeOfType<ForbidResult>();
    }
}
