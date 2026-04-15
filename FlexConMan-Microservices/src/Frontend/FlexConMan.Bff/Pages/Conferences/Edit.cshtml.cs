using FlexConMan.Bff.Services;
using FlexConMan.Shared.Contracts.DTOs;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace FlexConMan.Bff.Pages.Conferences;

[Authorize(Roles = "ADMIN")]
public class EditModel : BasePageModel
{
    private readonly ConferenceServiceClient _conferenceClient;

    public EditModel(ConferenceServiceClient conferenceClient)
    {
        _conferenceClient = conferenceClient;
    }

    [BindProperty]
    public EditConferenceInput Input { get; set; } = new();

    public class EditConferenceInput
    {
        public int ConferenceId { get; set; }
        public string Name { get; set; } = string.Empty;
        public DateTime DateFrom { get; set; }
        public DateTime DateTo { get; set; }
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

        var conference = await _conferenceClient.GetConferenceAsync(id.Value, token);
        if (conference == null)
        {
            return NotFound();
        }

        Input = new EditConferenceInput
        {
            ConferenceId = conference.ConferenceId,
            Name = conference.Name,
            DateFrom = conference.DateFrom,
            DateTo = conference.DateTo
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

        var request = new UpdateConferenceRequest(Input.Name, Input.DateFrom, Input.DateTo);
        var success = await _conferenceClient.UpdateConferenceAsync(Input.ConferenceId, request, token);

        if (!success)
        {
            ModelState.AddModelError(string.Empty, "Failed to update conference.");
            return Page();
        }

        return RedirectToPage("./Index");
    }
}
