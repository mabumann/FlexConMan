using FlexConMan.Shared.Contracts.DTOs;
using FlexConMan.Shared.Contracts.Events;
using FlexConMan.Shared.Infrastructure.Messaging;
using FlexConMan.VenueService.Data;
using FlexConMan.VenueService.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace FlexConMan.VenueService.Controllers;

[ApiController]
[Route("api/conference-centers")]
[Authorize]
public class ConferenceCentersController : ControllerBase
{
    private readonly VenueDbContext _context;
    private readonly IMessageBus _messageBus;
    private readonly ILogger<ConferenceCentersController> _logger;

    public ConferenceCentersController(
        VenueDbContext context,
        IMessageBus messageBus,
        ILogger<ConferenceCentersController> logger)
    {
        _context = context;
        _messageBus = messageBus;
        _logger = logger;
    }

    [HttpGet]
    public async Task<ActionResult<IEnumerable<ConferenceCenterDto>>> GetConferenceCenters()
    {
        var centers = await _context.ConferenceCenters
            .Include(cc => cc.Rooms)
            .ToListAsync();

        return Ok(centers.Select(cc => new ConferenceCenterDto(
            cc.CcId,
            cc.Name,
            cc.City,
            cc.Email,
            cc.Rooms.Select(r => new RoomDto(r.RoomId, r.CcId, r.Name, r.NumberOfSeats))
        )));
    }

    [HttpGet("{id}")]
    public async Task<ActionResult<ConferenceCenterDto>> GetConferenceCenter(int id)
    {
        var center = await _context.ConferenceCenters
            .Include(cc => cc.Rooms)
            .FirstOrDefaultAsync(cc => cc.CcId == id);

        if (center == null)
        {
            return NotFound(new { message = "Conference center not found" });
        }

        return Ok(new ConferenceCenterDto(
            center.CcId,
            center.Name,
            center.City,
            center.Email,
            center.Rooms.Select(r => new RoomDto(r.RoomId, r.CcId, r.Name, r.NumberOfSeats))
        ));
    }

    [HttpPost]
    [Authorize(Roles = "ADMIN")]
    public async Task<ActionResult<ConferenceCenterDto>> CreateConferenceCenter(
        [FromBody] CreateConferenceCenterRequest request)
    {
        var center = new ConferenceCenter
        {
            Name = request.Name,
            City = request.City,
            Email = request.Email
        };

        _context.ConferenceCenters.Add(center);
        await _context.SaveChangesAsync();

        _logger.LogInformation("Created conference center {Id}: {Name}", center.CcId, center.Name);

        return CreatedAtAction(
            nameof(GetConferenceCenter),
            new { id = center.CcId },
            new ConferenceCenterDto(center.CcId, center.Name, center.City, center.Email)
        );
    }

    [HttpPut("{id}")]
    [Authorize(Roles = "ADMIN")]
    public async Task<ActionResult<ConferenceCenterDto>> UpdateConferenceCenter(
        int id,
        [FromBody] UpdateConferenceCenterRequest request)
    {
        var center = await _context.ConferenceCenters.FindAsync(id);
        if (center == null)
        {
            return NotFound(new { message = "Conference center not found" });
        }

        center.Name = request.Name;
        center.City = request.City;
        center.Email = request.Email;

        await _context.SaveChangesAsync();

        _logger.LogInformation("Updated conference center {Id}: {Name}", center.CcId, center.Name);

        return Ok(new ConferenceCenterDto(center.CcId, center.Name, center.City, center.Email));
    }

    [HttpDelete("{id}")]
    [Authorize(Roles = "ADMIN")]
    public async Task<IActionResult> DeleteConferenceCenter(int id)
    {
        var center = await _context.ConferenceCenters
            .Include(cc => cc.Rooms)
            .FirstOrDefaultAsync(cc => cc.CcId == id);

        if (center == null)
        {
            return NotFound(new { message = "Conference center not found" });
        }

        _context.ConferenceCenters.Remove(center);
        await _context.SaveChangesAsync();

        // Publish event for other services
        await _messageBus.PublishAsync(new ConferenceCenterDeletedEvent(id));

        _logger.LogInformation("Deleted conference center {Id}", id);

        return NoContent();
    }

    [HttpGet("{id}/rooms")]
    public async Task<ActionResult<IEnumerable<RoomDto>>> GetRoomsForConferenceCenter(int id)
    {
        var center = await _context.ConferenceCenters
            .Include(cc => cc.Rooms)
            .FirstOrDefaultAsync(cc => cc.CcId == id);

        if (center == null)
        {
            return NotFound(new { message = "Conference center not found" });
        }

        return Ok(center.Rooms.Select(r => new RoomDto(
            r.RoomId,
            r.CcId,
            r.Name,
            r.NumberOfSeats,
            center.Name
        )));
    }
}
