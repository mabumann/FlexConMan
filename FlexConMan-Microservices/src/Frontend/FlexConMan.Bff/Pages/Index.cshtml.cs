using Microsoft.AspNetCore.Mvc;

namespace FlexConMan.Bff.Pages;

public class IndexModel : BasePageModel
{
    public IActionResult OnGet()
    {
        if (User.Identity?.IsAuthenticated ?? false)
        {
            return RedirectToPage("/Conferences/Index");
        }
        return Page();
    }
}
