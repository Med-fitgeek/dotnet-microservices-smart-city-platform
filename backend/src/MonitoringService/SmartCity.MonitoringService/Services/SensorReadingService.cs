using Microsoft.EntityFrameworkCore;
using SmartCity.MonitoringService.Data;
using SmartCity.MonitoringService.Domain;
using SmartCity.MonitoringService.Dtos;
using SmartCity.Shared.Events;

namespace SmartCity.MonitoringService.Services;

public sealed class SensorReadingService(MonitoringDbContext db) : ISensorReadingService
{
    public async Task HandleSensorReadingAsync(SensorReadingEvent @event, CancellationToken ct)
    {
        db.SensorReadings.Add(new SensorReading
        {
            Id = Guid.NewGuid(),
            DeviceId = @event.DeviceId,
            Temperature = @event.Temperature,
            Humidity = @event.Humidity,
            BatteryLevel = @event.BatteryLevel,
            OccurredAt = @event.OccurredAt
        });

        var monitored = await db.MonitoredDevices.FirstOrDefaultAsync(d => d.DeviceId == @event.DeviceId, ct);
        if (monitored is not null)
        {
            monitored.LastTemperature = @event.Temperature;
            monitored.LastHumidity = @event.Humidity;
            monitored.LastBatteryLevel = @event.BatteryLevel;
            monitored.LastSeenAt = @event.OccurredAt;
        }

        await db.SaveChangesAsync(ct);
    }

    // NB: filtre déjà par deviceId côté SQL — le service Java d'origine chargeait
    // *toutes* les lectures (findAll) puis ignorait le paramètre deviceId ; corrigé ici.
    public async Task<IReadOnlyList<SensorReadingResponse>> GetReadingsAsync(Guid deviceId, CancellationToken ct)
    {
        return await db.SensorReadings.AsNoTracking()
            .Where(r => r.DeviceId == deviceId)
            .OrderByDescending(r => r.OccurredAt)
            .Select(r => SensorReadingResponse.FromDomain(r))
            .ToListAsync(ct);
    }
}
