using TaskFlow.Domain.Exceptions;
using TaskFlow.Domain.ValueObjects;

namespace TaskFlow.Domain.Entities;

/// <summary>Represents a user task in the system.</summary>
public sealed class TaskItem : Entity<Guid>
{
    private TaskItem(
        Guid id,
        Guid userId,
        string title,
        string? description,
        TaskItemStatus status,
        DateTimeOffset? dueDate,
        DateTimeOffset createdAt,
        DateTimeOffset updatedAt) : base(id)
    {
        UserId = userId;
        Title = title;
        Description = description;
        Status = status;
        DueDate = dueDate;
        CreatedAt = createdAt;
        UpdatedAt = updatedAt;
    }

    /// <summary>Gets the identifier of the user who owns this task.</summary>
    public Guid UserId { get; }

    /// <summary>Gets the task title (1–200 characters).</summary>
    public string Title { get; private set; }

    /// <summary>Gets the optional free-text description.</summary>
    public string? Description { get; private set; }

    /// <summary>Gets the current lifecycle status.</summary>
    public TaskItemStatus Status { get; private set; }

    /// <summary>Gets the optional due date.</summary>
    public DateTimeOffset? DueDate { get; private set; }

    /// <summary>Gets the UTC timestamp when this task was created.</summary>
    public DateTimeOffset CreatedAt { get; }

    /// <summary>Gets the UTC timestamp of the most recent update.</summary>
    public DateTimeOffset UpdatedAt { get; private set; }

    /// <summary>
    ///   Creates a new <see cref="TaskItem"/>, enforcing the title invariant.
    /// </summary>
    /// <exception cref="DomainException">
    ///   Thrown with <see cref="InvalidTitleError"/> when the title is empty or exceeds 200 chars.
    /// </exception>
    public static TaskItem Create(
        Guid id,
        Guid userId,
        string title,
        string? description,
        DateTimeOffset? dueDate,
        DateTimeOffset now,
        TaskItemStatus status = TaskItemStatus.Pending)
    {
        ValidateTitle(title);
        return new TaskItem(id, userId, title, description, status, dueDate, now, now);
    }

    /// <summary>Updates the mutable fields of the task, re-enforcing the title invariant.</summary>
    /// <exception cref="DomainException">
    ///   Thrown with <see cref="InvalidTitleError"/> when the new title is invalid.
    /// </exception>
    public void Update(string title, string? description, DateTimeOffset? dueDate, DateTimeOffset now)
    {
        ValidateTitle(title);
        Title = title;
        Description = description;
        DueDate = dueDate;
        UpdatedAt = now;
    }

    /// <summary>
    ///   Transitions the task to a new <paramref name="to"/> status, enforcing the rule
    ///   that <see cref="TaskItemStatus.Done"/> cannot revert to <see cref="TaskItemStatus.Pending"/>.
    /// </summary>
    /// <exception cref="DomainException">
    ///   Thrown with <see cref="InvalidStatusTransitionError"/> when the transition is forbidden.
    /// </exception>
    public void Transition(TaskItemStatus to, DateTimeOffset now)
    {
        if (Status == TaskItemStatus.Done && to == TaskItemStatus.Pending)
            throw new DomainException(new InvalidStatusTransitionError(Status, to));

        Status = to;
        UpdatedAt = now;
    }

    /// <summary>
    ///   Reconstitutes a <see cref="TaskItem"/> from persisted data without applying creation invariants.
    ///   For use by repository mappers only.
    /// </summary>
    internal static TaskItem Reconstitute(
        Guid id, Guid userId, string title, string? description,
        TaskItemStatus status, DateTimeOffset? dueDate,
        DateTimeOffset createdAt, DateTimeOffset updatedAt) =>
        new(id, userId, title, description, status, dueDate, createdAt, updatedAt);

    private static void ValidateTitle(string title)
    {
        ArgumentNullException.ThrowIfNull(title);
        if (title.Trim().Length == 0 || title.Length > 200)
            throw new DomainException(new InvalidTitleError());
    }
}
