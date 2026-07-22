using Microsoft.EntityFrameworkCore;
using SmartCity.AlertService.Domain;

namespace SmartCity.AlertService.Data;

public sealed class AlertDbContext(DbContextOptions<AlertDbContext> options) : DbContext(options)
{
    public DbSet<Alert> Alerts => Set<Alert>();
    public DbSet<ProcessedEvent> ProcessedEvents => Set<ProcessedEvent>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Alert>(e =>
        {
            e.ToTable("alerts");
            e.HasKey(x => x.Id);
            e.Property(x => x.Id).HasColumnName("id");
            e.Property(x => x.DeviceId).HasColumnName("device_id");
            e.Property(x => x.Type).HasColumnName("type").HasConversion<string>();
            e.Property(x => x.Severity).HasColumnName("severity").HasConversion<string>();
            e.Property(x => x.Message).HasColumnName("message");
            e.Property(x => x.CreatedAt).HasColumnName("created_at");
            e.Property(x => x.Acknowledged).HasColumnName("acknowledged");
            e.HasIndex(x => x.DeviceId);
        });

        modelBuilder.Entity<ProcessedEvent>(e =>
        {
            e.ToTable("processed_events");
            e.HasKey(x => x.Id);
            e.Property(x => x.Id).HasColumnName("id");
            e.Property(x => x.EventId).HasColumnName("event_id");
            e.Property(x => x.ConsumerName).HasColumnName("consumer_name");
            e.Property(x => x.ProcessedAt).HasColumnName("processed_at");
            e.HasIndex(x => new { x.EventId, x.ConsumerName }).IsUnique();
        });
    }
}
