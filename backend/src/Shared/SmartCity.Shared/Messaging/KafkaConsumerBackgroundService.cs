using System.Text.Json;
using Confluent.Kafka;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;

namespace SmartCity.Shared.Messaging;

/// <summary>
/// Base générique pour un consumer Kafka exécuté comme <see cref="BackgroundService"/>,
/// équivalent fonctionnel de @KafkaListener côté Spring.
///
/// Chaque instance ouvre son propre <see cref="IServiceScope"/> par message traité,
/// pour respecter le cycle de vie "scoped" d'EF Core DbContext dans un handler async.
/// </summary>
public abstract class KafkaConsumerBackgroundService<TEvent> : BackgroundService
{
    private readonly KafkaConsumerOptions _options;
    private readonly string _topic;
    private readonly IServiceScopeFactory _scopeFactory;
    private readonly ILogger _logger;
    private static readonly JsonSerializerOptions JsonOptions = new(JsonSerializerDefaults.Web);

    protected KafkaConsumerBackgroundService(
        KafkaConsumerOptions options,
        string topic,
        IServiceScopeFactory scopeFactory,
        ILogger logger)
    {
        _options = options;
        _topic = topic;
        _scopeFactory = scopeFactory;
        _logger = logger;
    }

    /// <summary>
    /// Traitement métier du message désérialisé, exécuté dans un scope DI dédié.
    /// </summary>
    protected abstract Task HandleAsync(IServiceProvider scopedProvider, TEvent @event, CancellationToken ct);

    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        var config = new ConsumerConfig
        {
            BootstrapServers = _options.BootstrapServers,
            GroupId = _options.GroupId,
            AutoOffsetReset = Enum.Parse<AutoOffsetReset>(_options.AutoOffsetReset, ignoreCase: true),
            EnableAutoCommit = true,
        };

        using var consumer = new ConsumerBuilder<string, string>(config).Build();
        consumer.Subscribe(_topic);

        _logger.LogInformation("Kafka consumer subscribed to topic {Topic} (group {GroupId})", _topic, _options.GroupId);

        // Boucle bloquante volontairement exécutée hors du thread pool ASP.NET Core,
        // conformément aux recommandations Confluent pour Consume() synchrone.
        await Task.Run(async () =>
        {
            while (!stoppingToken.IsCancellationRequested)
            {
                try
                {
                    var result = consumer.Consume(stoppingToken);
                    if (result?.Message?.Value is null)
                    {
                        continue;
                    }

                    var @event = JsonSerializer.Deserialize<TEvent>(result.Message.Value, JsonOptions);
                    if (@event is null)
                    {
                        _logger.LogWarning("Could not deserialize message from topic {Topic}", _topic);
                        continue;
                    }

                    using var scope = _scopeFactory.CreateScope();
                    await HandleAsync(scope.ServiceProvider, @event, stoppingToken);
                }
                catch (OperationCanceledException)
                {
                    break;
                }
                catch (ConsumeException ex)
                {
                    _logger.LogError(ex, "Kafka consume error on topic {Topic}", _topic);
                }
                catch (Exception ex)
                {
                    _logger.LogError(ex, "Unhandled error while processing message from topic {Topic}", _topic);
                }
            }
        }, stoppingToken);

        consumer.Close();
    }
}
