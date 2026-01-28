using System.Net;
using System.Text.Json;
using RestfulApi.Models.DTOs;

namespace RestfulApi.Middleware;

/// <summary>
/// Centralized error handling middleware.
/// REST Principle: Consistent error response format across all endpoints makes
/// it easier for clients to handle errors predictably. This middleware catches
/// unhandled exceptions and formats them according to RFC 7807 Problem Details standard.
/// 
/// Why middleware instead of try-catch in each controller?
/// - DRY (Don't Repeat Yourself): Error handling logic in one place
/// - Consistency: All errors follow the same format
/// - Separation of concerns: Controllers focus on HTTP, middleware handles errors
/// - Scalability: Easy to add logging, monitoring, etc. in one place
/// </summary>
public class ErrorHandlingMiddleware
{
    private readonly RequestDelegate _next;
    private readonly ILogger<ErrorHandlingMiddleware> _logger;
    
    public ErrorHandlingMiddleware(RequestDelegate next, ILogger<ErrorHandlingMiddleware> logger)
    {
        _next = next;
        _logger = logger;
    }
    
    /// <summary>
    /// Invokes the middleware pipeline and catches any unhandled exceptions.
    /// REST Principle: This ensures that even unexpected errors return a proper
    /// JSON error response instead of HTML error pages or raw exceptions.
    /// </summary>
    public async Task InvokeAsync(HttpContext context)
    {
        try
        {
            // REST Principle: Continue to the next middleware/endpoint.
            // If an exception occurs downstream, it will bubble up and be caught here.
            await _next(context);
        }
        catch (Exception ex)
        {
            // REST Principle: Log the exception for debugging/monitoring,
            // but don't expose internal details to clients (security best practice).
            _logger.LogError(ex, "An unhandled exception occurred: {Message}", ex.Message);
            
            // REST Principle: Format the error response consistently.
            await HandleExceptionAsync(context, ex);
        }
    }
    
    /// <summary>
    /// Handles exceptions and creates a standardized error response.
    /// REST Principle: All errors return the same ErrorResponse structure,
    /// making it easy for clients to parse and handle errors uniformly.
    /// </summary>
    private static async Task HandleExceptionAsync(HttpContext context, Exception exception)
    {
        // REST Principle: Determine appropriate HTTP status code based on exception type.
        // This allows different exception types to map to different status codes.
        // Note: ArgumentNullException is checked before ArgumentException since it's a subclass.
        var statusCode = exception switch
        {
            ArgumentNullException => HttpStatusCode.BadRequest, // 400
            ArgumentException => HttpStatusCode.BadRequest, // 400
            KeyNotFoundException => HttpStatusCode.NotFound, // 404
            UnauthorizedAccessException => HttpStatusCode.Unauthorized, // 401
            NotImplementedException => HttpStatusCode.NotImplemented, // 501
            _ => HttpStatusCode.InternalServerError // 500
        };
        
        // REST Principle: Create error response following RFC 7807 Problem Details format.
        var errorResponse = new ErrorResponse
        {
            Type = GetErrorTypeUri(statusCode),
            Title = GetErrorTitle(statusCode),
            Status = (int)statusCode,
            Detail = exception.Message,
            Instance = context.Request.Path
        };
        
        // REST Principle: Set response content type and status code.
        context.Response.ContentType = "application/json";
        context.Response.StatusCode = (int)statusCode;
        
        // REST Principle: Serialize error response to JSON.
        // In production, you might want to hide exception details in non-development environments.
        var jsonOptions = new JsonSerializerOptions
        {
            PropertyNamingPolicy = JsonNamingPolicy.CamelCase,
            WriteIndented = true
        };
        
        var json = JsonSerializer.Serialize(errorResponse, jsonOptions);
        await context.Response.WriteAsync(json);
    }
    
    /// <summary>
    /// Gets the RFC 7231 error type URI for the status code.
    /// REST Principle: Error type URIs help clients understand the error category
    /// programmatically, supporting better error handling logic.
    /// </summary>
    private static string GetErrorTypeUri(HttpStatusCode statusCode)
    {
        return statusCode switch
        {
            HttpStatusCode.BadRequest => "https://tools.ietf.org/html/rfc7231#section-6.5.1",
            HttpStatusCode.Unauthorized => "https://tools.ietf.org/html/rfc7235#section-3.1",
            HttpStatusCode.Forbidden => "https://tools.ietf.org/html/rfc7231#section-6.5.3",
            HttpStatusCode.NotFound => "https://tools.ietf.org/html/rfc7231#section-6.5.4",
            HttpStatusCode.InternalServerError => "https://tools.ietf.org/html/rfc7231#section-6.6.1",
            _ => "https://tools.ietf.org/html/rfc7231#section-6.6.1"
        };
    }
    
    /// <summary>
    /// Gets a human-readable error title for the status code.
    /// REST Principle: Error titles provide quick context about what went wrong,
    /// complementing the detailed error message.
    /// </summary>
    private static string GetErrorTitle(HttpStatusCode statusCode)
    {
        return statusCode switch
        {
            HttpStatusCode.BadRequest => "Bad Request",
            HttpStatusCode.Unauthorized => "Unauthorized",
            HttpStatusCode.Forbidden => "Forbidden",
            HttpStatusCode.NotFound => "Not Found",
            HttpStatusCode.InternalServerError => "Internal Server Error",
            _ => "An error occurred"
        };
    }
}
