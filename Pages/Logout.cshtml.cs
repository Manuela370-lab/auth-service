using Microsoft.AspNetCore.Mvc.RazorPages;

namespace AuthMinimal.Pages;

public class LogoutModel : PageModel
{
    public void OnGet()
    {
        HttpContext.Session.Clear();
        Response.Redirect("/Login");
    }
}
