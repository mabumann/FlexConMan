using Microsoft.AspNetCore.Mvc.RazorPages;

namespace FlexConMan.Bff.Pages;

public abstract class BasePageModel : PageModel
{
    protected string? GetAccessToken()
    {
        return HttpContext.Session.GetString("AccessToken");
    }

    protected string? GetUserId()
    {
        return HttpContext.Session.GetString("UserId");
    }

    protected string? GetUserEmail()
    {
        return HttpContext.Session.GetString("UserEmail");
    }

    protected bool IsAdmin()
    {
        var roles = HttpContext.Session.GetString("UserRoles") ?? "";
        return roles.Contains("ADMIN");
    }

    protected void SetAuthSession(string accessToken, string refreshToken, string userId, string email, List<string> roles)
    {
        HttpContext.Session.SetString("AccessToken", accessToken);
        HttpContext.Session.SetString("RefreshToken", refreshToken);
        HttpContext.Session.SetString("UserId", userId);
        HttpContext.Session.SetString("UserEmail", email);
        HttpContext.Session.SetString("UserRoles", string.Join(",", roles));
    }

    protected void ClearAuthSession()
    {
        HttpContext.Session.Remove("AccessToken");
        HttpContext.Session.Remove("RefreshToken");
        HttpContext.Session.Remove("UserId");
        HttpContext.Session.Remove("UserEmail");
        HttpContext.Session.Remove("UserRoles");
    }
}
