using Microsoft.EntityFrameworkCore;
using SmartCity.MonitoringService.Data;
using SmartCity.MonitoringService.Endpoints;
using SmartCity.MonitoringService.Messaging.Consumers;
using SmartCity.MonitoringService.Services;
using SmartCity.Shared.Messaging;
using SmartCity.Shared.Security;

var builder = WebApplication.CreateBuilder(args);

var connectionString = builder.Configuration.GetConnectionString("MonitoringDb")
    ?? throw new InvalidOperationException("ConnectionStrings:MonitoringDb is not configured");

var kafkaBootstrapServers = builder.Configuration["Kafka:BootstrapServers"]
    ?? throw new InvalidOperationException("Kafka:BootstrapServers is not configured");

builder.Services.AddOpenTelemetry()
    .ConfigureResource(r => r.AddService("monitoring-service"))
    .WithTracing(t => t.AddAspNetCoreInstrumentation().AddHttpClientInstrumentation().AddOtlpExporter())
    .WithMetrics(m => m.AddAspNetCoreInstrumentation().AddOtlpExporter());

builder.Services.AddDbContext<MonitoringDbContext>(options => options.UseNpgsql(connectionString));

builder.Services.AddSingleton(new KafkaConsumerOptions
{
    BootstrapServers = kafkaBootstrapServers,
    GroupId = "monitoring-group"
});
builder.Services.AddHostedService<DeviceCreatedConsumer>();
builder.Services.AddHostedService<SensorReadingConsumer>();

builder.Services.AddKeycloakJwtAuthentication(builder.Configuration);

builder.Services.AddScoped<IMonitoredDeviceService, MonitoredDeviceService>();
builder.Services.AddScoped<ISensorReadingService, SensorReadingService>();

builder.Services.AddProblemDetails();
builder.Services.AddExceptionHandler<SmartCity.MonitoringService.GlobalExceptionHandler>();

var app = builder.Build();

DatabaseMigrator.Migrate(connectionString);

app.UseExceptionHandler();
app.UseAuthentication();
app.UseAuthorization();

app.MapGet("/health", () => Results.Ok(new { status = "UP" })).AllowAnonymous();
app.MapMonitoredDeviceEndpoints();
app.MapSensorReadingEndpoints();

app.Run();
