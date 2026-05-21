using MediatR;
using Microsoft.Extensions.Logging;

// Watches for slow requests and logs warning
// Threshold of 500ms is arbitrary - adjust based on production metrics
namespace ERP.Application.Behaviors;

public class PerformanceBehavior<TRequest, TResponse> : IPipelineBehavior<TRequest, TResponse>
    where TRequest : notnull
{
    private readonly ILogger<PerformanceBehavior<TRequest, TResponse>> _logger;

    public PerformanceBehavior(ILogger<PerformanceBehavior<TRequest, TResponse>> logger)
    {
        _logger = logger;
    }

    public async Task<TResponse> Handle(
        TRequest request,
        RequestHandlerDelegate<TResponse> next,
        CancellationToken cancellationToken)
    {
        var startTime = DateTime.UtcNow;

        var response = await next();

        var elapsed = DateTime.UtcNow - startTime;

        // Only log if over threshold - avoid log noise for fast requests
        // TODO: Could add metrics collection here for dashboards
        if (elapsed.TotalMilliseconds > 500)
        {
            var requestName = typeof(TRequest).Name;

            _logger.LogWarning(
                "Slow request: {RequestName} took {ElapsedMs}ms",
                requestName,
                elapsed.TotalMilliseconds);
        }

        return response;
    }
}