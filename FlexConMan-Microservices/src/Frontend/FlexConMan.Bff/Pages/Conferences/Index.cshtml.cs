using FlexConMan.Bff.Services;
using FlexConMan.Shared.Contracts.DTOs;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace FlexConMan.Bff.Pages.Conferences;

[Authorize]
public class IndexModel : BasePageModel
{
    private readonly ConferenceServiceClient _conferenceClient;

    public IndexModel(ConferenceServiceClient conferenceClient)
    {
        _conferenceClient = conferenceClient;
    }

    public IList<ConferenceDto> Conferences { get; set; } = new List<ConferenceDto>();

    public async Task<IActionResult> OnGetAsync()
    {
        var token = GetAccessToken();
        if (string.IsNullOrEmpty(token))
        {
            return RedirectToPage("/Account/Login");
        }

        Conferences = await _conferenceClient.GetConferencesAsync(token);
        return Page();
    }
}
