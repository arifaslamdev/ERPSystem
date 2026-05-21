using ERP.Application.Behaviors;
using ERP.Application.Mappings;
using Asp.Versioning;
using FluentValidation;
using MediatR;
using Microsoft.AspNetCore.Mvc;
using ERP.API.Filters;

namespace ERP.API.Extensions;
public static class ApplicationServiceExtensions
{
    public static IServiceCollection AddApplicationServices(
        this IServiceCollection services,
        IConfiguration configuration)
    {
        ArgumentNullException.ThrowIfNull(services);
        ArgumentNullException.ThrowIfNull(configuration);

        // ─── MediatR ──────────────────────────────────────────────────────────
        // Register MediatR from all module application assemblies to discover
        // all command and query handlers across Finance, Inventory, and HR modules.
        var applicationAssemblies = new[]
        {
            typeof(ERP.Application.Common.ApiResponse).Assembly,         // ERP.Application
            typeof(ERP.Application.Commands.Auth.Login.LoginCommand).Assembly, // ERP.Application (commands/handlers)
            typeof(Finance.Application.Queries.GetFinancialSummary.GetFinancialSummaryQuery).Assembly,  // Finance.Application
            typeof(Inventory.Application.Queries.GetInventoryStatus.GetInventoryStatusQuery).Assembly,  // Inventory.Application
            typeof(HR.Application.Queries.GetEmployees.GetEmployeesQuery).Assembly,                      // HR.Application
        };

        services.AddMediatR(cfg =>
        {
            cfg.RegisterServicesFromAssemblies(applicationAssemblies);
        });

        // ─── MediatR Pipeline Behaviors ───────────────────────────────────────
        // Registered in execution order: Validation → Logging → Performance
        services.AddScoped(
            typeof(IPipelineBehavior<,>),
            typeof(ValidationBehavior<,>));

        services.AddScoped(
            typeof(IPipelineBehavior<,>),
            typeof(LoggingBehavior<,>));

        services.AddScoped(
            typeof(IPipelineBehavior<,>),
            typeof(PerformanceBehavior<,>));

        // ─── FluentValidation ─────────────────────────────────────────────────
        // Register validators from all application assemblies and enable
        // automatic validation integration with the ASP.NET Core model binding pipeline.
        services.AddValidatorsFromAssemblies(applicationAssemblies);

        // ─── AutoMapper ───────────────────────────────────────────────────────
        services.AddAutoMapper(cfg => { }, typeof(MappingProfile).Assembly);

        // ─── API Versioning ───────────────────────────────────────────────────
        services.AddApiVersioning(options =>
        {
            options.DefaultApiVersion = new ApiVersion(1, 0);
            options.AssumeDefaultVersionWhenUnspecified = true;
            options.ReportApiVersions = true;
            options.ApiVersionReader = ApiVersionReader.Combine(
                new UrlSegmentApiVersionReader(),
                new HeaderApiVersionReader("X-Api-Version"),
                new QueryStringApiVersionReader("api-version"));
        })
        .AddApiExplorer(options =>
        {
            options.GroupNameFormat = "'v'VVV";
            options.SubstituteApiVersionInUrl = true;
        });

        // ─── Global Filters ──────────────────────────────────────────────────
        var mvcBuilder = services.AddControllers(options =>
        {
            options.Filters.Add<ApiExceptionFilter>();
        });

        // Ensure controllers from module API projects are discovered
        // so endpoints show up in Swagger and the app routes them correctly.
        mvcBuilder.AddApplicationPart(typeof(Finance.API.Controllers.FinanceController).Assembly);
        mvcBuilder.AddApplicationPart(typeof(Inventory.API.Controllers.InventoryController).Assembly);
        mvcBuilder.AddApplicationPart(typeof(HR.API.Controllers.HRController).Assembly);

        // ─── Custom Problem Details ───────────────────────────────────────────
        services.Configure<ApiBehaviorOptions>(options =>
        {
            options.InvalidModelStateResponseFactory = context =>
            {
                var errors = context.ModelState
                    .Where(e => e.Value?.Errors.Count > 0)
                    .SelectMany(e => e.Value!.Errors.Select(err =>
                        $"{e.Key}: {err.ErrorMessage}"))
                    .ToList();

                var problemDetails = new ValidationProblemDetails(context.ModelState)
                {
                    Status = StatusCodes.Status400BadRequest,
                    Title = "One or more validation errors occurred.",
                    Detail = "See the errors property for details.",
                    Instance = context.HttpContext.Request.Path
                };

                problemDetails.Extensions["traceId"] =
                    System.Diagnostics.Activity.Current?.Id ?? context.HttpContext.TraceIdentifier;
                problemDetails.Extensions["timestamp"] = DateTime.UtcNow;

                return new BadRequestObjectResult(problemDetails)
                {
                    ContentTypes = { "application/problem+json" }
                };
            };
        });

        return services;
    }
}
