using TaskFlow.Domain.ValueObjects;

namespace TaskFlow.Domain.Entities;

/// <summary>Represents an authenticated user account in the system.</summary>
public sealed class User : Entity<Guid>
{
    private User(Guid id, Email email, string passwordHash, DateTimeOffset createdAt)
        : base(id)
    {
        Email = email;
        PasswordHash = passwordHash;
        CreatedAt = createdAt;
    }

    /// <summary>Gets the user's validated email address.</summary>
    public Email Email { get; }

    /// <summary>Gets the BCrypt-hashed password.</summary>
    public string PasswordHash { get; }

    /// <summary>Gets the UTC timestamp when this account was created.</summary>
    public DateTimeOffset CreatedAt { get; }

    /// <summary>Creates a new <see cref="User"/> with the provided credentials.</summary>
    /// <param name="id">The unique user identifier.</param>
    /// <param name="email">The validated email address.</param>
    /// <param name="passwordHash">The BCrypt-hashed password.</param>
    /// <param name="now">The current UTC time.</param>
    public static User Create(Guid id, Email email, string passwordHash, DateTimeOffset now) =>
        new(id, email, passwordHash, now);
}
