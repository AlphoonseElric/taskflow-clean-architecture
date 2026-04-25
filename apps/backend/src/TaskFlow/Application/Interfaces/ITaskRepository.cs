using TaskFlow.Domain.Entities;
using TaskFlow.Domain.ValueObjects;

namespace TaskFlow.Application.Interfaces;

/// <summary>Data-access contract for <see cref="TaskItem"/> persistence.</summary>
public interface ITaskRepository
{
    /// <summary>Returns a task by its identifier, or <see langword="null"/> if not found.</summary>
    Task<TaskItem?> GetByIdAsync(Guid id, CancellationToken ct = default);

    /// <summary>Returns a paginated, optionally filtered list of tasks owned by <paramref name="userId"/>.</summary>
    Task<IReadOnlyList<TaskItem>> GetByUserIdAsync(
        Guid userId, TaskItemStatus? status, int page, int pageSize, CancellationToken ct = default);

    /// <summary>Returns the total number of tasks owned by <paramref name="userId"/>, applying the same filter.</summary>
    Task<int> CountByUserIdAsync(Guid userId, TaskItemStatus? status, CancellationToken ct = default);

    /// <summary>Persists a new task.</summary>
    Task CreateAsync(TaskItem task, CancellationToken ct = default);

    /// <summary>Persists changes to an existing task.</summary>
    Task UpdateAsync(TaskItem task, CancellationToken ct = default);

    /// <summary>Permanently removes the task with the given <paramref name="id"/>.</summary>
    Task DeleteAsync(Guid id, CancellationToken ct = default);
}
