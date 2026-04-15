using FlexConMan.Bff.Services;
using FlexConMan.Shared.Contracts.DTOs;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace FlexConMan.Bff.Pages.ConferenceCenters;

[Authorize]
public class DetailsModel : BasePageModel
{
    private readonly VenueServiceClient _venueClient;

    public DetailsModel(VenueServiceClient venueClient)
    {
        _venueClient = venueClient;
    }

    public ConferenceCenterDto ConferenceCenter { get; set; } = default!;
    public IList<RoomDto> Rooms { get; set; } = new List<RoomDto>();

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

        var cc = await _venueClient.GetConferenceCenterAsync(id.Value, token);
        if (cc == null)
        {
            return NotFound();
        }

        ConferenceCenter = cc;
        Rooms = await _venueClient.GetRoomsByConferenceCenterAsync(id.Value, token);

        return Page();
    }
}
