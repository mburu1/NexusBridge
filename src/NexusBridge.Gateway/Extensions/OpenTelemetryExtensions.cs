using OpenTelemetry.Resources;
using OpenTelemetry.Trace;

namespace NexusBridge.Gateway.Extensions;

/// <summary>
/// Wires OpenTelemetry tracing for the inbound request pipeline and outbound HTTP calls, exported over OTLP.
/// </summary>
public static class OpenTelemetryExtensions
{
    private const string ServiceName = "NexusBridge.Gateway";

    public static IServiceCollection AddNexusBridgeOpenTelemetry(this IServiceCollection services, IConfiguration configuration)
    {
        services.AddOpenTelemetry()
            .ConfigureResource(resource => resource.AddService(
                serviceName: ServiceName,
                serviceVersion: typeof(OpenTelemetryExtensions).Assembly.GetName().Version?.ToString()))
            .WithTracing(tracing => tracing
                .AddAspNetCoreInstrumentation()
                .AddHttpClientInstrumentation()
                .AddOtlpExporter());

        return services;
    }
}
