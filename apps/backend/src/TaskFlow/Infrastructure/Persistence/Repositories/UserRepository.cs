using TaskFlow.Application.Interfaces;
using TaskFlow.Domain.Entities;
using TaskFlow.Infrastructure.Persistence.Database;
using TaskFlow.Infrastructure.Persistence.Mappers;

namespace TaskFlow.Infrastructure.Persistence.Repositories;

/// <summary>Npgsql-backed implementation of <see cref="IUserRepository"/>.</summary>
public sealed class UserRepository : IUserRepository
{
    private readonly INpgsqlConnectionFactory _factory;

    /// <summary>Initializes the repository with a connection factory.</summary>
    public UserRepository(INpgsqlConnectionFactory factory)
    {
        ArgumentNullException.ThrowIfNull(factory);
        _factory = factory;
    }

    /// <inheritdoc/>
    public async Task<User?> GetByEmailAsync(string email, CancellationToken ct = default)
    {
        ArgumentNullException.ThrowIfNull(email);
        const string sql = """
            SELECT id, email, password_hash, created_at
            FROM users WHERE email = @email
            """;

        await using var conn = _factory.Create();
        await conn.OpenAsync(ct);
        await using var cmd = conn.CreateCommand();
        cmd.CommandText = sql;
        cmd.Parameters.AddWithValue("@email", email);
        await using var reader = await cmd.ExecuteReaderAsync(ct);
        return await reader.ReadAsync(ct) ? UserMapper.Map(reader) : null;
    }

    /// <inheritdoc/>
    public async Task CreateAsync(User user, CancellationToken ct = default)
    {
        ArgumentNullException.ThrowIfNull(user);
        const string sql = """
            INSERT INTO users (id, email, password_hash, created_at)
            VALUES (@id, @email, @passwordHash, @createdAt)
            """;

        await using var conn = _factory.Create();
        await conn.OpenAsync(ct);
        await using var cmd = conn.CreateCommand();
        cmd.CommandText = sql;
        cmd.Parameters.AddWithValue("@id", user.Id);
        cmd.Parameters.AddWithValue("@email", user.Email.Value);
        cmd.Parameters.AddWithValue("@passwordHash", user.PasswordHash);
        cmd.Parameters.AddWithValue("@createdAt", user.CreatedAt);
        await cmd.ExecuteNonQueryAsync(ct);
    }
}
