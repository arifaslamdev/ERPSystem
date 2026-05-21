using OpenTelemetry.Resources;
using OpenTelemetry.Trace;

namespace ERP.API.Extensions;

public static class OpenTelemetryExtensions
{
    public static IServiceCollection AddOpenTelemetryTracing(
        this IServiceCollection services,
        IConfiguration configuration)
    {
        var serviceName = configuration["ApplicationName"] ?? "ERP.System";
        var otlpEndpoint = configuration["OpenTelemetry:OtlpEndpoint"] ?? "http://localhost:4317";
        var enableConsoleExporter = configuration.GetValue<bool>("OpenTelemetry:ConsoleExporter", false);

        services.AddOpenTelemetry()
            .ConfigureResource(resource => resource
                .AddService(serviceName)
                .AddAttributes(new Dictionary<string, object>
                {
                    ["deployment.environment"] = configuration["ASPNETCORE_ENVIRONMENT"] ?? "Production",
                    ["service.version"] = "1.0.0"
                }))
            .WithTracing(tracing =>
            {
                // Always include these sources
                tracing
                    .AddSource(serviceName)
                    .AddSource("Microsoft.AspNetCore")
                    .AddSource("Microsoft.EntityFrameworkCore")
                    .AddSource("System.Net.Http");

                // Instrumentation
                tracing
                    .AddAspNetCoreInstrumentation(options =>
                    {
                        options.RecordException = true;
                        options.EnrichWithHttpRequest = (activity, request) =>
                        {
                            activity.SetTag("http.request.host", request.Host.ToString());
                            activity.SetTag("http.request.path", request.Path);
                        };
                    })
                    .AddHttpClientInstrumentation();

                // Console exporter for development
                if (enableConsoleExporter)
                {
                    tracing.AddConsoleExporter();
                }

                // OTLP exporter (for Jaeger, Zipkin, Grafana Tempo, etc.)
                if (!string.IsNullOrEmpty(otlpEndpoint) && Uri.TryCreate(otlpEndpoint, UriKind.Absolute, out _))
                {
                    tracing.AddOtlpExporter(otlp =>
                    {
                        otlp.Endpoint = new Uri(otlpEndpoint);
                        otlp.Protocol = OpenTelemetry.Exporter.OtlpExportProtocol.Grpc;
                    });
                }
            });

        return services;
    }

    public static IApplicationBuilder UseOpenTelemetryTracing(this IApplicationBuilder app)
    {
        return app;
    }
}