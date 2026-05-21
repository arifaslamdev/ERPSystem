using Microsoft.Extensions.Logging;
using Polly;
using Polly.Retry;

namespace ERP.Infrastructure.Resilience;

public static class ResiliencePolicies
{
    public static AsyncRetryPolicy CreateRetryPolicy(ILogger? logger = null)
    {
        return Policy
            .Handle<Exception>()
            .WaitAndRetryAsync(
                retryCount: 3,
                sleepDurationProvider: attempt => TimeSpan.FromMilliseconds(100 * Math.Pow(2, attempt)),
                onRetry: (exception, timeSpan, retryCount, context) =>
                {
                    logger?.LogWarning(
                        exception,
                        "Retry {RetryCount} after {Delay}ms due to: {Message}",
                        retryCount,
                        timeSpan.TotalMilliseconds,
                        exception.Message);
                });
    }

    public static AsyncRetryPolicy<T> CreateRetryPolicy<T>(ILogger? logger = null)
    {
        return Policy<T>
            .Handle<Exception>()
            .WaitAndRetryAsync(
                retryCount: 3,
                sleepDurationProvider: attempt => TimeSpan.FromMilliseconds(100 * Math.Pow(2, attempt)),
                onRetry: (outcome, timeSpan, retryCount, context) =>
                {
                    logger?.LogWarning(
                        outcome.Exception,
                        "Retry {RetryCount} after {Delay}ms",
                        retryCount,
                        timeSpan.TotalMilliseconds);
                });
    }

    public static AsyncRetryPolicy CreateDatabaseRetryPolicy(ILogger? logger = null)
    {
        return Policy
            .Handle<Exception>()
            .WaitAndRetryAsync(
                retryCount: 5,
                sleepDurationProvider: attempt => TimeSpan.FromMilliseconds(200 * Math.Pow(2, attempt)),
                onRetry: (exception, timeSpan, retryCount, context) =>
                {
                    logger?.LogError(
                        exception,
                        "Database retry {RetryCount} after {Delay}ms: {Message}",
                        retryCount,
                        timeSpan.TotalMilliseconds,
                        exception.Message);
                });
    }

    public static AsyncRetryPolicy CreateHttpRetryPolicy(ILogger? logger = null)
    {
        return Policy
            .Handle<HttpRequestException>()
            .Or<Exception>()
            .WaitAndRetryAsync(
                retryCount: 3,
                sleepDurationProvider: attempt => TimeSpan.FromSeconds(Math.Pow(2, attempt)),
                onRetry: (exception, timeSpan, retryCount, context) =>
                {
                    logger?.LogWarning(
                        exception,
                        "HTTP retry {RetryCount} after {Delay}s",
                        retryCount,
                        timeSpan.TotalSeconds);
                });
    }
}