namespace TaskFlow.Application.Interfaces;

/// <summary>Password hashing and verification contract.</summary>
public interface IPasswordHasher
{
    /// <summary>Returns a BCrypt hash of <paramref name="plainPassword"/>.</summary>
    string Hash(string plainPassword);

    /// <summary>
    ///   Returns <see langword="true"/> if <paramref name="plainPassword"/> matches
    ///   the stored <paramref name="hash"/>.
    /// </summary>
    bool Verify(string plainPassword, string hash);
}
