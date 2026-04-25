using TaskFlow.Application.Common;
using TaskFlow.Application.Interfaces;

namespace TaskFlow.Application.UseCases;

/// <summary>Deletes a task, enforcing that the caller is the owner.</summary>
public sealed class DeleteTaskHandler
{
    private readonly ITaskRepository _tasks;
    private readonly ICurrentUser _currentUser;

    /// <summary>Initializes the handler with its dependencies.</summary>
    public DeleteTaskHandler(ITaskRepository tasks, ICurrentUser currentUser)
    {
        _tasks = tasks;
        _currentUser = currentUser;
    }

    /// <summary>Executes the delete-task use case.</summary>
    public async Task<Result<bool>> HandleAsync(DeleteTaskCommand command, CancellationToken ct = default)
    {
        ArgumentNullException.ThrowIfNull(command);

        var task = await _tasks.GetByIdAsync(command.TaskId, ct);
        if (task is null)
            return Error.NotFound;

        if (task.UserId != _currentUser.UserId)
            return Error.Forbidden;

        await _tasks.DeleteAsync(command.TaskId, ct);
        return true;
    }
}
