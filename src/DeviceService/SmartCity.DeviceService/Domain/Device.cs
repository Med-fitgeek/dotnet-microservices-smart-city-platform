using SmartCity.DeviceService.Domain.Enums;

namespace SmartCity.DeviceService.Domain;

public sealed class Device
{
    public Guid Id { get; init; }
    public required string Name { get; set; }
    public required DeviceType Type { get; set; }
    public DeviceStatus Status { get; set; }
    public required string Location { get; set; }
    public required string FirmwareVersion { get; set; }
    public DateTimeOffset CreatedAt { get; init; }
}
