namespace SmartCity.MonitoringService.Dtos;

public sealed record SensorReadingResponse(
    Guid Id,
    Guid DeviceId,
    double Temperature,
    double Humidity,
    double BatteryLevel,
    DateTimeOffset OccurredAt)
{
    public static SensorReadingResponse FromDomain(Domain.SensorReading r) => new(
        r.Id, r.DeviceId, r.Temperature, r.Humidity, r.BatteryLevel, r.OccurredAt);
}
