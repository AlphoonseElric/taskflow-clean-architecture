using TaskFlow.Application.Interfaces;

namespace TaskFlow.Infrastructure.Security;

/// <summary>BCrypt-based password hashing and verification.</summary>
public sealed class BcryptPasswordHasher : IPasswordHasher
{
    /// <summary>Returns a BCrypt hash of <paramref name="plainPassword"/>.</summary>
    public string Hash(string plainPassword)
    {
        ArgumentNullException.ThrowIfNull(plainPassword);
        return BCrypt.Net.BCrypt.HashPassword(plainPassword);
    }

    /// <summary>Returns <see langword="true"/> when <paramref name="plainPassword"/> matches <paramref name="hash"/>.</summary>
    public bool Verify(string plainPassword, string hash)
    {
        ArgumentNullException.ThrowIfNull(plainPassword);
        ArgumentNullException.ThrowIfNull(hash);
        return BCrypt.Net.BCrypt.Verify(plainPassword, hash);
    }
}
