using FlexConMan.Bff.Services;
using FlexConMan.Shared.Contracts.DTOs;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace FlexConMan.Bff.Pages.Sessions;

[Authorize(Roles = "ADMIN")]
public class EditModel : BasePageModel
{
    private readonly ConferenceServiceClient _conferenceClient;
    private readonly VenueServiceClient _venueClient;

    public EditModel(ConferenceServiceClient conferenceClient, VenueServiceClient venueClient)
    {
        _conferenceClient = conferenceClient;
        _venueClient = venueClient;
    }

    [BindProperty]
    public EditSessionInput Input { get; set; } = new();

    public SelectList Rooms { get; set; } = default!;
    public SelectList Presentations { get; set; } = default!;

    public class EditSessionInput
    {
        public int SessionId { get; set; }
        public int RoomId { get; set; }
        public int PreId { get; set; }
        public DateTime Datetime { get; set; }
    }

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

        var session = await _conferenceClient.GetSessionAsync(id.Value, token);
        if (session == null)
        {
            return NotFound();
        }

        Input = new EditSessionInput
        {
            SessionId = session.SessionId,
            RoomId = session.RoomId,
            PreId = session.PreId,
            Datetime = session.Datetime
        };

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

        var request = new UpdateSessionRequest(Input.RoomId, Input.PreId, Input.Datetime);
        var success = await _conferenceClient.UpdateSessionAsync(Input.SessionId, request, token);

        if (!success)
        {
            ModelState.AddModelError(string.Empty, "Failed to update session.");
            await LoadSelectLists(token);
            return Page();
        }

        return RedirectToPage("./Index");
    }

    private async Task LoadSelectLists(string token)
    {
        var rooms = await _venueClient.GetRoomsAsync(token);
        Rooms = new SelectList(rooms, "RoomId", "Name");

        var presentations = await _conferenceClient.GetPresentationsAsync(token);
        Presentations = new SelectList(presentations, "PreId", "Title");
    }
}
