using System.Threading.RateLimiting;
using SmartCity.Shared.Security;

var builder = WebApplication.CreateBuilder(args);

// ----- Observability -----
builder.Services.AddOpenTelemetry()
    .ConfigureResource(r => r.AddService("gateway-service"))
    .WithTracing(t => t.AddAspNetCoreInstrumentation().AddHttpClientInstrumentation().AddOtlpExporter())
    .WithMetrics(m => m.AddAspNetCoreInstrumentation().AddOtlpExporter());

// ----- YARP : routes chargées depuis appsettings (section ReverseProxy) -----
builder.Services.AddReverseProxy()
    .LoadFromConfig(builder.Configuration.GetSection("ReverseProxy"));

// ----- Auth : validation JWT centralisée à la porte d'entrée -----
builder.Services.AddKeycloakJwtAuthentication(builder.Configuration);

// ----- Rate limiting global à l'edge -----
builder.Services.AddRateLimiter(options =>
{
    options.RejectionStatusCode = StatusCodes.Status429TooManyRequests;
    options.AddFixedWindowLimiter("edge", opt =>
    {
        opt.PermitLimit = 200;
        opt.Window = TimeSpan.FromMinutes(1);
        opt.QueueLimit = 0;
    });
});

var app = builder.Build();

app.UseAuthentication();
app.UseAuthorization();
app.UseRateLimiter();

app.MapGet("/health", () => Results.Ok(new { status = "UP" })).AllowAnonymous();

// Toutes les routes proxyées exigent un utilisateur authentifié (équivalent
// .anyExchange().authenticated() du SecurityConfig Spring Cloud Gateway),
// sauf /health déjà exclu ci-dessus.
app.MapReverseProxy()
    .RequireAuthorization("Authenticated")
    .RequireRateLimiting("edge");

app.Run();
