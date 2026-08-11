using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using NexusBridge.Infrastructure.Messaging.DeadLetter;
using NexusBridge.Infrastructure.Messaging.RabbitMq;

namespace NexusBridge.PerformanceTests.Infrastructure;

/// <summary>
/// Boots the Gateway host in-memory for load-testing its unauthenticated <c>/health</c> endpoint,
/// which touches no database, message broker, or background job — so the only surgery needed here
/// is removing the RabbitMQ consumer, dead-letter handler, and Quartz's hosted service, each of
/// which would otherwise dial a live dependency from <c>ExecuteAsync</c> shortly after the host
/// starts and take it down. See <c>NexusBridge.IntegrationTests.Infrastructure.NexusBridgeApiFactory</c>
/// for the fuller test host used for authenticated, database-backed endpoints.
/// </summary>
public class PerformanceTestApiFactory : WebApplicationFactory<Program>
{
    protected override void ConfigureWebHost(IWebHostBuilder builder)
    {
        builder.UseEnvironment("Testing");

        builder.ConfigureServices(services =>
        {
            RemoveHostedService<RabbitMqConsumer>(services);
            RemoveHostedService<DeadLetterHandler>(services);
            RemoveByAssemblyName(services, "Quartz");
        });
    }

    private static void RemoveHostedService<TImplementation>(IServiceCollection services)
        where TImplementation : class
    {
        var descriptors = services
            .Where(d => d.ServiceType == typeof(IHostedService) && d.ImplementationType == typeof(TImplementation))
            .ToList();

        foreach (var descriptor in descriptors)
        {
            services.Remove(descriptor);
        }
    }

    private static void RemoveByAssemblyName(IServiceCollection services, string assemblyNameContains)
    {
        var descriptors = services
            .Where(d =>
                (d.ServiceType.Assembly.GetName().Name?.Contains(assemblyNameContains, StringComparison.OrdinalIgnoreCase) ?? false) ||
                (d.ImplementationType?.Assembly.GetName().Name?.Contains(assemblyNameContains, StringComparison.OrdinalIgnoreCase) ?? false))
            .ToList();

        foreach (var descriptor in descriptors)
        {
            services.Remove(descriptor);
        }
    }
}
