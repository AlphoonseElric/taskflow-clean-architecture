using Npgsql;
using TaskFlow.Domain.Entities;
using TaskFlow.Domain.ValueObjects;

namespace TaskFlow.Infrastructure.Persistence.Mappers;

internal static class TaskMapper
{
    internal static TaskItem Map(NpgsqlDataReader reader)
    {
        ArgumentNullException.ThrowIfNull(reader);

        var dueDateOrd = reader.GetOrdinal("due_date");
        DateTimeOffset? dueDate = reader.IsDBNull(dueDateOrd)
            ? null
            : reader.GetFieldValue<DateTimeOffset>(dueDateOrd);

        var descOrd = reader.GetOrdinal("description");
        string? description = reader.IsDBNull(descOrd)
            ? null
            : reader.GetString(descOrd);

        var status = Enum.Parse<TaskItemStatus>(
            reader.GetString(reader.GetOrdinal("status")));

        return TaskItem.Reconstitute(
            reader.GetGuid(reader.GetOrdinal("id")),
            reader.GetGuid(reader.GetOrdinal("user_id")),
            reader.GetString(reader.GetOrdinal("title")),
            description,
            status,
            dueDate,
            reader.GetFieldValue<DateTimeOffset>(reader.GetOrdinal("created_at")),
            reader.GetFieldValue<DateTimeOffset>(reader.GetOrdinal("updated_at")));
    }
}
