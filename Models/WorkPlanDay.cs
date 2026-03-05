using System.ComponentModel.DataAnnotations;

namespace BlazorApp1.Models;

public class WorkPlanDay
{
    public int Id { get; set; }

    [Required]
    public int WorkerId { get; set; }
    public Worker Worker { get; set; } = null!;

    [Required]
    public DateOnly Date { get; set; }

    public decimal PlannedHours { get; set; } = 8m;
}