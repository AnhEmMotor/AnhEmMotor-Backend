using Application.Common.Models;
using Microsoft.AspNetCore.Mvc;
using System.Text.Json;

namespace WebAPI.Controllers.Base;

public class SseResult<T>(IAsyncEnumerable<Result<T>> stream) : IActionResult
{
    private static readonly JsonSerializerOptions JsonSerializerOptions = new()
    {
        PropertyNamingPolicy = JsonNamingPolicy.CamelCase,
        WriteIndented = false
    };

    public async Task ExecuteResultAsync(ActionContext context)
    {
        var response = context.HttpContext.Response;
        var cancellationToken = context.HttpContext.RequestAborted;
        response.Headers.Append("Content-Type", "text/event-stream");
        response.Headers.Append("Cache-Control", "no-cache");
        response.Headers.Append("X-Accel-Buffering", "no");

        using var linkedCts = CancellationTokenSource.CreateLinkedTokenSource(cancellationToken);
        var writeLock = new SemaphoreSlim(1, 1);

        var heartbeatTask = Task.Run(async () =>
        {
            using var timer = new PeriodicTimer(TimeSpan.FromSeconds(20));
            try
            {
                while (!linkedCts.Token.IsCancellationRequested && await timer.WaitForNextTickAsync(linkedCts.Token))
                {
                    await writeLock.WaitAsync(linkedCts.Token);
                    try
                    {
                        await response.WriteAsync("data: heartbeat\n\n", linkedCts.Token);
                        await response.Body.FlushAsync(linkedCts.Token);
                    }
                    finally
                    {
                        writeLock.Release();
                    }
                }
            }
            catch (OperationCanceledException)
            {
            }
            catch
            {
            }
        }, linkedCts.Token);

        try
        {
            await foreach (var result in stream.WithCancellation(cancellationToken))
            {
                await writeLock.WaitAsync(cancellationToken);
                try
                {
                    if (result.IsSuccess)
                    {
                        var json = JsonSerializer.Serialize(result.Value, JsonSerializerOptions);
                        await response.WriteAsync($"data: {json}\n\n", cancellationToken);
                    }
                    else
                    {
                        var errorJson = JsonSerializer.Serialize(result.Error, JsonSerializerOptions);
                        await response.WriteAsync($"event: error\ndata: {errorJson}\n\n", cancellationToken);
                    }
                    await response.Body.FlushAsync(cancellationToken);
                }
                finally
                {
                    writeLock.Release();
                }
            }
        }
        catch (OperationCanceledException)
        {
        }
        finally
        {
            await linkedCts.CancelAsync();
            try
            {
                await heartbeatTask;
            }
            catch
            {
            }
        }
    }
}
