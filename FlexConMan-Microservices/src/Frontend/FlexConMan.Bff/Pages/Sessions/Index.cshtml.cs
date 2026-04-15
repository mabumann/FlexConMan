using FlexConMan.Bff.Services;
using FlexConMan.Shared.Contracts.DTOs;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace FlexConMan.Bff.Pages.Sessions;

[Authorize]
public class IndexModel : BasePageModel
{
    private readonly ConferenceServiceClient _conferenceClient;

    public IndexModel(ConferenceServiceClient conferenceClient)
    {
        _conferenceClient = conferenceClient;
    }

    public IList<SessionDto> Sessions { get; set; } = new List<SessionDto>();

    public async Task<IActionResult> OnGetAsync()
    {
        var token = GetAccessToken();
        if (string.IsNullOrEmpty(token))
        {
            return RedirectToPage("/Account/Login");
        }

        Sessions = await _conferenceClient.GetSessionsAsync(token);
        return Page();
    }
}
