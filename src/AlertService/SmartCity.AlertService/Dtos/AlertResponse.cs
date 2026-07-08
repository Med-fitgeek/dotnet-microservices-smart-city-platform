using SmartCity.AlertService.Domain;

namespace SmartCity.AlertService.Dtos;

public sealed record AlertResponse(
    Guid Id,
    Guid DeviceId,
    AlertType Type,
    AlertSeverity Severity,
    string Message,
    DateTimeOffset CreatedAt,
    bool Acknowledged)
{
    public static AlertResponse FromDomain(Alert alert) => new(
        alert.Id, alert.DeviceId, alert.Type, alert.Severity,
        alert.Message, alert.CreatedAt, alert.Acknowledged);
}
