namespace TRAMSAPI.Application.DTOs.Common;

/// <summary>
/// Standard API response envelope returned by controllers.
/// </summary>
public class ApiResponse<T>
{
    public bool Success { get; init; }
    public string Message { get; init; } = string.Empty;
    public T? Data { get; init; }

    public static ApiResponse<T> Ok(T data, string message = "Success") => new()
    {
        Success = true,
        Message = message,
        Data = data
    };

    public static ApiResponse<T> Fail(string message) => new()
    {
        Success = false,
        Message = message,
        Data = default
    };
}

/// <summary>
/// Represents an application service operation result paired with an HTTP status code.
/// </summary>
public sealed class MaintenanceResult<T>
{
    public int StatusCode { get; }
    public ApiResponse<T> Response { get; }

    private MaintenanceResult(int statusCode, ApiResponse<T> response)
    {
        StatusCode = statusCode;
        Response = response;
    }

    public static MaintenanceResult<T> Ok(T data, string message = "Success") =>
        new(200, ApiResponse<T>.Ok(data, message));

    public static MaintenanceResult<T> Created(T data, string message = "Created successfully.") =>
        new(201, ApiResponse<T>.Ok(data, message));

    public static MaintenanceResult<T> BadRequest(string message) =>
        new(400, ApiResponse<T>.Fail(message));

    public static MaintenanceResult<T> NotFound(string message) =>
        new(404, ApiResponse<T>.Fail(message));

    public static MaintenanceResult<T> Conflict(string message) =>
        new(409, ApiResponse<T>.Fail(message));

    public static MaintenanceResult<T> InternalServerError(string message) =>
        new(500, ApiResponse<T>.Fail(message));
}
