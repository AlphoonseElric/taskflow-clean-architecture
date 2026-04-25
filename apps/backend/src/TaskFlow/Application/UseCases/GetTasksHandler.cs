using TaskFlow.Application.Common;
using TaskFlow.Application.DTOs;
using TaskFlow.Application.Interfaces;

namespace TaskFlow.Application.UseCases;

/// <summary>Returns a paginated list of the current user's tasks.</summary>
public sealed class GetTasksHandler
{
    private readonly ITaskRepository _tasks;
    private readonly ICurrentUser _currentUser;

    /// <summary>Initializes the handler with its dependencies.</summary>
    public GetTasksHandler(ITaskRepository tasks, ICurrentUser currentUser)
    {
        _tasks = tasks;
        _currentUser = currentUser;
    }

    /// <summary>Executes the get-tasks query.</summary>
    public async Task<Result<PagedResponse<TaskResponse>>> HandleAsync(GetTasksQuery query, CancellationToken ct = default)
    {
        ArgumentNullException.ThrowIfNull(query);

        var userId = _currentUser.UserId;
        var items = await _tasks.GetByUserIdAsync(userId, query.Status, query.Page, query.PageSize, ct);
        var total = await _tasks.CountByUserIdAsync(userId, query.Status, ct);

        var response = new PagedResponse<TaskResponse>(
            items.Select(TaskResponse.FromDomain).ToList(),
            total,
            query.Page,
            query.PageSize);

        return response;
    }
}
