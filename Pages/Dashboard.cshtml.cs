using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace AuthMinimal.Pages;

public class DashboardModel : PageModel
{
    public string UserName { get; set; }

    public IActionResult OnGet()
    {
        var name = HttpContext.Session.GetString("UserName");

        if (name == null)
            return RedirectToPage("/Login");

        UserName = name;
        return Page();
    }
}
