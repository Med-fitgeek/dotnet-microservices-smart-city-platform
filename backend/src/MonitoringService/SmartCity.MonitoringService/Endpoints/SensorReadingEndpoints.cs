using SmartCity.MonitoringService.Services;

namespace SmartCity.MonitoringService.Endpoints;

public static class SensorReadingEndpoints
{
    public static void MapSensorReadingEndpoints(this IEndpointRouteBuilder app)
    {
        var group = app.MapGroup("/api/monitoring/readings").WithTags("SensorReadings").RequireAuthorization("Authenticated");

        group.MapGet("/{deviceId:guid}", async (Guid deviceId, ISensorReadingService service, CancellationToken ct) =>
        {
            var result = await service.GetReadingsAsync(deviceId, ct);
            return TypedResults.Ok(result);
        });
    }
}
