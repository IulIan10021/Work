using Microsoft.EntityFrameworkCore;
using BlazorApp1.Models;

namespace BlazorApp1.Data
{
    public class AppDbContext : DbContext
    {
        public DbSet<WorkerDevice> WorkerDevices { get; set; } = null!;
        public DbSet<WorkPlanDay> WorkPlanDays => Set<WorkPlanDay>();
        public DbSet<LeaveRequest> LeaveRequests { get; set; }
        
        
        
        public AppDbContext(DbContextOptions<AppDbContext> options)
            : base(options)
        {
        }

        public DbSet<Worker> Workers { get; set; } = null!;

        public DbSet<WorkSession> WorkSessions { get; set; } = null!;
        public DbSet<Admin> Admins { get; set; } = null!;

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            modelBuilder.Entity<WorkSession>()
                .HasOne(s => s.Worker)
                .WithMany()
                .HasForeignKey(s => s.WorkerId)
                .OnDelete(DeleteBehavior.Cascade);

            modelBuilder.Entity<Worker>()
                .HasIndex(w => w.Idnp)
                .IsUnique();

            modelBuilder.Entity<WorkPlanDay>()
                .HasIndex(x => new { x.WorkerId, x.Date })
                .IsUnique();

            
            
            
            
            
           
            
            
        }


    }
}