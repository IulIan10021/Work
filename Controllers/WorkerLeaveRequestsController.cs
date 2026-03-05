using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using BlazorApp1.Data;
using BlazorApp1.Models;

namespace BlazorApp1.Controllers;

[ApiController]
[Route("api/worker/leave-requests")]
public class WorkerLeaveRequestsController : ControllerBase
{
    private readonly AppDbContext _db;
    public WorkerLeaveRequestsController(AppDbContext db) => _db = db;

    public record CreateLeaveRequestDto(
        int WorkerId,
        DateTime FromDate,
        DateTime ToDate,
        string? Reason,
        string? Type,
        string? Details,
        DateTime? Date
    );

    private static DateTime EnsureUtc(DateTime dt)
    {
        // JSON/Swagger trimite des Kind=Unspecified → îl tratăm ca local și îl convertim la UTC
        if (dt.Kind == DateTimeKind.Unspecified)
            return DateTime.SpecifyKind(dt, DateTimeKind.Local).ToUniversalTime();

        if (dt.Kind == DateTimeKind.Local)
            return dt.ToUniversalTime();

        return dt; // deja UTC
    }

    // POST /api/worker/leave-requests
    [HttpPost]
    public async Task<IActionResult> Create([FromBody] CreateLeaveRequestDto dto)
    {
        if (dto.WorkerId <= 0) return BadRequest("WorkerId invalid.");

        // normalizează la UTC înainte de validări/DB
        var fromUtc = EnsureUtc(dto.FromDate);
        var toUtc = EnsureUtc(dto.ToDate);
        DateTime? dateUtc = dto.Date.HasValue ? EnsureUtc(dto.Date.Value) : null;

        if (fromUtc == default || toUtc == default)
            return BadRequest("FromDate și ToDate sunt obligatorii.");

        if (toUtc < fromUtc)
            return BadRequest("ToDate trebuie să fie >= FromDate.");

        var workerExists = await _db.Workers.AnyAsync(w => w.Id == dto.WorkerId && w.IsActive);
        if (!workerExists) return NotFound("Worker nu există sau nu este activ.");

        var req = new LeaveRequest
        {
            WorkerId = dto.WorkerId,
            FromDate = fromUtc,
            ToDate = toUtc,
            Reason = string.IsNullOrWhiteSpace(dto.Reason) ? null : dto.Reason.Trim(),
            Type = string.IsNullOrWhiteSpace(dto.Type) ? null : dto.Type.Trim(),
            Details = string.IsNullOrWhiteSpace(dto.Details) ? null : dto.Details.Trim(),
            Date = dateUtc,
            Status = "Pending",
            CreatedAt = DateTime.UtcNow
        };

        _db.LeaveRequests.Add(req);
        await _db.SaveChangesAsync();

        return Ok(new
        {
            req.Id,
            req.Status,
            req.CreatedAt,
            req.FromDate,
            req.ToDate,
            req.Reason,
            req.Type,
            req.Details,
            req.Date
        });
    }

    // GET /api/worker/leave-requests/{workerId}
    [HttpGet("{workerId:int}")]
    public async Task<IActionResult> GetForWorker(int workerId)
    {
        var list = await _db.LeaveRequests
            .Where(x => x.WorkerId == workerId)
            .OrderByDescending(x => x.CreatedAt)
            .Select(x => new
            {
                x.Id,
                x.WorkerId,
                x.Status,
                x.CreatedAt,
                x.FromDate,
                x.ToDate,
                x.Reason,
                x.Type,
                x.Details,
                x.Date
            })
            .ToListAsync();

        return Ok(list);
    }
}