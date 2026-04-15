using FlexConMan.Bff.Services;
using FlexConMan.Shared.Contracts.DTOs;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace FlexConMan.Bff.Pages.Conferences;

[Authorize]
public class DetailsModel : BasePageModel
{
    private readonly ConferenceServiceClient _conferenceClient;
    private readonly TicketingServiceClient _ticketingClient;

    public DetailsModel(ConferenceServiceClient conferenceClient, TicketingServiceClient ticketingClient)
    {
        _conferenceClient = conferenceClient;
        _ticketingClient = ticketingClient;
    }

    public ConferenceDto Conference { get; set; } = default!;
    public IList<SessionDto> Sessions { get; set; } = new List<SessionDto>();
    public Dictionary<int, ContingentDto?> SessionContingents { get; set; } = new();
    public Dictionary<int, int> UserTicketsBySession { get; set; } = new();
    public string? ErrorMessage { get; set; }

    public async Task<IActionResult> OnGetAsync(int? id)
    {
        if (id == null)
        {
            return NotFound();
        }

        var token = GetAccessToken();
        if (string.IsNullOrEmpty(token))
        {
            return RedirectToPage("/Account/Login");
        }

        var conference = await _conferenceClient.GetConferenceAsync(id.Value, token);
        if (conference == null)
        {
            return NotFound();
        }

        Conference = conference;
        Sessions = await _conferenceClient.GetSessionsByConferenceAsync(id.Value, token);

        // Get contingent for each session
        foreach (var session in Sessions)
        {
            var contingent = await _conferenceClient.GetContingentAsync(session.SessionId, token);
            SessionContingents[session.SessionId] = contingent;
        }

        // Get user's tickets and count by session
        var userTickets = await _ticketingClient.GetTicketsAsync(token);
        foreach (var ticket in userTickets)
        {
            if (!UserTicketsBySession.ContainsKey(ticket.SessionId))
            {
                UserTicketsBySession[ticket.SessionId] = 0;
            }
            UserTicketsBySession[ticket.SessionId]++;
        }

        return Page();
    }

    public async Task<IActionResult> OnPostBuyAsync(int sessionId, int ticketCount)
    {
        var token = GetAccessToken();
        if (string.IsNullOrEmpty(token))
        {
            return RedirectToPage("/Account/Login");
        }

        var request = new PurchaseTicketsRequest(sessionId, ticketCount, "ONLINE");

        var result = await _ticketingClient.PurchaseTicketsAsync(request, token);

        if (result == null || !result.Success)
        {
            ErrorMessage = result?.Message ?? "Failed to purchase tickets.";
            // Reload the page data - need to find the conference ID
            var sessions = await _conferenceClient.GetSessionsAsync(token);
            var session = sessions.FirstOrDefault(s => s.SessionId == sessionId);
            if (session != null)
            {
                return await OnGetAsync(session.ConferenceId);
            }
            return RedirectToPage("/Conferences/Index");
        }

        return RedirectToPage("/Tickets/Index");
    }
}
