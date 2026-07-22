using SmartCity.MonitoringService.Dtos;
using SmartCity.Shared.Events;

namespace SmartCity.MonitoringService.Services;

public interface ISensorReadingService
{
    Task HandleSensorReadingAsync(SensorReadingEvent @event, CancellationToken ct);
    Task<IReadOnlyList<SensorReadingResponse>> GetReadingsAsync(Guid deviceId, CancellationToken ct);
}
