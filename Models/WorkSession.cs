using System;

namespace BlazorApp1.Models
{
    public class WorkSession
    {
        public int Id { get; set; }

        public int WorkerId { get; set; }
        public Worker Worker { get; set; } = null!;

        public DateTimeOffset StartedAt { get; set; }
        public DateTimeOffset? EndedAt { get; set; }

        public decimal? TotalHours { get; set; }
        public decimal RateSnapshot { get; set; }
        public decimal MoneyEarned { get; set; }
        
        public decimal CumulativeMoney { get; set; }
    }
}