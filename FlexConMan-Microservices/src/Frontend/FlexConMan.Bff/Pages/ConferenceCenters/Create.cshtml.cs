using FlexConMan.Bff.Services;
using FlexConMan.Shared.Contracts.DTOs;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace FlexConMan.Bff.Pages.ConferenceCenters;

[Authorize(Roles = "ADMIN")]
public class CreateModel : BasePageModel
{
    private readonly VenueServiceClient _venueClient;

    public CreateModel(VenueServiceClient venueClient)
    {
        _venueClient = venueClient;
    }

    [BindProperty]
    public CreateConferenceCenterInput Input { get; set; } = new();

    public class CreateConferenceCenterInput
    {
        public string Name { get; set; } = string.Empty;
        public string City { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;
    }

    public void OnGet()
    {
    }

    public async Task<IActionResult> OnPostAsync()
    {
        if (!ModelState.IsValid)
        {
            return Page();
        }

        var token = GetAccessToken();
        if (string.IsNullOrEmpty(token))
        {
            return RedirectToPage("/Account/Login");
        }

        var request = new CreateConferenceCenterRequest(Input.Name, Input.City, Input.Email);
        var result = await _venueClient.CreateConferenceCenterAsync(request, token);

        if (result == null)
        {
            ModelState.AddModelError(string.Empty, "Failed to create conference center.");
            return Page();
        }

        return RedirectToPage("./Index");
    }
}
