using System.Collections.Concurrent;
using CacheStampede;


/// <summary>
/// A naive currency conversion solution with basic caching.
/// Problems:
/// 1. Cache Stampede: Multiple concurrent requests for the same currency when cache is empty.
/// 2. No cache expiration or invalidation strategy.
/// </summary>
public static class NaiveSolution
{
    private static ConcurrentDictionary<string, decimal> _cache = new();
    public static async Task<decimal> ConvertCurrencyAsync(string toCurrency, decimal amount)
    {
        if (_cache.TryGetValue(toCurrency, out var cachedResult))
        {
            Console.WriteLine("Naive Cache Hit!");
            return cachedResult;
        }

        // Cache miss here, leading to potential stampede
        var result = await CurrencyConverterApi.ConvertAsync(toCurrency);

        _cache.AddOrUpdate(toCurrency, result, (_, _) => result);
        return result;
    }
}