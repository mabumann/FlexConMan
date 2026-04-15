using FlexConMan.Bff.Services;
using FlexConMan.Shared.Contracts.DTOs;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace FlexConMan.Bff.Pages.Conferences;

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
    public CreateConferenceInput Input { get; set; } = new();

    public SelectList ConferenceCenters { get; set; } = default!;

    public class CreateConferenceInput
    {
        public int CcId { get; set; }
        public string Name { get; set; } = string.Empty;
        public DateTime DateFrom { get; set; } = DateTime.Today;
        public DateTime DateTo { get; set; } = DateTime.Today.AddDays(1);
    }

    public async Task<IActionResult> OnGetAsync()
    {
        var token = GetAccessToken();
        if (string.IsNullOrEmpty(token))
        {
            return RedirectToPage("/Account/Login");
        }

        var centers = await _venueClient.GetConferenceCentersAsync(token);
        ConferenceCenters = new SelectList(centers, "CcId", "Name");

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
            var centers = await _venueClient.GetConferenceCentersAsync(token);
            ConferenceCenters = new SelectList(centers, "CcId", "Name");
            return Page();
        }

        var request = new CreateConferenceRequest(Input.CcId, Input.Name, Input.DateFrom, Input.DateTo);
        var result = await _conferenceClient.CreateConferenceAsync(request, token);

        if (result == null)
        {
            ModelState.AddModelError(string.Empty, "Failed to create conference.");
            var centers = await _venueClient.GetConferenceCentersAsync(token);
            ConferenceCenters = new SelectList(centers, "CcId", "Name");
            return Page();
        }

        return RedirectToPage("./Index");
    }
}
