using OpenTelemetry.Exporter;
using OpenTelemetry.Metrics;
using OpenTelemetry.Resources;
using OpenTelemetry.Trace;
using Serilog;
using Serilog.Events;
using Serilog.Sinks.OpenTelemetry;

namespace WebAPI.Extensions;

public static class ObservabilityExtensions
{
    public static IServiceCollection AddCustomLogging(
        this IServiceCollection services,
        IConfiguration configuration,
        string serviceName)
    {
        ArgumentNullException.ThrowIfNull(services);
        ArgumentNullException.ThrowIfNull(configuration);
        var otelUrl = configuration.GetValue<string>("OpenTelemetry:OtlpEndpoint") ?? "http://localhost:4317";
        Log.Logger = new LoggerConfiguration()
            .ReadFrom
            .Configuration(configuration)
            .Enrich
            .FromLogContext()
            .Enrich
            .WithProcessId()
            .Enrich
            .WithThreadId()
            .WriteTo
            .Logger(
                lc => lc
                .Filter
                    .ByIncludingOnly(
                        le => le.Level >= LogEventLevel.Warning ||
                                le.Properties.ContainsKey("StatusCode") ||
                                le.MessageTemplate.Text.Contains("OpenTelemetry"))
                    .WriteTo
                    .OpenTelemetry(
                        options =>
                        {
                            options.Endpoint = otelUrl;
                            options.Protocol = OtlpProtocol.Grpc;
                            options.ResourceAttributes = new Dictionary<string, object>
                            {
                                ["service.name"] = "Anh Em Motor",
                                ["deployment.environment"] =
                                    configuration.GetValue<string>("ASPNETCORE_ENVIRONMENT") ?? "Production"
                            };
                        }))
            .WriteTo
            .Logger(
                lc => lc
                .Filter
                    .ByIncludingOnly(le => !le.Properties.ContainsKey("StatusCode"))
                    .WriteTo
                    .Console())
            .CreateLogger();
        return services;
    }

    public static IServiceCollection AddCustomOpenTelemetry(
        this IServiceCollection services,
        IConfiguration configuration,
        string serviceName,
        string? serviceVersion = null)
    {
        var otlpEndpoint = configuration.GetValue<string>("OpenTelemetry:OtlpEndpoint") ?? "http://localhost:4317";
        var resourceBuilder = ResourceBuilder.CreateDefault().AddService(serviceName, serviceVersion);
        services.AddOpenTelemetry()
            .WithTracing(
                tracerProviderBuilder =>
                {
                    tracerProviderBuilder
                    .AddSource(serviceName)
                        .SetResourceBuilder(resourceBuilder)
                        .AddAspNetCoreInstrumentation()
                        .AddHttpClientInstrumentation()
                        .AddOtlpExporter(
                            otlpOptions =>
                            {
                                otlpOptions.Endpoint = new Uri(otlpEndpoint);
                                otlpOptions.Protocol = OtlpExportProtocol.Grpc;
                            });
                })
            .WithMetrics(
                meterProviderBuilder =>
                {
                    meterProviderBuilder
                    .SetResourceBuilder(resourceBuilder)
                        .AddAspNetCoreInstrumentation()
                        .AddHttpClientInstrumentation()
                        .AddRuntimeInstrumentation()
                        .AddOtlpExporter(
                            (otlpOptions, metricReaderOptions) =>
                            {
                                otlpOptions.Endpoint = new Uri(otlpEndpoint);
                                otlpOptions.Protocol = OtlpExportProtocol.Grpc;
                                metricReaderOptions.PeriodicExportingMetricReaderOptions.ExportIntervalMilliseconds = 5000;
                            });
                });
        return services;
    }
}
