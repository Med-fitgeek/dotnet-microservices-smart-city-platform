using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Options;
using SmartCity.AlertService.Data;
using SmartCity.AlertService.Domain;
using SmartCity.AlertService.Dtos;
using SmartCity.AlertService.Exceptions;
using SmartCity.Shared.Events;
using SmartCity.Shared.Messaging;

namespace SmartCity.AlertService.Services;

public sealed class AlertService(
    AlertDbContext db,
    IEventProducer eventProducer,
    IOptions<AlertThresholds> thresholds,
    ILogger<AlertService> logger) : IAlertService
{
    private readonly AlertThresholds _thresholds = thresholds.Value;

    public async Task<IReadOnlyList<AlertResponse>> GetAlertsAsync(CancellationToken ct)
    {
        return await db.Alerts.AsNoTracking()
            .OrderByDescending(a => a.CreatedAt)
            .Select(a => AlertResponse.FromDomain(a))
            .ToListAsync(ct);
    }

    public async Task<IReadOnlyList<AlertResponse>> GetActiveAlertsAsync(CancellationToken ct)
    {
        return await db.Alerts.AsNoTracking()
            .Where(a => !a.Acknowledged)
            .OrderByDescending(a => a.CreatedAt)
            .Select(a => AlertResponse.FromDomain(a))
            .ToListAsync(ct);
    }

    public async Task<AlertResponse> AcknowledgeAsync(Guid id, CancellationToken ct)
    {
        var alert = await db.Alerts.FirstOrDefaultAsync(a => a.Id == id, ct)
            ?? throw new AlertNotFoundException("Alert not found");

        alert.Acknowledged = true;
        await db.SaveChangesAsync(ct);

        return AlertResponse.FromDomain(alert);
    }

    public async Task ProcessSensorReadingAsync(SensorReadingEvent @event, CancellationToken ct)
    {
        await CheckTemperatureAsync(@event, ct);
        await CheckBatteryAsync(@event, ct);
    }

    private async Task CheckTemperatureAsync(SensorReadingEvent @event, CancellationToken ct)
    {
        if (@event.Temperature <= _thresholds.HighTemperatureCelsius)
        {
            return;
        }

        await RaiseAlertAsync(
            @event.DeviceId,
            AlertType.HighTemperature,
            AlertSeverity.High,
            $"Temperature exceeded threshold: {@event.Temperature}",
            ct);
    }

    private async Task CheckBatteryAsync(SensorReadingEvent @event, CancellationToken ct)
    {
        if (@event.BatteryLevel >= _thresholds.LowBatteryPercent)
        {
            return;
        }

        await RaiseAlertAsync(
            @event.DeviceId,
            AlertType.LowBattery,
            AlertSeverity.Medium,
            $"Battery level critical: {@event.BatteryLevel}",
            ct);
    }

    private async Task RaiseAlertAsync(
        Guid deviceId, AlertType type, AlertSeverity severity, string message, CancellationToken ct)
    {
        var alert = new Alert
        {
            Id = Guid.NewGuid(),
            DeviceId = deviceId,
            Type = type,
            Severity = severity,
            Message = message,
            CreatedAt = DateTimeOffset.UtcNow,
            Acknowledged = false
        };

        db.Alerts.Add(alert);
        await db.SaveChangesAsync(ct);

        var alertCreated = new AlertCreatedEvent(
            EventId: Guid.NewGuid(),
            AlertId: alert.Id,
            DeviceId: alert.DeviceId,
            Type: alert.Type.ToString(),
            Severity: alert.Severity.ToString(),
            Message: alert.Message,
            OccurredAt: DateTimeOffset.UtcNow);

        await eventProducer.PublishAsync(KafkaTopics.AlertEvents, alert.Id.ToString(), alertCreated, ct);

        logger.LogInformation("Alert {AlertType} raised for device {DeviceId}", type, deviceId);
    }
}
