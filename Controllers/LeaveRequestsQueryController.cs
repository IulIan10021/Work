using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using BlazorApp1.Data;

namespace BlazorApp1.Controllers;

[ApiController]
[Route("api/admin/leave-requests")]
public class LeaveRequestsQueryController : ControllerBase
{
    private readonly AppDbContext _db;
    public LeaveRequestsQueryController(AppDbContext db) => _db = db;

    [HttpGet("pending-count")]
    public async Task<IActionResult> PendingCount()
    {
        var count = await _db.LeaveRequests.CountAsync(x => x.Status == "Pending");
        return Ok(new { count });
    }

    [HttpGet("pending")]
    public async Task<IActionResult> Pending([FromQuery] int take = 15)
    {
        var list = await _db.LeaveRequests
            .Where(x => x.Status == "Pending")
            .OrderByDescending(x => x.CreatedAt)
            .Take(take)
            .Select(x => new {
                x.Id,
                x.WorkerId,
                x.Type,
                x.Status,
                x.CreatedAt,
                x.FromDate,
                x.ToDate,
                x.Reason,
                x.Details,
                x.Date
            })
            .ToListAsync();

        return Ok(list);
    }
}