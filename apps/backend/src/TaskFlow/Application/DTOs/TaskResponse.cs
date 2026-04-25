using TaskFlow.Domain.Entities;

namespace TaskFlow.Application.DTOs;

/// <summary>Read model returned by task queries.</summary>
public sealed record TaskResponse(
    Guid Id,
    Guid UserId,
    string Title,
    string? Description,
    string Status,
    DateTimeOffset? DueDate,
    DateTimeOffset CreatedAt,
    DateTimeOffset UpdatedAt)
{
    /// <summary>Maps a <see cref="TaskItem"/> domain entity to a <see cref="TaskResponse"/>.</summary>
    public static TaskResponse FromDomain(TaskItem task)
    {
        ArgumentNullException.ThrowIfNull(task);
        return new(
            task.Id, task.UserId, task.Title, task.Description,
            task.Status.ToString(), task.DueDate, task.CreatedAt, task.UpdatedAt);
    }
}
