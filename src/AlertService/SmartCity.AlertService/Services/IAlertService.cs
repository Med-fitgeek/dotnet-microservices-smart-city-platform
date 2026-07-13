using SmartCity.AlertService.Dtos;
using SmartCity.Shared.Events;

namespace SmartCity.AlertService.Services;

public interface IAlertService
{
    Task<IReadOnlyList<AlertResponse>> GetAlertsAsync(CancellationToken ct);
    Task<IReadOnlyList<AlertResponse>> GetActiveAlertsAsync(CancellationToken ct);
    Task<AlertResponse> AcknowledgeAsync(Guid id, CancellationToken ct);
    Task ProcessSensorReadingAsync(SensorReadingEvent @event, CancellationToken ct);
}
