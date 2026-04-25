using TaskFlow.Application.Common;
using TaskFlow.Domain.Exceptions;

namespace TaskFlow.Api.Middleware;

/// <summary>Middleware that catches unhandled exceptions and returns ProblemDetails responses.</summary>
public sealed class GlobalExceptionHandler
{
    private readonly RequestDelegate _next;
    private readonly ILogger<GlobalExceptionHandler> _logger;

    /// <summary>Initializes the middleware with the next delegate and logger.</summary>
    public GlobalExceptionHandler(RequestDelegate next, ILogger<GlobalExceptionHandler> logger)
    {
        _next = next;
        _logger = logger;
    }

    /// <summary>Processes the request and handles any exceptions.</summary>
#pragma warning disable CA1031
    public async Task InvokeAsync(HttpContext context)
    {
        ArgumentNullException.ThrowIfNull(context);
        try
        {
            await _next(context);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Unhandled exception");
            await HandleExceptionAsync(context, ex);
        }
    }
#pragma warning restore CA1031

    private static Task HandleExceptionAsync(HttpContext context, Exception exception)
    {
        context.Response.ContentType = "application/json";

        var response = new ProblemDetails
        {
            Instance = context.Request.Path,
        };

        switch (exception)
        {
            case DomainException domainEx when domainEx.Cause is not null:
                response.Title = "Domain error";
                response.Detail = domainEx.Cause.Message;
                response.Status = StatusCodes.Status400BadRequest;
                break;
            default:
                response.Title = "Internal server error";
                response.Detail = "An unexpected error occurred";
                response.Status = StatusCodes.Status500InternalServerError;
                break;
        }

        context.Response.StatusCode = response.Status.GetValueOrDefault();
        return context.Response.WriteAsJsonAsync(response);
    }
}
