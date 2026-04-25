namespace TaskFlow.Application.UseCases;

/// <summary>Request to permanently delete a task.</summary>
public sealed record DeleteTaskCommand(Guid TaskId);
