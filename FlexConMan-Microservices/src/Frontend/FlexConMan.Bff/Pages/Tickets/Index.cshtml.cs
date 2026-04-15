using FlexConMan.Bff.Services;
using FlexConMan.Shared.Contracts.DTOs;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace FlexConMan.Bff.Pages.Tickets;

[Authorize]
public class IndexModel : BasePageModel
{
    private readonly TicketingServiceClient _ticketingClient;

    public IndexModel(TicketingServiceClient ticketingClient)
    {
        _ticketingClient = ticketingClient;
    }

    public IList<TicketDto> Tickets { get; set; } = new List<TicketDto>();

    public async Task<IActionResult> OnGetAsync()
    {
        var token = GetAccessToken();
        if (string.IsNullOrEmpty(token))
        {
            return RedirectToPage("/Account/Login");
        }

        Tickets = await _ticketingClient.GetTicketsAsync(token);
        return Page();
    }
}
