using SmartCity.DeviceService.Domain.Enums;

namespace SmartCity.DeviceService.Dtos;

public sealed record DeviceResponse(
    Guid Id,
    string Name,
    DeviceType Type,
    DeviceStatus Status,
    string Location,
    string FirmwareVersion,
    DateTimeOffset CreatedAt)
{
    public static DeviceResponse FromDomain(Domain.Device device) => new(
        device.Id, device.Name, device.Type, device.Status,
        device.Location, device.FirmwareVersion, device.CreatedAt);
}
