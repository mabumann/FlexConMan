using FlexConMan.Bff.Services;
using FlexConMan.Shared.Contracts.DTOs;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace FlexConMan.Bff.Pages.ConferenceCenters;

[Authorize(Roles = "ADMIN")]
public class DeleteModel : BasePageModel
{
    private readonly VenueServiceClient _venueClient;

    public DeleteModel(VenueServiceClient venueClient)
    {
        _venueClient = venueClient;
    }

    public ConferenceCenterDto ConferenceCenter { get; set; } = default!;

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
        return Page();
    }

    public async Task<IActionResult> OnPostAsync(int? id)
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

        await _venueClient.DeleteConferenceCenterAsync(id.Value, token);

        return RedirectToPage("./Index");
    }
}
