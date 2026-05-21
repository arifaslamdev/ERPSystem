namespace ERP.API.Middleware;

// Correlation ID for request tracing across services
// WIP: May want to use Activity for distributed tracing instead of manual correlation
public class CorrelationIdMiddleware
{
    private const string CorrelationIdHeaderName = "X-Correlation-Id";
    private readonly RequestDelegate _next;
    private readonly ILogger<CorrelationIdMiddleware> _logger;

    public CorrelationIdMiddleware(RequestDelegate next, ILogger<CorrelationIdMiddleware> logger)
    {
        _next = next;
        _logger = logger;
    }

    public async Task InvokeAsync(HttpContext httpContext)
    {
        ArgumentNullException.ThrowIfNull(httpContext);

        var correlationId = GetOrGenerateCorrelationId(httpContext);

        // Store in HttpContext.Items for downstream middleware access
        httpContext.Items[CorrelationIdHeaderName] = correlationId;

        // Set on the AsyncLocal holder for access outside HttpContext (e.g., services)
        CorrelationIdHolder.Current = correlationId;

        // Add to response headers so clients can reference the correlation ID
        httpContext.Response.OnStarting(() =>
        {
            if (!httpContext.Response.Headers.ContainsKey(CorrelationIdHeaderName))
            {
                httpContext.Response.Headers.Append(CorrelationIdHeaderName, correlationId);
            }

            return Task.CompletedTask;
        });

        // Add correlation ID to the logging scope for structured log enrichment
        using (_logger.BeginScope(new Dictionary<string, object>
               {
                   ["CorrelationId"] = correlationId
               }))
        {
            _logger.LogDebug(
                "Correlation ID {CorrelationId} assigned for {Method} {Path}",
                correlationId,
                httpContext.Request.Method,
                httpContext.Request.Path);

            await _next(httpContext);
        }
    }

    private static string GetOrGenerateCorrelationId(HttpContext httpContext)
    {
        // Accept correlation ID from client if provided - allows tracing across services
        if (httpContext.Request.Headers.TryGetValue(CorrelationIdHeaderName, out var headerValue)
            && !string.IsNullOrWhiteSpace(headerValue))
        {
            return headerValue.ToString();
        }

        // Generate new one - format "D" is more readable than default
        return Guid.NewGuid().ToString("D");
    }
}

// Static holder for correlation ID - accessible anywhere in the call stack
// TODO: Consider using AsyncLocal in a more structured way with TraceContext
public static class CorrelationIdHolder
{
    private static readonly AsyncLocal<string?> AsyncLocal = new();

    public static string? Current
    {
        get => AsyncLocal.Value;
        set => AsyncLocal.Value = value;
    }
}
