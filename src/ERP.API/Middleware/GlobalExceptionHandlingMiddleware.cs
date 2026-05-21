using System.Net;
using System.Text.Json;
using ERP.Application.Common;
using ERP.Domain.Exceptions;
using FluentValidation;
using Microsoft.AspNetCore.Diagnostics;
using Microsoft.AspNetCore.Mvc;

namespace ERP.API.Middleware;
// Consider: Could extract to separate handler per exception type for cleaner code
// Current switch expression is getting long
public class GlobalExceptionHandlingMiddleware
{
    private readonly RequestDelegate _next;
    private readonly ILogger<GlobalExceptionHandlingMiddleware> _logger;
    private readonly IHostEnvironment _environment;

    public GlobalExceptionHandlingMiddleware(
        RequestDelegate next,
        ILogger<GlobalExceptionHandlingMiddleware> logger,
        IHostEnvironment environment)
    {
        _next = next;
        _logger = logger;
        _environment = environment;
    }
    public async Task InvokeAsync(HttpContext httpContext)
    {
        ArgumentNullException.ThrowIfNull(httpContext);

        try
        {
            await _next(httpContext);
        }
        catch (Exception ex)
        {
            await HandleExceptionAsync(httpContext, ex);
        }
    }
    private async Task HandleExceptionAsync(HttpContext httpContext, Exception exception)
    {
        var correlationId = httpContext.Items["CorrelationId"]?.ToString() ?? Guid.NewGuid().ToString("N");

        var (statusCode, title, errors) = exception switch
        {
            ValidationException validationEx => (
                HttpStatusCode.BadRequest,
                "Validation failed",
                validationEx.Errors.Select(e => $"{e.PropertyName}: {e.ErrorMessage}").ToList()),

            EntityNotFoundException notFoundEx => (
                HttpStatusCode.NotFound,
                notFoundEx.Message,
                new List<string> { notFoundEx.Message }),

            BusinessRuleViolationException businessEx => (
                HttpStatusCode.BadRequest,
                businessEx.Message,
                new List<string> { businessEx.Message }),

            DomainException domainEx => (
                HttpStatusCode.BadRequest,
                domainEx.Message,
                new List<string> { domainEx.Message }),

            UnauthorizedAccessException => (
                HttpStatusCode.Unauthorized,
                "Unauthorized access",
                new List<string> { "You are not authorized to perform this action." }),

            _ => (
                HttpStatusCode.InternalServerError,
                "An unexpected error occurred",
                new List<string> { "An internal server error occurred. Please try again later." })
        };

        // Log the exception with correlation ID for tracing
        var logLevel = statusCode == HttpStatusCode.InternalServerError
            ? LogLevel.Error
            : LogLevel.Warning;

        _logger.Log(logLevel, exception,
            "HTTP {StatusCode} response for {Method} {Path} [CorrelationId: {CorrelationId}]. " +
            "Exception: {ExceptionType} - {ExceptionMessage}",
            (int)statusCode,
            httpContext.Request.Method,
            httpContext.Request.Path,
            correlationId,
            exception.GetType().Name,
            exception.Message);

        // In development, include the stack trace in logs but never in the response body
        if (_environment.IsDevelopment() && statusCode == HttpStatusCode.InternalServerError)
        {
            _logger.LogDebug(exception,
                "Stack trace for correlation {CorrelationId}: {StackTrace}",
                correlationId,
                exception.StackTrace);
        }

        // Build the standardized error response
        var problemDetails = new ProblemDetails
        {
            Status = (int)statusCode,
            Title = title,
            Type = GetProblemDetailsType(statusCode),
            Detail = _environment.IsDevelopment() && statusCode == HttpStatusCode.InternalServerError
                ? exception.Message
                : title,
            Instance = httpContext.Request.Path
        };

        problemDetails.Extensions["correlationId"] = correlationId;
        problemDetails.Extensions["timestamp"] = DateTime.UtcNow;

        if (errors.Count > 0 && statusCode != HttpStatusCode.InternalServerError)
        {
            problemDetails.Extensions["errors"] = errors;
        }

        httpContext.Response.StatusCode = (int)statusCode;
        httpContext.Response.ContentType = "application/problem+json";

        var jsonResponse = JsonSerializer.Serialize(problemDetails, new JsonSerializerOptions
        {
            PropertyNamingPolicy = JsonNamingPolicy.CamelCase,
            WriteIndented = _environment.IsDevelopment()
        });

        await httpContext.Response.WriteAsync(jsonResponse);
    }
    private static string GetProblemDetailsType(HttpStatusCode statusCode) => statusCode switch
    {
        HttpStatusCode.BadRequest => "https://tools.ietf.org/html/rfc9110#section-15.5.1",
        HttpStatusCode.Unauthorized => "https://tools.ietf.org/html/rfc9110#section-15.5.2",
        HttpStatusCode.NotFound => "https://tools.ietf.org/html/rfc9110#section-15.5.5",
        HttpStatusCode.InternalServerError => "https://tools.ietf.org/html/rfc9110#section-15.6.1",
        _ => "https://tools.ietf.org/html/rfc9110#section-15.5"
    };
}
