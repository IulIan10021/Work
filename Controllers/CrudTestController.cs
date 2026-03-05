using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using BlazorApp1.Data;
using BlazorApp1.Models;

namespace BlazorApp1.Controllers;

[ApiController]
[Route("api/workers")]
public class WorkerCrudExtraController : ControllerBase
{
    private readonly AppDbContext _db;

    public WorkerCrudExtraController(AppDbContext db)
    {
        _db = db;
    }

    // =========================
    // PUT - Update worker
    // =========================
    [HttpPut("{id:int}")]
    public async Task<IActionResult> UpdateWorker(int id, [FromBody] Worker updated)
    {
        var worker = await _db.Workers.FindAsync(id);

        if (worker == null)
            return NotFound("Worker not found");

        worker.FirstName = updated.FirstName;
        worker.LastName = updated.LastName;
        worker.HourlyRate = updated.HourlyRate;
        worker.IsActive = updated.IsActive;

        await _db.SaveChangesAsync();

        return Ok(worker);
    }

    // =========================
    // DELETE - Delete worker
    // =========================
    [HttpDelete("{id:int}")]
    public async Task<IActionResult> DeleteWorker(int id)
    {
        var worker = await _db.Workers.FindAsync(id);

        if (worker == null)
            return NotFound("Worker not found");

        _db.Workers.Remove(worker);
        await _db.SaveChangesAsync();

        return Ok("Worker deleted");
    }
    
    [HttpPost]
    public async Task<IActionResult> Create([FromBody] Worker worker)
    {
        if (worker == null) return BadRequest("Body is required.");

        worker.FirstName = (worker.FirstName ?? "").Trim();
        worker.LastName  = (worker.LastName ?? "").Trim();
        worker.Idnp      = (worker.Idnp ?? "").Trim();

        if (string.IsNullOrWhiteSpace(worker.FirstName) ||
            string.IsNullOrWhiteSpace(worker.LastName) ||
            string.IsNullOrWhiteSpace(worker.Idnp))
            return BadRequest("FirstName, LastName, Idnp are required.");

        _db.Workers.Add(worker);
        await _db.SaveChangesAsync();
        return Ok(worker);
    }
}