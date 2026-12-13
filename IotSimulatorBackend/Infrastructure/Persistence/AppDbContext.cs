using System.Text.Json;
using IotSimulatorBackend.Domain;
using IotSimulatorBackend.Presentation.Models;
using Microsoft.EntityFrameworkCore;

namespace IotSimulatorBackend.Infrastructure.Persistence
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
        {
        }

        public DbSet<TelemetryRecord> TelemetryRecords => Set<TelemetryRecord>();

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<TelemetryRecord>()
                .Property(r => r.TelemetryData)
                .HasColumnType("TEXT")
                .HasConversion(
                    v => JsonSerializer.Serialize(v),
                    v => JsonSerializer.Deserialize<TelemetryData>(v));
        }
    }
}
