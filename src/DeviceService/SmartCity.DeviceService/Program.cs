using Microsoft.EntityFrameworkCore;
using SmartCity.DeviceService.Data;
using SmartCity.DeviceService.Endpoints;
using SmartCity.DeviceService.Services;
using SmartCity.Shared.Messaging;
using SmartCity.Shared.Security;

var builder = WebApplication.CreateBuilder(args);

// ----- Configuration -----
var connectionString = builder.Configuration.GetConnectionString("DeviceDb")
    ?? throw new InvalidOperationException("ConnectionStrings:DeviceDb is not configured");

var kafkaBootstrapServers = builder.Configuration["Kafka:BootstrapServers"]
    ?? throw new InvalidOperationException("Kafka:BootstrapServers is not configured");

// ----- Observability -----
builder.Services.AddOpenTelemetry()
    .ConfigureResource(r => r.AddService("device-service"))
    .WithTracing(t => t.AddAspNetCoreInstrumentation().AddHttpClientInstrumentation().AddOtlpExporter())
    .WithMetrics(m => m.AddAspNetCoreInstrumentation().AddOtlpExporter());

// ----- Data -----
builder.Services.AddDbContext<DeviceDbContext>(options => options.UseNpgsql(connectionString));

// ----- Messaging -----
builder.Services.AddSingleton(new KafkaProducerOptions { BootstrapServers = kafkaBootstrapServers });
builder.Services.AddSingleton<IEventProducer, KafkaEventProducer>();

// ----- Auth -----
builder.Services.AddKeycloakJwtAuthentication(builder.Configuration);

// ----- Business services -----
builder.Services.AddScoped<IDeviceService, SmartCity.DeviceService.Services.DeviceService>();

// ----- Problem details (équivalent de @RestControllerAdvice + ProblemDetail Java) -----
builder.Services.AddProblemDetails();
builder.Services.AddExceptionHandler<SmartCity.DeviceService.GlobalExceptionHandler>();

var app = builder.Build();

// ----- Migration au démarrage (équivalent Flyway) -----
DatabaseMigrator.Migrate(connectionString);

app.UseExceptionHandler();
app.UseAuthentication();
app.UseAuthorization();

app.MapGet("/health", () => Results.Ok(new { status = "UP" })).AllowAnonymous();
app.MapDeviceEndpoints();

app.Run();
