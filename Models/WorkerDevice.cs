namespace BlazorApp1.Models;

public class WorkerDevice
{
    public int Id { get; set; }
    public int WorkerId { get; set; }
    public Worker Worker { get; set; } = null!;

    public string Platform { get; set; } = "android"; // android/ios
    public string Token { get; set; } = "";

    public DateTimeOffset UpdatedAt { get; set; } = DateTimeOffset.UtcNow;
} 