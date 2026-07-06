namespace SmartCity.AlertService.Domain;

public sealed class Alert
{
    public Guid Id { get; init; }
    public required Guid DeviceId { get; init; }
    public required AlertType Type { get; init; }
    public required AlertSeverity Severity { get; init; }
    public required string Message { get; init; }
    public DateTimeOffset CreatedAt { get; init; }
    public bool Acknowledged { get; set; }
}
