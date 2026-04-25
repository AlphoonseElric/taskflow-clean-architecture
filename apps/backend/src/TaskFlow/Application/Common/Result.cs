using System.Diagnostics.CodeAnalysis;

namespace TaskFlow.Application.Common;

/// <summary>Represents the outcome of an operation that returns no value.</summary>
public sealed class Result
{
    private Result(bool isSuccess, Error? error) { IsSuccess = isSuccess; Error = error; }

    /// <summary>Gets a value indicating whether the operation succeeded.</summary>
    [MemberNotNullWhen(false, nameof(Error))]
    public bool IsSuccess { get; }

    /// <summary>Gets a value indicating whether the operation failed.</summary>
    [MemberNotNullWhen(true, nameof(Error))]
    public bool IsFailure => !IsSuccess;

    /// <summary>Gets the failure error; <see langword="null"/> on success.</summary>
    public Error? Error { get; }

    /// <summary>Returns a successful result.</summary>
    public static Result Success() => new(true, null);

    /// <summary>Returns a failure result carrying <paramref name="error"/>.</summary>
    public static Result Failure(Error error) => new(false, error);

    /// <summary>Implicitly wraps an error in a failure <see cref="Result"/>.</summary>
    public static implicit operator Result(Error error) => Failure(error);
}

/// <summary>Represents the outcome of an operation that returns a value of type <typeparamref name="T"/>.</summary>
/// <typeparam name="T">The type of the success value.</typeparam>
public sealed class Result<T>
{
    private Result(T? value, Error? error) { Value = value; Error = error; IsSuccess = error is null; }

    /// <summary>Gets a value indicating whether the operation succeeded.</summary>
    [MemberNotNullWhen(true, nameof(Value))]
    [MemberNotNullWhen(false, nameof(Error))]
    public bool IsSuccess { get; }

    /// <summary>Gets a value indicating whether the operation failed.</summary>
    [MemberNotNullWhen(false, nameof(Value))]
    [MemberNotNullWhen(true, nameof(Error))]
    public bool IsFailure => !IsSuccess;

    /// <summary>Gets the success value; <see langword="null"/> on failure.</summary>
    public T? Value { get; }

    /// <summary>Gets the failure error; <see langword="null"/> on success.</summary>
    public Error? Error { get; }

    /// <summary>Creates a successful result wrapping <paramref name="value"/>.</summary>
    public static Result<T> Success(T value) => new(value, null);

    /// <summary>Creates a failure result wrapping <paramref name="error"/>.</summary>
    public static Result<T> Failure(Error error) => new(default, error);

    /// <summary>Implicitly wraps a value in a successful <see cref="Result{T}"/>.</summary>
    public static implicit operator Result<T>(T value) => Success(value);

    /// <summary>Implicitly wraps an error in a failure <see cref="Result{T}"/>.</summary>
    public static implicit operator Result<T>(Error error) => Failure(error);
}
