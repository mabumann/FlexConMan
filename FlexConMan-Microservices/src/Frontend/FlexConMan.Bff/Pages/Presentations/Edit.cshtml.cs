using FlexConMan.Bff.Services;
using FlexConMan.Shared.Contracts.DTOs;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace FlexConMan.Bff.Pages.Presentations;

[Authorize(Roles = "ADMIN")]
public class EditModel : BasePageModel
{
    private readonly ConferenceServiceClient _conferenceClient;

    public EditModel(ConferenceServiceClient conferenceClient)
    {
        _conferenceClient = conferenceClient;
    }

    [BindProperty]
    public EditPresentationInput Input { get; set; } = new();

    public class EditPresentationInput
    {
        public int PreId { get; set; }
        public string Title { get; set; } = string.Empty;
        public string? Speaker { get; set; }
    }

    public async Task<IActionResult> OnGetAsync(int? id)
    {
        if (id == null) return NotFound();
        var token = GetAccessToken();
        if (string.IsNullOrEmpty(token)) return RedirectToPage("/Account/Login");
        var p = await _conferenceClient.GetPresentationAsync(id.Value, token);
        if (p == null) return NotFound();
        Input = new EditPresentationInput { PreId = p.PreId, Title = p.Title, Speaker = p.Speaker };
        return Page();
    }

    public async Task<IActionResult> OnPostAsync()
    {
        if (!ModelState.IsValid) return Page();
        var token = GetAccessToken();
        if (string.IsNullOrEmpty(token)) return RedirectToPage("/Account/Login");
        var request = new UpdatePresentationRequest(Input.Title, Input.Speaker);
        await _conferenceClient.UpdatePresentationAsync(Input.PreId, request, token);
        return RedirectToPage("./Index");
    }
}
