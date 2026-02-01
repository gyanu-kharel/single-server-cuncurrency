using System.Collections.Concurrent;

namespace CacheStampede;

/// <summary>
/// This solves the problem of cache expiration & cache stampede
/// There is still one problem
/// A single semaphore locks for all currency symbols
/// </summary>
public static class BetterSolution
{
    public static ConcurrentDictionary<string, CurrencyCacheDto> _cache = new();
    public static TimeSpan expirationTime = TimeSpan.FromSeconds(1);

    public static SemaphoreSlim semaphore = new(1, 1);

    public static async Task<decimal> ConvertCurrencyAsync(string toCurrency)
    {
        if (_cache.TryGetValue(toCurrency, out var data) && (DateTime.UtcNow - data.DateAddedUtc) < expirationTime)
        {
            Console.WriteLine("Better Cache Hit!");
            return data.Value;
        }

        // Only one thread will acquire the lock and call the API
        await semaphore.WaitAsync();

        try
        {
            // recheck again because other thread may have updated the cache
            if (_cache.TryGetValue(toCurrency, out var cacheData) && (DateTime.UtcNow - cacheData.DateAddedUtc) < expirationTime)
            {
                Console.WriteLine("Better Second Cache Hit!");
                return cacheData.Value;
            }

            var amount = await CurrencyConverterApi.ConvertAsync(toCurrency);
            _cache.AddOrUpdate(toCurrency,
                new CurrencyCacheDto(amount, DateTime.UtcNow),
                (_, _) => new CurrencyCacheDto(amount, DateTime.UtcNow));

            Console.WriteLine("Better First Cache Inserted!");

            return amount;
        }
        finally
        {
            semaphore.Release();
        }

    }
}


public record CurrencyCacheDto(decimal Value, DateTime DateAddedUtc);