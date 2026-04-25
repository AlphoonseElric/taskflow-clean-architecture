using System.Text.RegularExpressions;
using TaskFlow.Domain.Exceptions;

namespace TaskFlow.Domain.ValueObjects;

/// <summary>Validated, normalized email address value object.</summary>
public sealed partial class Email : IEquatable<Email>
{
    [GeneratedRegex(@"^[^@\s]+@[^@\s]+\.[^@\s]+$", RegexOptions.IgnoreCase)]
    private static partial Regex EmailRegex();

    private Email(string value) => Value = value;

    /// <summary>Gets the normalized (trimmed, lowercase) email address.</summary>
    public string Value { get; }

    /// <summary>Creates a validated, normalized <see cref="Email"/> from a raw string.</summary>
    /// <param name="value">The raw email string to validate.</param>
    /// <returns>A normalized <see cref="Email"/> instance.</returns>
    /// <exception cref="DomainException">
    ///   Thrown with <see cref="InvalidEmailError"/> when <paramref name="value"/> is empty or
    ///   does not match the expected RFC format.
    /// </exception>
    public static Email Create(string value)
    {
        ArgumentNullException.ThrowIfNull(value);
        var trimmed = value.Trim();
        if (trimmed.Length == 0 || !EmailRegex().IsMatch(trimmed))
            throw new DomainException(new InvalidEmailError(value));

        return new Email(trimmed.ToLowerInvariant());
    }

    /// <inheritdoc/>
    public bool Equals(Email? other) => other is not null && Value == other.Value;

    /// <inheritdoc/>
    public override bool Equals(object? obj) => obj is Email other && Equals(other);

    /// <inheritdoc/>
    public override int GetHashCode() => Value.GetHashCode(StringComparison.Ordinal);

    /// <inheritdoc/>
    public override string ToString() => Value;
}
