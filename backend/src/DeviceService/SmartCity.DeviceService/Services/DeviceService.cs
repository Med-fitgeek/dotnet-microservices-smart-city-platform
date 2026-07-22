using Microsoft.EntityFrameworkCore;
using SmartCity.DeviceService.Data;
using SmartCity.DeviceService.Domain;
using SmartCity.DeviceService.Domain.Enums;
using SmartCity.DeviceService.Dtos;
using SmartCity.DeviceService.Exceptions;
using SmartCity.Shared.Events;
using SmartCity.Shared.Messaging;

namespace SmartCity.DeviceService.Services;

public sealed class DeviceService(DeviceDbContext db, IEventProducer eventProducer) : IDeviceService
{
    public async Task<DeviceResponse> RegisterAsync(CreateDeviceRequest request, CancellationToken ct)
    {
        var device = new Domain.Device
        {
            Id = Guid.NewGuid(),
            Name = request.Name,
            Type = request.Type,
            Location = request.Location,
            FirmwareVersion = request.FirmwareVersion,
            Status = DeviceStatus.Active,
            CreatedAt = DateTimeOffset.UtcNow
        };

        db.Devices.Add(device);
        await db.SaveChangesAsync(ct);

        var @event = new DeviceCreatedEvent(
            EventId: Guid.NewGuid(),
            DeviceId: device.Id,
            Name: device.Name,
            Type: device.Type.ToString(),
            OccurredAt: DateTimeOffset.UtcNow);

        await eventProducer.PublishAsync(KafkaTopics.DeviceEvents, device.Id.ToString(), @event, ct);

        return DeviceResponse.FromDomain(device);
    }

    public async Task<DeviceResponse> GetByIdAsync(Guid id, CancellationToken ct)
    {
        var device = await db.Devices.AsNoTracking().FirstOrDefaultAsync(d => d.Id == id, ct)
            ?? throw new DeviceNotFoundException("Device not found");

        return DeviceResponse.FromDomain(device);
    }

    public async Task<DeviceResponse> DeactivateAsync(Guid id, CancellationToken ct)
    {
        var device = await db.Devices.FirstOrDefaultAsync(d => d.Id == id, ct)
            ?? throw new DeviceNotFoundException("Device not found");

        device.Status = DeviceStatus.Inactive;
        await db.SaveChangesAsync(ct);

        return DeviceResponse.FromDomain(device);
    }
}
