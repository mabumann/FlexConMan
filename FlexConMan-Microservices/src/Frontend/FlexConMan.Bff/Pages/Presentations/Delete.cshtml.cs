using FlexConMan.Bff.Services;
using FlexConMan.Shared.Contracts.DTOs;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace FlexConMan.Bff.Pages.Presentations;

[Authorize(Roles = "ADMIN")]
public class DeleteModel : BasePageModel
{
    private readonly ConferenceServiceClient _conferenceClient;

    public DeleteModel(ConferenceServiceClient conferenceClient)
    {
        _conferenceClient = conferenceClient;
    }

    public PresentationDto Presentation { get; set; } = default!;

    public async Task<IActionResult> OnGetAsync(int? id)
    {
        if (id == null) return NotFound();
        var token = GetAccessToken();
        if (string.IsNullOrEmpty(token)) return RedirectToPage("/Account/Login");
        var p = await _conferenceClient.GetPresentationAsync(id.Value, token);
        if (p == null) return NotFound();
        Presentation = p;
        return Page();
    }

    public async Task<IActionResult> OnPostAsync(int? id)
    {
        if (id == null) return NotFound();
        var token = GetAccessToken();
        if (string.IsNullOrEmpty(token)) return RedirectToPage("/Account/Login");
        await _conferenceClient.DeletePresentationAsync(id.Value, token);
        return RedirectToPage("./Index");
    }
}
