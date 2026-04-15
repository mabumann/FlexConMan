using FlexConMan.ConferenceService.Data;
using FlexConMan.ConferenceService.Models;
using FlexConMan.ConferenceService.Services;
using FlexConMan.Shared.Contracts.DTOs;
using FlexConMan.Shared.Contracts.Events;
using FlexConMan.Shared.Infrastructure.Messaging;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace FlexConMan.ConferenceService.Controllers;

[ApiController]
[Route("api/sessions")]
[Authorize]
public class SessionsController : ControllerBase
{
    private readonly ConferenceDbContext _context;
    private readonly IVenueServiceClient _venueClient;
    private readonly IMessageBus _messageBus;
    private readonly ILogger<SessionsController> _logger;

    public SessionsController(
        ConferenceDbContext context,
        IVenueServiceClient venueClient,
        IMessageBus messageBus,
        ILogger<SessionsController> logger)
    {
        _context = context;
        _venueClient = venueClient;
        _messageBus = messageBus;
        _logger = logger;
    }

    [HttpGet]
    public async Task<ActionResult<IEnumerable<SessionDto>>> GetSessions()
    {
        var sessions = await _context.Sessions
            .Include(s => s.Conference)
            .Include(s => s.Presentation)
            .Include(s => s.Contingent)
            .ToListAsync();

        return Ok(sessions.Select(s => new SessionDto(
            s.SessionId,
            s.ConferenceId,
            s.RoomId,
            s.PreId,
            s.ContingentId,
            s.Datetime,
            s.Conference?.Name,
            null,
            s.Presentation?.Title,
            s.Presentation?.Speaker,
            s.Contingent?.RemainingOnlineQuota,
            s.Contingent?.RemainingBoxofficeQuota
        )));
    }

    [HttpGet("{id}")]
    public async Task<ActionResult<SessionDto>> GetSession(int id)
    {
        var session = await _context.Sessions
            .Include(s => s.Conference)
            .Include(s => s.Presentation)
            .Include(s => s.Contingent)
            .FirstOrDefaultAsync(s => s.SessionId == id);

        if (session == null)
        {
            return NotFound(new { message = "Session not found" });
        }

        return Ok(new SessionDto(
            session.SessionId,
            session.ConferenceId,
            session.RoomId,
            session.PreId,
            session.ContingentId,
            session.Datetime,
            session.Conference?.Name,
            null,
            session.Presentation?.Title,
            session.Presentation?.Speaker,
            session.Contingent?.RemainingOnlineQuota,
            session.Contingent?.RemainingBoxofficeQuota
        ));
    }

    [HttpGet("{id}/availability")]
    public async Task<ActionResult<SessionAvailabilityDto>> GetSessionAvailability(int id)
    {
        var session = await _context.Sessions
            .Include(s => s.Contingent)
            .FirstOrDefaultAsync(s => s.SessionId == id);

        if (session == null || session.Contingent == null)
        {
            return NotFound(new { message = "Session or contingent not found" });
        }

        return Ok(new SessionAvailabilityDto(
            session.SessionId,
            session.Contingent.RemainingOnlineQuota,
            session.Contingent.RemainingBoxofficeQuota
        ));
    }

