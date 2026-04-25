using Npgsql;

namespace TaskFlow.Infrastructure.Persistence.Database;

/// <summary>Creates Npgsql connections from a fixed connection string.</summary>
public sealed class NpgsqlConnectionFactory : INpgsqlConnectionFactory
{
    private readonly string _connectionString;

    /// <summary>Initializes the factory with the database connection string.</summary>
    public NpgsqlConnectionFactory(string connectionString)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(connectionString);
        _connectionString = connectionString;
    }

    /// <summary>Creates a new <see cref="NpgsqlConnection"/>.</summary>
    public NpgsqlConnection Create() => new(_connectionString);
}
