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
[Route("api/rooms")]
[Authorize]
public class RoomsController : ControllerBase
{
    private readonly VenueDbContext _context;
    private readonly IMessageBus _messageBus;
    private readonly ILogger<RoomsController> _logger;

    public RoomsController(
        VenueDbContext context,
        IMessageBus messageBus,
        ILogger<RoomsController> logger)
    {
        _context = context;
        _messageBus = messageBus;
        _logger = logger;
    }

    [HttpGet]
    public async Task<ActionResult<IEnumerable<RoomDto>>> GetRooms([FromQuery] int? ccId)
    {
        var query = _context.Rooms.Include(r => r.ConferenceCenter).AsQueryable();

        if (ccId.HasValue)
        {
            query = query.Where(r => r.CcId == ccId.Value);
        }

        var rooms = await query.ToListAsync();

        return Ok(rooms.Select(r => new RoomDto(
            r.RoomId,
            r.CcId,
            r.Name,
            r.NumberOfSeats,
            r.ConferenceCenter?.Name
        )));
    }

    [HttpGet("{id}")]
    public async Task<ActionResult<RoomDto>> GetRoom(int id)
    {
        var room = await _context.Rooms
            .Include(r => r.ConferenceCenter)
            .FirstOrDefaultAsync(r => r.RoomId == id);

        if (room == null)
        {
            return NotFound(new { message = "Room not found" });
        }

        return Ok(new RoomDto(
            room.RoomId,
            room.CcId,
            room.Name,
            room.NumberOfSeats,
            room.ConferenceCenter?.Name
        ));
    }

    [HttpPost]
    [Authorize(Roles = "ADMIN")]
    public async Task<ActionResult<RoomDto>> CreateRoom([FromBody] CreateRoomRequest request)
    {
        var center = await _context.ConferenceCenters.FindAsync(request.CcId);
        if (center == null)
        {
            return BadRequest(new { message = "Conference center not found" });
        }

        var room = new Room
        {
            CcId = request.CcId,
            Name = request.Name,
            NumberOfSeats = request.NumberOfSeats
        };

        _context.Rooms.Add(room);
        await _context.SaveChangesAsync();

        // Publish event
        await _messageBus.PublishAsync(new RoomCreatedEvent(
            room.RoomId,
            room.CcId,
            room.Name,
            room.NumberOfSeats
        ));

        _logger.LogInformation("Created room {Id}: {Name} with {Seats} seats",
            room.RoomId, room.Name, room.NumberOfSeats);

        return CreatedAtAction(
            nameof(GetRoom),
            new { id = room.RoomId },
            new RoomDto(room.RoomId, room.CcId, room.Name, room.NumberOfSeats, center.Name)
        );
    }

    [HttpPut("{id}")]
    [Authorize(Roles = "ADMIN")]
    public async Task<ActionResult<RoomDto>> UpdateRoom(int id, [FromBody] UpdateRoomRequest request)
    {
        var room = await _context.Rooms
            .Include(r => r.ConferenceCenter)
            .FirstOrDefaultAsync(r => r.RoomId == id);

        if (room == null)
        {
            return NotFound(new { message = "Room not found" });
        }

        var oldCapacity = room.NumberOfSeats;

        room.Name = request.Name;
        room.NumberOfSeats = request.NumberOfSeats;

        await _context.SaveChangesAsync();

        // Publish events
        await _messageBus.PublishAsync(new RoomUpdatedEvent(
            room.RoomId,
            room.CcId,
            room.Name,
            room.NumberOfSeats
        ));

        if (oldCapacity != room.NumberOfSeats)
        {
            await _messageBus.PublishAsync(new RoomCapacityChangedEvent(
                room.RoomId,
                oldCapacity,
                room.NumberOfSeats
            ));
        }

        _logger.LogInformation("Updated room {Id}: {Name}", room.RoomId, room.Name);

        return Ok(new RoomDto(
            room.RoomId,
            room.CcId,
            room.Name,
            room.NumberOfSeats,
            room.ConferenceCenter?.Name
        ));
    }

    [HttpDelete("{id}")]
    [Authorize(Roles = "ADMIN")]
    public async Task<IActionResult> DeleteRoom(int id)
    {
        var room = await _context.Rooms.FindAsync(id);
        if (room == null)
        {
            return NotFound(new { message = "Room not found" });
        }

        _context.Rooms.Remove(room);
        await _context.SaveChangesAsync();

        // Publish event
        await _messageBus.PublishAsync(new RoomDeletedEvent(room.RoomId));

        _logger.LogInformation("Deleted room {Id}", id);

        return NoContent();
    }
}
