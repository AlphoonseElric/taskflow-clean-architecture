using TaskFlow.Domain.ValueObjects;

namespace TaskFlow.Application.UseCases;

/// <summary>Query to retrieve a paginated, optionally filtered list of tasks for the current user.</summary>
public sealed record GetTasksQuery(TaskItemStatus? Status = null, int Page = 1, int PageSize = 10);
