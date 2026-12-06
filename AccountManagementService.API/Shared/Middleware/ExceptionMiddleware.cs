using System.Data;
using AccountManagementService.CrossCutting.Attributes;

namespace AccountManagementService.API.Shared.Middleware
{
    /// <summary>
    /// Global exception handler. Logs full details server-side; returns only a generic,
    /// correlated message to the client (no stack traces, ORA- errors or internals).
    /// </summary>
    [NoLog]
    public class ExceptionMiddleware(RequestDelegate next, ILogger<ExceptionMiddleware> logger)
    {
        public async Task InvokeAsync(HttpContext context)
        {
            try
            {
                await next(context);
            }
            catch (Exception ex) when (!context.Response.HasStarted)
            {
                var correlationId = context.Items["CorrelationId"]?.ToString() ?? context.TraceIdentifier;
                logger.LogError(ex, "Unhandled exception. CorrelationId: {CorrelationId}", correlationId);

                var (statusCode, errorCode, message) = ex switch
                {
                    UnauthorizedAccessException => (StatusCodes.Status403Forbidden, "FORBIDDEN", "Operation not permitted."),
                    KeyNotFoundException => (StatusCodes.Status404NotFound, "NOT_FOUND", "Resource not found."),
                    ArgumentException => (StatusCodes.Status400BadRequest, "BAD_REQUEST", "Invalid request."),
                    InvalidOperationException => (StatusCodes.Status422UnprocessableEntity, "BUSINESS_RULE", "The request could not be processed."),
                    DataException => (StatusCodes.Status503ServiceUnavailable, "DB_UNAVAILABLE", "Service temporarily unavailable."),
                    OperationCanceledException => (StatusCodes.Status499ClientClosedRequest, "CANCELLED", "Request cancelled."),
                    _ => (StatusCodes.Status500InternalServerError, "INTERNAL_ERROR", "An unexpected error occurred.")
                };

                context.Response.Clear();
                context.Response.StatusCode = statusCode;
                await context.Response.WriteAsJsonAsync(new { errorCode, message, correlationId });
            }
        }
    }
}
