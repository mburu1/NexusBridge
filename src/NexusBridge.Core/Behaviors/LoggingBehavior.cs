using System.Diagnostics;
using MediatR;
using NexusBridge.Core.Diagnostics;

namespace NexusBridge.Core.Behaviors;

/// <summary>
/// Cross-cutting MediatR pipeline behavior that times and logs every command/query dispatch via
/// <see cref="ICqrsDiagnosticsLogger"/>.
/// </summary>
public class LoggingBehavior<TRequest, TResponse> : IPipelineBehavior<TRequest, TResponse>
    where TRequest : notnull
{
    private readonly ICqrsDiagnosticsLogger _diagnostics;

    public LoggingBehavior(ICqrsDiagnosticsLogger diagnostics)
    {
        _diagnostics = diagnostics;
    }

    public async Task<TResponse> Handle(TRequest request, RequestHandlerDelegate<TResponse> next, CancellationToken cancellationToken)
    {
        var requestName = typeof(TRequest).Name;
        var stopwatch = Stopwatch.StartNew();

        try
        {
            var response = await next(cancellationToken);
            _diagnostics.RequestHandled(requestName, stopwatch.Elapsed);
            return response;
        }
        catch (Exception ex)
        {
            _diagnostics.RequestFailed(requestName, stopwatch.Elapsed, ex);
            throw;
        }
    }
}
