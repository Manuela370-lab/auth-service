using AuthMinimal.Data;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddRazorPages();

// Controllers API (pour communication HTTP)
builder.Services.AddControllers();

builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseSqlite("Data Source=auth.db"));
builder.Services.AddSession();

builder.WebHost.ConfigureKestrel(options =>
{
    options.ListenAnyIP(8080);
});


var app = builder.Build();

using (var scope = app.Services.CreateScope())
{
    var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();
    db.Database.EnsureCreated();
}


app.UseStaticFiles();
app.UseRouting();

app.UseSession(); // Important : après UseRouting

app.MapRazorPages();
// Activer Razor Pages + Controllers
app.MapControllers();


app.Run();
