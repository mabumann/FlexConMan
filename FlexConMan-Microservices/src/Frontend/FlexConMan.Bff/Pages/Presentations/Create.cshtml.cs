using FlexConMan.Bff.Services;
using FlexConMan.Shared.Contracts.DTOs;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace FlexConMan.Bff.Pages.Presentations;

[Authorize(Roles = "ADMIN")]
public class CreateModel : BasePageModel
{
    private readonly ConferenceServiceClient _conferenceClient;

    public CreateModel(ConferenceServiceClient conferenceClient)
    {
        _conferenceClient = conferenceClient;
    }

    [BindProperty]
    public CreatePresentationInput Input { get; set; } = new();

    public class CreatePresentationInput
    {
        public string Title { get; set; } = string.Empty;
        public string? Speaker { get; set; }
    }

    public void OnGet() { }

    public async Task<IActionResult> OnPostAsync()
    {
        if (!ModelState.IsValid) return Page();
        var token = GetAccessToken();
        if (string.IsNullOrEmpty(token)) return RedirectToPage("/Account/Login");

        var request = new CreatePresentationRequest(Input.Title, Input.Speaker);
        var result = await _conferenceClient.CreatePresentationAsync(request, token);
        if (result == null)
        {
            ModelState.AddModelError(string.Empty, "Failed to create presentation.");
            return Page();
        }
        return RedirectToPage("./Index");
    }
}
