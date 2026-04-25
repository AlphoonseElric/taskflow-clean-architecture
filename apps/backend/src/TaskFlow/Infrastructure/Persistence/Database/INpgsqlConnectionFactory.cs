using Npgsql;

namespace TaskFlow.Infrastructure.Persistence.Database;

/// <summary>Factory that creates open-ready Npgsql connections.</summary>
public interface INpgsqlConnectionFactory
{
    /// <summary>Creates a new <see cref="NpgsqlConnection"/> (not yet opened).</summary>
    NpgsqlConnection Create();
}
