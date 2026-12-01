using System.Net;
using System.Text.Json;

namespace TRAMSAPI.Web.Middleware;

public class GlobalExceptionMiddleware
{
    private readonly RequestDelegate _next;
    private readonly ILogger<GlobalExceptionMiddleware> _logger;

    public GlobalExceptionMiddleware(RequestDelegate next, ILogger<GlobalExceptionMiddleware> logger)
    {
        _next = next;
        _logger = logger;
    }

    public async Task InvokeAsync(HttpContext context)
    {
        try
        {
            await _next(context);
        }
        catch (Exception ex)
        {
            await HandleExceptionAsync(context, ex);
        }
    }

    private Task HandleExceptionAsync(HttpContext context, Exception ex)
    {
        context.Response.ContentType = "application/json";

        var statusCode = ex switch
        {
            ArgumentException => HttpStatusCode.BadRequest,
            UnauthorizedAccessException => HttpStatusCode.Forbidden,
            KeyNotFoundException => HttpStatusCode.NotFound,
            InvalidOperationException => HttpStatusCode.Conflict,
            _ => HttpStatusCode.InternalServerError
        };

        context.Response.StatusCode = (int)statusCode;

        if (statusCode == HttpStatusCode.InternalServerError)
        {
            var traceId = context.TraceIdentifier;
            _logger.LogError(ex, ">>> [UNHANDLED EXCEPTION] TraceId: {TraceId} | Error: {Message}", traceId, ex.Message);

            var errorResponse = new
            {
                statusCode = 500,
                error = "InternalServerError",
                message = "An unexpected error occurred while processing your request. Please contact support.",
                traceId
            };

            return context.Response.WriteAsync(JsonSerializer.Serialize(errorResponse));
        }

        _logger.LogWarning(">>> [REQUEST EXCEPTION] Status {StatusCode} | Error: {Message}", (int)statusCode, ex.Message);
        return context.Response.WriteAsync(JsonSerializer.Serialize(new { message = ex.Message }));
    }
}
