using FlexConMan.ConferenceService.Data;
using FlexConMan.ConferenceService.Models;
using FlexConMan.Shared.Contracts.DTOs;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace FlexConMan.ConferenceService.Controllers;

[ApiController]
[Route("api/conferences")]
[Authorize]
public class ConferencesController : ControllerBase
{
    private readonly ConferenceDbContext _context;
    private readonly ILogger<ConferencesController> _logger;

    public ConferencesController(
        ConferenceDbContext context,
        ILogger<ConferencesController> logger)
    {
        _context = context;
        _logger = logger;
    }

    [HttpGet]
    public async Task<ActionResult<IEnumerable<ConferenceDto>>> GetConferences()
    {
        var conferences = await _context.Conferences.ToListAsync();

        return Ok(conferences.Select(c => new ConferenceDto(
            c.ConferenceId,
            c.CcId,
            c.Name,
            c.DateFrom,
            c.DateTo
        )));
    }

    [HttpGet("{id}")]
    public async Task<ActionResult<ConferenceDto>> GetConference(int id)
    {
        var conference = await _context.Conferences
            .Include(c => c.Sessions)
                .ThenInclude(s => s.Presentation)
            .Include(c => c.Sessions)
                .ThenInclude(s => s.Contingent)
            .FirstOrDefaultAsync(c => c.ConferenceId == id);

        if (conference == null)
        {
            return NotFound(new { message = "Conference not found" });
        }

        return Ok(new ConferenceDto(
            conference.ConferenceId,
            conference.CcId,
            conference.Name,
            conference.DateFrom,
            conference.DateTo,
            null,
            conference.Sessions.Select(s => new SessionDto(
                s.SessionId,
                s.ConferenceId,
                s.RoomId,
                s.PreId,
                s.ContingentId,
                s.Datetime,
                conference.Name,
                null,
                s.Presentation?.Title,
                s.Presentation?.Speaker,
                s.Contingent?.RemainingOnlineQuota,
                s.Contingent?.RemainingBoxofficeQuota
            ))
        ));
    }

    [HttpPost]
    [Authorize(Roles = "ADMIN")]
    public async Task<ActionResult<ConferenceDto>> CreateConference(
        [FromBody] CreateConferenceRequest request)
    {
        var conference = new Conference
        {
            CcId = request.CcId,
            Name = request.Name,
            DateFrom = request.DateFrom,
            DateTo = request.DateTo
        };

        _context.Conferences.Add(conference);
        await _context.SaveChangesAsync();

        _logger.LogInformation("Created conference {Id}: {Name}", conference.ConferenceId, conference.Name);

        return CreatedAtAction(
            nameof(GetConference),
            new { id = conference.ConferenceId },
            new ConferenceDto(
                conference.ConferenceId,
                conference.CcId,
                conference.Name,
                conference.DateFrom,
                conference.DateTo
            )
        );
    }

    [HttpPut("{id}")]
    [Authorize(Roles = "ADMIN")]
    public async Task<ActionResult<ConferenceDto>> UpdateConference(
        int id,
        [FromBody] UpdateConferenceRequest request)
    {
        var conference = await _context.Conferences.FindAsync(id);
        if (conference == null)
        {
            return NotFound(new { message = "Conference not found" });
        }

        conference.Name = request.Name;
        conference.DateFrom = request.DateFrom;
        conference.DateTo = request.DateTo;

        await _context.SaveChangesAsync();

        _logger.LogInformation("Updated conference {Id}: {Name}", conference.ConferenceId, conference.Name);

        return Ok(new ConferenceDto(
            conference.ConferenceId,
            conference.CcId,
            conference.Name,
            conference.DateFrom,
            conference.DateTo
        ));
    }

    [HttpDelete("{id}")]
    [Authorize(Roles = "ADMIN")]
    public async Task<IActionResult> DeleteConference(int id)
    {
        var conference = await _context.Conferences
            .Include(c => c.Sessions)
            .FirstOrDefaultAsync(c => c.ConferenceId == id);

        if (conference == null)
        {
            return NotFound(new { message = "Conference not found" });
        }

        _context.Conferences.Remove(conference);
        await _context.SaveChangesAsync();

        _logger.LogInformation("Deleted conference {Id}", id);

        return NoContent();
    }

    [HttpGet("{id}/sessions")]
    public async Task<ActionResult<IEnumerable<SessionDto>>> GetConferenceSessions(int id)
    {
        var conference = await _context.Conferences
            .Include(c => c.Sessions)
                .ThenInclude(s => s.Presentation)
            .Include(c => c.Sessions)
                .ThenInclude(s => s.Contingent)
            .FirstOrDefaultAsync(c => c.ConferenceId == id);

        if (conference == null)
        {
            return NotFound(new { message = "Conference not found" });
        }

        return Ok(conference.Sessions.Select(s => new SessionDto(
            s.SessionId,
            s.ConferenceId,
            s.RoomId,
            s.PreId,
            s.ContingentId,
            s.Datetime,
            conference.Name,
            null,
            s.Presentation?.Title,
            s.Presentation?.Speaker,
            s.Contingent?.RemainingOnlineQuota,
            s.Contingent?.RemainingBoxofficeQuota
        )));
    }
}
