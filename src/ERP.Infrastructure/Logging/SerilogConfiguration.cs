using Serilog;
using Serilog.Events;
using Serilog.Formatting.Compact;

namespace ERP.Infrastructure.Logging;
public static class SerilogConfiguration
{
    /// The name of the application, used in log output and file naming.
    /// </param>
    /// The hosting environment name (e.g., "Development", "Production").
    /// </param>
    /// Optional override for the log file path. Defaults to
    /// <c>logs/{applicationName}-.log</c> with rolling date suffix.
    /// </param>
    /// Optional override for the minimum log level. Defaults to
    /// <see cref="LogEventLevel.Information"/> in production,
    /// <see cref="LogEventLevel.Debug"/> otherwise.
    /// </param>
    public static ILogger Configure(
        string applicationName = "ERP.System",
        string environmentName = "Production",
        string? logFilePath = null,
        LogEventLevel? minimumLogLevel = null)
    {
        var isDevelopment = string.Equals(
            environmentName, "Development", StringComparison.OrdinalIgnoreCase);

        var level = minimumLogLevel
            ?? (isDevelopment ? LogEventLevel.Debug : LogEventLevel.Information);

        var logPath = logFilePath ?? $"logs/{applicationName}-.log";

        var loggerConfiguration = new LoggerConfiguration()
            .MinimumLevel.Is(level)
            .MinimumLevel.Override("Microsoft", LogEventLevel.Warning)
            .MinimumLevel.Override("Microsoft.EntityFrameworkCore", LogEventLevel.Warning)
            .MinimumLevel.Override("System", LogEventLevel.Warning)
            .Enrich.FromLogContext()
            .Enrich.WithCorrelationId()
            .Enrich.WithMachineName()
            .Enrich.WithProperty("Application", applicationName)
            .Enrich.WithProperty("Environment", environmentName);

        // Console sink — always enabled
        var consoleTemplate =
            "[{Timestamp:yyyy-MM-dd HH:mm:ss.fff zzz}] " +
            "[{Level:u3}] " +
            "[CorrelationId:{CorrelationId}] " +
            "[{SourceContext}] " +
            "{Message:lj}{NewLine}{Exception}";

        loggerConfiguration.WriteTo.Console(
            outputTemplate: consoleTemplate,
            restrictedToMinimumLevel: level);

        // File sink — rolling log files with date suffix
        loggerConfiguration.WriteTo.File(
            path: logPath,
            outputTemplate: consoleTemplate,
            rollingInterval: RollingInterval.Day,
            restrictedToMinimumLevel: level,
            retainedFileCountLimit: 30,
            buffered: true,
            flushToDiskInterval: TimeSpan.FromSeconds(5));

        // Compact JSON file sink for production log aggregation
        if (!isDevelopment)
        {
            loggerConfiguration.WriteTo.File(
                new CompactJsonFormatter(),
                path: $"logs/{applicationName}-json-.log",
                rollingInterval: RollingInterval.Day,
                restrictedToMinimumLevel: LogEventLevel.Information,
                retainedFileCountLimit: 30,
                buffered: true,
                flushToDiskInterval: TimeSpan.FromSeconds(5));
        }

        return loggerConfiguration.CreateLogger();
    }
}
