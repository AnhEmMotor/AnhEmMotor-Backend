using Microsoft.AspNetCore.HttpOverrides;
using System.Net;
using System.Threading.RateLimiting;

namespace WebAPI.Extensions;

public static class RateLimitingExtensions
{
    public static IServiceCollection AddRateLimitingServices(this IServiceCollection services)
    {
        services.Configure<ForwardedHeadersOptions>(
            options =>
            {
                options.ForwardedHeaders = ForwardedHeaders.XForwardedFor | ForwardedHeaders.XForwardedProto;
                options.KnownIPNetworks.Clear();
                options.KnownProxies.Clear();
            });
        services.AddRateLimiter(
            options =>
            {
                options.OnRejected = async (context, token) =>
                {
                    context.HttpContext.Response.StatusCode = StatusCodes.Status429TooManyRequests;
                    await context.HttpContext.Response.WriteAsync("Busy", token).ConfigureAwait(false);
                };
                options.AddPolicy(
                    policyName: "public_api",
                    partitioner: httpContext =>
                    {
                        if (IsLoopback(httpContext))
                        {
                            return RateLimitPartition.GetNoLimiter(string.Empty);
                        }
                        var remoteIp = httpContext.Request.Headers["CF-Connecting-IP"].FirstOrDefault() ??
                            httpContext.Connection.RemoteIpAddress?.ToString() ??
                            "unknown";
                        return RateLimitPartition.GetFixedWindowLimiter(
                            partitionKey: remoteIp,
                            factory: _ => new FixedWindowRateLimiterOptions
                                    {
                                        PermitLimit = 5,
                                        Window = TimeSpan.FromSeconds(1),
                                        QueueLimit = 0,
                                        AutoReplenishment = true
                                    });
                    });
                options.AddPolicy(
                    policyName: "auth_api",
                    partitioner: httpContext =>
                    {
                        if (IsLoopback(httpContext))
                        {
                            return RateLimitPartition.GetNoLimiter(string.Empty);
                        }
                        var remoteIp = httpContext.Request.Headers["CF-Connecting-IP"].FirstOrDefault() ??
                            httpContext.Connection.RemoteIpAddress?.ToString() ??
                            "unknown";
                        return RateLimitPartition.GetFixedWindowLimiter(
                            partitionKey: remoteIp,
                            factory: _ => new FixedWindowRateLimiterOptions
                                    {
                                        PermitLimit = 50,
                                        Window = TimeSpan.FromSeconds(1),
                                        QueueLimit = 0
                                    });
                    });
                options.AddPolicy(
                    policyName: "store_chat_session_creation",
                    partitioner: httpContext =>
                    {
                        if (IsLoopback(httpContext))
                        {
                            return RateLimitPartition.GetNoLimiter(string.Empty);
                        }
                        var remoteIp = httpContext.Request.Headers["CF-Connecting-IP"].FirstOrDefault() ??
                            httpContext.Connection.RemoteIpAddress?.ToString() ??
                            "unknown";
                        return RateLimitPartition.GetFixedWindowLimiter(
                            partitionKey: remoteIp,
                            factory: _ => new FixedWindowRateLimiterOptions
                                    {
                                        PermitLimit = 5,
                                        Window = TimeSpan.FromHours(1),
                                        QueueLimit = 0,
                                        AutoReplenishment = true
                                    });
                    });
                options.GlobalLimiter = PartitionedRateLimiter.Create<HttpContext, string>(
                    httpContext =>
                    {
                        if (IsLoopback(httpContext))
                        {
                            return RateLimitPartition.GetNoLimiter(string.Empty);
                        }
                        var remoteIp = httpContext.Request.Headers["CF-Connecting-IP"].FirstOrDefault() ??
                            httpContext.Connection.RemoteIpAddress?.ToString() ??
                            "unknown";
                        return RateLimitPartition.GetFixedWindowLimiter(
                            partitionKey: remoteIp,
                            factory: _ => new FixedWindowRateLimiterOptions
                                    {
                                        PermitLimit = 200,
                                        Window = TimeSpan.FromSeconds(1),
                                        QueueLimit = 0
                                    });
                    });
            });
        services.AddSingleton(
            PartitionedRateLimiter.Create<string, string>(
                visitorKey => RateLimitPartition.GetFixedWindowLimiter(
                    partitionKey: visitorKey,
                    factory: _ => new FixedWindowRateLimiterOptions
                    {
                        PermitLimit = 20,
                        Window = TimeSpan.FromMinutes(1),
                        QueueLimit = 0,
                        AutoReplenishment = true
                    })));
        return services;
    }

    private static bool IsLoopback(HttpContext httpContext)
    {
        var remoteIp = httpContext.Connection.RemoteIpAddress;
        return remoteIp is not null && IPAddress.IsLoopback(remoteIp);
    }
}
