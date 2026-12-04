namespace TRAMSAPI.Application.DTOs.Common;

/// <summary>
/// Unified API response envelope returned by all controllers and middleware.
/// </summary>
public class ApiResponse<T>
{
    public bool Success { get; init; }
    public int StatusCode { get; init; }
    public string Message { get; init; } = string.Empty;
    public T? Data { get; init; }
    public IReadOnlyList<string>? Errors { get; init; }
    public string? TraceId { get; init; }
    public DateTime Timestamp { get; init; } = DateTime.UtcNow;

    public static ApiResponse<T> Ok(T data, string message = "Success", int statusCode = 200) => new()
    {
        Success = true,
        StatusCode = statusCode,
        Message = message,
        Data = data,
        Errors = null
    };

    public static ApiResponse<T> Fail(
        string message,
        int statusCode = 400,
        IReadOnlyList<string>? errors = null,
        string? traceId = null) => new()
    {
        Success = false,
        StatusCode = statusCode,
        Message = message,
        Data = default,
        Errors = errors is { Count: > 0 } ? errors : new[] { message },
        TraceId = traceId
    };
}

/// <summary>
/// Non-generic API response envelope for endpoints without a typed payload.
/// </summary>
public class ApiResponse : ApiResponse<object?>
{
    public static ApiResponse Ok(string message = "Success", int statusCode = 200) => new()
    {
        Success = true,
        StatusCode = statusCode,
        Message = message,
        Data = null,
        Errors = null
    };

    public new static ApiResponse Fail(
        string message,
        int statusCode = 400,
        IReadOnlyList<string>? errors = null,
        string? traceId = null) => new()
    {
        Success = false,
        StatusCode = statusCode,
        Message = message,
        Data = null,
        Errors = errors is { Count: > 0 } ? errors : new[] { message },
        TraceId = traceId
    };
}
