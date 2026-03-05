using System;
using System.Linq;
using Microsoft.EntityFrameworkCore;

namespace BlazorApp1.Data
{
    public static class DbDebugTest
    {
        public static void TestDatabase(AppDbContext db)
        {
            Console.WriteLine("=== TEST DB CONNECTION ===");

            try
            {
                bool canConnect = db.Database.CanConnect();
                Console.WriteLine($"DB connected: {canConnect}");

                if (!canConnect)
                {
                    Console.WriteLine("❌ NU se poate conecta la baza de date");
                    return;
                }

                var workers = db.Workers.AsNoTracking().ToList();

                Console.WriteLine($"Nr lucrători: {workers.Count}");
                Console.WriteLine("----- WORKERS -----");

                foreach (var w in workers)
                {
                    Console.WriteLine(
                        $"Id={w.Id}, " +
                        $"FirstName={w.FirstName}, " +
                        $"LastName={w.LastName}, " +
                        $"Idnp={w.Idnp}, " +
                        $"HourlyRate={w.HourlyRate}, " +
                        $"IsActive={w.IsActive}"
                    );
                }

                Console.WriteLine("=== END TEST ===");
            }
            catch (Exception ex)
            {
                Console.WriteLine("❌ EROARE DB:");
                Console.WriteLine(ex.ToString());
            }
        }
    }
}