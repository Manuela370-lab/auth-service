using Microsoft.AspNetCore.Mvc;
using AuthMinimal.Data;

namespace AuthMinimal.Controllers;

[ApiController]
[Route("api/auth")]
public class AuthController : ControllerBase
{
    private readonly AppDbContext _db;

    public AuthController(AppDbContext db)
    {
        _db = db;
    }

    [HttpPost("login")]
    public IActionResult Login([FromBody] LoginRequest request)
    {
        var user = _db.Users.FirstOrDefault(u =>
            u.Email == request.Email && u.Password == request.Password);

        if (user == null)
            return Unauthorized();

        return Ok(new
        {
            user.Id,
            user.Name,
            user.Email
        });
    }

    [HttpGet("validate")]
    public IActionResult Validate(int userId)
    {
        var exists = _db.Users.Any(u => u.Id == userId);
        return exists ? Ok() : Unauthorized();
    }
}

public record LoginRequest(string Email, string Password);
