using TaskFlow.Application.Common;
using TaskFlow.Application.Interfaces;
using TaskFlow.Domain.Entities;
using TaskFlow.Domain.Exceptions;
using TaskFlow.Domain.ValueObjects;

namespace TaskFlow.Application.UseCases;

/// <summary>Creates a new task owned by the current user and returns its identifier.</summary>
public sealed class CreateTaskHandler
{
    private readonly ITaskRepository _tasks;
    private readonly ICurrentUser _currentUser;
    private readonly IDateTimeProvider _clock;

    /// <summary>Initializes the handler with its dependencies.</summary>
    public CreateTaskHandler(ITaskRepository tasks, ICurrentUser currentUser, IDateTimeProvider clock)
    {
        _tasks = tasks;
        _currentUser = currentUser;
        _clock = clock;
    }

    /// <summary>Executes the create-task use case.</summary>
    public async Task<Result<Guid>> HandleAsync(CreateTaskCommand command, CancellationToken ct = default)
    {
        ArgumentNullException.ThrowIfNull(command);

        var status = TaskItemStatus.Pending;
        if (!string.IsNullOrWhiteSpace(command.Status)
            && !Enum.TryParse(command.Status, ignoreCase: true, out status))
        {
            return new Error("INVALID_STATUS", $"Invalid status value: {command.Status}");
        }

        TaskItem task;
        try
        {
            task = TaskItem.Create(
                Guid.NewGuid(), _currentUser.UserId,
                command.Title, command.Description, command.DueDate, _clock.UtcNow,
                status);
        }
        catch (DomainException ex) when (ex.Cause is not null)
        {
            return Error.FromDomain(ex.Cause);
        }

        await _tasks.CreateAsync(task, ct);
        return task.Id;
    }
}
