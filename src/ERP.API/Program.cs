using ERP.API.Authorization;
using ERP.API.Extensions;
using ERP.API.Middleware;
using ERP.Infrastructure.Extensions;
using ERP.Infrastructure.Persistence;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.RateLimiting;
using Serilog;
using System.Threading.RateLimiting;
using OpenTelemetry.Resources;
using OpenTelemetry.Trace;

// ─────────────────────────────────────────────────────────────────────────────
// ERP System API — Application Entry Point
// ─────────────────────────────────────────────────────────────────────────────
// Configures and runs the ASP.NET Core web application using the minimal
// hosting pattern (.NET 6+). Follows Clean Architecture conventions where
// this outermost API layer depends on all other layers and modules.
// ─────────────────────────────────────────────────────────────────────────────

// ─── Npgsql Timestamp Compatibility ──────────────────────────────────────────
// Must be set BEFORE any Npgsql type mapping occurs. Npgsql 6+ defaults to
// mapping DateTime to PostgreSQL 'timestamp with time zone' which requires
// DateTimeKind.Utc. Enabling legacy behavior maps DateTime to
// 'timestamp without time zone' instead, eliminating the Kind restriction.
AppContext.SetSwitch("Npgsql.EnableLegacyTimestampBehavior", true);

var builder = WebApplication.CreateBuilder(args);

// ─── Infrastructure Services ─────────────────────────────────────────────────
// Registers database context, repositories, JWT authentication, domain event
// dispatcher, outbox processor, Serilog logging, and other cross-cutting concerns.
builder.Services.AddInfrastructure(builder.Configuration);
builder.Services.AddSerilogLogging(builder.Configuration);

// ─── OpenTelemetry Distributed Tracing ──────────────────────────────────────
// Enables tracing for ASP.NET Core, EF Core, HTTP client, and runtime metrics.
// Configure OpenTelemetry:OtlpEndpoint in appsettings.json for external collectors.
builder.Services.AddOpenTelemetryTracing(builder.Configuration);

// ─── Application Services ────────────────────────────────────────────────────
// Registers MediatR (from all module assemblies), FluentValidation, AutoMapper,
// pipeline behaviors (Validation, Logging, Performance), API versioning, and
// global action filters.
builder.Services.AddApplicationServices(builder.Configuration);

// ─── Swagger / OpenAPI Documentation ─────────────────────────────────────────
// Adds Swagger generation with JWT security definition, versioned API explorer,
// and XML comments. Only enabled in Development by default.
builder.Services.AddSwaggerDocumentation();

// ─── Health Checks ───────────────────────────────────────────────────────────
// Configures health checks for database connectivity and application liveness.
var connectionString = builder.Configuration.GetConnectionString("PostgreSQLConnection")
                       ?? builder.Configuration.GetConnectionString("DefaultConnection")
                       ?? throw new InvalidOperationException(
                           "No database connection string found in configuration.");

var databaseProvider = builder.Configuration.GetValue<string>("DatabaseProvider") ?? "PostgreSQL";

var healthChecksBuilder = builder.Services.AddHealthChecks();

// Always add PostgreSQL health check since this project uses PostgreSQL only
var pgConnString = builder.Configuration.GetConnectionString("PostgreSQLConnection") ?? connectionString;
healthChecksBuilder.AddNpgSql(pgConnString);

healthChecksBuilder.AddCheck("self", () =>
    Microsoft.Extensions.Diagnostics.HealthChecks.HealthCheckResult.Healthy(
        "ERP API is running."),
    tags: new[] { "live" });

// ─── CORS ────────────────────────────────────────────────────────────────────
var corsOrigins = builder.Configuration.GetSection("Cors:AllowedOrigins")
    .Get<string[]>() ?? Array.Empty<string>();

builder.Services.AddCors(options =>
{
    options.AddPolicy("ERPCorsPolicy", policy =>
    {
        if (corsOrigins.Length == 0)
        {
            // Development fallback — allow any origin when no origins configured.
            // Note: AllowAnyOrigin cannot be combined with AllowCredentials.
            policy.AllowAnyOrigin()
                  .AllowAnyHeader()
                  .AllowAnyMethod();
        }
        else
        {
            policy.WithOrigins(corsOrigins)
                  .AllowAnyHeader()
                  .AllowAnyMethod()
                  .AllowCredentials();
        }
    });
});

