using FlexConMan.Bff.Services;
using FlexConMan.Shared.Contracts.DTOs;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace FlexConMan.Bff.Pages.Presentations;

[Authorize]
public class IndexModel : BasePageModel
{
    private readonly ConferenceServiceClient _conferenceClient;

    public IndexModel(ConferenceServiceClient conferenceClient)
    {
        _conferenceClient = conferenceClient;
    }

    public IList<PresentationDto> Presentations { get; set; } = new List<PresentationDto>();

    public async Task<IActionResult> OnGetAsync()
    {
        var token = GetAccessToken();
        if (string.IsNullOrEmpty(token)) return RedirectToPage("/Account/Login");
        Presentations = await _conferenceClient.GetPresentationsAsync(token);
        return Page();
    }
}
