using FlexConMan.ConferenceService.Data;
using FlexConMan.ConferenceService.Models;
using FlexConMan.Shared.Contracts.DTOs;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace FlexConMan.ConferenceService.Controllers;

[ApiController]
[Route("api/presentations")]
[Authorize]
public class PresentationsController : ControllerBase
{
    private readonly ConferenceDbContext _context;
    private readonly ILogger<PresentationsController> _logger;

    public PresentationsController(
        ConferenceDbContext context,
        ILogger<PresentationsController> logger)
    {
        _context = context;
        _logger = logger;
    }

    [HttpGet]
    public async Task<ActionResult<IEnumerable<PresentationDto>>> GetPresentations()
    {
        var presentations = await _context.Presentations.ToListAsync();

        return Ok(presentations.Select(p => new PresentationDto(
            p.PreId,
            p.Title,
            p.Speaker
        )));
    }

    [HttpGet("{id}")]
    public async Task<ActionResult<PresentationDto>> GetPresentation(int id)
    {
        var presentation = await _context.Presentations.FindAsync(id);
        if (presentation == null)
        {
            return NotFound(new { message = "Presentation not found" });
        }

        return Ok(new PresentationDto(
            presentation.PreId,
            presentation.Title,
            presentation.Speaker
        ));
    }

    [HttpPost]
    [Authorize(Roles = "ADMIN")]
    public async Task<ActionResult<PresentationDto>> CreatePresentation(
        [FromBody] CreatePresentationRequest request)
    {
        var presentation = new Presentation
        {
            Title = request.Title,
            Speaker = request.Speaker
        };

        _context.Presentations.Add(presentation);
        await _context.SaveChangesAsync();

        _logger.LogInformation("Created presentation {Id}: {Title}", presentation.PreId, presentation.Title);

        return CreatedAtAction(
            nameof(GetPresentation),
            new { id = presentation.PreId },
            new PresentationDto(presentation.PreId, presentation.Title, presentation.Speaker)
        );
    }

    [HttpPut("{id}")]
    [Authorize(Roles = "ADMIN")]
    public async Task<ActionResult<PresentationDto>> UpdatePresentation(
        int id,
        [FromBody] UpdatePresentationRequest request)
    {
        var presentation = await _context.Presentations.FindAsync(id);
        if (presentation == null)
        {
            return NotFound(new { message = "Presentation not found" });
        }

        presentation.Title = request.Title;
        presentation.Speaker = request.Speaker;

        await _context.SaveChangesAsync();

        _logger.LogInformation("Updated presentation {Id}: {Title}", presentation.PreId, presentation.Title);

        return Ok(new PresentationDto(presentation.PreId, presentation.Title, presentation.Speaker));
    }

    [HttpDelete("{id}")]
    [Authorize(Roles = "ADMIN")]
    public async Task<IActionResult> DeletePresentation(int id)
    {
        var presentation = await _context.Presentations
            .Include(p => p.Sessions)
            .FirstOrDefaultAsync(p => p.PreId == id);

        if (presentation == null)
        {
            return NotFound(new { message = "Presentation not found" });
        }

        if (presentation.Sessions.Any())
        {
            return BadRequest(new { message = "Cannot delete presentation with associated sessions" });
        }

        _context.Presentations.Remove(presentation);
        await _context.SaveChangesAsync();

        _logger.LogInformation("Deleted presentation {Id}", id);

        return NoContent();
    }
}
