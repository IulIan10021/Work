using Microsoft.EntityFrameworkCore;
using BlazorApp1.Models;

namespace BlazorApp1.Data
{
    // clasa principala care gestioneaza conexiunea cu baza de date
    public class AppDbContext : DbContext
    {
        // tabel (telefon, device)
        public DbSet<WorkerDevice> WorkerDevices { get; set; } = null!;

        //  planul de lucru 
        public DbSet<WorkPlanDay> WorkPlanDays => Set<WorkPlanDay>();

        // cererile de concediu ale workerilor
        public DbSet<LeaveRequest> LeaveRequests { get; set; }
        
        
        // constructor care primeste configuratia pentru conectarea la baza de date
        public AppDbContext(DbContextOptions<AppDbContext> options)
            : base(options)
        {
        }

        // informatiile despre angajati (workers)
        public DbSet<Worker> Workers { get; set; } = null!;

        // (orele lucrate)
        public DbSet<WorkSession> WorkSessions { get; set; } = null!;

        // conturile de administrator
        public DbSet<Admin> Admins { get; set; } = null!;

        // metoda unde configurez relatiile si regulile dintre tabele
        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            // defineste relatia dintre WorkSession si Worker
            modelBuilder.Entity<WorkSession>()
                .HasOne(s => s.Worker)
                .WithMany()
                .HasForeignKey(s => s.WorkerId)
                .OnDelete(DeleteBehavior.Cascade);

            //  IDNP ca sa nu existe duplicat
            modelBuilder.Entity<Worker>()
                .HasIndex(w => w.Idnp)
                .IsUnique();

           // sa nu aiba doua sesiuni in acea zi
            modelBuilder.Entity<WorkPlanDay>()
                .HasIndex(x => new { x.WorkerId, x.Date })
                .IsUnique();
        }
    }
}