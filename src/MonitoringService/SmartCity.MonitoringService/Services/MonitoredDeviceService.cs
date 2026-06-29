using Microsoft.EntityFrameworkCore;
using SmartCity.MonitoringService.Data;
using SmartCity.MonitoringService.Domain;
using SmartCity.MonitoringService.Dtos;
using SmartCity.MonitoringService.Exceptions;
using SmartCity.Shared.Events;

namespace SmartCity.MonitoringService.Services;

public sealed class MonitoredDeviceService(MonitoringDbContext db) : IMonitoredDeviceService
{
    public async Task<PagedResult<MonitoredDeviceResponse>> GetMonitoredDevicesAsync(
        int page, int pageSize, CancellationToken ct)
    {
        var query = db.MonitoredDevices.AsNoTracking().OrderBy(d => d.CreatedAt);

        var total = await query.LongCountAsync(ct);
        var items = await query
            .Skip(page * pageSize)
            .Take(pageSize)
            .Select(d => MonitoredDeviceResponse.FromDomain(d))
            .ToListAsync(ct);

        return new PagedResult<MonitoredDeviceResponse>(items, page, pageSize, total);
    }

    public async Task<MonitoredDeviceResponse> GetMonitoredDeviceByIdAsync(Guid id, CancellationToken ct)
    {
        var device = await db.MonitoredDevices.AsNoTracking().FirstOrDefaultAsync(d => d.Id == id, ct)
            ?? throw new DeviceNotFoundException($"Monitored device not found with id: {id}");

        return MonitoredDeviceResponse.FromDomain(device);
    }

    public async Task HandleDeviceCreatedAsync(DeviceCreatedEvent @event, CancellationToken ct)
    {
        var alreadyExists = await db.MonitoredDevices.AnyAsync(d => d.DeviceId == @event.DeviceId, ct);
        if (alreadyExists)
        {
            return;
        }

        db.MonitoredDevices.Add(new MonitoredDevice
        {
            Id = Guid.NewGuid(),
            DeviceId = @event.DeviceId,
            Status = "ONLINE",
            CreatedAt = @event.OccurredAt,
            LastSeenAt = @event.OccurredAt
        });

        await db.SaveChangesAsync(ct);
    }
}
