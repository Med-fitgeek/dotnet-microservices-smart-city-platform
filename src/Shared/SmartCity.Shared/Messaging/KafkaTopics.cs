namespace SmartCity.Shared.Messaging;

/// <summary>
/// Noms de topics Kafka centralisés — équivalent des chaînes littérales
/// dispersées dans le code Java d'origine ("device-events", "sensor-readings", "alert-events").
/// </summary>
public static class KafkaTopics
{
    public const string DeviceEvents = "device-events";
    public const string SensorReadings = "sensor-readings";
    public const string AlertEvents = "alert-events";
}
