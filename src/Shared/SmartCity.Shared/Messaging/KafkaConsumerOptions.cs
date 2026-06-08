namespace SmartCity.Shared.Messaging;

public sealed record KafkaConsumerOptions
{
    public required string BootstrapServers { get; init; }
    public required string GroupId { get; init; }
    public string AutoOffsetReset { get; init; } = "earliest";
}
