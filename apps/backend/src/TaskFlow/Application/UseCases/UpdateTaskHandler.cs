using TaskFlow.Application.Common;
using TaskFlow.Application.Interfaces;
using TaskFlow.Domain.Exceptions;
using TaskFlow.Domain.ValueObjects;

namespace TaskFlow.Application.UseCases;

/// <summary>Updates a task's mutable fields, enforcing ownership.</summary>
public sealed class UpdateTaskHandler
{
    private readonly ITaskRepository _tasks;
    private readonly ICurrentUser _currentUser;
    private readonly IDateTimeProvider _clock;

    /// <summary>Initializes the handler with its dependencies.</summary>
    public UpdateTaskHandler(ITaskRepository tasks, ICurrentUser currentUser, IDateTimeProvider clock)
    {
        _tasks = tasks;
        _currentUser = currentUser;
        _clock = clock;
    }

    /// <summary>Executes the update-task use case.</summary>
    public async Task<Result<bool>> HandleAsync(UpdateTaskCommand command, CancellationToken ct = default)
    {
        ArgumentNullException.ThrowIfNull(command);

        var task = await _tasks.GetByIdAsync(command.TaskId, ct);
        if (task is null)
            return Error.NotFound;

        if (task.UserId != _currentUser.UserId)
            return Error.Forbidden;

        TaskItemStatus? newStatus = null;
        if (!string.IsNullOrWhiteSpace(command.Status))
        {
            if (!Enum.TryParse<TaskItemStatus>(command.Status, ignoreCase: true, out var parsed))
                return new Error("INVALID_STATUS", $"Invalid status value: {command.Status}");
            newStatus = parsed;
        }

        try
        {
            task.Update(command.Title, command.Description, command.DueDate, _clock.UtcNow);
            if (newStatus.HasValue && newStatus.Value != task.Status)
                task.Transition(newStatus.Value, _clock.UtcNow);
        }
        catch (DomainException ex) when (ex.Cause is not null)
        {
            return Error.FromDomain(ex.Cause);
        }

        await _tasks.UpdateAsync(task, ct);
        return true;
    }
}
