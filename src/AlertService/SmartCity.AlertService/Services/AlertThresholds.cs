namespace SmartCity.AlertService.Services;

/// <summary>
/// Seuils de déclenchement d'alerte, externalisés en configuration
/// (codés en dur, 80 et 15, dans le service Java d'origine).
/// </summary>
public sealed class AlertThresholds
{
    public double HighTemperatureCelsius { get; init; } = 80;
    public double LowBatteryPercent { get; init; } = 15;
}
