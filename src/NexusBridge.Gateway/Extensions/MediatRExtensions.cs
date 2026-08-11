using NexusBridge.Core.Behaviors;
using NexusBridge.Core.CQRS;
using NexusBridge.Core.Diagnostics;

namespace NexusBridge.Gateway.Extensions;

/// <summary>
/// Registers MediatR, scans NexusBridge.Core for CQRS command/query handlers, and wires the
/// cross-cutting logging pipeline behavior.
/// </summary>
public static class MediatRExtensions
{
    public static IServiceCollection AddNexusBridgeMediatR(this IServiceCollection services)
    {
        services.AddSingleton<ICqrsDiagnosticsLogger, CqrsDiagnosticsLogger>();

        services.AddMediatR(cfg =>
        {
            cfg.RegisterServicesFromAssembly(typeof(ICommand).Assembly);
            cfg.AddOpenBehavior(typeof(LoggingBehavior<,>));
        });

        return services;
    }
}
