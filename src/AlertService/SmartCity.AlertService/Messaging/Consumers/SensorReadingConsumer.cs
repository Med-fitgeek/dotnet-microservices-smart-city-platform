using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using SmartCity.AlertService.Data;
using SmartCity.AlertService.Domain;
using SmartCity.AlertService.Services;
using SmartCity.Shared.Events;
using SmartCity.Shared.Messaging;

namespace SmartCity.AlertService.Messaging.Consumers;

public sealed class SensorReadingConsumer(
    KafkaConsumerOptions options,
    IServiceScopeFactory scopeFactory,
    ILogger<SensorReadingConsumer> logger)
    : KafkaConsumerBackgroundService<SensorReadingEvent>(options, KafkaTopics.SensorReadings, scopeFactory, logger)
{
    private const string ConsumerName = "alert-sensor-reading-consumer";

    protected override async Task HandleAsync(IServiceProvider scopedProvider, SensorReadingEvent @event, CancellationToken ct)
    {
        var db = scopedProvider.GetRequiredService<AlertDbContext>();

        var alreadyProcessed = await db.ProcessedEvents
            .AnyAsync(p => p.EventId == @event.EventId && p.ConsumerName == ConsumerName, ct);

        if (alreadyProcessed)
        {
            return;
        }

        var service = scopedProvider.GetRequiredService<IAlertService>();
        await service.ProcessSensorReadingAsync(@event, ct);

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
