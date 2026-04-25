using TaskFlow.Domain.Exceptions;

namespace TaskFlow.Application.Common;

/// <summary>Represents an operation error with a machine-readable code and human-readable message.</summary>
public sealed record Error(string Code, string Message)
{
    /// <summary>The requested resource was not found.</summary>
    public static readonly Error NotFound =
        new(ErrorCodes.ResourceNotFound, "The requested resource was not found.");

    /// <summary>The caller does not have permission to perform this action.</summary>
    public static readonly Error Forbidden =
        new(ErrorCodes.ResourceForbidden, "You do not have permission to perform this action.");

    /// <summary>The supplied credentials are incorrect.</summary>
    public static readonly Error InvalidCredentials =
        new(ErrorCodes.AuthInvalidCredentials, "The email or password is incorrect.");

    /// <summary>An account with this email address already exists.</summary>
    public static readonly Error EmailAlreadyExists =
        new(ErrorCodes.AuthEmailAlreadyExists, "A user with this email address already exists.");

    /// <summary>Creates an <see cref="Error"/> from a domain error value.</summary>
    /// <param name="domainError">The domain error to convert.</param>
    public static Error FromDomain(DomainError domainError)
    {
        ArgumentNullException.ThrowIfNull(domainError);
        return new(domainError.Code, domainError.Message);
    }
}
