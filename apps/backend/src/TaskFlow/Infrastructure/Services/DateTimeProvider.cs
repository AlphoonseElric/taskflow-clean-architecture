using TaskFlow.Application.Interfaces;

namespace TaskFlow.Infrastructure.Services;

/// <summary>System clock implementation of <see cref="IDateTimeProvider"/>.</summary>
public sealed class DateTimeProvider : IDateTimeProvider
{
    /// <summary>Gets the current UTC date and time.</summary>
    public DateTimeOffset UtcNow => DateTimeOffset.UtcNow;
}
