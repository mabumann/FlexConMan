using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Mvc;

namespace FlexConMan.Bff.Pages.Account;

public class LogoutModel : BasePageModel
{
    public async Task<IActionResult> OnPostAsync()
    {
        ClearAuthSession();
        await HttpContext.SignOutAsync("Cookies");
        return RedirectToPage("/Index");
    }
}
