using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Infrastructure;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;
using Microsoft.Extensions.Hosting;
using NexusBridge.Core.Interfaces;
using NexusBridge.Infrastructure.Messaging.DeadLetter;
using NexusBridge.Infrastructure.Messaging.RabbitMq;
using NexusBridge.Infrastructure.Persistence.SqlServer;
using NexusBridge.IntegrationTests.Fakes;

namespace NexusBridge.IntegrationTests.Infrastructure;

/// <summary>
/// Boots the Gateway host in-memory for API tests. Every external dependency is swapped for an
/// in-memory or test double so the suite runs without any live infrastructure:
/// <list type="bullet">
/// <item>SQL Server → EF Core InMemory, a fresh database per factory instance.</item>
/// <item>RabbitMQ publishing → <see cref="RecordingEventPublisher"/>.</item>
/// <item>The RabbitMQ consumer and dead-letter handler are removed outright — both dial a live
/// broker from <c>ExecuteAsync</c>, and an unhandled exception there would take the whole test
/// host down. Quartz is removed too: its SimpleSchedule fires the first execution immediately on
/// scheduler start (not after the first interval), so ReconciliationJob would otherwise run inside
/// every test's short-lived host and hit the unfaked Mongo dependency. Background job execution is
/// out of scope for these API-level tests.</item>
/// <item>JWT bearer authentication → <see cref="TestAuthHandler"/>.</item>
/// </list>
/// </summary>
public class NexusBridgeApiFactory : WebApplicationFactory<Program>
{
    public RecordingEventPublisher EventPublisher { get; } = new();

    protected override void ConfigureWebHost(IWebHostBuilder builder)
    {
        builder.UseEnvironment("Testing");

        // Generated once per factory instance, not inside the options lambda below: EF Core
        // re-invokes that lambda on every scoped resolution (i.e. every HTTP request), so a
        // Guid.NewGuid() call inside it would hand each request a fresh, empty database.
        var databaseName = $"nexusbridge-tests-{Guid.NewGuid()}";

        builder.ConfigureServices(services =>
        {
            RemoveSqlServerProvider(services);
            services.AddDbContext<NexusBridgeDbContext>(options =>
                options.UseInMemoryDatabase(databaseName));

            RemoveHostedService<RabbitMqConsumer>(services);
            RemoveHostedService<DeadLetterHandler>(services);

            // Quartz's SimpleSchedule fires its first execution immediately on scheduler start, not
            // after the first interval — so ReconciliationJob (which queries the unfaked Mongo
            // dependency) would run inside every single test's short-lived host, racing its own
            // disposal and burning time on a connection attempt with nothing listening. Background
            // job execution is out of scope for API-level integration tests; strip it entirely.
            RemoveByAssemblyName(services, "Quartz");

            services.RemoveAll<IEventPublisher>();
            services.AddSingleton<IEventPublisher>(EventPublisher);

            services.AddAuthentication(TestAuthHandler.SchemeName)
                .AddScheme<AuthenticationSchemeOptions, TestAuthHandler>(TestAuthHandler.SchemeName, _ => { });

            services.Configure<AuthenticationOptions>(options =>
            {
                options.DefaultScheme = TestAuthHandler.SchemeName;
                options.DefaultAuthenticateScheme = TestAuthHandler.SchemeName;
                options.DefaultChallengeScheme = TestAuthHandler.SchemeName;
            });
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

    /// <summary>
    /// Modern EF Core's <c>AddDbContext</c> doesn't replace a prior registration when called twice
    /// for the same context — it registers ANOTHER <see cref="IDbContextOptionsConfiguration{TContext}"/>
    /// entry, and every registered entry gets applied when building the final
    /// <c>DbContextOptions&lt;TContext&gt;</c>. So without removing this, Program.cs's
    /// <c>UseSqlServer</c> configuration keeps applying alongside this factory's
    /// <c>UseInMemoryDatabase</c> one, and EF Core throws "Services for database providers X, Y have
    /// been registered" the moment both providers' extensions land on the same options object.
    /// </summary>
    private static void RemoveSqlServerProvider(IServiceCollection services)
    {
        services.RemoveAll<IDbContextOptionsConfiguration<NexusBridgeDbContext>>();
        services.RemoveAll<DbContextOptions<NexusBridgeDbContext>>();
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
