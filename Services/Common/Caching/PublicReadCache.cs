using System.Collections.Concurrent;
using Microsoft.Extensions.Caching.Memory;

namespace Services.Common.Caching;

public sealed class PublicReadCache(IMemoryCache memoryCache)
{
    private static readonly TimeSpan CacheDuration = TimeSpan.FromSeconds(30);
    private readonly ConcurrentDictionary<string, long> _generations = new(StringComparer.Ordinal);

    public T? GetOrCreate<T>(string group, string key, Func<T?> factory)
    {
        var generation = _generations.GetOrAdd(group, 0);
        var cacheKey = $"public-read:{group}:{generation}:{key}";
        return memoryCache.GetOrCreate(cacheKey, entry =>
        {
            entry.AbsoluteExpirationRelativeToNow = CacheDuration;
            return factory();
        });
    }

    public void Invalidate(string group) => _generations.AddOrUpdate(group, 1, static (_, generation) => generation + 1);
}
