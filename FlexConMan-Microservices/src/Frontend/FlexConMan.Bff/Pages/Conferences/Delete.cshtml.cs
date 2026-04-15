using FlexConMan.Bff.Services;
using FlexConMan.Shared.Contracts.DTOs;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace FlexConMan.Bff.Pages.Conferences;

[Authorize(Roles = "ADMIN")]
public class DeleteModel : BasePageModel
{
    private readonly ConferenceServiceClient _conferenceClient;

    public DeleteModel(ConferenceServiceClient conferenceClient)
    {
        _conferenceClient = conferenceClient;
    }

    public ConferenceDto Conference { get; set; } = default!;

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

        var conference = await _conferenceClient.GetConferenceAsync(id.Value, token);
        if (conference == null)
        {
            return NotFound();
        }

        Conference = conference;
        return Page();
    }

    public async Task<IActionResult> OnPostAsync(int? id)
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

        await _conferenceClient.DeleteConferenceAsync(id.Value, token);

        return RedirectToPage("./Index");
    }
}
