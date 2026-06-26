namespace SmartCity.MonitoringService.Exceptions;

public sealed class DeviceNotFoundException(string message) : Exception(message);
