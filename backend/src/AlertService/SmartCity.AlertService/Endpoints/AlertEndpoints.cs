using SmartCity.AlertService.Services;

namespace SmartCity.AlertService.Endpoints;

public static class AlertEndpoints
{
    public static void MapAlertEndpoints(this IEndpointRouteBuilder app)
    {
        var group = app.MapGroup("/api/alerts").WithTags("Alerts").RequireAuthorization("Authenticated");

        group.MapGet("/", async (IAlertService service, CancellationToken ct) =>
            TypedResults.Ok(await service.GetAlertsAsync(ct)));

        group.MapGet("/active", async (IAlertService service, CancellationToken ct) =>
            TypedResults.Ok(await service.GetActiveAlertsAsync(ct)));

        group.MapPatch("/{id:guid}/acknowledge", async (Guid id, IAlertService service, CancellationToken ct) =>
            TypedResults.Ok(await service.AcknowledgeAsync(id, ct)));
    }
}
