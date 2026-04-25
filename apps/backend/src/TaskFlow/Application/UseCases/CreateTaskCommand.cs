namespace TaskFlow.Application.UseCases;

/// <summary>Request to create a new task for the current user.</summary>
public sealed record CreateTaskCommand(
    string Title,
    string? Description,
    DateTimeOffset? DueDate,
    string? Status = null);
