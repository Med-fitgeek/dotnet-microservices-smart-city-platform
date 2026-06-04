namespace SmartCity.Shared.Events;

public sealed record AlertCreatedEvent(
    Guid EventId,
    Guid AlertId,
    Guid DeviceId,
    string Type,
    string Severity,
    string Message,
    DateTimeOffset OccurredAt);
