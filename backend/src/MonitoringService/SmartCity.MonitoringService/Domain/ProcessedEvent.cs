namespace SmartCity.MonitoringService.Domain;

/// <summary>
/// Trace des événements déjà traités par chaque consumer, pour garantir l'idempotence
/// (Kafka livre "at-least-once" : un même événement peut arriver plusieurs fois).
/// Table présente mais non exploitée dans le service Java d'origine ; câblée ici
/// pour de vraies garanties d'idempotence — point à discuter dans les choix de conception.
/// </summary>
public sealed class ProcessedEvent
{
    public Guid Id { get; init; }
    public required Guid EventId { get; init; }
    public required string ConsumerName { get; init; }
    public DateTimeOffset ProcessedAt { get; init; }
}
