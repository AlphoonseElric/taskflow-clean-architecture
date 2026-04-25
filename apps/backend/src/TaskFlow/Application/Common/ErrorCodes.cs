namespace TaskFlow.Application.Common;

/// <summary>Machine-readable error code constants used to map application errors to HTTP responses.</summary>
public static class ErrorCodes
{
    /// <summary>Requested resource was not found.</summary>
    public const string ResourceNotFound = "Resource.NotFound";

    /// <summary>Caller is not allowed to perform the action.</summary>
    public const string ResourceForbidden = "Resource.Forbidden";

    /// <summary>Supplied credentials are incorrect.</summary>
    public const string AuthInvalidCredentials = "Auth.InvalidCredentials";

    /// <summary>Email address is already registered.</summary>
    public const string AuthEmailAlreadyExists = "Auth.EmailAlreadyExists";
}
