namespace SmartCity.DeviceService.Exceptions;

public sealed class DeviceNotFoundException(string message) : Exception(message);
