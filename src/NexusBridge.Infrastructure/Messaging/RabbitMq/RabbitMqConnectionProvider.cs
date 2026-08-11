using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using RabbitMQ.Client;
using RabbitMQ.Client.Exceptions;

namespace NexusBridge.Infrastructure.Messaging.RabbitMq;

/// <summary>
/// Lazily creates and caches a single RabbitMQ connection for the lifetime of the application, and
/// declares the integration event topology (exchanges, queues, dead-lettering) exactly once.
/// </summary>
public class RabbitMqConnectionProvider : IAsyncDisposable
{
    private readonly RabbitMqOptions _options;
    private readonly SemaphoreSlim _connectionLock = new(1, 1);
    private readonly SemaphoreSlim _topologyLock = new(1, 1);
    private IConnection? _connection;
    private bool _topologyDeclared;

    public RabbitMqConnectionProvider(IOptions<RabbitMqOptions> options)
    {
        _options = options.Value;
    }

    public async Task<IConnection> GetConnectionAsync(CancellationToken cancellationToken)
    {
        if (_connection is { IsOpen: true })
        {
            return _connection;
        }

        await _connectionLock.WaitAsync(cancellationToken);
        try
        {
            if (_connection is { IsOpen: true })
            {
                return _connection;
            }

            var factory = new ConnectionFactory
            {
                HostName = _options.HostName,
                Port = _options.Port,
                UserName = _options.UserName,
                Password = _options.Password
            };

            _connection = await factory.CreateConnectionAsync(cancellationToken);
            return _connection;
        }
        finally
        {
            SafeRelease(_connectionLock);
        }
    }

    /// <summary>
    /// Declares the exchanges, queues, and dead-letter bindings on first call; a no-op afterward.
    /// Safe to call from the publisher and every consumer without re-declaring topology per message.
    /// </summary>
    public async Task EnsureTopologyDeclaredAsync(CancellationToken cancellationToken)
    {
        if (_topologyDeclared)
        {
            return;
        }

        await _topologyLock.WaitAsync(cancellationToken);
        try
        {
            if (_topologyDeclared)
            {
                return;
            }

            var connection = await GetConnectionAsync(cancellationToken);
            await using var channel = await connection.CreateChannelAsync(cancellationToken: cancellationToken);
            await RabbitMqTopology.DeclareAsync(channel, _options, cancellationToken);

            _topologyDeclared = true;
        }
        finally
        {
            SafeRelease(_topologyLock);
        }
    }

    /// <summary>
    /// A shutdown-triggered <see cref="DisposeAsync"/> can dispose the semaphore while
    /// <see cref="WaitUntilReadyAsync"/> is still unwinding a connection attempt that started before
    /// shutdown began (the host's shutdown timeout doesn't wait for a full retry cycle, which can run
    /// up to 30s). At that point the app is already tearing down, so a disposed semaphore here is an
    /// expected race, not a bug — nothing is left waiting on it that this would leave stuck.
    /// </summary>
    private static void SafeRelease(SemaphoreSlim semaphore)
    {
        try
        {
            semaphore.Release();
        }
        catch (ObjectDisposedException)
        {
        }
    }

    /// <summary>
    /// Declares the topology, retrying with capped exponential backoff on <see cref="BrokerUnreachableException"/>
    /// instead of throwing. For background workers (the consumer, the dead-letter handler) that start
    /// before the broker is necessarily up — a single failed connection attempt here must not take
    /// the whole host down (the default <c>BackgroundService</c> exception behavior is exactly that).
    /// <see cref="EnsureTopologyDeclaredAsync"/> remains the fail-fast, single-attempt path used by
    /// <see cref="RabbitMqPublisher"/>, where an HTTP request should error quickly rather than hang.
    /// </summary>
    public async Task WaitUntilReadyAsync(ILogger logger, CancellationToken cancellationToken)
    {
        var delay = TimeSpan.FromSeconds(2);
        var maxDelay = TimeSpan.FromSeconds(30);

        while (true)
        {
            try
            {
                await EnsureTopologyDeclaredAsync(cancellationToken);
                return;
            }
            catch (BrokerUnreachableException ex)
            {
                logger.LogWarning(ex, "RabbitMQ is unreachable; retrying in {Delay}", delay);
                await Task.Delay(delay, cancellationToken);
                delay = TimeSpan.FromSeconds(Math.Min(delay.TotalSeconds * 2, maxDelay.TotalSeconds));
            }
            catch (ObjectDisposedException ex)
            {
                // The host is shutting down and disposed this provider out from under a retry that was
                // already in flight. Returning normally here would wrongly tell the caller topology is
                // ready; throwing the same cooperative-cancellation signal the host already expects
                // from a BackgroundService during shutdown is the honest outcome, not an unhandled error.
                throw new OperationCanceledException("RabbitMqConnectionProvider was disposed during shutdown.", ex, cancellationToken);
            }
        }
    }

    public async ValueTask DisposeAsync()
    {
        if (_connection is not null)
        {
            await _connection.CloseAsync();
            _connection.Dispose();
        }

        _connectionLock.Dispose();
        _topologyLock.Dispose();
    }
}
