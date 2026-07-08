namespace SmartCity.AlertService.Domain;

public sealed class ProcessedEvent
{
    public Guid Id { get; init; }
    public required Guid EventId { get; init; }
    public required string ConsumerName { get; init; }
    public DateTimeOffset ProcessedAt { get; init; }
}
