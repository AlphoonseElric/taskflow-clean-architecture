namespace TaskFlow.Domain.ValueObjects;

/// <summary>Represents the lifecycle status of a task.</summary>
public enum TaskItemStatus
{
    /// <summary>Task has not been started yet.</summary>
    Pending,

    /// <summary>Task is currently being worked on.</summary>
    InProgress,

    /// <summary>Task has been completed.</summary>
    Done,
}
