namespace TRAMSAPI.Application.DTOs.Common;

public enum ServiceErrorType
{
    None = 0,
    Validation = 1,
    NotFound = 2,
    Conflict = 3,
    Unauthorized = 4,
    InternalError = 5
}

public class ServiceResult<T>
{
    public bool Success { get; init; }
    public ServiceErrorType ErrorType { get; init; }
    public string Message { get; init; } = string.Empty;
    public T? Data { get; init; }

    public static ServiceResult<T> Ok(T data, string message = "Success") => new()
    {
        Success = true,
        ErrorType = ServiceErrorType.None,
        Message = message,
        Data = data
    };

    public static ServiceResult<T> Fail(ServiceErrorType errorType, string message) => new()
    {
        Success = false,
        ErrorType = errorType,
        Message = message
    };
}
