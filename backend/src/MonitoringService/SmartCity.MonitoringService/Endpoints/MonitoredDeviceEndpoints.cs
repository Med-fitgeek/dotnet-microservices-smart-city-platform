using SmartCity.MonitoringService.Services;

namespace SmartCity.MonitoringService.Endpoints;

public static class MonitoredDeviceEndpoints
{
    public static void MapMonitoredDeviceEndpoints(this IEndpointRouteBuilder app)
    {
        var group = app.MapGroup("/api/monitoring").WithTags("Monitoring").RequireAuthorization("Authenticated");

        group.MapGet("/", async (int? page, int? size, IMonitoredDeviceService service, CancellationToken ct) =>
        {
            var result = await service.GetMonitoredDevicesAsync(page ?? 0, size ?? 20, ct);
            return TypedResults.Ok(result);
        });

        group.MapGet("/{id:guid}", async (Guid id, IMonitoredDeviceService service, CancellationToken ct) =>
        {
            var result = await service.GetMonitoredDeviceByIdAsync(id, ct);
            return TypedResults.Ok(result);
        });
    }
}
