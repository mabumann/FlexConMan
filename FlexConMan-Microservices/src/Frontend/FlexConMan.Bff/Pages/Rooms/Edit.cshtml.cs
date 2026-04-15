using FlexConMan.Bff.Services;
using FlexConMan.Shared.Contracts.DTOs;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace FlexConMan.Bff.Pages.Rooms;

[Authorize(Roles = "ADMIN")]
public class EditModel : BasePageModel
{
    private readonly VenueServiceClient _venueClient;

    public EditModel(VenueServiceClient venueClient)
    {
        _venueClient = venueClient;
    }

    [BindProperty]
    public EditRoomInput Input { get; set; } = new();

    public class EditRoomInput
    {
        public int RoomId { get; set; }
        public string Name { get; set; } = string.Empty;
        public int NumberOfSeats { get; set; }
    }

    public async Task<IActionResult> OnGetAsync(int? id)
    {
        if (id == null) return NotFound();

        var token = GetAccessToken();
        if (string.IsNullOrEmpty(token)) return RedirectToPage("/Account/Login");

        var room = await _venueClient.GetRoomAsync(id.Value, token);
        if (room == null) return NotFound();

        Input = new EditRoomInput { RoomId = room.RoomId, Name = room.Name, NumberOfSeats = room.NumberOfSeats };
        return Page();
    }

    public async Task<IActionResult> OnPostAsync()
    {
        if (!ModelState.IsValid) return Page();

        var token = GetAccessToken();
        if (string.IsNullOrEmpty(token)) return RedirectToPage("/Account/Login");

        var request = new UpdateRoomRequest(Input.Name, Input.NumberOfSeats);
        await _venueClient.UpdateRoomAsync(Input.RoomId, request, token);
        return RedirectToPage("./Index");
    }
}
