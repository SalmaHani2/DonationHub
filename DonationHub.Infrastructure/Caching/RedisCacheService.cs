using System.Text.Json;
using DonationHub.Application.Abstractions.Caching;
using Microsoft.Extensions.Caching.Distributed;

namespace DonationHub.Infrastructure.Caching;

public class RedisCacheService : ICacheService
{
    private readonly IDistributedCache _distributedCache;
    private readonly TimeProvider _timeProvider;

    public RedisCacheService(
        IDistributedCache distributedCache,
        TimeProvider timeProvider)
    {
        _distributedCache = distributedCache;
        _timeProvider = timeProvider;
    }

    public async Task<T?> GetOrCreateAsync<T>(
        string key,
        Func<CancellationToken, Task<T>> factory,
        TimeSpan absoluteExpiration,
        TimeSpan? slidingExpiration = null,
        CancellationToken cancellationToken = default)
    {
        var cachedData = await _distributedCache.GetStringAsync(
            key,
            cancellationToken);

        if (cachedData is not null)
        {
            var cachedItem =
                JsonSerializer.Deserialize<CacheItem<T>>(cachedData);

            if (cachedItem is not null)
            {
                var now = _timeProvider.GetUtcNow();

                // Check the absolute expiration.
                if (now < cachedItem.AbsoluteExpiration)
                {
                    // Refresh the sliding expiration on every successful read.
                    if (slidingExpiration.HasValue)
                    {
                        await _distributedCache.RefreshAsync(
                            key,
                            cancellationToken);
                    }

                    return cachedItem.Value;
                }

                // The absolute expiration has passed.
                await _distributedCache.RemoveAsync(
                    key,
                    cancellationToken);
            }
            else
            {
                await _distributedCache.RemoveAsync(
                    key,
                    cancellationToken);
            }
        }

        // Cache miss: get the data from the database.
        var value = await factory(cancellationToken);

        var item = new CacheItem<T>
        {
            Value = value,
            AbsoluteExpiration = _timeProvider.GetUtcNow()
                .Add(absoluteExpiration)
        };

        var serializedData = JsonSerializer.Serialize(item);

        var options = new DistributedCacheEntryOptions();

        if (slidingExpiration.HasValue)
        {
            options.SlidingExpiration = slidingExpiration.Value;
        }
        else
        {
            options.AbsoluteExpirationRelativeToNow = absoluteExpiration;
        }

        await _distributedCache.SetStringAsync(
            key,
            serializedData,
            options,
            cancellationToken);

        return value;
    }

    public Task RemoveAsync(
        string key,
        CancellationToken cancellationToken = default)
    {
        return _distributedCache.RemoveAsync(key, cancellationToken);
    }

    private class CacheItem<T>
    {
        public T? Value { get; set; }

        public DateTimeOffset AbsoluteExpiration { get; set; }
    }
}