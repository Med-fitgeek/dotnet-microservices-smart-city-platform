using Microsoft.EntityFrameworkCore;
using SmartCity.DeviceService.Domain;
using SmartCity.DeviceService.Domain.Enums;

namespace SmartCity.DeviceService.Data;

/// <summary>
/// DbContext EF Core utilisé uniquement pour les requêtes (Ef Core "Database First").
/// Le schéma lui-même est géré par les scripts DbUp (voir Data/Scripts), pas par
/// les migrations EF Core : choix équivalent à Flyway côté Java, volontairement
/// découplé du cycle de vie applicatif.
/// </summary>
public sealed class DeviceDbContext(DbContextOptions<DeviceDbContext> options) : DbContext(options)
{
    public DbSet<Device> Devices => Set<Device>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Device>(entity =>
        {
            entity.ToTable("devices");
            entity.HasKey(d => d.Id);
            entity.Property(d => d.Id).HasColumnName("id");
            entity.Property(d => d.Name).HasColumnName("name").IsRequired();
            entity.Property(d => d.Type)
                .HasColumnName("type")
                .HasConversion<string>()
                .IsRequired();
            entity.Property(d => d.Status)
                .HasColumnName("status")
                .HasConversion<string>()
                .IsRequired();
            entity.Property(d => d.Location).HasColumnName("location").IsRequired();
            entity.Property(d => d.FirmwareVersion).HasColumnName("firmware_version").IsRequired();
            entity.Property(d => d.CreatedAt).HasColumnName("created_at");
        });
    }
}
