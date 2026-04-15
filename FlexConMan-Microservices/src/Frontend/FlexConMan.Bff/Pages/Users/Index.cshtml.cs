using FlexConMan.Bff.Services;
using FlexConMan.Shared.Contracts.DTOs;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace FlexConMan.Bff.Pages.Users;

[Authorize(Roles = "ADMIN")]
public class IndexModel : BasePageModel
{
    private readonly IdentityServiceClient _identityClient;

    public IndexModel(IdentityServiceClient identityClient)
    {
        _identityClient = identityClient;
    }

    public IList<UserDto> Users { get; set; } = new List<UserDto>();

    public async Task<IActionResult> OnGetAsync()
    {
        var token = GetAccessToken();
        if (string.IsNullOrEmpty(token))
        {
            return RedirectToPage("/Account/Login");
        }

        Users = await _identityClient.GetUsersAsync(token);
        return Page();
    }
}
