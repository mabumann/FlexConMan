using FlexConMan.Bff.Services;
using FlexConMan.Shared.Contracts.DTOs;
using Microsoft.AspNetCore.Mvc;

namespace FlexConMan.Bff.Pages.Account;

public class RegisterModel : BasePageModel
{
    private readonly IdentityServiceClient _identityClient;

    public RegisterModel(IdentityServiceClient identityClient)
    {
        _identityClient = identityClient;
    }

    [BindProperty]
    public RegisterInputModel Input { get; set; } = new();

    public string? ErrorMessage { get; set; }

    public class RegisterInputModel
    {
        public string Email { get; set; } = string.Empty;
        public string Name { get; set; } = string.Empty;
        public string Firstname { get; set; } = string.Empty;
        public string Password { get; set; } = string.Empty;
        public string ConfirmPassword { get; set; } = string.Empty;
    }

    public void OnGet()
    {
    }

    public async Task<IActionResult> OnPostAsync()
    {
        if (!ModelState.IsValid)
        {
            return Page();
        }

        var request = new RegisterRequest(
            Input.Email,
            Input.Password,
            Input.ConfirmPassword,
            Input.Name,
            Input.Firstname
        );

        var success = await _identityClient.RegisterAsync(request);

        if (!success)
        {
            ErrorMessage = "Registration failed. Please try again.";
            return Page();
        }

        return RedirectToPage("./Login");
    }
}
