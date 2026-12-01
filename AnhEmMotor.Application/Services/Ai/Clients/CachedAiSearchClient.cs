using Application.ApiContracts.Ai;
using Application.Interfaces.Repositories.Ai;
using Microsoft.Extensions.Caching.Memory;

namespace Infrastructure.Services.Ai.Clients;

public class CachedAiSearchClient(IAiSearchClient inner, IMemoryCache cache) : IAiSearchClient
{
    private static readonly TimeSpan CacheDuration = TimeSpan.FromHours(24);

    public async Task<AiAgentResponse<AiSearchResult>> ChatSearchAsync(string keyword, string? userId)
    {
        var cacheKey = $"AiSearch_Llm_{keyword.Trim().ToLowerInvariant()}";
        if (cache.TryGetValue(cacheKey, out AiAgentResponse<AiSearchResult>? cached))
            return cached!;
        var response = await inner.ChatSearchAsync(keyword, userId);
        if (response.Status == "success")
            cache.Set(cacheKey, response, CacheDuration);
        return response;
    }
}
