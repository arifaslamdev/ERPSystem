using ERP.Application.Interfaces;
using ERP.Domain.Interfaces;
using ERP.Domain.Services;
using ERP.Infrastructure.Persistence;
using ERP.Infrastructure.Repositories;
using ERP.Infrastructure.Security;
using ERP.Infrastructure.Services;
using Finance.Domain.Entities;
using Finance.Infrastructure.Repositories;
using HR.Domain.Entities;
using HR.Domain.Interfaces;
using HR.Infrastructure.Repositories;
using Inventory.Domain.Entities;
using Inventory.Domain.Interfaces;
using Inventory.Infrastructure.Repositories;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using Microsoft.IdentityModel.Tokens;
using Serilog;
using Serilog.Extensions.Hosting;
using StackExchange.Redis;
using System.Text;

namespace ERP.Infrastructure.Extensions;
public static class ServiceCollectionExtensions
{
    public static IServiceCollection AddInfrastructure(
        this IServiceCollection services,
        IConfiguration configuration)
    {
        ArgumentNullException.ThrowIfNull(services);
        ArgumentNullException.ThrowIfNull(configuration);

        // ─── Npgsql Legacy Timestamp Behavior ──────────────────────────────────
        // Npgsql 6+ maps DateTime to PostgreSQL 'timestamp with time zone' by default,
        // which requires DateTimeKind.Utc. Enabling legacy behavior maps DateTime to
        // 'timestamp without time zone' instead, avoiding the Kind requirement.
        // This is the recommended approach for applications that use DateTime without
        // explicit Kind (e.g., new DateTime(2024, 1, 1) creates Kind=Unspecified).
        AppContext.SetSwitch("Npgsql.EnableLegacyTimestampBehavior", true);

        // ─── Database Context ─────────────────────────────────────────────────
        services.AddDbContext<ErpDbContext>(options =>
        {
            var provider = configuration.GetValue<string>("DatabaseProvider") ?? "PostgreSQL";

            var connectionString = configuration.GetConnectionString("PostgreSQLConnection")
                ?? configuration.GetConnectionString("DefaultConnection")
                ?? throw new InvalidOperationException(
                    "PostgreSQL connection string not found in configuration. " +
                    "Expected 'PostgreSQLConnection' or 'DefaultConnection' connection string.");

            options.UseNpgsql(connectionString, npgsqlOptions =>
            {
                npgsqlOptions.MigrationsAssembly(typeof(ErpDbContext).Assembly.FullName);
                npgsqlOptions.EnableRetryOnFailure(
                    maxRetryCount: 3,
                    maxRetryDelay: TimeSpan.FromSeconds(10),
                    errorCodesToAdd: null);
            });

            // Enable sensitive data logging in development only
            var environment = configuration["ASPNETCORE_ENVIRONMENT"] ?? "Production";
            if (string.Equals(environment, "Development", StringComparison.OrdinalIgnoreCase))
            {
                options.EnableSensitiveDataLogging();
                options.EnableDetailedErrors();
            }
        });

        // ─── DbContext Base Registration ───────────────────────────────────────
        // Module repositories depend on the abstract DbContext in their constructors
        // (to avoid circular references with ERP.Infrastructure). Register the base
        // DbContext so the DI container can resolve it to the concrete ErpDbContext.
        services.AddScoped<DbContext>(sp => sp.GetRequiredService<ErpDbContext>());

        // ─── Repositories (Core) ──────────────────────────────────────────────
        services.AddScoped<IUnitOfWork, UnitOfWork>();
        services.AddScoped<IOutboxMessageRepository, OutboxMessageRepository>();
        services.AddScoped<IUserRepository, UserRepository>();
        services.AddScoped<IRoleRepository, RoleRepository>();
        services.AddScoped<IRefreshTokenRepository, RefreshTokenRepository>();
        services.AddScoped<IAuditLogRepository, AuditLogRepository>();

        // ─── Module Repositories ─────────────────────────────────────────────
        // NOTE: These references are kept for DI registration. For full microservices
        // extraction, each module should expose its own IServiceCollection extension
        // method and ERP.Infrastructure should call those instead.

        // Finance Module
        services.AddScoped<IRepository<ChartOfAccount>, ChartOfAccountRepository>();
        services.AddScoped<IRepository<JournalEntry>, JournalEntryRepository>();

        // Inventory Module
        services.AddScoped<IRepository<Product>, ProductRepository>();
        services.AddScoped<IProductRepository, ProductRepository>();
        services.AddScoped<IRepository<Warehouse>, WarehouseRepository>();
        services.AddScoped<IWarehouseRepository, WarehouseRepository>();
        services.AddScoped<StockMovementRepository>();

        // HR Module
        services.AddScoped<IRepository<Employee>, EmployeeRepository>();
        services.AddScoped<IEmployeeRepository, EmployeeRepository>();
        services.AddScoped<IRepository<Department>, DepartmentRepository>();
        services.AddScoped<IDepartmentRepository, DepartmentRepository>();
        services.AddScoped<IRepository<Payroll>, PayrollRepository>();
        services.AddScoped<IPayrollRepository, PayrollRepository>();

        // ─── Services ─────────────────────────────────────────────────────────
        services.AddScoped<IDomainEventDispatcher, DomainEventDispatcher>();
        services.AddSingleton<IDateTimeProvider, DateTimeProvider>();
        services.AddScoped<IJwtTokenService, JwtTokenService>();
        services.AddScoped<ICurrentUserService, CurrentUserService>();
        services.AddScoped<ERP.Application.Interfaces.IFileStorageService, FileStorageService>();
        services.AddSingleton<IPasswordHasher, BcryptPasswordHasher>();

        // ─── Memory Cache ────────────────────────────────────────────────────
        services.AddMemoryCache();

        // ─── Caching ──────────────────────────────────────────────────────────
        var cacheConfig = configuration.GetSection("Cache");
        var cacheProvider = cacheConfig?["Provider"] ?? "Memory";

        if (string.Equals(cacheProvider, "Redis", StringComparison.OrdinalIgnoreCase))
        {
            var redisConnectionString = cacheConfig?["Redis:ConnectionString"] ?? "localhost:6379";
            var redisInstanceName = cacheConfig?["Redis:InstanceName"] ?? "ERP.Cache";

            services.AddSingleton<IConnectionMultiplexer>(sp =>
                ConnectionMultiplexer.Connect(new ConfigurationOptions
                {
                    EndPoints = { redisConnectionString },
                    AbortOnConnectFail = false
                }));

            services.AddScoped<ERP.Application.Interfaces.ICacheService, RedisCacheService>();
            services.Configure<RedisCacheOptions>(opts =>
            {
                opts.ConnectionString = redisConnectionString;
                opts.InstanceName = redisInstanceName;
            });
        }
        else
        {
            services.AddScoped<ERP.Application.Interfaces.ICacheService, CacheService>();
        }

        // ─── JWT Authentication ───────────────────────────────────────────────
        services.AddAuthentication(configuration);

        // ─── HttpContext Accessor ─────────────────────────────────────────────
        services.AddHttpContextAccessor();

        // ─── Database Initializer ─────────────────────────────────────────────
        services.AddScoped<ErpDbContextInitializer>();

        // ─── Outbox Processor Background Service ──────────────────────────────
        services.Configure<OutboxProcessorOptions>(
            configuration.GetSection(OutboxProcessorOptions.SectionName));
        services.AddHostedService<OutboxProcessor>();

        return services;
    }
    private static void AddAuthentication(
        this IServiceCollection services,
        IConfiguration configuration)
    {
        // Bind and validate JWT settings
        services.Configure<JwtSettings>(configuration.GetSection(JwtSettings.SectionName));

        var jwtSettingsSection = configuration.GetSection(JwtSettings.SectionName);
        var jwtSettings = new JwtSettings();
        jwtSettingsSection.Bind(jwtSettings);

        if (string.IsNullOrWhiteSpace(jwtSettings.SecretKey) || jwtSettings.SecretKey.Length < 16)
        {
            throw new InvalidOperationException(
                "JWT SecretKey must be configured and at least 16 characters long. " +
                $"Check the '{JwtSettings.SectionName}:SecretKey' configuration value.");
        }

        var key = Encoding.UTF8.GetBytes(jwtSettings.SecretKey);

        services.AddAuthentication(options =>
        {
            options.DefaultAuthenticateScheme = JwtBearerDefaults.AuthenticationScheme;
            options.DefaultChallengeScheme = JwtBearerDefaults.AuthenticationScheme;
        })
        .AddJwtBearer(options =>
        {
            options.RequireHttpsMetadata = true;
            options.SaveToken = true;
            options.TokenValidationParameters = new TokenValidationParameters
            {
                ValidateIssuer = true,
                ValidateAudience = true,
                ValidateLifetime = true,
                ValidateIssuerSigningKey = true,
                ValidIssuer = jwtSettings.Issuer,
                ValidAudience = jwtSettings.Audience,
                IssuerSigningKey = new SymmetricSecurityKey(key),
                ClockSkew = TimeSpan.FromSeconds(30),
                NameClaimType = System.Security.Claims.ClaimTypes.NameIdentifier,
                RoleClaimType = System.Security.Claims.ClaimTypes.Role,
            };

            // Customize token validation events for logging
            options.Events = new JwtBearerEvents
            {
                OnAuthenticationFailed = context =>
                {
                    var logger = context.HttpContext.RequestServices
                        .GetService<Microsoft.Extensions.Logging.ILoggerFactory>()
                        ?.CreateLogger("JwtAuthentication");

                    logger?.LogWarning(context.Exception,
                        "JWT authentication failed: {Message}",
                        context.Exception.Message);

                    return Task.CompletedTask;
                },
                OnTokenValidated = context =>
                {
                    var logger = context.HttpContext.RequestServices
                        .GetService<Microsoft.Extensions.Logging.ILoggerFactory>()
                        ?.CreateLogger("JwtAuthentication");

                    var userId = context.Principal?.FindFirst(
                        System.Security.Claims.ClaimTypes.NameIdentifier)?.Value;

                    logger?.LogDebug(
                        "JWT token validated successfully for user {UserId}.",
                        userId ?? "unknown");

                    return Task.CompletedTask;
                },
            };
        });
    }
    public static IServiceCollection AddSerilogLogging(
        this IServiceCollection services,
        IConfiguration configuration)
    {
        var applicationName = configuration["ApplicationName"] ?? "ERP.System";
        var environmentName = configuration["ASPNETCORE_ENVIRONMENT"] ?? "Production";

        Log.Logger = Logging.SerilogConfiguration.Configure(
            applicationName: applicationName,
            environmentName: environmentName);

        services.AddLogging(loggingBuilder =>
        {
            loggingBuilder.ClearProviders();
            loggingBuilder.AddSerilog(dispose: true);
        });

        // Register Serilog DiagnosticContext so the RequestLoggingMiddleware
        // can be activated by DI (required by Serilog.AspNetCore middleware).
        // Register the Serilog logger instance so DiagnosticContext can be constructed
        services.AddSingleton<Serilog.ILogger>(Log.Logger);
        services.AddSingleton<DiagnosticContext>();

        return services;
    }
}
