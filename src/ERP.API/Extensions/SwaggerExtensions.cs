using Asp.Versioning.ApiExplorer;
using Microsoft.AspNetCore.Builder;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Options;
using Microsoft.OpenApi.Models;
using Swashbuckle.AspNetCore.SwaggerGen;

namespace ERP.API.Extensions;
public static class SwaggerExtensions
{
    public static IServiceCollection AddSwaggerDocumentation(this IServiceCollection services)
    {
        ArgumentNullException.ThrowIfNull(services);

        services.AddTransient<IConfigureOptions<SwaggerGenOptions>,
            ConfigureSwaggerOptions>();

        services.AddSwaggerGen(options =>
        {
            // JWT Bearer security definition
            options.AddSecurityDefinition("Bearer", new OpenApiSecurityScheme
            {
                Description =
                    "JWT Authorization header using the Bearer scheme. " +
                    "Enter 'Bearer' [space] and then your token in the text input below. " +
                    "Example: 'Bearer eyJhbGciOiJIUzI1NiIs...'",
                Name = "Authorization",
                In = ParameterLocation.Header,
                Type = SecuritySchemeType.ApiKey,
                Scheme = "Bearer",
                BearerFormat = "JWT"
            });

            // Require Bearer token for all operations marked with [Authorize]
            options.AddSecurityRequirement(new OpenApiSecurityRequirement
            {
                {
                    new OpenApiSecurityScheme
                    {
                        Reference = new OpenApiReference
                        {
                            Type = ReferenceType.SecurityScheme,
                            Id = "Bearer"
                        },
                        Scheme = "oauth2",
                        Name = "Bearer",
                        In = ParameterLocation.Header
                    },
                    Array.Empty<string>()
                }
            });

            // Include XML comments from the API assembly if available
            var xmlFile = $"{typeof(SwaggerExtensions).Assembly.GetName().Name}.xml";
            var xmlPath = Path.Combine(AppContext.BaseDirectory, xmlFile);

            if (File.Exists(xmlPath))
            {
                options.IncludeXmlComments(xmlPath, includeControllerXmlComments: true);
            }

            // Sort endpoints by HTTP method and path
            options.OrderActionsBy(apiDesc =>
                $"{apiDesc.HttpMethod}_{apiDesc.RelativePath}");

            // Enable annotations for richer Swagger documentation
            options.EnableAnnotations();

            // Use full controller names as tags (fallback to "Default" if GroupName is null)
            options.TagActionsBy(api => new[] { api.GroupName ?? api.ActionDescriptor.RouteValues["controller"] ?? "Default" });
            options.DocInclusionPredicate((_, _) => true);
        });

        return services;
    }
    public static WebApplication UseSwaggerDocumentation(this WebApplication app)
    {
        ArgumentNullException.ThrowIfNull(app);

        var provider = app.Services.GetRequiredService<IApiVersionDescriptionProvider>();

        app.UseSwagger(options =>
        {
            options.RouteTemplate = "swagger/{documentName}/swagger.json";
        });

        app.UseSwaggerUI(options =>
        {
            // Build a Swagger endpoint for each discovered API version
            foreach (var description in provider.ApiVersionDescriptions.OrderByDescending(d => d.ApiVersion))
            {
                options.SwaggerEndpoint(
                    $"/swagger/{description.GroupName}/swagger.json",
                    $"ERP API {description.GroupName.ToUpperInvariant()}");
            }

            options.RoutePrefix = "swagger";
            options.DocumentTitle = "ERP System API Documentation";
            options.DefaultModelsExpandDepth(-1); // Collapse models by default
            options.DisplayRequestDuration();
            options.EnableDeepLinking();
            options.EnableFilter();
            options.ShowExtensions();
        });

        return app;
    }
}
internal sealed class ConfigureSwaggerOptions : IConfigureOptions<SwaggerGenOptions>
{
    private readonly IApiVersionDescriptionProvider _provider;
    private readonly IConfiguration _configuration;
    public ConfigureSwaggerOptions(
        IApiVersionDescriptionProvider provider,
        IConfiguration configuration)
    {
        _provider = provider;
        _configuration = configuration;
    }
public void Configure(SwaggerGenOptions options)
    {
        // Add a Swagger document for each discovered API version
        foreach (var description in _provider.ApiVersionDescriptions)
        {
            options.SwaggerDoc(description.GroupName, CreateInfoForApiVersion(description));
        }
    }
    private OpenApiInfo CreateInfoForApiVersion(ApiVersionDescription description)
    {
        var info = new OpenApiInfo
        {
            Title = "ERP System API",
            Version = description.ApiVersion.ToString(),
            Description = "A comprehensive Enterprise Resource Planning (ERP) system API " +
                          "providing Finance, Inventory, and HR module endpoints. " +
                          "Built with Clean Architecture and CQRS patterns.",
            Contact = new OpenApiContact
            {
                Name = "ERP System Team",
                Email = "support@erp-system.com"
            },
            License = new OpenApiLicense
            {
                Name = "MIT License",
                Url = new Uri("https://opensource.org/licenses/MIT")
            }
        };

        if (description.IsDeprecated)
        {
            info.Description += " (This API version has been deprecated.)";
        }

        return info;
    }
}
