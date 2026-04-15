using FlexConMan.Bff.Services;
using FlexConMan.Shared.Contracts.DTOs;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace FlexConMan.Bff.Pages.Sessions;

[Authorize]
public class DetailsModel : BasePageModel
{
    private readonly ConferenceServiceClient _conferenceClient;

    public DetailsModel(ConferenceServiceClient conferenceClient)
    {
        _conferenceClient = conferenceClient;
    }

    public SessionDto Session { get; set; } = default!;
    public ContingentDto? Contingent { get; set; }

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

        var session = await _conferenceClient.GetSessionAsync(id.Value, token);
        if (session == null)
        {
            return NotFound();
        }

        Session = session;
        Contingent = await _conferenceClient.GetContingentAsync(id.Value, token);

        return Page();
    }
}
