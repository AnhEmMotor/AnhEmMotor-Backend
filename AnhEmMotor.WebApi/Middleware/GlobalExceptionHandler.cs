using Application.Common.Models;
using Microsoft.AspNetCore.Diagnostics;

namespace WebAPI.Middleware;

public partial class GlobalExceptionHandler(IWebHostEnvironment environment, ILogger<GlobalExceptionHandler> logger) : IExceptionHandler
{
    [LoggerMessage(Level = LogLevel.Error, Message = "CRITICAL: An unhandled exception occurred. TraceId: {TraceId}")]
    private partial void LogUnhandledException(Exception exception, string traceId);

    public async ValueTask<bool> TryHandleAsync(
        HttpContext httpContext,
        Exception exception,
        CancellationToken cancellationToken)
    {
        LogUnhandledException(exception, httpContext.TraceIdentifier);
        var errorResponse = environment.IsDevelopment() || environment.IsEnvironment("Test")
            ? ErrorResponse.CreateDevelopmentError(exception)
            : ErrorResponse.CreateProductionError("An unexpected system error occurred. Please contact support.");
        httpContext.Response.ContentType = "application/json";
        httpContext.Response.StatusCode = StatusCodes.Status500InternalServerError;
        await httpContext.Response.WriteAsJsonAsync(errorResponse, cancellationToken).ConfigureAwait(false);
        return true;
    }
}
