namespace ERP.Application.Common;

// Simple result type - keeping it minimal for now
// Full functional stuff (Map, Bind, Match) can be added later if needed
public class Result
{
    public bool IsSuccess { get; }
    public bool IsFailure => !IsSuccess;
    public string? ErrorCode { get; }
    public string? ErrorDescription { get; }

    private Result(bool isSuccess, string? errorCode, string? errorDescription)
    {
        if (isSuccess && (errorCode is not null || errorDescription is not null))
            throw new InvalidOperationException("Successful result can't have errors");

        if (!isSuccess && string.IsNullOrWhiteSpace(errorCode))
            throw new InvalidOperationException("Failed result must have error code");

        IsSuccess = isSuccess;
        ErrorCode = errorCode;
        ErrorDescription = errorDescription;
    }

    public static Result Success() => new(true, null, null);
    public static Result Failure(string errorCode, string errorDescription) =>
        new(false, errorCode, errorDescription);

    // Tuple implicit conversion for convenience
    public static implicit operator Result((string Code, string Description) error) =>
        Failure(error.Code, error.Description);
}

// Generic version
public class Result<T>
{
    public bool IsSuccess { get; }
    public bool IsFailure => !IsSuccess;
    public T? Value { get; }
    public string? ErrorCode { get; }
    public string? ErrorDescription { get; }

    private Result(bool isSuccess, T? value, string? errorCode, string? errorDescription)
    {
        if (isSuccess && (errorCode is not null || errorDescription is not null))
            throw new InvalidOperationException("Successful result can't have errors");

        if (!isSuccess && string.IsNullOrWhiteSpace(errorCode))
            throw new InvalidOperationException("Failed result must have error code");

        IsSuccess = isSuccess;
        Value = value;
        ErrorCode = errorCode;
        ErrorDescription = errorDescription;
    }

    public static Result<T> Success(T value) => new(true, value, null, null);
    public static Result<T> Failure(string errorCode, string errorDescription) =>
        new(false, default, errorCode, errorDescription);

    public static implicit operator Result<T>(T value) => Success(value);
    public static implicit operator Result<T>((string Code, string Description) error) =>
        Failure(error.Code, error.Description);

    // Basic map - more complex stuff not needed yet
    public Result<TResult> Map<TResult>(Func<T, TResult> map) =>
        IsSuccess ? Result<TResult>.Success(map(Value!)) : Result<TResult>.Failure(ErrorCode!, ErrorDescription!);
}