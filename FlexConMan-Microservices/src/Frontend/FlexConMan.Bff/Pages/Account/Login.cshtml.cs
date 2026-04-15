using System.Security.Claims;
using FlexConMan.Bff.Services;
using FlexConMan.Shared.Contracts.DTOs;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Mvc;

namespace FlexConMan.Bff.Pages.Account;

public class LoginModel : BasePageModel
{
    private readonly IdentityServiceClient _identityClient;

    public LoginModel(IdentityServiceClient identityClient)
    {
        _identityClient = identityClient;
    }

    [BindProperty]
    public LoginInputModel Input { get; set; } = new();

    public class LoginInputModel
    {
        public string Email { get; set; } = string.Empty;
        public string Password { get; set; } = string.Empty;
    }

    public string? ErrorMessage { get; set; }

    public void OnGet()
    {
    }

    public async Task<IActionResult> OnPostAsync(string? returnUrl = null)
    {
        returnUrl ??= Url.Content("~/");

        if (!ModelState.IsValid)
        {
            return Page();
        }

        var result = await _identityClient.LoginAsync(new LoginRequest(Input.Email, Input.Password));

        if (result == null)
        {
            ErrorMessage = "Invalid email or password.";
            return Page();
        }

        // Store tokens in session
        SetAuthSession(result.AccessToken, result.RefreshToken, result.User.Id, result.User.Email, result.User.Roles.ToList());

        // Create claims for cookie authentication
        var claims = new List<Claim>
        {
            new(ClaimTypes.NameIdentifier, result.User.Id),
            new(ClaimTypes.Email, result.User.Email),
            new(ClaimTypes.Name, result.User.Email)
        };

        foreach (var role in result.User.Roles)
        {
            claims.Add(new Claim(ClaimTypes.Role, role));
        }

        var identity = new ClaimsIdentity(claims, "Cookies");
        var principal = new ClaimsPrincipal(identity);

        await HttpContext.SignInAsync("Cookies", principal);

        return LocalRedirect(returnUrl);
    }
}
