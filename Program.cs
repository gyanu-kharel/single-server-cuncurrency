using System.Diagnostics;
using CacheStampede;

Console.WriteLine("\n--- Testing Parallelism (EUR vs JPY) ---");
var sw2 = Stopwatch.StartNew();

// Fire two different currencies
var t1 = ConcurrentSemaphoresSolution.ConvertCurrencyAsync("EUR");
var t2 = ConcurrentSemaphoresSolution.ConvertCurrencyAsync("JPY");
var t3 = ConcurrentSemaphoresSolution.ConvertCurrencyAsync("GBP");


await Task.WhenAll(t1, t2, t3);
sw2.Stop();

// If your keyed locking works, these should run in PARALLEL.
// Total time should still be ~500ms, not 1000ms.
Console.WriteLine($"Dual currency fetch finished in: {sw2.ElapsedMilliseconds}ms");