    [HttpPost]
    [Authorize(Roles = "ADMIN")]
    public async Task<ActionResult<SessionDto>> CreateSession([FromBody] CreateSessionRequest request)
    {
        // Validate conference exists
        var conference = await _context.Conferences.FindAsync(request.ConferenceId);
        if (conference == null)
        {
            return BadRequest(new { message = "Conference not found" });
        }

        // Validate session datetime is within conference dates
        if (request.Datetime < conference.DateFrom || request.Datetime > conference.DateTo.AddHours(23).AddMinutes(59).AddSeconds(59))
        {
            return BadRequest(new
            {
                message = $"Session date must be between {conference.DateFrom:dd.MM.yyyy} and {conference.DateTo:dd.MM.yyyy}"
            });
        }

        // Get room capacity from Venue Service
        var room = await _venueClient.GetRoomAsync(request.RoomId);
        if (room == null || room.NumberOfSeats <= 0)
        {
            return BadRequest(new { message = "Room not found or has no seats" });
        }

        // Create contingent based on room capacity
        var contingent = new Contingent(room.NumberOfSeats, 100);
        _context.Contingents.Add(contingent);
        await _context.SaveChangesAsync();

        // Create session
        var session = new Session
        {
            ConferenceId = request.ConferenceId,
            RoomId = request.RoomId,
            PreId = request.PreId,
            Datetime = request.Datetime,
            ContingentId = contingent.ContingentId
        };

        _context.Sessions.Add(session);
        await _context.SaveChangesAsync();

        // Load presentation for response
        var presentation = await _context.Presentations.FindAsync(request.PreId);

        // Publish event
        await _messageBus.PublishAsync(new SessionCreatedEvent(
            session.SessionId,
            session.ConferenceId,
            session.RoomId,
            session.PreId,
            contingent.ContingentId,
            session.Datetime
        ));

        _logger.LogInformation("Created session {Id} with contingent {ContingentId}",
            session.SessionId, contingent.ContingentId);

        return CreatedAtAction(
            nameof(GetSession),
            new { id = session.SessionId },
            new SessionDto(
                session.SessionId,
                session.ConferenceId,
                session.RoomId,
                session.PreId,
                session.ContingentId,
                session.Datetime,
                conference.Name,
                room.Name,
                presentation?.Title,
                presentation?.Speaker,
                contingent.RemainingOnlineQuota,
                contingent.RemainingBoxofficeQuota
            )
        );
    }

    [HttpPut("{id}")]
    [Authorize(Roles = "ADMIN")]
    public async Task<ActionResult<SessionDto>> UpdateSession(int id, [FromBody] UpdateSessionRequest request)
    {
        var session = await _context.Sessions
            .Include(s => s.Conference)
            .Include(s => s.Contingent)
            .FirstOrDefaultAsync(s => s.SessionId == id);

        if (session == null)
        {
            return NotFound(new { message = "Session not found" });
        }

        // Validate session datetime is within conference dates
        if (session.Conference != null &&
            (request.Datetime < session.Conference.DateFrom ||
             request.Datetime > session.Conference.DateTo.AddHours(23).AddMinutes(59).AddSeconds(59)))
        {
            return BadRequest(new
            {
                message = $"Session date must be between {session.Conference.DateFrom:dd.MM.yyyy} and {session.Conference.DateTo:dd.MM.yyyy}"
            });
        }

        session.RoomId = request.RoomId;
        session.PreId = request.PreId;
        session.Datetime = request.Datetime;

        await _context.SaveChangesAsync();

        // Publish event
        await _messageBus.PublishAsync(new SessionUpdatedEvent(
            session.SessionId,
            session.ConferenceId,
            session.RoomId,
            session.PreId,
            session.Datetime
        ));

        var presentation = await _context.Presentations.FindAsync(session.PreId);

        _logger.LogInformation("Updated session {Id}", session.SessionId);

        return Ok(new SessionDto(
            session.SessionId,
            session.ConferenceId,
            session.RoomId,
            session.PreId,
            session.ContingentId,
            session.Datetime,
            session.Conference?.Name,
            null,
            presentation?.Title,
            presentation?.Speaker,
            session.Contingent?.RemainingOnlineQuota,
            session.Contingent?.RemainingBoxofficeQuota
        ));
    }

    [HttpDelete("{id}")]
    [Authorize(Roles = "ADMIN")]
    public async Task<IActionResult> DeleteSession(int id)
    {
        var session = await _context.Sessions.FindAsync(id);
        if (session == null)
        {
            return NotFound(new { message = "Session not found" });
        }

        var contingentId = session.ContingentId;

        _context.Sessions.Remove(session);
        await _context.SaveChangesAsync();

        // Publish event
        await _messageBus.PublishAsync(new SessionDeletedEvent(session.SessionId, contingentId));

        _logger.LogInformation("Deleted session {Id}", id);

        return NoContent();
    }
}
