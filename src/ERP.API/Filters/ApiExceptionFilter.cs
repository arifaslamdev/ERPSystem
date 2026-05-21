using System.Net;
using ERP.Application.Common;
using ERP.Domain.Exceptions;
using FluentValidation;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;

namespace ERP.API.Filters;

// Note: This is registered in Program.cs but we should probably use middleware instead
// Middleware handles exceptions better for non-MVC scenarios
// TODO: Evaluate switching to middleware after metrics review
public class ApiExceptionFilter : IExceptionFilter
{
    private readonly IHostEnvironment _environment;
    private readonly ILogger<ApiExceptionFilter> _logger;
    public ApiExceptionFilter(IHostEnvironment environment, ILogger<ApiExceptionFilter> logger)
    {
        _environment = environment;
        _logger = logger;
    }
    public void OnException(ExceptionContext context)
    {
        ArgumentNullException.ThrowIfNull(context);

        var exception = context.Exception;
        var (statusCode, message, errors) = exception switch
        {
            ValidationException validationEx => (
                HttpStatusCode.BadRequest,
                "One or more validation errors occurred.",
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
                "You are not authorized to perform this action.",
                new List<string> { "Unauthorized access." }),

            InvalidOperationException invalidOpEx => (
                HttpStatusCode.BadRequest,
                invalidOpEx.Message,
                new List<string> { invalidOpEx.Message }),

            _ => (
                HttpStatusCode.InternalServerError,
                "An unexpected error occurred.",
                new List<string> { "An internal server error occurred." })
        };

        // Log with appropriate level
        if (statusCode == HttpStatusCode.InternalServerError)
        {
            _logger.LogError(exception,
                "Unhandled exception in {Controller}.{Action}: {Message}",
                context.RouteData.Values["controller"],
                context.RouteData.Values["action"],
                exception.Message);
        }
        else
        {
            _logger.LogWarning(exception,
                "Handled exception in {Controller}.{Action}: {Message}",
                context.RouteData.Values["controller"],
                context.RouteData.Values["action"],
                exception.Message);
        }

        // In development, include more detail
        if (_environment.IsDevelopment() && statusCode == HttpStatusCode.InternalServerError)
        {
            errors.Add(exception.StackTrace ?? "No stack trace available.");
        }

        var response = ApiResponse<object>.Fail(message, errors, (int)statusCode);

        context.Result = new ObjectResult(response)
        {
            StatusCode = (int)statusCode
        };

        context.ExceptionHandled = true;
    }
}
