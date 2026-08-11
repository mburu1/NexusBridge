using NexusBridge.Infrastructure.Diagnostics;
using Polly;
using Polly.CircuitBreaker;
using Polly.Retry;
using Polly.Timeout;

namespace NexusBridge.Infrastructure.Resilience;

/// <summary>
/// Central definitions for the Polly retry, circuit-breaker, and timeout policies used when calling
/// downstream integration targets.
/// </summary>
public static class ResiliencePolicies
{
    /// <summary>
    /// Retries transient failures with exponential backoff, trips a circuit breaker on sustained failure,
    /// and bounds the overall attempt with a timeout. Every retry/trip is reported via
    /// <paramref name="diagnostics"/> against the given <paramref name="operationName"/>.
    /// </summary>
    public static ResiliencePipeline CreateDownstreamCallPipeline(string operationName, IResilienceDiagnosticsLogger diagnostics) =>
        new ResiliencePipelineBuilder()
            .AddRetry(new RetryStrategyOptions
            {
                MaxRetryAttempts = 3,
                BackoffType = DelayBackoffType.Exponential,
                Delay = TimeSpan.FromMilliseconds(200),
                OnRetry = args =>
                {
                    diagnostics.RetryAttempted(operationName, args.AttemptNumber, args.RetryDelay, args.Outcome.Exception);
                    return ValueTask.CompletedTask;
                }
            })
            .AddCircuitBreaker(new CircuitBreakerStrategyOptions
            {
                FailureRatio = 0.5,
                SamplingDuration = TimeSpan.FromSeconds(30),
                MinimumThroughput = 10,
                BreakDuration = TimeSpan.FromSeconds(15),
                OnOpened = args =>
                {
                    diagnostics.CircuitBreakerOpened(operationName, args.BreakDuration);
                    return ValueTask.CompletedTask;
                }
            })
            .AddTimeout(new TimeoutStrategyOptions
            {
                Timeout = TimeSpan.FromSeconds(10)
            })
            .Build();
}
