namespace ERP.Application.Common;

// API response wrapper for consistent response format across all endpoints
public class ApiResponse<T>
{
    public bool IsSuccess { get; init; }
    public string Message { get; init; } = string.Empty;
    public T? Data { get; init; }
    public IReadOnlyList<string> Errors { get; init; } = Array.Empty<string>();
    public int StatusCode { get; init; }
    public DateTime Timestamp { get; init; } = DateTime.UtcNow;

    public static ApiResponse<T> Success(T data, string message = "Operation completed successfully.", int statusCode = 200)
    {
        return new ApiResponse<T>
        {
            IsSuccess = true,
            Message = message,
            Data = data,
            StatusCode = statusCode
        };
    }

    public static ApiResponse<T> Fail(
        string message = "Operation failed.",
        IReadOnlyList<string>? errors = null,
        int statusCode = 400)
    {
        return new ApiResponse<T>
        {
            IsSuccess = false,
            Message = message,
            Errors = errors ?? Array.Empty<string>(),
            StatusCode = statusCode
        };
    }

    public static ApiResponse<T> NotFound(string message = "The requested resource was not found.")
    {
        return new ApiResponse<T>
        {
            IsSuccess = false,
            Message = message,
            StatusCode = 404
        };
    }
}

// Non-generic version for operations without return data
public class ApiResponse
{
    public bool IsSuccess { get; init; }
    public string Message { get; init; } = string.Empty;
    public IReadOnlyList<string> Errors { get; init; } = Array.Empty<string>();
    public int StatusCode { get; init; }
    public DateTime Timestamp { get; init; } = DateTime.UtcNow;

    public static ApiResponse Success(string message = "Operation completed successfully.", int statusCode = 200)
    {
        return new ApiResponse
        {
            IsSuccess = true,
            Message = message,
            StatusCode = statusCode
        };
    }

    public static ApiResponse Fail(
        string message = "Operation failed.",
        IReadOnlyList<string>? errors = null,
        int statusCode = 400)
    {
        return new ApiResponse
        {
            IsSuccess = false,
            Message = message,
            Errors = errors ?? Array.Empty<string>(),
            StatusCode = statusCode
        };
    }

    public static ApiResponse NotFound(string message = "The requested resource was not found.")
    {
        return new ApiResponse
        {
            IsSuccess = false,
            Message = message,
            StatusCode = 404
        };
    }
}