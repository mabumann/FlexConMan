using FlexConMan.Bff.Services;
using FlexConMan.Shared.Contracts.DTOs;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace FlexConMan.Bff.Pages.Rooms;

[Authorize(Roles = "ADMIN")]
public class CreateModel : BasePageModel
{
    private readonly VenueServiceClient _venueClient;

    public CreateModel(VenueServiceClient venueClient)
    {
        _venueClient = venueClient;
    }

    [BindProperty]
    public CreateRoomInput Input { get; set; } = new();

    public SelectList ConferenceCenters { get; set; } = default!;

    public class CreateRoomInput
    {
        public int CcId { get; set; }
        public string Name { get; set; } = string.Empty;
        public int NumberOfSeats { get; set; } = 50;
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

        var request = new CreateRoomRequest(Input.CcId, Input.Name, Input.NumberOfSeats);
        var result = await _venueClient.CreateRoomAsync(request, token);

        if (result == null)
        {
            ModelState.AddModelError(string.Empty, "Failed to create room.");
            var centers = await _venueClient.GetConferenceCentersAsync(token);
            ConferenceCenters = new SelectList(centers, "CcId", "Name");
            return Page();
        }

        return RedirectToPage("./Index");
    }
}
