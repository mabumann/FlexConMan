using FlexConMan.Bff.Services;
using FlexConMan.Shared.Contracts.DTOs;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace FlexConMan.Bff.Pages.ConferenceCenters;

[Authorize(Roles = "ADMIN")]
public class EditModel : BasePageModel
{
    private readonly VenueServiceClient _venueClient;

    public EditModel(VenueServiceClient venueClient)
    {
        _venueClient = venueClient;
    }

    [BindProperty]
    public EditConferenceCenterInput Input { get; set; } = new();

    public class EditConferenceCenterInput
    {
        public int CcId { get; set; }
        public string Name { get; set; } = string.Empty;
        public string City { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;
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

        var cc = await _venueClient.GetConferenceCenterAsync(id.Value, token);
        if (cc == null)
        {
            return NotFound();
        }

        Input = new EditConferenceCenterInput
        {
            CcId = cc.CcId,
            Name = cc.Name,
            City = cc.City,
            Email = cc.Email
        };

        return Page();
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

        var request = new UpdateConferenceCenterRequest(Input.Name, Input.City, Input.Email);
        var success = await _venueClient.UpdateConferenceCenterAsync(Input.CcId, request, token);

        if (!success)
        {
            ModelState.AddModelError(string.Empty, "Failed to update conference center.");
            return Page();
        }

        return RedirectToPage("./Index");
    }
}
