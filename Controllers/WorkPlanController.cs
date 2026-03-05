using BlazorApp1.Data;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
namespace BlazorApp1.Controllers;

[ApiController]
[Route("api/workplan")]
public class WorkPlanController : ControllerBase
{
    private readonly AppDbContext _db;
    public WorkPlanController(AppDbContext db) => _db = db;

    public record WorkPlanDayDto(string Date, decimal PlannedHours);
    
   
    [HttpGet("{workerId:int}")]
    public async Task<ActionResult<List<WorkPlanDayDto>>> GetMonth(int workerId, [FromQuery] string month)
    {
        if (string.IsNullOrWhiteSpace(month) || month.Length != 7)
            return BadRequest("month format: YYYY-MM");

        var year = int.Parse(month[..4]);
        var mon = int.Parse(month.Substring(5, 2));

        var start = new DateOnly(year, mon, 1);
        var end = start.AddMonths(1);

        var data = await _db.WorkPlanDays
            .Where(x => x.WorkerId == workerId && x.Date >= start && x.Date < end)
            .OrderBy(x => x.Date)
            .Select(x => new WorkPlanDayDto(x.Date.ToString("yyyy-MM-dd"), x.PlannedHours))
            .ToListAsync();

        return Ok(data); }


    [HttpGet("summary/{workerId:int}")]
    public async Task<IActionResult> GetSummary(int workerId, [FromQuery] string month)
    {
        if (string.IsNullOrWhiteSpace(month) || month.Length != 7)
            return BadRequest("month format: YYYY-MM");

        var year = int.Parse(month[..4]);
        var mon = int.Parse(month.Substring(5, 2));

        var start = new DateTimeOffset(new DateTime(year, mon, 1, 0, 0, 0, DateTimeKind.Utc));
        var end = start.AddMonths(1);

        // ore doar din sesiuni INCHISE (EndedAt != null), filtrate pe EndedAt
        var workedHoursClosed = await _db.WorkSessions
            .Where(x => x.WorkerId == workerId &&
                        x.EndedAt != null &&
                        x.EndedAt >= start &&
                        x.EndedAt < end)
            .SumAsync(x => (decimal?)x.TotalHours) ?? 0m;

        // sesiune curentă (pornită)
        var currentSession = await _db.WorkSessions
            .Where(x => x.WorkerId == workerId && x.EndedAt == null)
            .OrderByDescending(x => x.StartedAt)
            .Select(x => new
            {
                x.Id,
                x.StartedAt
            })
            .FirstOrDefaultAsync();

        // bani cumulativ (ultimul închis)
        var cumulativeMoney = await _db.WorkSessions
            .Where(x => x.WorkerId == workerId && x.EndedAt != null)
            .OrderByDescending(x => x.EndedAt)
            .Select(x => (decimal?)x.CumulativeMoney)
            .FirstOrDefaultAsync() ?? 0m;

        return Ok(new
        {
            workedHours = workedHoursClosed,
            hasRunningSession = currentSession != null,
            runningStartedAt = currentSession?.StartedAt,
            cumulativeMoney
        });
    }

    }
