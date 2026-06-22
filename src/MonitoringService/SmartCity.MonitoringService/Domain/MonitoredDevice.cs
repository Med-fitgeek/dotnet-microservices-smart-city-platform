namespace SmartCity.MonitoringService.Domain;

public sealed class MonitoredDevice
{
    public Guid Id { get; init; }
    public required Guid DeviceId { get; init; }
    public required string Status { get; set; }
    public double? LastTemperature { get; set; }
    public double? LastHumidity { get; set; }
    public double? LastBatteryLevel { get; set; }
    public DateTimeOffset CreatedAt { get; init; }
    public DateTimeOffset LastSeenAt { get; set; }
}
