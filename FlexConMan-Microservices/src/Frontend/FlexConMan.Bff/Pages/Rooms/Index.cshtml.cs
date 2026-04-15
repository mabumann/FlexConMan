using FlexConMan.Bff.Services;
using FlexConMan.Shared.Contracts.DTOs;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace FlexConMan.Bff.Pages.Rooms;

[Authorize]
public class IndexModel : BasePageModel
{
    private readonly VenueServiceClient _venueClient;

    public IndexModel(VenueServiceClient venueClient)
    {
        _venueClient = venueClient;
    }

    public IList<RoomDto> Rooms { get; set; } = new List<RoomDto>();

    public async Task<IActionResult> OnGetAsync()
    {
        var token = GetAccessToken();
        if (string.IsNullOrEmpty(token))
        {
            return RedirectToPage("/Account/Login");
        }

        Rooms = await _venueClient.GetRoomsAsync(token);
        return Page();
    }
}
