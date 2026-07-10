namespace SmartCity.AlertService.Exceptions;

public sealed class AlertNotFoundException(string message) : Exception(message);
