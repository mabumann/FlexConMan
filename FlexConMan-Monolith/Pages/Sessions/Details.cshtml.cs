using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using FlexConMan_Monolith.Models;

namespace FlexConMan_Monolith.Pages.Sessions;

public class DetailsModel(ApplicationDbContext context) : PageModel
{
    public Session Session { get; set; } = default!;
    public int RoomSeatCount { get; set; }
    public int TicketsSold { get; set; }

    public async Task<IActionResult> OnGetAsync(int id)
    {
        if (id == null)
        {
            return NotFound();
        }

        var session = await context.Sessions
            .Include(s => s.Room)
            .Include(s => s.Conference)
            .Include(s => s.Presentation)
            .FirstOrDefaultAsync(m => m.SessionId == id);
        if (session == null)
        {
            return NotFound();
        }

        Session = session;

        RoomSeatCount = Session.Room?.NumberOfSeats ?? 0;
        TicketsSold = await context.Tickets
            .CountAsync(t => t.SessionId == Session.SessionId);
        return Page();
    }
}