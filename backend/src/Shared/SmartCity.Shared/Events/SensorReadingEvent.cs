namespace SmartCity.Shared.Events;

public sealed record SensorReadingEvent(
    Guid EventId,
    Guid DeviceId,
    double Temperature,
    double Humidity,
    double BatteryLevel,
    DateTimeOffset OccurredAt);
