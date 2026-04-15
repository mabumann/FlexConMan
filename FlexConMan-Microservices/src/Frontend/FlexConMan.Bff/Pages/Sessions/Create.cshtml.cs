using FlexConMan.Bff.Services;
using FlexConMan.Shared.Contracts.DTOs;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace FlexConMan.Bff.Pages.Sessions;

[Authorize(Roles = "ADMIN")]
public class CreateModel : BasePageModel
{
    private readonly ConferenceServiceClient _conferenceClient;
    private readonly VenueServiceClient _venueClient;

    public CreateModel(ConferenceServiceClient conferenceClient, VenueServiceClient venueClient)
    {
        _conferenceClient = conferenceClient;
        _venueClient = venueClient;
    }

    [BindProperty]
    public CreateSessionInput Input { get; set; } = new();

    public SelectList Conferences { get; set; } = default!;
    public SelectList Rooms { get; set; } = default!;
    public SelectList Presentations { get; set; } = default!;

    public class CreateSessionInput
    {
        public int ConferenceId { get; set; }
        public int RoomId { get; set; }
        public int PreId { get; set; }
        public DateTime Datetime { get; set; } = DateTime.Today.AddHours(9);
    }

    public async Task<IActionResult> OnGetAsync()
    {
        var token = GetAccessToken();
        if (string.IsNullOrEmpty(token))
        {
            return RedirectToPage("/Account/Login");
        }

        await LoadSelectLists(token);
        return Page();
    }

    public async Task<IActionResult> OnPostAsync()
    {
        var token = GetAccessToken();
        if (string.IsNullOrEmpty(token))
        {
            return RedirectToPage("/Account/Login");
        }

        if (!ModelState.IsValid)
        {
            await LoadSelectLists(token);
            return Page();
        }

        var request = new CreateSessionRequest(Input.ConferenceId, Input.RoomId, Input.PreId, Input.Datetime);
        var result = await _conferenceClient.CreateSessionAsync(request, token);

        if (result == null)
        {
            ModelState.AddModelError(string.Empty, "Failed to create session.");
            await LoadSelectLists(token);
            return Page();
        }

        return RedirectToPage("./Index");
    }

    private async Task LoadSelectLists(string token)
    {
        var conferences = await _conferenceClient.GetConferencesAsync(token);
        Conferences = new SelectList(conferences, "ConferenceId", "Name");

        var rooms = await _venueClient.GetRoomsAsync(token);
        Rooms = new SelectList(rooms, "RoomId", "Name");

        var presentations = await _conferenceClient.GetPresentationsAsync(token);
        Presentations = new SelectList(presentations, "PreId", "Title");
    }
}
