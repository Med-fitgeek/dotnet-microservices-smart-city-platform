using Microsoft.EntityFrameworkCore;
using SmartCity.AlertService.Data;
using SmartCity.AlertService.Endpoints;
using SmartCity.AlertService.Messaging.Consumers;
using SmartCity.AlertService.Services;
using SmartCity.Shared.Messaging;
using SmartCity.Shared.Security;

var builder = WebApplication.CreateBuilder(args);

var connectionString = builder.Configuration.GetConnectionString("AlertDb")
    ?? throw new InvalidOperationException("ConnectionStrings:AlertDb is not configured");

var kafkaBootstrapServers = builder.Configuration["Kafka:BootstrapServers"]
    ?? throw new InvalidOperationException("Kafka:BootstrapServers is not configured");

builder.Services.AddOpenTelemetry()
    .ConfigureResource(r => r.AddService("alert-service"))
    .WithTracing(t => t.AddAspNetCoreInstrumentation().AddHttpClientInstrumentation().AddOtlpExporter())
    .WithMetrics(m => m.AddAspNetCoreInstrumentation().AddOtlpExporter());

builder.Services.AddDbContext<AlertDbContext>(options => options.UseNpgsql(connectionString));

builder.Services.AddSingleton(new KafkaProducerOptions { BootstrapServers = kafkaBootstrapServers });
builder.Services.AddSingleton<IEventProducer, KafkaEventProducer>();

builder.Services.AddSingleton(new KafkaConsumerOptions
{
    BootstrapServers = kafkaBootstrapServers,
    GroupId = "alert-group"
});
builder.Services.AddHostedService<SensorReadingConsumer>();

builder.Services.Configure<AlertThresholds>(builder.Configuration.GetSection("AlertThresholds"));

builder.Services.AddKeycloakJwtAuthentication(builder.Configuration);

builder.Services.AddScoped<IAlertService, SmartCity.AlertService.Services.AlertService>();

builder.Services.AddProblemDetails();
builder.Services.AddExceptionHandler<SmartCity.AlertService.GlobalExceptionHandler>();

var app = builder.Build();

DatabaseMigrator.Migrate(connectionString);

app.UseExceptionHandler();
app.UseAuthentication();
app.UseAuthorization();

app.MapGet("/health", () => Results.Ok(new { status = "UP" })).AllowAnonymous();
app.MapAlertEndpoints();

app.Run();
