using Microsoft.Extensions.Caching.Memory;
using System.Text.Json;
using Santander.HackerNews.Domain.Entities;
using Santander.HackerNews.Domain.Interfaces;
using Santander.HackerNews.Infrastructure.Clients.Models;

namespace Santander.HackerNews.Infrastructure.Clients;

public class HackerNewsClient : IHackerNewsClient
{
    private readonly HttpClient _httpClient;
    private readonly IMemoryCache _cache;

    private const string CacheKey = "best_stories_ids"; //Cache to centralize cache, can be used with hybridcache, memCache.
    private const string CacheItemKey = "best_stories_id";

    public HackerNewsClient(HttpClient httpClient, IMemoryCache cache)
    {
        _httpClient = httpClient;
        _cache = cache;
    }

    public async Task<IReadOnlyCollection<long>> GetBestStoryIdsAsync()
    {
        if (_cache.TryGetValue(CacheKey, out List<long>? cached))
            return cached!;

        var response = await _httpClient.GetStringAsync("v0/beststories.json");

        var ids = JsonSerializer.Deserialize<List<long>>(response) ?? new();

        _cache.Set(CacheKey, ids, TimeSpan.FromMinutes(5));

        return ids;
    }

    public async Task<Story?> GetStoryByIdAsync(long id)
    {
        if (_cache.TryGetValue($"{CacheItemKey}_{id}", out Story? cached))
            return cached!;

        var response = await _httpClient.GetStringAsync($"v0/item/{id}.json");

        var item = JsonSerializer.Deserialize<HackerNewsItemResponse>(response);

        if (item == null || string.IsNullOrWhiteSpace(item.title))
            return null;

        var story = new Story(
            item.title,
            item.url ?? string.Empty,
            item.by ?? string.Empty,
            DateTimeOffset.FromUnixTimeSeconds(item.time).UtcDateTime,
                        item.score,
            item.descendants
        );

        _cache.Set($"{CacheItemKey}_{id}", story, TimeSpan.FromMinutes(5));
        return story;
    }
}