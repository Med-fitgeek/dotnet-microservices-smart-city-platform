namespace SmartCity.MonitoringService.Domain;

public sealed class SensorReading
{
    public Guid Id { get; init; }
    public required Guid DeviceId { get; init; }
    public double Temperature { get; init; }
    public double Humidity { get; init; }
    public double BatteryLevel { get; init; }
    public DateTimeOffset OccurredAt { get; init; }
}
