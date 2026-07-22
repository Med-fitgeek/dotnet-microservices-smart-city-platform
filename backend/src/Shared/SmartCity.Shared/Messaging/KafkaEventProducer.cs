using System.Text.Json;
using Confluent.Kafka;
using Microsoft.Extensions.Logging;

namespace SmartCity.Shared.Messaging;

/// <summary>
/// Producteur Kafka générique basé sur Confluent.Kafka.
/// Sérialise en JSON (System.Text.Json) et publie avec la clé fournie
/// (typiquement l'identifiant du device) pour garantir le partitionnement par device.
/// </summary>
public sealed class KafkaEventProducer : IEventProducer, IAsyncDisposable
{
    private readonly IProducer<string, string> _producer;
    private readonly ILogger<KafkaEventProducer> _logger;
    private static readonly JsonSerializerOptions JsonOptions = new(JsonSerializerDefaults.Web);

    public KafkaEventProducer(KafkaProducerOptions options, ILogger<KafkaEventProducer> logger)
    {
        _logger = logger;

        var config = new ProducerConfig
        {
            BootstrapServers = options.BootstrapServers,
            Acks = Acks.All,
            MessageSendMaxRetries = 3,
            EnableIdempotence = true,
            MessageTimeoutMs = 15000,
            RequestTimeoutMs = 5000
        };

        _producer = new ProducerBuilder<string, string>(config).Build();
    }

    public async Task PublishAsync<TEvent>(string topic, string key, TEvent @event, CancellationToken ct = default)
    {
        var payload = JsonSerializer.Serialize(@event, JsonOptions);

        var result = await _producer.ProduceAsync(
            topic,
            new Message<string, string> { Key = key, Value = payload },
            ct);

        _logger.LogInformation(
            "Published event to topic {Topic} partition {Partition} offset {Offset}",
            topic, result.Partition.Value, result.Offset.Value);
    }

    public ValueTask DisposeAsync()
    {
        _producer.Flush(TimeSpan.FromSeconds(5));
        _producer.Dispose();
        return ValueTask.CompletedTask;
    }
}

public sealed record KafkaProducerOptions
{
    public required string BootstrapServers { get; init; }
}
