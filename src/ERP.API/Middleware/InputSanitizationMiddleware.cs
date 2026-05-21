using System.Text.RegularExpressions;

namespace ERP.API.Middleware;

public class InputSanitizationMiddleware
{
    private readonly RequestDelegate _next;
    private readonly ILogger<InputSanitizationMiddleware> _logger;

    private static readonly Regex DangerousPattern = new(
        @"(\b(SELECT|INSERT|UPDATE|DELETE|DROP|CREATE|ALTER|EXEC|EXECUTE|XP_|SP_|WAITFOR|BENCHMARK|SLEEP)\b|'|--|\/\*|\*\/|@@|0x[0-9a-fA-F]+)",
        RegexOptions.Compiled | RegexOptions.IgnoreCase,
        TimeSpan.FromMilliseconds(100));

    private static readonly HashSet<string> SafeHeaders = new(StringComparer.OrdinalIgnoreCase)
    {
        "Content-Type",
        "Accept",
        "Authorization",
        "User-Agent"
    };

    public InputSanitizationMiddleware(RequestDelegate next, ILogger<InputSanitizationMiddleware> logger)
    {
        _next = next;
        _logger = logger;
    }

    public async Task InvokeAsync(HttpContext context)
    {
        if (context.Request.Path.StartsWithSegments("/api"))
        {
            var clientIp = context.Connection.RemoteIpAddress?.ToString() ?? "unknown";

            if (!IsSafeHeader(context.Request.Headers.Keys))
            {
                foreach (var header in context.Request.Headers)
                {
                    if (ContainsDangerousInput(header.Value.ToString()))
                    {
                        _logger.LogWarning(
                            "Suspicious header detected from {Ip}: {Header}={Value}",
                            clientIp, header.Key, MaskSensitiveData(header.Value.ToString()));
                    }
                }
            }

            context.Items["ClientIp"] = clientIp;
            context.Items["UserAgent"] = context.Request.Headers.UserAgent.ToString();
        }

        await _next(context);
    }

    private static bool IsSafeHeader(IEnumerable<string> headers) =>
        headers.All(h => SafeHeaders.Contains(h));

    private static bool ContainsDangerousInput(string input)
    {
        try
        {
            return DangerousPattern.IsMatch(input);
        }
        catch (RegexMatchTimeoutException)
        {
            return false;
        }
    }

    private static string MaskSensitiveData(string value)
    {
        if (string.IsNullOrEmpty(value)) return string.Empty;
        if (value.Length <= 4) return "****";
        return value[..2] + new string('*', value.Length - 4) + value[^2..];
    }
}

public static class InputSanitizationMiddlewareExtensions
{
    public static IApplicationBuilder UseInputSanitization(this IApplicationBuilder builder)
    {
        return builder.UseMiddleware<InputSanitizationMiddleware>();
    }
}