namespace TaskFlow.Application.Interfaces;

/// <summary>Testable clock abstraction.</summary>
public interface IDateTimeProvider
{
    /// <summary>Gets the current UTC date and time.</summary>
    DateTimeOffset UtcNow { get; }
}
