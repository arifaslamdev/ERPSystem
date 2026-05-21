using MediatR;
using Microsoft.Extensions.Logging;

// Request/response logging for debugging and audit
// Can be noisy in production - consider conditional enablement
namespace ERP.Application.Behaviors;

public class LoggingBehavior<TRequest, TResponse> : IPipelineBehavior<TRequest, TResponse>
    where TRequest : notnull
{
    private readonly ILogger<LoggingBehavior<TRequest, TResponse>> _logger;

    public LoggingBehavior(ILogger<LoggingBehavior<TRequest, TResponse>> logger)
    {
        _logger = logger;
    }

    public async Task<TResponse> Handle(
        TRequest request,
        RequestHandlerDelegate<TResponse> next,
        CancellationToken cancellationToken)
    {
        var requestName = typeof(TRequest).Name;

        // Log request start - useful for tracing
        _logger.LogDebug("Starting {RequestName}", requestName);

        try
        {
            var response = await next();

            // Log completion
            _logger.LogDebug("Completed {RequestName}", requestName);

            return response;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Failed {RequestName}", requestName);
            throw;
        }
    }
}