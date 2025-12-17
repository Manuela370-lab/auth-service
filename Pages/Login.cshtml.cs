using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using AuthMinimal.Data;

namespace AuthMinimal.Pages;

public class LoginModel : PageModel
{
    private readonly AppDbContext _db;

    public LoginModel(AppDbContext db)
    {
        _db = db;
    }

    [BindProperty] public string Email { get; set; }
    [BindProperty] public string Password { get; set; }

    public string ErrorMessage { get; set; }

    public void OnGet() { }

    public IActionResult OnPost()
    {
        var user = _db.Users.FirstOrDefault(u => u.Email == Email && u.Password == Password);

        if (user == null)
        {
            ErrorMessage = "Email ou mot de passe incorrect.";
            return Page();
        }

        HttpContext.Session.SetInt32("UserId", user.Id);
        HttpContext.Session.SetString("UserName", user.Name);

        return RedirectToPage("/Dashboard");
    }
}
