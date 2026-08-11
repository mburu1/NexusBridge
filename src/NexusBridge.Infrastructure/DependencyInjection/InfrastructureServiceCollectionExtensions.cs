using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using MongoDB.Driver;
using NexusBridge.Core.Interfaces;
using NexusBridge.Infrastructure.Diagnostics;
using NexusBridge.Infrastructure.ExternalClients.Soap;
using NexusBridge.Infrastructure.Jobs;
using NexusBridge.Infrastructure.Messaging.DeadLetter;
using NexusBridge.Infrastructure.Messaging.RabbitMq;
using NexusBridge.Infrastructure.Persistence.Mongo;
using NexusBridge.Infrastructure.Persistence.SqlServer;
using Quartz;

namespace NexusBridge.Infrastructure.DependencyInjection;

/// <summary>
/// Registers every Infrastructure-provided implementation: SQL Server persistence, MongoDB logging,
/// RabbitMQ messaging (including the dead-letter consumer), and the Quartz.NET reconciliation job.
/// </summary>
public static class InfrastructureServiceCollectionExtensions
{
    public static IServiceCollection AddNexusBridgeInfrastructure(this IServiceCollection services, IConfiguration configuration)
    {
        services.AddDbContext<NexusBridgeDbContext>(options =>
            options.UseSqlServer(configuration.GetConnectionString("SqlServer")));
        services.AddScoped<IIntegrationRepository, IntegrationRepository>();

        var mongoConnectionString = configuration.GetConnectionString("Mongo")
            ?? "mongodb://localhost:27017/nexusbridge_logs";
        var mongoUrl = MongoUrl.Create(mongoConnectionString);

        services.AddSingleton<IMongoClient>(_ => new MongoClient(mongoUrl));
        services.AddScoped(sp => new IntegrationLogContext(sp.GetRequiredService<IMongoClient>().GetDatabase(mongoUrl.DatabaseName)));
        services.AddScoped<IIntegrationLogWriter, MongoIntegrationLogWriter>();

        services.Configure<RabbitMqOptions>(configuration.GetSection(RabbitMqOptions.SectionName));
        services.AddSingleton<RabbitMqConnectionProvider>();
        services.AddSingleton<IEventPublisher, RabbitMqPublisher>();
        services.AddHostedService<RabbitMqConsumer>();
        services.AddHostedService<DeadLetterHandler>();

        services.AddSingleton<IResilienceDiagnosticsLogger, ResilienceDiagnosticsLogger>();
        services.AddSingleton<LegacySoapClient>();

        services.AddQuartz(quartz =>
        {
            var jobKey = new JobKey(nameof(ReconciliationJob));
            quartz.AddJob<ReconciliationJob>(options => options.WithIdentity(jobKey));
            quartz.AddTrigger(trigger => trigger
                .ForJob(jobKey)
                .WithIdentity($"{nameof(ReconciliationJob)}-trigger")
                .WithSimpleSchedule(schedule => schedule.WithIntervalInMinutes(5).RepeatForever()));
        });
        services.AddQuartzHostedService(options => options.WaitForJobsToComplete = true);

        return services;
    }
}
