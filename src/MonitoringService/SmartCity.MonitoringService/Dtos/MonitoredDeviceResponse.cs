namespace SmartCity.MonitoringService.Dtos;

public sealed record MonitoredDeviceResponse(
    Guid Id,
    Guid DeviceId,
    string Status,
    double? LastTemperature,
    double? LastHumidity,
    double? LastBatteryLevel,
    DateTimeOffset CreatedAt,
    DateTimeOffset LastSeenAt)
{
    public static MonitoredDeviceResponse FromDomain(Domain.MonitoredDevice d) => new(
        d.Id, d.DeviceId, d.Status, d.LastTemperature, d.LastHumidity, d.LastBatteryLevel,
        d.CreatedAt, d.LastSeenAt);
}
