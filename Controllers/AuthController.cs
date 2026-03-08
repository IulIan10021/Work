using BlazorApp1.Data; 
using BlazorApp1.Models; 
using Microsoft.AspNetCore.Mvc; 
using Microsoft.EntityFrameworkCore; 

namespace BlazorApp1.Controllers;

[ApiController] // controller API
[Route("api/auth")] 
public class AuthController : ControllerBase // login
{
    private readonly AppDbContext _db; 

    public AuthController(AppDbContext db) => _db = db; // constructor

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
            return BadRequest(new { message = "Username și parola sunt obligatorii." }); // eroare date lipsa

        var admin = await _db.Admins.FirstOrDefaultAsync(a => a.Username == username); // cautare admin
        if (admin == null || string.IsNullOrWhiteSpace(admin.PasswordHash)) // ver admin 
            return Unauthorized(new { message = "Date de autentificare invalide." }); 

        var ok = BCrypt.Net.BCrypt.Verify(password, admin.PasswordHash); 
        if (!ok)
            return Unauthorized(new { message = "Date de autentificare invalide." }); 

        return Ok(new { admin.Id, admin.Username }); // login reusit
    }

   
    // POST /api/auth/worker/login
    [HttpPost("worker/login")]
    public async Task<IActionResult> WorkerLogin([FromBody] WorkerLoginDto dto) // m L w
    {
        var idnp = (dto?.Idnp ?? "").Trim(); 
        var pin  = (dto?.Pin  ?? "").Trim(); 

        if (string.IsNullOrWhiteSpace(idnp) || string.IsNullOrWhiteSpace(pin)) 
            return BadRequest(new { message = "IDNP și PIN sunt obligatorii." }); 

        var worker = await _db.Workers
            .FirstOrDefaultAsync(w => w.Idnp == idnp && w.IsActive); // wo activ

        if (worker == null)
            return Unauthorized(new { message = "Workerul nu a fost găsit sau este inactiv." });

        if (string.IsNullOrWhiteSpace(worker.PinHash))
            return Unauthorized(new { message = "PIN-ul nu este setat. Contactați administratorul." }); 

        var hashed = BCrypt.Net.BCrypt.HashPassword(pin); // h p

        // bcrypt
        if (!worker.PinHash.StartsWith("$2"))
            return Unauthorized(new { message = "PIN-ul workerului este vechi. Vă rugăm să îl resetați." }); 

        // verificare bcrypt
        var ok = BCrypt.Net.BCrypt.Verify(pin, worker.PinHash); // v pin

        if (!ok)
            return Unauthorized(new { message = "PIN invalid." }); 

        var fullName = $"{worker.FirstName} {worker.LastName}".Trim();

        return Ok(new
        {
            worker.Id,
            worker.Idnp,
            worker.FirstName,
            worker.LastName
        });
    }
}