namespace CacheStampede;


public static class CurrencyConverterApi
{
    public static Dictionary<string, decimal> GetSupportedCurrencies()
    {
        return new Dictionary<string, decimal>
        {
            { "USD", 1.0m },
            { "EUR", 0.9m },
            { "GBP", 0.8m },
            { "JPY", 110.0m }
        };
    }
    public static async Task<decimal> ConvertAsync(string toCurrency)
    {
        var rates = GetSupportedCurrencies();
        if (!rates.ContainsKey(toCurrency))
        {
            throw new ArgumentException("Unsupported currency.");
        }

        await Task.Delay(500); // Simulate network delay

        return rates[toCurrency];
    }
}