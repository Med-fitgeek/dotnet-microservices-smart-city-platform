namespace SmartCity.Shared.Messaging;

/// <summary>
/// Abstraction de publication d'événements, indépendante du client Kafka concret.
/// Permet de mocker facilement la messagerie dans les tests unitaires des services métier.
/// </summary>
public interface IEventProducer
{
    Task PublishAsync<TEvent>(string topic, string key, TEvent @event, CancellationToken ct = default);
}
