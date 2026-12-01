using Serilog.Context;

namespace WebAPI.Middleware;

public class LogContextMiddleware(RequestDelegate next)
{
    public async Task InvokeAsync(HttpContext context)
    {
        var clientIp = context.Request.Headers["CF-Connecting-IP"].FirstOrDefault() ??
            context.Connection.RemoteIpAddress?.ToString() ??
            "unknown";
        var method = context.Request.Method;
        var path = context.Request.Path.Value ?? "unknown";
        using (LogContext.PushProperty("ClientIP", clientIp))
            using (LogContext.PushProperty("RequestMethod", method))
                using (LogContext.PushProperty("RequestPath", path))
                {
                    await next(context).ConfigureAwait(false);
                }
    }
}
