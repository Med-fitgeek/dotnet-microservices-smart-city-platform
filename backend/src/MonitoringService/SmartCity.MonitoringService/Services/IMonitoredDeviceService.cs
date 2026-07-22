using SmartCity.MonitoringService.Dtos;
using SmartCity.Shared.Events;

namespace SmartCity.MonitoringService.Services;

public interface IMonitoredDeviceService
{
    Task<PagedResult<MonitoredDeviceResponse>> GetMonitoredDevicesAsync(int page, int pageSize, CancellationToken ct);
    Task<MonitoredDeviceResponse> GetMonitoredDeviceByIdAsync(Guid id, CancellationToken ct);
    Task HandleDeviceCreatedAsync(DeviceCreatedEvent @event, CancellationToken ct);
}
