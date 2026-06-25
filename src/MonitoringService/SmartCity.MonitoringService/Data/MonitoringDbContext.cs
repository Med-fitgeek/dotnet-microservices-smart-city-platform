using Microsoft.EntityFrameworkCore;
using SmartCity.MonitoringService.Domain;

namespace SmartCity.MonitoringService.Data;

public sealed class MonitoringDbContext(DbContextOptions<MonitoringDbContext> options) : DbContext(options)
{
    public DbSet<MonitoredDevice> MonitoredDevices => Set<MonitoredDevice>();
    public DbSet<SensorReading> SensorReadings => Set<SensorReading>();
    public DbSet<ProcessedEvent> ProcessedEvents => Set<ProcessedEvent>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<MonitoredDevice>(e =>
        {
            e.ToTable("monitored_devices");
            e.HasKey(x => x.Id);
            e.Property(x => x.Id).HasColumnName("id");
            e.Property(x => x.DeviceId).HasColumnName("device_id");
            e.Property(x => x.Status).HasColumnName("status");
            e.Property(x => x.LastTemperature).HasColumnName("last_temperature");
            e.Property(x => x.LastHumidity).HasColumnName("last_humidity");
            e.Property(x => x.LastBatteryLevel).HasColumnName("last_battery_level");
            e.Property(x => x.CreatedAt).HasColumnName("created_at");
            e.Property(x => x.LastSeenAt).HasColumnName("last_seen_at");
            e.HasIndex(x => x.DeviceId).IsUnique();
        });

        modelBuilder.Entity<SensorReading>(e =>
        {
            e.ToTable("sensor_readings");
            e.HasKey(x => x.Id);
            e.Property(x => x.Id).HasColumnName("id");
            e.Property(x => x.DeviceId).HasColumnName("device_id");
            e.Property(x => x.Temperature).HasColumnName("temperature");
            e.Property(x => x.Humidity).HasColumnName("humidity");
            e.Property(x => x.BatteryLevel).HasColumnName("battery_level");
            e.Property(x => x.OccurredAt).HasColumnName("occurred_at");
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
