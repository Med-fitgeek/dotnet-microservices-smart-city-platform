namespace SmartCity.Shared.Events;

public sealed record DeviceCreatedEvent(
    Guid EventId,
    Guid DeviceId,
    string Name,
    string Type,
    DateTimeOffset OccurredAt);
