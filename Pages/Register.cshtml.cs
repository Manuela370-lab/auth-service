using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using AuthMinimal.Data;
using AuthMinimal.Models;

namespace AuthMinimal.Pages;

public class RegisterModel : PageModel
{
    private readonly AppDbContext _db;

    public RegisterModel(AppDbContext db)
    {
        _db = db;
    }

    [BindProperty] public string Name { get; set; }
    [BindProperty] public string Email { get; set; }
    [BindProperty] public string Password { get; set; }

    public string ErrorMessage { get; set; }

    public void OnGet() { }

    public IActionResult OnPost()
    {
        if (_db.Users.Any(u => u.Email == Email))
        {
            ErrorMessage = "Email déjà utilisé.";
            return Page();
        }

        var user = new User
        {
            Name = Name,
            Email = Email,
            Password = Password
        };

        _db.Users.Add(user);
        _db.SaveChanges();

        return RedirectToPage("/Login");
    }
}
