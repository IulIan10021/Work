using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using BlazorApp1.Data;
using BlazorApp1.Models;

namespace BlazorApp1.Controllers;

[ApiController]
[Route("api/admins")]
public class AdminsController : ControllerBase
{
    private readonly AppDbContext _db;

    public AdminsController(AppDbContext db)
    {
        _db = db;
    }

    public record CreateAdminDto(string Username, string Password);
    public record ResetPasswordDto(string Username, string NewPassword);

    // POST: /api/admins/create
    [HttpPost("create")]
    public async Task<IActionResult> Create([FromBody] CreateAdminDto dto)
    {
        var username = (dto.Username ?? "").Trim();
        var password = (dto.Password ?? "").Trim();

        if (string.IsNullOrWhiteSpace(username) || string.IsNullOrWhiteSpace(password))
            return BadRequest("Username și Password sunt obligatorii.");

        var exists = await _db.Admins.AnyAsync(a => a.Username == username);
        if (exists)
            return Conflict("Admin cu acest username deja există.");

        var admin = new Admin
        {
            Username = username,
            PasswordHash = BCrypt.Net.BCrypt.HashPassword(password)
        };

        _db.Admins.Add(admin);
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

        var admin = await _db.Admins.FirstOrDefaultAsync(a => a.Username == username);
        if (admin is null)
            return NotFound("Admin inexistent.");

        admin.PasswordHash = BCrypt.Net.BCrypt.HashPassword(newPassword);
        await _db.SaveChangesAsync();

        return Ok(new { message = "Parola a fost resetată.", admin.Username });
    }
}