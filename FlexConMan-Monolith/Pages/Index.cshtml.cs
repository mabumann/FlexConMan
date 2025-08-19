using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace FlexConMan_Monolith.Pages;

public class IndexModel(ILogger<IndexModel> logger) : PageModel
{
    private readonly ILogger<IndexModel> _logger = logger;

    public IActionResult OnGet()
    {
        if (User.Identity.IsAuthenticated && User.IsInRole("USER"))
        {
            return RedirectToPage("/Conferences/Index");
        }
        return Page();
    }
}