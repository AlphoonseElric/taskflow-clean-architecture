using Npgsql;
using TaskFlow.Domain.Entities;
using TaskFlow.Domain.ValueObjects;

namespace TaskFlow.Infrastructure.Persistence.Mappers;

internal static class UserMapper
{
    internal static User Map(NpgsqlDataReader reader)
    {
        ArgumentNullException.ThrowIfNull(reader);
        return User.Create(
            reader.GetGuid(reader.GetOrdinal("id")),
            Email.Create(reader.GetString(reader.GetOrdinal("email"))),
            reader.GetString(reader.GetOrdinal("password_hash")),
            reader.GetFieldValue<DateTimeOffset>(reader.GetOrdinal("created_at")));
    }
}
