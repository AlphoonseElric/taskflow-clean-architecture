namespace TaskFlow.Application.UseCases;

/// <summary>Request to update an existing task's mutable fields.</summary>
public sealed record UpdateTaskCommand(
    Guid TaskId,
    string Title,
    string? Description,
    DateTimeOffset? DueDate,
    string? Status = null);
