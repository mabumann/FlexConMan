using FlexConMan.Bff.Services;
using FlexConMan.Shared.Contracts.DTOs;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace FlexConMan.Bff.Pages.Rooms;

[Authorize(Roles = "ADMIN")]
public class DeleteModel : BasePageModel
{
    private readonly VenueServiceClient _venueClient;

    public DeleteModel(VenueServiceClient venueClient)
    {
        _venueClient = venueClient;
    }

    public RoomDto Room { get; set; } = default!;

    public async Task<IActionResult> OnGetAsync(int? id)
    {
        if (id == null) return NotFound();
        var token = GetAccessToken();
        if (string.IsNullOrEmpty(token)) return RedirectToPage("/Account/Login");
        var room = await _venueClient.GetRoomAsync(id.Value, token);
        if (room == null) return NotFound();
        Room = room;
        return Page();
    }

    public async Task<IActionResult> OnPostAsync(int? id)
    {
        if (id == null) return NotFound();
        var token = GetAccessToken();
        if (string.IsNullOrEmpty(token)) return RedirectToPage("/Account/Login");
        await _venueClient.DeleteRoomAsync(id.Value, token);
        return RedirectToPage("./Index");
    }
}
