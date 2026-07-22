using System.ComponentModel.DataAnnotations;
using SmartCity.DeviceService.Domain.Enums;

namespace SmartCity.DeviceService.Dtos;

public sealed record CreateDeviceRequest(
    [Required(ErrorMessage = "Device name is required")] string Name,
    [Required(ErrorMessage = "Device type is required")] DeviceType Type,
    [Required(ErrorMessage = "The location is required")] string Location,
    [Required(ErrorMessage = "Firmware version is required")] string FirmwareVersion);
