using BlazorApp1.Data;
using BlazorApp1.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace BlazorApp1.Controllers;

[ApiController]
[Route("api/auth")]
public class AuthController : ControllerBase
{
    private readonly AppDbContext _db;

    public AuthController(AppDbContext db) => _db = db;

    // ===== DTOs =====
    public record WorkerLoginDto(string Idnp, string Pin);
    public record AdminLoginDto(string Username, string Password);
    
   
    // POST /api/auth/admin/login
    [HttpPost("admin/login")]
    public async Task<IActionResult> AdminLogin([FromBody] AdminLoginDto dto)
    {
        var username = (dto?.Username ?? "").Trim();
        var password = (dto?.Password ?? "").Trim();

        if (string.IsNullOrWhiteSpace(username) || string.IsNullOrWhiteSpace(password))
            return BadRequest(new { message = "Username and Password are required." });

        var admin = await _db.Admins.FirstOrDefaultAsync(a => a.Username == username);
        if (admin == null || string.IsNullOrWhiteSpace(admin.PasswordHash))
            return Unauthorized(new { message = "Invalid credentials." });

        var ok = BCrypt.Net.BCrypt.Verify(password, admin.PasswordHash);
        if (!ok)
            return Unauthorized(new { message = "Invalid credentials." });

        return Ok(new { admin.Id, admin.Username });
    }

   
    // POST /api/auth/worker/login
    [HttpPost("worker/login")]
    public async Task<IActionResult> WorkerLogin([FromBody] WorkerLoginDto dto)
    {
        var idnp = (dto?.Idnp ?? "").Trim();
        var pin  = (dto?.Pin  ?? "").Trim();

        if (string.IsNullOrWhiteSpace(idnp) || string.IsNullOrWhiteSpace(pin))
            return BadRequest(new { message = "IDNP and PIN are required." });

        var worker = await _db.Workers
            .FirstOrDefaultAsync(w => w.Idnp == idnp && w.IsActive);

        if (worker == null)
            return Unauthorized(new { message = "Worker not found or inactive." });

        if (string.IsNullOrWhiteSpace(worker.PinHash))
            return Unauthorized(new { message = "PIN not set. Contact administrator." });

        
        var hashed = BCrypt.Net.BCrypt.HashPassword(pin);
        
        // 🔐 acceptăm DOAR bcrypt
        if (!worker.PinHash.StartsWith("$2"))
            return Unauthorized(new { message = "Worker PIN is outdated. Please reset your PIN." });

        // verificare bcrypt
        var ok = BCrypt.Net.BCrypt.Verify(pin, worker.PinHash);

        if (!ok)
            return Unauthorized(new { message = "Invalid PIN" });

        var fullName = $"{worker.FirstName} {worker.LastName}".Trim();

        return Ok(new
        {
            worker.Id,
            worker.Idnp,
            FullName = string.IsNullOrWhiteSpace(fullName) ? worker.FirstName : fullName
        });
    }
}