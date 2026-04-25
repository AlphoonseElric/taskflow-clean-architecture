using TaskFlow.Application.Common;

namespace TaskFlow.Api.Mapping;

/// <summary>Maps application-layer <see cref="Error"/> values to HTTP ProblemDetails responses.</summary>
public static class ErrorResultMapping
{
    /// <summary>Converts an <see cref="Error"/> into an <see cref="IActionResult"/> with the appropriate HTTP status and ProblemDetails body.</summary>
    /// <param name="error">The error to convert.</param>
    public static IActionResult ToActionResult(this Error error)
    {
        ArgumentNullException.ThrowIfNull(error);

        var (status, title) = error.Code switch
        {
            ErrorCodes.ResourceNotFound       => (StatusCodes.Status404NotFound,     "Resource not found"),
            ErrorCodes.ResourceForbidden      => (StatusCodes.Status403Forbidden,    "Forbidden"),
            ErrorCodes.AuthInvalidCredentials => (StatusCodes.Status401Unauthorized, "Invalid credentials"),
            ErrorCodes.AuthEmailAlreadyExists => (StatusCodes.Status409Conflict,     "Email already registered"),
            _                                 => (StatusCodes.Status400BadRequest,   "Bad request"),
        };

        return new ObjectResult(new ProblemDetails
        {
            Title = title,
            Detail = error.Message,
            Status = status,
        })
        {
            StatusCode = status,
        };
    }
}
