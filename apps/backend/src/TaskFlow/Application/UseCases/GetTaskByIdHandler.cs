using TaskFlow.Application.Common;
using TaskFlow.Application.DTOs;
using TaskFlow.Application.Interfaces;

namespace TaskFlow.Application.UseCases;

/// <summary>Returns a single task by id, enforcing ownership.</summary>
public sealed class GetTaskByIdHandler
{
    private readonly ITaskRepository _tasks;
    private readonly ICurrentUser _currentUser;

    /// <summary>Initializes the handler with its dependencies.</summary>
    public GetTaskByIdHandler(ITaskRepository tasks, ICurrentUser currentUser)
    {
        _tasks = tasks;
        _currentUser = currentUser;
    }

    /// <summary>Executes the get-task-by-id query.</summary>
    public async Task<Result<TaskResponse>> HandleAsync(GetTaskByIdQuery query, CancellationToken ct = default)
    {
        ArgumentNullException.ThrowIfNull(query);

        var task = await _tasks.GetByIdAsync(query.TaskId, ct);
        if (task is null)
            return Error.NotFound;

        if (task.UserId != _currentUser.UserId)
            return Error.Forbidden;

        return TaskResponse.FromDomain(task);
    }
}
