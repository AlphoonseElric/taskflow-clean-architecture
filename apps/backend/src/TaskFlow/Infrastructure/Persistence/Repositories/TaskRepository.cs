using Npgsql;
using TaskFlow.Application.Interfaces;
using TaskFlow.Domain.Entities;
using TaskFlow.Domain.ValueObjects;
using TaskFlow.Infrastructure.Persistence.Database;
using TaskFlow.Infrastructure.Persistence.Mappers;

namespace TaskFlow.Infrastructure.Persistence.Repositories;

/// <summary>Npgsql-backed implementation of <see cref="ITaskRepository"/>.</summary>
public sealed class TaskRepository : ITaskRepository
{
    private readonly INpgsqlConnectionFactory _factory;

    /// <summary>Initializes the repository with a connection factory.</summary>
    public TaskRepository(INpgsqlConnectionFactory factory)
    {
        ArgumentNullException.ThrowIfNull(factory);
        _factory = factory;
    }

    /// <inheritdoc/>
    public async Task<TaskItem?> GetByIdAsync(Guid id, CancellationToken ct = default)
    {
        const string sql = """
            SELECT id, user_id, title, description, status, due_date, created_at, updated_at
            FROM tasks WHERE id = @id
            """;

        await using var conn = _factory.Create();
        await conn.OpenAsync(ct);
        await using var cmd = conn.CreateCommand();
        cmd.CommandText = sql;
        cmd.Parameters.AddWithValue("@id", id);
        await using var reader = await cmd.ExecuteReaderAsync(ct);
        return await reader.ReadAsync(ct) ? TaskMapper.Map(reader) : null;
    }

    /// <inheritdoc/>
    public async Task<IReadOnlyList<TaskItem>> GetByUserIdAsync(
        Guid userId, TaskItemStatus? status, int page, int pageSize, CancellationToken ct = default)
    {
        string sql = status is null
            ? """
                SELECT id, user_id, title, description, status, due_date, created_at, updated_at
                FROM tasks
                WHERE user_id = @userId
                ORDER BY created_at DESC
                LIMIT @limit OFFSET @offset
              """
            : """
                SELECT id, user_id, title, description, status, due_date, created_at, updated_at
                FROM tasks
                WHERE user_id = @userId AND status = @status
                ORDER BY created_at DESC
                LIMIT @limit OFFSET @offset
              """;

        await using var conn = _factory.Create();
        await conn.OpenAsync(ct);
        await using var cmd = conn.CreateCommand();
        cmd.CommandText = sql;
        cmd.Parameters.AddWithValue("@userId", userId);
        if (status.HasValue)
            cmd.Parameters.AddWithValue("@status", status.Value.ToString());
        cmd.Parameters.AddWithValue("@limit", pageSize);
        cmd.Parameters.AddWithValue("@offset", (page - 1) * pageSize);

        await using var reader = await cmd.ExecuteReaderAsync(ct);
        var results = new List<TaskItem>();
        while (await reader.ReadAsync(ct))
            results.Add(TaskMapper.Map(reader));
        return results;
    }

    /// <inheritdoc/>
    public async Task<int> CountByUserIdAsync(Guid userId, TaskItemStatus? status, CancellationToken ct = default)
    {
        string sql = status is null
            ? "SELECT COUNT(*)::int FROM tasks WHERE user_id = @userId"
            : "SELECT COUNT(*)::int FROM tasks WHERE user_id = @userId AND status = @status";

        await using var conn = _factory.Create();
        await conn.OpenAsync(ct);
        await using var cmd = conn.CreateCommand();
        cmd.CommandText = sql;
        cmd.Parameters.AddWithValue("@userId", userId);
        if (status.HasValue)
            cmd.Parameters.AddWithValue("@status", status.Value.ToString());
        var result = await cmd.ExecuteScalarAsync(ct);
        return result is int count ? count : 0;
    }

    /// <inheritdoc/>
    public async Task CreateAsync(TaskItem task, CancellationToken ct = default)
    {
        ArgumentNullException.ThrowIfNull(task);
        const string sql = """
            INSERT INTO tasks (id, user_id, title, description, status, due_date, created_at, updated_at)
            VALUES (@id, @userId, @title, @description, @status, @dueDate, @createdAt, @updatedAt)
            """;

        await using var conn = _factory.Create();
        await conn.OpenAsync(ct);
        await using var cmd = conn.CreateCommand();
        cmd.CommandText = sql;
        cmd.Parameters.AddWithValue("@id", task.Id);
        cmd.Parameters.AddWithValue("@userId", task.UserId);
        cmd.Parameters.AddWithValue("@title", task.Title);
        cmd.Parameters.AddWithValue("@description", (object?)task.Description ?? DBNull.Value);
        cmd.Parameters.AddWithValue("@status", task.Status.ToString());
        cmd.Parameters.AddWithValue("@dueDate", task.DueDate.HasValue ? (object)task.DueDate.Value : DBNull.Value);
        cmd.Parameters.AddWithValue("@createdAt", task.CreatedAt);
        cmd.Parameters.AddWithValue("@updatedAt", task.UpdatedAt);
        await cmd.ExecuteNonQueryAsync(ct);
    }

    /// <inheritdoc/>
    public async Task UpdateAsync(TaskItem task, CancellationToken ct = default)
    {
        ArgumentNullException.ThrowIfNull(task);
        const string sql = """
            UPDATE tasks
            SET title = @title, description = @description, status = @status,
                due_date = @dueDate, updated_at = @updatedAt
            WHERE id = @id
            """;

        await using var conn = _factory.Create();
        await conn.OpenAsync(ct);
        await using var cmd = conn.CreateCommand();
        cmd.CommandText = sql;
        cmd.Parameters.AddWithValue("@title", task.Title);
        cmd.Parameters.AddWithValue("@description", (object?)task.Description ?? DBNull.Value);
        cmd.Parameters.AddWithValue("@status", task.Status.ToString());
        cmd.Parameters.AddWithValue("@dueDate", task.DueDate.HasValue ? (object)task.DueDate.Value : DBNull.Value);
        cmd.Parameters.AddWithValue("@updatedAt", task.UpdatedAt);
        cmd.Parameters.AddWithValue("@id", task.Id);
        await cmd.ExecuteNonQueryAsync(ct);
    }

    /// <inheritdoc/>
    public async Task DeleteAsync(Guid id, CancellationToken ct = default)
    {
        const string sql = "DELETE FROM tasks WHERE id = @id";

        await using var conn = _factory.Create();
        await conn.OpenAsync(ct);
        await using var cmd = conn.CreateCommand();
        cmd.CommandText = sql;
        cmd.Parameters.AddWithValue("@id", id);
        await cmd.ExecuteNonQueryAsync(ct);
    }
}
