using FlexConMan.ConferenceService.Data;
using FlexConMan.ConferenceService.Exceptions;
using FlexConMan.ConferenceService.Models;
using FlexConMan.Shared.Contracts.DTOs;
using FlexConMan.Shared.Contracts.Events;
using FlexConMan.Shared.Infrastructure.Messaging;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace FlexConMan.ConferenceService.Controllers;

[ApiController]
[Route("api/internal")]
[Authorize]
public class InternalController : ControllerBase
{
    private readonly ConferenceDbContext _context;
    private readonly IMessageBus _messageBus;
    private readonly ILogger<InternalController> _logger;

    public InternalController(
        ConferenceDbContext context,
        IMessageBus messageBus,
        ILogger<InternalController> logger)
    {
        _context = context;
        _messageBus = messageBus;
        _logger = logger;
    }

    [HttpPost("contingent/reserve")]
    public async Task<IActionResult> ReserveContingent([FromBody] ReserveContingentRequest request)
    {
        var contingent = await _context.Contingents.FindAsync(request.ContingentId);
        if (contingent == null)
        {
            return NotFound(new { message = "Contingent not found" });
        }

        var session = await _context.Sessions
            .FirstOrDefaultAsync(s => s.ContingentId == request.ContingentId);

        if (!Enum.TryParse<Contingent.ContingentType>(request.ContingentType, out var contingentType))
        {
            return BadRequest(new { message = "Invalid contingent type" });
        }

        try
        {
            contingent.ReduceContingent(contingentType, request.NumberOfTickets);
            await _context.SaveChangesAsync();

            var remainingQuota = contingentType == Contingent.ContingentType.ONLINE
                ? contingent.RemainingOnlineQuota
                : contingent.RemainingBoxofficeQuota;

            // Publish event
            await _messageBus.PublishAsync(new ContingentReservedEvent(
                Guid.NewGuid(),
                contingent.ContingentId,
                session?.SessionId ?? 0,
                request.ContingentType,
                request.NumberOfTickets,
                remainingQuota
            ));

            _logger.LogInformation("Reserved {Count} tickets from contingent {Id}",
                request.NumberOfTickets, contingent.ContingentId);

            return Ok(new ContingentDto(
                contingent.ContingentId,
                contingent.RemainingBoxofficeQuota,
                contingent.RemainingOnlineQuota
            ));
        }
        catch (FlexConManContingentAlreadyExhaustedException ex)
        {
            return BadRequest(new { message = ex.Message });
        }
        catch (FlexConManIllegalNumberOfTicketsException ex)
        {
            return BadRequest(new { message = ex.Message });
        }
    }

    [HttpPost("contingent/release")]
    public async Task<IActionResult> ReleaseContingent([FromBody] ReleaseContingentRequest request)
    {
        var contingent = await _context.Contingents.FindAsync(request.ContingentId);
        if (contingent == null)
        {
            return NotFound(new { message = "Contingent not found" });
        }

        var session = await _context.Sessions
            .FirstOrDefaultAsync(s => s.ContingentId == request.ContingentId);

        if (!Enum.TryParse<Contingent.ContingentType>(request.ContingentType, out var contingentType))
        {
            return BadRequest(new { message = "Invalid contingent type" });
        }

        try
        {
            contingent.ReleaseContingent(contingentType, request.NumberOfTickets);
            await _context.SaveChangesAsync();

            // Publish event
            await _messageBus.PublishAsync(new ContingentReleasedEvent(
                contingent.ContingentId,
                session?.SessionId ?? 0,
                request.ContingentType,
                request.NumberOfTickets
            ));

            _logger.LogInformation("Released {Count} tickets to contingent {Id}",
                request.NumberOfTickets, contingent.ContingentId);

            return Ok(new ContingentDto(
                contingent.ContingentId,
                contingent.RemainingBoxofficeQuota,
                contingent.RemainingOnlineQuota
            ));
        }
        catch (FlexConManIllegalNumberOfTicketsException ex)
        {
            return BadRequest(new { message = ex.Message });
        }
    }

    [HttpGet("contingent/{sessionId}")]
    public async Task<ActionResult<ContingentDto>> GetContingentBySession(int sessionId)
    {
        var session = await _context.Sessions
            .Include(s => s.Contingent)
            .FirstOrDefaultAsync(s => s.SessionId == sessionId);

        if (session?.Contingent == null)
        {
            return NotFound(new { message = "Session or contingent not found" });
        }

        return Ok(new ContingentDto(
            session.Contingent.ContingentId,
            session.Contingent.RemainingBoxofficeQuota,
            session.Contingent.RemainingOnlineQuota
        ));
    }
}
