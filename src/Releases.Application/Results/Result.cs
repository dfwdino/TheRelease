namespace Releases.Application.Results;

/// <summary>
/// Represents the outcome of any operation that can succeed or fail.
/// Used by every service and repository method so callers never rely on exceptions
/// for expected failure paths (validation errors, not found, lockout, etc.).
///
/// Usage:
///   Result.Ok()                        -- success, no data
///   Result.Ok(value)                   -- success with data
///   Result.Fail("reason")              -- failure with a user-facing message
///   Result&lt;T&gt;.Fail("reason")          -- typed failure
/// </summary>
public class Result
{
    protected Result(bool isSuccess, string? error)
    {
        IsSuccess = isSuccess;
        Error = error;
    }

    public bool IsSuccess { get; }

    // True when IsSuccess is false. Convenience for callers -- avoids !result.IsSuccess everywhere.
    public bool IsFailure => !IsSuccess;

    // User-facing error message. Null on success.
    public string? Error { get; }

    public static Result Ok() => new(true, null);
    public static Result Fail(string error) => new(false, error);

    // Typed convenience methods so callers don't need to use the generic type directly.
    public static Result<T> Ok<T>(T value) => Result<T>.Ok(value);
    public static Result<T> Fail<T>(string error) => Result<T>.Fail(error);
}

/// <summary>
/// Result that carries a value on success.
/// Value is null on failure -- always check IsSuccess before accessing Value.
/// </summary>
public sealed class Result<T> : Result
{
    private Result(bool isSuccess, T? value, string? error)
        : base(isSuccess, error)
    {
        Value = value;
    }

    // Non-null when IsSuccess is true.
    public T? Value { get; }

    public static Result<T> Ok(T value) => new(true, value, null);
    public static new Result<T> Fail(string error) => new(false, default, error);
}
