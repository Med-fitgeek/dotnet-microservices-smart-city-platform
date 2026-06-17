using SmartCity.DeviceService.Dtos;

namespace SmartCity.DeviceService.Services;

public interface IDeviceService
{
    Task<DeviceResponse> RegisterAsync(CreateDeviceRequest request, CancellationToken ct);
    Task<DeviceResponse> GetByIdAsync(Guid id, CancellationToken ct);
    Task<DeviceResponse> DeactivateAsync(Guid id, CancellationToken ct);
}
