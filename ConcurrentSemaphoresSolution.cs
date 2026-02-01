using System.Collections.Concurrent;

namespace CacheStampede;

public static class ConcurrentSemaphoresSolution
{
    public static ConcurrentDictionary<string, CurrencyCacheDto> _cache = new();
    public static TimeSpan expirationTime = TimeSpan.FromSeconds(1);
    public static ConcurrentDictionary<string, SemaphoreSlim> locks = new();

    public static async Task<decimal> ConvertCurrencyAsync(string toCurrency)
    {

        if (_cache.TryGetValue(toCurrency, out var data) && (DateTime.UtcNow - data.DateAddedUtc) < expirationTime)
        {
            return data.Value;
        }

        // semaphore per currency code where locking only happens once per currency code
        // allowing other currency code to proceed without global locking

        var semaphore = locks.GetOrAdd(toCurrency, _ => new SemaphoreSlim(1, 1));

        var acquire = await semaphore.WaitAsync(TimeSpan.FromSeconds(3));

        if (!acquire)
        {
            throw new TimeoutException("Could not get exchange rate. Try again later");
        }

        try
        {
            if (_cache.TryGetValue(toCurrency, out var cacheData) && (DateTime.UtcNow - cacheData.DateAddedUtc) < expirationTime)
            {
                return cacheData.Value;
            }

            var amount = await CurrencyConverterApi.ConvertAsync(toCurrency);

            _cache.AddOrUpdate(toCurrency,
                new CurrencyCacheDto(amount, DateTime.UtcNow),
                (_, _) => new CurrencyCacheDto(amount, DateTime.UtcNow));

            return amount;
        }
        finally
        {
            semaphore.Release();
        }


    }
}
