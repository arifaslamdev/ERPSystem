using System.Diagnostics;

// HTTP request/response logging for debugging
// Consider disabling in high-throughput scenarios - adds overhead
namespace ERP.API.Middleware;

public class RequestResponseLoggingMiddleware
{
    private const string CorrelationIdHeaderName = "X-Correlation-Id";

    // Paths to skip - health checks generate a lot of noise
    private static readonly HashSet<string> ExcludedPaths = new(StringComparer.OrdinalIgnoreCase)
    {
        "/health",
        "/healthz",
        "/alive"
    };

    // Headers to redact - security sensitive
    private static readonly HashSet<string> SensitiveHeaders = new(StringComparer.OrdinalIgnoreCase)
    {
        "Authorization",
        "Cookie",
        "X-Api-Key",
        "Proxy-Authorization"
    };

    private readonly RequestDelegate _next;
    private readonly ILogger<RequestResponseLoggingMiddleware> _logger;

    public RequestResponseLoggingMiddleware(RequestDelegate next, ILogger<RequestResponseLoggingMiddleware> logger)
    {
        _next = next;
        _logger = logger;
    }

    public async Task InvokeAsync(HttpContext httpContext)
    {
        ArgumentNullException.ThrowIfNull(httpContext);

        // Skip health checks - they're hit frequently and noise isn't useful
        if (IsHealthCheckEndpoint(httpContext.Request.Path))
        {
            await _next(httpContext);
            return;
        }

        // Get correlation ID from context or generate new one
        var correlationId = httpContext.Items[CorrelationIdHeaderName]?.ToString()
                            ?? httpContext.Request.Headers[CorrelationIdHeaderName].FirstOrDefault()
                            ?? Guid.NewGuid().ToString("D");

        var stopwatch = Stopwatch.StartNew();

        LogRequest(httpContext, correlationId);

        try
        {
            await _next(httpContext);
        }
        finally
        {
            stopwatch.Stop();
            LogResponse(httpContext, correlationId, stopwatch.Elapsed);
        }
    }

    private void LogRequest(HttpContext httpContext, string correlationId)
    {
        var request = httpContext.Request;
        var safeHeaders = GetSafeHeaders(request);

        // Log at Information level - useful for debugging but can be noisy
        _logger.LogInformation(
            "HTTP Request [{CorrelationId}]: {Method} {Scheme}://{Host}{Path}{QueryString} Headers: {Headers}",
            correlationId,
            request.Method,
            request.Scheme,
            request.Host,
            request.Path,
            request.QueryString,
            safeHeaders);
    }

    private void LogResponse(HttpContext httpContext, string correlationId, TimeSpan elapsed)
    {
        var statusCode = httpContext.Response.StatusCode;

        // Log level based on status code - easier to filter in ELK/Splunk
        var logLevel = statusCode >= 500 ? LogLevel.Error
            : statusCode >= 400 ? LogLevel.Warning
            : LogLevel.Information;

        _logger.Log(logLevel,
            "HTTP Response [{CorrelationId}]: {StatusCode} completed in {ElapsedMs:F2}ms",
            correlationId,
            statusCode,
            elapsed.TotalMilliseconds);
    }

    private static bool IsHealthCheckEndpoint(PathString path)
    {
        return ExcludedPaths.Contains(path.Value ?? string.Empty);
    }

    private static Dictionary<string, string> GetSafeHeaders(HttpRequest request)
    {
        var safeHeaders = new Dictionary<string, string>();

        foreach (var (key, value) in request.Headers)
        {
            // Redact sensitive headers
            if (!SensitiveHeaders.Contains(key))
            {
                safeHeaders[key] = value.ToString();
            }
            else
            {
                safeHeaders[key] = "[REDACTED]";
            }
        }

        return safeHeaders;
    }
}
