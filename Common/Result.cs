namespace MovieApi.Common;

/// <summary>
/// Represents the result of an operation that can succeed or fail
/// </summary>
/// <typeparam name="T">The type of the value returned on success</typeparam>
public class Result<T>
{
    public bool IsSuccess { get; }
    public T? Value { get; }
    public string? Error { get; }
    public List<string>? Errors { get; }

    private Result(bool isSuccess, T? value, string? error, List<string>? errors)
    {
        IsSuccess = isSuccess;
        Value = value;
        Error = error;
        Errors = errors;
    }

    /// <summary>
    /// Creates a successful result with a value
    /// </summary>
    public static Result<T> Success(T value) => new(true, value, null, null);

    /// <summary>
    /// Creates a failed result with a single error message
    /// </summary>
    public static Result<T> Failure(string error) => new(false, default, error, null);

    /// <summary>
    /// Creates a failed result with multiple error messages
    /// </summary>
    public static Result<T> Failure(List<string> errors) => new(false, default, null, errors);

    /// <summary>
    /// Gets all error messages (combines single error and multiple errors)
    /// </summary>
    public List<string> GetAllErrors()
    {
        if (Errors != null && Errors.Any())
            return Errors;

        if (!string.IsNullOrEmpty(Error))
            return new List<string> { Error };

        return new List<string>();
    }
}

/// <summary>
/// Represents the result of an operation that doesn't return a value
/// </summary>
public class Result
{
    public bool IsSuccess { get; }
    public string? Error { get; }
    public List<string>? Errors { get; }

    private Result(bool isSuccess, string? error, List<string>? errors)
    {
        IsSuccess = isSuccess;
        Error = error;
        Errors = errors;
    }

    /// <summary>
    /// Creates a successful result
    /// </summary>
    public static Result Success() => new(true, null, null);

    /// <summary>
    /// Creates a failed result with a single error message
    /// </summary>
    public static Result Failure(string error) => new(false, error, null);

    /// <summary>
    /// Creates a failed result with multiple error messages
    /// </summary>
    public static Result Failure(List<string> errors) => new(false, null, errors);

    /// <summary>
    /// Gets all error messages (combines single error and multiple errors)
    /// </summary>
    public List<string> GetAllErrors()
    {
        if (Errors != null && Errors.Any())
            return Errors;

        if (!string.IsNullOrEmpty(Error))
            return new List<string> { Error };

        return new List<string>();
    }
}
