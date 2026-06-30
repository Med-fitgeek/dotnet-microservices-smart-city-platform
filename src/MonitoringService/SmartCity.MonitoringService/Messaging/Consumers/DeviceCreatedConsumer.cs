using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using SmartCity.MonitoringService.Data;
using SmartCity.MonitoringService.Domain;
using SmartCity.MonitoringService.Services;
using SmartCity.Shared.Events;
using SmartCity.Shared.Messaging;

namespace SmartCity.MonitoringService.Messaging.Consumers;

public sealed class DeviceCreatedConsumer(
    KafkaConsumerOptions options,
    IServiceScopeFactory scopeFactory,
    ILogger<DeviceCreatedConsumer> logger)
    : KafkaConsumerBackgroundService<DeviceCreatedEvent>(options, KafkaTopics.DeviceEvents, scopeFactory, logger)
{
    private const string ConsumerName = "monitoring-device-created-consumer";

    protected override async Task HandleAsync(IServiceProvider scopedProvider, DeviceCreatedEvent @event, CancellationToken ct)
    {
        var db = scopedProvider.GetRequiredService<MonitoringDbContext>();

        var alreadyProcessed = await db.ProcessedEvents
            .AnyAsync(p => p.EventId == @event.EventId && p.ConsumerName == ConsumerName, ct);

        if (alreadyProcessed)
        {
            return;
        }

        var service = scopedProvider.GetRequiredService<IMonitoredDeviceService>();
        await service.HandleDeviceCreatedAsync(@event, ct);

        db.ProcessedEvents.Add(new ProcessedEvent
        {
            Id = Guid.NewGuid(),
            EventId = @event.EventId,
            ConsumerName = ConsumerName,
            ProcessedAt = DateTimeOffset.UtcNow
        });
        await db.SaveChangesAsync(ct);
    }
}
