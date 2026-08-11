using Microsoft.Extensions.Logging;
using MongoDB.Driver;
using NexusBridge.Infrastructure.Persistence.Mongo;
using Quartz;

namespace NexusBridge.Infrastructure.Jobs;

/// <summary>
/// Periodically scans recent dead-lettered integrations and logs a reconciliation summary/alert.
/// </summary>
[DisallowConcurrentExecution]
public class ReconciliationJob : IJob
{
    private readonly IntegrationLogContext _logContext;
    private readonly ILogger<ReconciliationJob> _logger;

    public ReconciliationJob(IntegrationLogContext logContext, ILogger<ReconciliationJob> logger)
    {
        _logContext = logContext;
        _logger = logger;
    }

    public async Task Execute(IJobExecutionContext context)
    {
        var since = DateTimeOffset.UtcNow.AddMinutes(-15);

        var failures = await _logContext.Logs
            .Find(entry => !entry.Success && entry.TimestampUtc >= since)
            .ToListAsync(context.CancellationToken);

        if (failures.Count == 0)
        {
            _logger.LogInformation("Reconciliation: no failed integrations in the last 15 minutes");
            return;
        }

        _logger.LogWarning(
            "Reconciliation: {FailureCount} failed integration(s) in the last 15 minutes, most recent: {Detail}",
            failures.Count,
            failures[^1].Detail);
    }
}