// ─── Additional Framework Services ───────────────────────────────────────────
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddHttpContextAccessor();

// ─── Authorization Policies ─────────────────────────────────────────────────────
builder.Services.AddAuthorization(options =>
{
    // Policy: FinanceRead - Can view finance data (Admin, Manager, Employee)
    options.AddPolicy("FinanceRead", policy =>
        policy.RequireRole("Admin", "Manager", "Employee"));

    // Policy: FinanceWrite - Can create/update/post finance records (Admin, Manager)
    options.AddPolicy("FinanceWrite", policy =>
        policy.RequireRole("Admin", "Manager"));

    // Policy: InventoryRead - Can view inventory data (Admin, Manager, Employee)
    options.AddPolicy("InventoryRead", policy =>
        policy.RequireRole("Admin", "Manager", "Employee"));

    // Policy: InventoryWrite - Can create/update inventory records (Admin, Manager)
    options.AddPolicy("InventoryWrite", policy =>
        policy.RequireRole("Admin", "Manager"));

    // Policy: HRRead - Can view HR data (Admin, Manager)
    options.AddPolicy("HRRead", policy =>
        policy.RequireRole("Admin", "Manager"));

    // Policy: HRWrite - Can create/update HR records (Admin, Manager)
    options.AddPolicy("HRWrite", policy =>
        policy.RequireRole("Admin", "Manager"));

    // Policy: Reports - Can view reports (Admin, Manager)
    options.AddPolicy("Reports", policy =>
        policy.RequireRole("Admin", "Manager"));

    // Permission-based authorization
    options.AddPolicy("Permission", policy =>
        policy.Requirements.Add(new PermissionRequirement(string.Empty)));
});

// ─── Authorization Handlers ────────────────────────────────────────────────────
builder.Services.AddScoped<IAuthorizationHandler, PermissionHandler>();
builder.Services.AddScoped<IClaimsTransformation, PermissionClaimsTransformation>();

// ─── Rate Limiting ─────────────────────────────────────────────────────────────
builder.Services.AddRateLimiter(options =>
{
    options.RejectionStatusCode = StatusCodes.Status429TooManyRequests;

    options.AddPolicy("SlidingWindow", context =>
        RateLimitPartition.GetSlidingWindowLimiter(
            partitionKey: context.User.Identity?.Name ?? context.Connection.Id ?? "anonymous",
            factory: _ => new SlidingWindowRateLimiterOptions
            {
                PermitLimit = 100,
                Window = TimeSpan.FromMinutes(1),
                SegmentsPerWindow = 6
            }));

    options.AddPolicy("FixedWindow", context =>
        RateLimitPartition.GetFixedWindowLimiter(
            partitionKey: context.User.Identity?.Name ?? context.Connection.Id ?? "anonymous",
            factory: _ => new FixedWindowRateLimiterOptions
            {
                PermitLimit = 50,
                Window = TimeSpan.FromSeconds(10)
            }));

    // Stricter limits for authentication endpoints
    options.AddPolicy("AuthLimiter", context =>
        RateLimitPartition.GetFixedWindowLimiter(
            partitionKey: context.Connection.RemoteIpAddress?.ToString() ?? "anonymous",
            factory: _ => new FixedWindowRateLimiterOptions
            {
                PermitLimit = 5,
                Window = TimeSpan.FromMinutes(1)
            }));
});

// ═════════════════════════════════════════════════════════════════════════════
// BUILD THE APPLICATION
// ═════════════════════════════════════════════════════════════════════════════
var app = builder.Build();

// ─── Middleware Pipeline (order matters!) ─────────────────────────────────────
// 1. Global exception handling — catches all unhandled exceptions first
app.UseMiddleware<GlobalExceptionHandlingMiddleware>();

// 2. Correlation ID — assigns/receives correlation ID for request tracing
app.UseMiddleware<CorrelationIdMiddleware>();

