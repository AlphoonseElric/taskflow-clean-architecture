namespace TaskFlow.Application.Interfaces;

/// <summary>Provides identity information about the caller of the current request.</summary>
public interface ICurrentUser
{
    /// <summary>Gets the authenticated user's identifier.</summary>
    Guid UserId { get; }

    /// <summary>Gets a value indicating whether the caller is authenticated.</summary>
    bool IsAuthenticated { get; }
}
