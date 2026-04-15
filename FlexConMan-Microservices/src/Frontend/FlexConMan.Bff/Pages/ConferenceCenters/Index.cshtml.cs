using FlexConMan.Bff.Services;
using FlexConMan.Shared.Contracts.DTOs;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace FlexConMan.Bff.Pages.ConferenceCenters;

[Authorize]
public class IndexModel : BasePageModel
{
    private readonly VenueServiceClient _venueClient;

    public IndexModel(VenueServiceClient venueClient)
    {
        _venueClient = venueClient;
    }

    public IList<ConferenceCenterDto> ConferenceCenters { get; set; } = new List<ConferenceCenterDto>();

    public async Task<IActionResult> OnGetAsync()
    {
        var token = GetAccessToken();
        if (string.IsNullOrEmpty(token))
        {
            return RedirectToPage("/Account/Login");
        }

        ConferenceCenters = await _venueClient.GetConferenceCentersAsync(token);
        return Page();
    }
}
