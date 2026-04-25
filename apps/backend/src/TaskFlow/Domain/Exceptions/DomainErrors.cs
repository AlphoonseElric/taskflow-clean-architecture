using TaskFlow.Domain.ValueObjects;

namespace TaskFlow.Domain.Exceptions;

/// <summary>Base class for all domain validation errors.</summary>
public abstract class DomainError
{
    /// <summary>Initializes a domain error with a code and message.</summary>
    /// <param name="code">Machine-readable error code.</param>
    /// <param name="message">Human-readable description.</param>
    protected DomainError(string code, string message)
    {
        Code = code;
        Message = message;
    }

    /// <summary>Gets the machine-readable error code.</summary>
    public string Code { get; }

    /// <summary>Gets the human-readable error description.</summary>
    public string Message { get; }
}

/// <summary>Exception thrown when a domain invariant is violated.</summary>
[Serializable]
public sealed class DomainException : Exception
{
    /// <summary>Initializes a new instance with the domain error that caused it.</summary>
    /// <param name="cause">The domain error that triggered this exception.</param>
    public DomainException(DomainError cause) : base(NotNull(cause).Message) => Cause = cause;

    /// <summary>Initializes a new instance.</summary>
    public DomainException() { }

    /// <summary>Initializes a new instance with a message.</summary>
    /// <param name="message">The error message.</param>
    public DomainException(string message) : base(message) { }

    /// <summary>Initializes a new instance with a message and an inner exception.</summary>
    /// <param name="message">The error message.</param>
    /// <param name="inner">The exception that caused this one.</param>
    public DomainException(string message, Exception inner) : base(message, inner) { }

    /// <summary>Gets the domain error that caused this exception, if any.</summary>
    public DomainError? Cause { get; }

    private static DomainError NotNull(DomainError cause)
    {
        ArgumentNullException.ThrowIfNull(cause);
        return cause;
    }
}

/// <summary>Raised when an email address fails format validation.</summary>
public sealed class InvalidEmailError : DomainError
{
    /// <summary>Initializes the error for the given invalid value.</summary>
    /// <param name="value">The invalid email string.</param>
    public InvalidEmailError(string value)
        : base("Email.Invalid", $"'{value}' is not a valid email address.") { }
}

/// <summary>Raised when a task title is empty or exceeds 200 characters.</summary>
public sealed class InvalidTitleError : DomainError
{
    /// <summary>Initializes the error.</summary>
    public InvalidTitleError()
        : base("Task.Title.Invalid", "Task title must be between 1 and 200 characters.") { }
}

/// <summary>Raised when an invalid status transition is attempted on a task.</summary>
public sealed class InvalidStatusTransitionError : DomainError
{
    /// <summary>Initializes the error for the attempted transition.</summary>
    /// <param name="from">The current status.</param>
    /// <param name="to">The target status that is not allowed.</param>
    public InvalidStatusTransitionError(TaskItemStatus from, TaskItemStatus to)
        : base(
            "Task.Status.InvalidTransition",
            $"Cannot transition task status from '{from}' to '{to}'.") { }
}
