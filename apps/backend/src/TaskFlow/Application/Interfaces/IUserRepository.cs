using TaskFlow.Domain.Entities;

namespace TaskFlow.Application.Interfaces;

/// <summary>Data-access contract for <see cref="User"/> persistence.</summary>
public interface IUserRepository
{
    /// <summary>Returns the user with the given email, or <see langword="null"/> if not found.</summary>
    Task<User?> GetByEmailAsync(string email, CancellationToken ct = default);

    /// <summary>Persists a new user.</summary>
    Task CreateAsync(User user, CancellationToken ct = default);
}
