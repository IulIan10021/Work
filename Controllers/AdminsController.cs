using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore; 
using BlazorApp1.Data; 
using BlazorApp1.Models; 

namespace BlazorApp1.Controllers;

[ApiController] // controller API
[Route("api/admins")] 
public class AdminsController : ControllerBase // controller administratori
{
    private readonly AppDbContext _db; // baza date

    public AdminsController(AppDbContext db) // constructor controller
    {
        _db = db; // initializare context
    }

    public record CreateAdminDto(string Username, string Password); // date creare admin
    public record ResetPasswordDto(string Username, string NewPassword); // date reset parola

    // POST: /api/admins/create
    [HttpPost("create")] // endpoint creare admin
    public async Task<IActionResult> Create([FromBody] CreateAdminDto dto) 
    {
        var username = (dto.Username ?? "").Trim(); // curatare username
        var password = (dto.Password ?? "").Trim(); // curatare parola

        if (string.IsNullOrWhiteSpace(username) || string.IsNullOrWhiteSpace(password)) // verificare date goale
            return BadRequest("Username și Password sunt obligatorii."); 

        var exists = await _db.Admins.AnyAsync(a => a.Username == username); // verificare admin
        if (exists)
            return Conflict("Admin cu acest username deja există."); 

        var admin = new Admin
        {
            Username = username, // setare nume
            PasswordHash = BCrypt.Net.BCrypt.HashPassword(password) 
        };

        _db.Admins.Add(admin); // adaugare ad salvare db
        await _db.SaveChangesAsync(); 

        return Ok(new { message = "Admin creat.", admin.Id, admin.Username }); 
    }

    // POST: /api/admins/reset-password
    [HttpPost("reset-password")] 
    public async Task<IActionResult> ResetPassword([FromBody] ResetPasswordDto dto) 
    {
        var username = (dto.Username ?? "").Trim(); 
        var newPassword = (dto.NewPassword ?? "").Trim(); 

        if (string.IsNullOrWhiteSpace(username) || string.IsNullOrWhiteSpace(newPassword)) 
            return BadRequest("Username și NewPassword sunt obligatorii."); 

        var admin = await _db.Admins.FirstOrDefaultAsync(a => a.Username == username); // cautare admin
        if (admin is null)
            return NotFound("Admin inexistent.");

        admin.PasswordHash = BCrypt.Net.BCrypt.HashPassword(newPassword); // actualizare parola
        await _db.SaveChangesAsync(); // salvare modificari

        return Ok(new { message = "Parola a fost resetată.", admin.Username }); // confirmare reset
    }
}