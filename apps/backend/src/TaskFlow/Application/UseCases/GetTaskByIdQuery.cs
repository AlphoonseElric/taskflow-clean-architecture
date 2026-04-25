namespace TaskFlow.Application.UseCases;

/// <summary>Query to retrieve a single task by its identifier.</summary>
public sealed record GetTaskByIdQuery(Guid TaskId);
