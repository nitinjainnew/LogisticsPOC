using Microsoft.EntityFrameworkCore;
using LogisticsPOC.Models;

namespace LogisticsPOC.Data
{
    public class LogisticsDbContext : DbContext
    {
        public LogisticsDbContext(DbContextOptions<LogisticsDbContext> options)
     : base(options)
        {
        }

        public DbSet<Load> Loads { get; set; }
        public DbSet<Truck> Trucks { get; set; }
        public DbSet<Models.Route> Routes { get; set; }
        public DbSet<RouteLoad> RouteLoads { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            // Configure many-to-many relationship with composite key
            modelBuilder.Entity<RouteLoad>()
          .HasKey(rl => new { rl.RouteId, rl.LoadId });

            modelBuilder.Entity<RouteLoad>()
              .HasOne(rl => rl.Route)
            .WithMany(r => r.RouteLoads)
      .HasForeignKey(rl => rl.RouteId)
       .OnDelete(DeleteBehavior.Cascade);

            modelBuilder.Entity<RouteLoad>()
             .HasOne(rl => rl.Load)
             .WithMany(l => l.RouteLoads)
              .HasForeignKey(rl => rl.LoadId)
             .OnDelete(DeleteBehavior.Restrict);

            // Configure Route-Truck relationship
            modelBuilder.Entity<Models.Route>()
                    .HasOne(r => r.Truck)
                .WithMany(t => t.Routes)
                .HasForeignKey(r => r.TruckId)
              .OnDelete(DeleteBehavior.SetNull);

            // Seed some initial data
            modelBuilder.Entity<Truck>().HasData(
                    new Truck { Id = 1, TruckNumber = "TRK-001", TruckStatus = "Available", DriverName = "Surya", Capacity = 5000 },
                 new Truck { Id = 2, TruckNumber = "TRK-002", TruckStatus = "Available", DriverName = "Teja", Capacity = 7500 }
              );
        }
    }
}
