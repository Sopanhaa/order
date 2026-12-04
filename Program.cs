using Microsoft.EntityFrameworkCore;
using OpenTelemetry.Logs;
using OpenTelemetry.Metrics;
using OpenTelemetry.Resources;
using OpenTelemetry.Trace;
using order.service.Data;
using order.service.Observability;
using order.service.Services;

var builder = WebApplication.CreateBuilder(args);

builder.Logging.Configure(options =>
{
    options.ActivityTrackingOptions =
        ActivityTrackingOptions.TraceId |
        ActivityTrackingOptions.SpanId |
        ActivityTrackingOptions.ParentId;
});

// Add services to the container.

var orderDbConnectionString = builder.Configuration.GetConnectionString("OrderDb");
if (string.IsNullOrWhiteSpace(orderDbConnectionString))
{
    throw new InvalidOperationException(
        "Connection string 'OrderDb' is missing. Configure it with user secrets or environment variables.");
}

var otlpEndpoint = builder.Configuration["OpenTelemetry:OtlpEndpoint"];

builder.Services.AddDbContext<OrderDbContext>(options =>
    options.UseNpgsql(orderDbConnectionString));

builder.Services.AddOpenTelemetry()
    .ConfigureResource(resource => resource.AddService(
        serviceName: OrderTelemetry.ServiceName,
        serviceVersion: OrderTelemetry.ServiceVersion,
        serviceInstanceId: OrderTelemetry.ServiceInstanceId))
    .WithTracing(tracing =>
    {
        tracing
            .AddAspNetCoreInstrumentation(options => options.RecordException = true)
            .AddEntityFrameworkCoreInstrumentation()
            .AddSource(OrderTelemetry.Source.Name);

        if (builder.Environment.IsDevelopment())
        {
            tracing.AddConsoleExporter();
        }

        if (!string.IsNullOrWhiteSpace(otlpEndpoint))
        {
            tracing.AddOtlpExporter(options => options.Endpoint = new Uri(otlpEndpoint));
        }
    })
    .WithMetrics(metrics =>
    {
        metrics
            .AddAspNetCoreInstrumentation()
            .AddMeter(OrderTelemetry.MeterSource.Name);

        if (builder.Environment.IsDevelopment())
        {
            metrics.AddConsoleExporter();
        }

        if (!string.IsNullOrWhiteSpace(otlpEndpoint))
        {
            metrics.AddOtlpExporter((exporterOptions, readerOptions) =>
            {
                exporterOptions.Endpoint = new Uri(otlpEndpoint);

                if (builder.Environment.IsDevelopment())
                {
                    readerOptions.PeriodicExportingMetricReaderOptions
                        .ExportIntervalMilliseconds = 5000;
                }
            });
        }
    })
    .WithLogging(
        logging =>
        {
            if (!string.IsNullOrWhiteSpace(otlpEndpoint))
            {
                logging.AddOtlpExporter(options => options.Endpoint = new Uri(otlpEndpoint));
            }
        },
        loggingOptions =>
        {
            loggingOptions.IncludeScopes = true;
            loggingOptions.IncludeFormattedMessage = true;
            loggingOptions.ParseStateValues = true;
        });

builder.Services.AddScoped<OrderService>();
builder.Services.AddProblemDetails();
builder.Services.AddExceptionHandler<GlobalExceptionHandler>();

builder.Services.AddControllers();

var app = builder.Build();

// Configure the HTTP request pipeline.

app.UseRouting();

app.UseMiddleware<RequestMetricsMiddleware>();

app.UseExceptionHandler();

app.UseHttpsRedirection();

app.UseAuthorization();

app.MapControllers();

app.Run();