// 2a. Input sanitization — detect suspicious SQL-like patterns
app.UseInputSanitization();

// 3. Serilog request logging — structured HTTP request logging
app.UseSerilogRequestLogging(options =>
{
    options.MessageTemplate =
        "HTTP {RequestMethod} {RequestPath} responded {StatusCode} in {Elapsed:0.0000} ms";
    options.EnrichDiagnosticContext = (diagnosticContext, httpContext) =>
    {
        diagnosticContext.Set("RequestHost", httpContext.Request.Host.Value);
        diagnosticContext.Set("RequestScheme", httpContext.Request.Scheme);
        diagnosticContext.Set("CorrelationId",
            httpContext.Items["X-Correlation-Id"]?.ToString() ?? httpContext.TraceIdentifier);
    };
});

// 4. HTTPS redirection — enforce HTTPS in production
if (!app.Environment.IsDevelopment())
{
    app.UseHttpsRedirection();
    app.UseHsts();
}

// 5. CORS — apply the configured CORS policy
app.UseCors("ERPCorsPolicy");

// 6. Authentication — validate JWT tokens
app.UseAuthentication();

// 7. Rate limiting — prevent brute-force and DoS attacks
app.UseRateLimiter();

// 8. Authorization — enforce role/policy-based access
app.UseAuthorization();

// 9. Request/Response logging — log HTTP details (after auth to skip health checks)
app.UseMiddleware<RequestResponseLoggingMiddleware>();

// ─── Map Endpoints ───────────────────────────────────────────────────────────
app.MapControllers();

// Health check endpoint for orchestrators and monitoring
app.MapHealthChecks("/health/ready", new()
{
    Predicate = check => check.Tags.Contains("database"),
    ResponseWriter = async (context, report) =>
    {
        context.Response.ContentType = "application/json";
        var response = new
        {
            status = report.Status.ToString(),
            checks = report.Entries.Select(e => new
            {
                name = e.Key,
                status = e.Value.Status.ToString(),
                description = e.Value.Description,
                duration = e.Value.Duration.TotalMilliseconds
            }),
            totalDuration = report.TotalDuration.TotalMilliseconds
        };
        await context.Response.WriteAsync(System.Text.Json.JsonSerializer.Serialize(response));
    }
});

app.MapHealthChecks("/health/live", new()
{
    Predicate = check => check.Tags.Contains("live")
});

// ─── Swagger UI ──────────────────────────────────────────────────────────────
var enableSwagger = app.Environment.IsDevelopment()
    || builder.Configuration.GetValue<bool>("EnableSwagger");

if (enableSwagger)
{
    app.UseSwaggerDocumentation();
}

// ─── Database Initialization & Seeding ───────────────────────────────────────
// On startup, apply pending migrations and seed demo data.
// This is safe for production when using idempotent migrations.
if (app.Environment.IsDevelopment()
    || builder.Configuration.GetValue<bool>("RunMigrationsOnStartup"))
{
    await InitializeDatabaseAsync(app);
}

// ═════════════════════════════════════════════════════════════════════════════
// RUN THE APPLICATION
// ═════════════════════════════════════════════════════════════════════════════
app.Run();

// ─── Helper: Database Initialization ─────────────────────────────────────────
static async Task InitializeDatabaseAsync(WebApplication app)
{
    using var scope = app.Services.CreateScope();
    var initializer = scope.ServiceProvider.GetRequiredService<ErpDbContextInitializer>();
    var logger = scope.ServiceProvider.GetRequiredService<ILogger<Program>>();

    try
    {
        logger.LogInformation("Starting database initialization...");

        await initializer.EnsureDatabaseAsync();
        await initializer.SeedAsync();

        logger.LogInformation("Database initialization completed successfully.");
    }
    catch (Exception ex)
    {
        logger.LogError(ex,
            "An error occurred during database initialization. " +
            "The application will continue but some features may not work correctly.");

        // In development, re-throw to surface the error immediately
        if (app.Environment.IsDevelopment())
        {
            throw;
        }
    }
}

// ─── Make Program accessible for integration testing ─────────────────────────
public partial class Program;
