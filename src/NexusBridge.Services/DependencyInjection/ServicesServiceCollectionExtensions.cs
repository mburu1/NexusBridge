using Microsoft.Extensions.DependencyInjection;
using NexusBridge.Services.Adapters;
using NexusBridge.Services.Diagnostics;
using NexusBridge.Services.Transformation;

namespace NexusBridge.Services.DependencyInjection;

/// <summary>
/// Registers the protocol transformers and adapters that make up the multi-protocol adapter engine.
/// </summary>
public static class ServicesServiceCollectionExtensions
{
    public static IServiceCollection AddNexusBridgeServices(this IServiceCollection services)
    {
        services.AddSingleton<SoapToJsonTransformer>();
        services.AddSingleton<JsonToSoapTransformer>();
        services.AddSingleton<ITransformationDiagnosticsLogger, TransformationDiagnosticsLogger>();
        services.AddSingleton<IProtocolAdapter, SoapProtocolAdapter>();
        services.AddSingleton<IProtocolAdapter, RestProtocolAdapter>();

        return services;
    }
}
