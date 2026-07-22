using SmartCity.DeviceService.Dtos;
using SmartCity.DeviceService.Services;

namespace SmartCity.DeviceService.Endpoints;

public static class DeviceEndpoints
{
    public static void MapDeviceEndpoints(this IEndpointRouteBuilder app)
    {
        var group = app.MapGroup("/api/devices").WithTags("Devices");

        group.MapPost("/", async (CreateDeviceRequest request, IDeviceService service, CancellationToken ct) =>
        {
            var response = await service.RegisterAsync(request, ct);
            return TypedResults.Created($"/api/devices/{response.Id}", response);
        })
        .RequireAuthorization("DeviceWrite")
        .WithSummary("Enregistre un nouveau device et publie DeviceCreatedEvent sur Kafka");

        group.MapGet("/{id:guid}", async (Guid id, IDeviceService service, CancellationToken ct) =>
        {
            var response = await service.GetByIdAsync(id, ct);
            return TypedResults.Ok(response);
        })
        .RequireAuthorization("DeviceRead");

        group.MapPatch("/{id:guid}/deactivate", async (Guid id, IDeviceService service, CancellationToken ct) =>
        {
            var response = await service.DeactivateAsync(id, ct);
            return TypedResults.Ok(response);
        })
        .RequireAuthorization("DeviceAdminOnly");
    }
}
