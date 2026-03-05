using BlazorApp1.Models;
using Microsoft.EntityFrameworkCore;

namespace BlazorApp1.Data;

public class WorkService
{
    private readonly AppDbContext _db;

    //2 minute reale = 1 oră pentru teste
    private const decimal MinutesPerHour = 60;

    public WorkService(AppDbContext db)
    {
        _db = db;
    }

    public async Task<(bool ok, string msg)> StartAsync(string idnp)
    {
        idnp = (idnp ?? "").Trim();
        if (idnp.Length == 0) return (false, "Introdu IDNP.");

        var worker = await _db.Workers.FirstOrDefaultAsync(w => w.Idnp == idnp && w.IsActive);
        if (worker is null) return (false, "Date incorecte: lucrător inexistent sau inactiv.");

        bool alreadyOpen = await _db.WorkSessions.AnyAsync(s => s.WorkerId == worker.Id && s.EndedAt == null);
        if (alreadyOpen) return (false, "Ai deja o sesiune pornită.");

        _db.WorkSessions.Add(new WorkSession
        {
            WorkerId = worker.Id,
            StartedAt = DateTimeOffset.UtcNow,
            EndedAt = null,
            TotalHours = null,
            RateSnapshot = 0m,
            MoneyEarned = 0m,
            CumulativeMoney = 0m
        });

        await _db.SaveChangesAsync();
        return (true, "✅ Ziua de lucru a început!");
        
    }

    public async Task<(bool ok, string msg)> StopAsync(string idnp)
    {
        idnp = (idnp ?? "").Trim();
        if (idnp.Length == 0) return (false, "Introdu IDNP.");

        var worker = await _db.Workers.FirstOrDefaultAsync(w => w.Idnp == idnp && w.IsActive);
        if (worker is null) return (false, "Date incorecte: lucrător inexistent sau inactiv.");

        var session = await _db.WorkSessions
            .Where(s => s.WorkerId == worker.Id && s.EndedAt == null)
            .OrderByDescending(s => s.StartedAt)
            .FirstOrDefaultAsync();

        if (session is null) return (false, "Nu ai o sesiune pornită.");

        session.EndedAt = DateTimeOffset.UtcNow;

        var minutes = (session.EndedAt.Value - session.StartedAt).TotalMinutes;
        var hours = (decimal)minutes / MinutesPerHour;   // 2m test, 60m real
        hours = Math.Max(0, hours);
        session.TotalHours = Math.Round(hours,2);

        session.RateSnapshot = worker.HourlyRate;
        session.MoneyEarned = Math.Round(session.TotalHours.Value * session.RateSnapshot, 2);

        // total cumulativ
        var prevTotal = await _db.WorkSessions
            .Where(s => s.WorkerId == worker.Id && s.EndedAt != null && s.Id != session.Id)
            .SumAsync(s => (decimal?)s.MoneyEarned) ?? 0m;

        session.CumulativeMoney = Math.Round(prevTotal + session.MoneyEarned, 2);

        await _db.SaveChangesAsync();

        return (true,
            $"🛑 Închis. Ore: {session.TotalHours} | Lei: {session.MoneyEarned} | Total acumulat: {session.CumulativeMoney}");
    }

    public async Task<decimal> GetTodayHoursAsync(string idnp)
    {
        idnp = (idnp ?? "").Trim();
        if (idnp.Length == 0) return 0;

        var worker = await _db.Workers.FirstOrDefaultAsync(w => w.Idnp == idnp);
        if (worker is null) return 0;

        var nowLocal = DateTimeOffset.Now;
        var startLocal = new DateTimeOffset(nowLocal.Date, nowLocal.Offset);
        var endLocal = startLocal.AddDays(1);

        var startUtc = startLocal.ToUniversalTime();
        var endUtc = endLocal.ToUniversalTime();
        var nowUtc = DateTimeOffset.UtcNow;

        var sessions = await _db.WorkSessions
            .Where(s => s.WorkerId == worker.Id && s.StartedAt >= startUtc && s.StartedAt < endUtc)
            .ToListAsync();

        decimal total = 0;
        foreach (var s in sessions)
        {
            var end = s.EndedAt ?? nowUtc;
            var h = (decimal)(end - s.StartedAt).TotalMinutes / MinutesPerHour; // 2m test, 60m real
            if (h > 0) total += h;
        }

        return Math.Round(total, 2);
    }

    public async Task<DateTimeOffset?> GetOpenSessionStartAsync(string idnp)
    {
        idnp = (idnp ?? "").Trim();
        if (idnp.Length == 0) return null;

        var worker = await _db.Workers.FirstOrDefaultAsync(w => w.Idnp == idnp);
        if (worker is null) return null;

        var open = await _db.WorkSessions
            .Where(s => s.WorkerId == worker.Id && s.EndedAt == null)
            .OrderByDescending(s => s.StartedAt)
            .FirstOrDefaultAsync();

        return open?.StartedAt;
    }
}
