using System.Security.Claims;
using FlexConMan.Shared.Contracts.DTOs;
using FlexConMan.Shared.Contracts.Events;
using FlexConMan.Shared.Infrastructure.Messaging;
using FlexConMan.TicketingService.Data;
using FlexConMan.TicketingService.Models;
using FlexConMan.TicketingService.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace FlexConMan.TicketingService.Controllers;

[ApiController]
[Route("api/tickets")]
[Authorize]
public class TicketsController : ControllerBase
{
    private readonly TicketingDbContext _context;
    private readonly IConferenceServiceClient _conferenceClient;
    private readonly IMessageBus _messageBus;
    private readonly ILogger<TicketsController> _logger;

    public TicketsController(
        TicketingDbContext context,
        IConferenceServiceClient conferenceClient,
        IMessageBus messageBus,
        ILogger<TicketsController> logger)
    {
        _context = context;
        _conferenceClient = conferenceClient;
        _messageBus = messageBus;
        _logger = logger;
    }

    [HttpGet]
    public async Task<ActionResult<IEnumerable<TicketDto>>> GetTickets()
    {
        var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
        var isAdmin = User.IsInRole("ADMIN");

        IQueryable<Ticket> query = _context.Tickets;

        // Regular users only see their own tickets
        if (!isAdmin)
        {
            query = query.Where(t => t.CustomerId == userId);
        }

        var tickets = await query.ToListAsync();

        // Fetch session details for each unique session
        var sessionIds = tickets.Select(t => t.SessionId).Distinct().ToList();
        var sessionCache = new Dictionary<int, SessionDto?>();

        foreach (var sessionId in sessionIds)
        {
            sessionCache[sessionId] = await _conferenceClient.GetSessionAsync(sessionId);
        }

        // Build TicketDto list with full details
        var ticketDtos = tickets.Select(t =>
        {
            var session = sessionCache.GetValueOrDefault(t.SessionId);
            return new TicketDto(
                t.OrderId,
                t.CustomerId,
                t.SessionId,
                null, // CustomerEmail - not needed for display
                session?.ConferenceName,
                session?.PresentationTitle,
                session?.Datetime
            );
        }).ToList();

        return Ok(ticketDtos);
    }

    [HttpGet("{id}")]
    public async Task<ActionResult<TicketDto>> GetTicket(int id)
    {
        var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
        var isAdmin = User.IsInRole("ADMIN");

        var ticket = await _context.Tickets.FindAsync(id);
        if (ticket == null)
        {
            return NotFound(new { message = "Ticket not found" });
        }

        // Users can only view their own tickets unless admin
        if (!isAdmin && ticket.CustomerId != userId)
        {
            return Forbid();
        }

        return Ok(new TicketDto(
            ticket.OrderId,
            ticket.CustomerId,
            ticket.SessionId
        ));
    }

    [HttpPost("purchase")]
    public async Task<ActionResult<PurchaseTicketsResponse>> PurchaseTickets(
        [FromBody] PurchaseTicketsRequest request)
    {
        var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
        if (string.IsNullOrEmpty(userId))
        {
            return Unauthorized();
        }

        // Check if user already has tickets for this session
        var existingTickets = await _context.Tickets
            .AnyAsync(t => t.SessionId == request.SessionId && t.CustomerId == userId);

        if (existingTickets)
        {
            return BadRequest(new PurchaseTicketsResponse(
                false,
                "You already have tickets for this session",
                null,
                null
            ));
        }

        // Validate request
        if (request.TicketCount <= 0)
        {
            return BadRequest(new PurchaseTicketsResponse(
                false,
                "Ticket count must be greater than 0",
                null,
                null
            ));
        }

        // Get session to validate it exists
        var session = await _conferenceClient.GetSessionAsync(request.SessionId);
        if (session == null)
        {
            return BadRequest(new PurchaseTicketsResponse(
                false,
                "Session not found",
                null,
                null
            ));
        }

        // Get contingent
        var contingent = await _conferenceClient.GetContingentAsync(request.SessionId);
        if (contingent == null || session.ContingentId == null)
        {
            return BadRequest(new PurchaseTicketsResponse(
                false,
                "Contingent not found for session",
                null,
                null
            ));
        }

        // Check availability
        var availableQuota = request.ContingentType.ToUpper() == "ONLINE"
            ? contingent.RemainingOnlineQuota
            : contingent.RemainingBoxofficeQuota;

        if (availableQuota < request.TicketCount)
        {
            return BadRequest(new PurchaseTicketsResponse(
                false,
                $"Not enough tickets available. Only {availableQuota} remaining.",
                null,
                null
            ));
        }

        // Reserve contingent
        var reserveResult = await _conferenceClient.ReserveContingentAsync(
            session.ContingentId.Value,
            request.ContingentType.ToUpper(),
            request.TicketCount
        );

        if (reserveResult == null)
        {
            return BadRequest(new PurchaseTicketsResponse(
                false,
                "Failed to reserve tickets. Please try again.",
                null,
                null
            ));
        }

        // Create tickets
        var tickets = new List<Ticket>();
        for (var i = 0; i < request.TicketCount; i++)
        {
            var ticket = new Ticket
            {
                CustomerId = userId,
                SessionId = request.SessionId
            };
            tickets.Add(ticket);
            _context.Tickets.Add(ticket);
        }

        await _context.SaveChangesAsync();

        // Publish event
        await _messageBus.PublishAsync(new TicketPurchasedEvent(
            Guid.NewGuid(),
            userId,
            request.SessionId,
            request.TicketCount,
            tickets.Select(t => t.OrderId)
        ));

        _logger.LogInformation("User {UserId} purchased {Count} tickets for session {SessionId}",
            userId, request.TicketCount, request.SessionId);

        return Ok(new PurchaseTicketsResponse(
            true,
            "Tickets purchased successfully",
            tickets.Select(t => new TicketDto(t.OrderId, t.CustomerId, t.SessionId)),
            null
        ));
    }

    [HttpGet("purchase/{correlationId}/status")]
    public async Task<ActionResult<PurchaseStatusResponse>> GetPurchaseStatus(Guid correlationId)
    {
        var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);

        var pending = await _context.PendingPurchases
            .FirstOrDefaultAsync(p => p.CorrelationId == correlationId);

        if (pending == null)
        {
            return NotFound(new { message = "Purchase not found" });
        }

        // Users can only view their own purchases
        if (pending.CustomerId != userId && !User.IsInRole("ADMIN"))
        {
            return Forbid();
        }

        IEnumerable<TicketDto>? tickets = null;
        if (pending.Status == "COMPLETED")
        {
            var ticketList = await _context.Tickets
                .Where(t => t.CustomerId == pending.CustomerId && t.SessionId == pending.SessionId)
                .Take(pending.TicketCount)
                .ToListAsync();

            tickets = ticketList.Select(t => new TicketDto(t.OrderId, t.CustomerId, t.SessionId));
        }

        return Ok(new PurchaseStatusResponse(
            pending.CorrelationId,
            pending.Status,
            pending.Message,
            tickets
        ));
    }
}
