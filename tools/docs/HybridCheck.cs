using Community.Microsoft.Extensions.Caching.PostgreSql;
using Microsoft.Extensions.Caching.Hybrid;
using System.Text.Json;

var defaults = new PostgreSqlCacheOptions();
var properties = defaults.GetType().GetProperties();
using var document = JsonDocument.Parse(File.ReadAllText(args[0]));
var settings = document.RootElement.GetProperty("options");
if (settings.EnumerateObject().Count() != properties.Length)
    throw new Exception("Document every option.");
foreach (var property in properties)
{
    var value = property.GetValue(defaults);
    var expected = settings.GetProperty(property.Name).GetProperty("default");
    if (property.Name == "SystemClock") value = value.GetType().Name;
    if (JsonSerializer.Serialize(value) != expected.GetRawText())
        throw new Exception($"Wrong default for {property.Name}.");
}

WebApplication BuildNode()
{
    var builder = WebApplication.CreateBuilder();
    var services = builder.Services;
    services.AddDistributedPostgreSqlCache(options =>
    {
        options.ConnectionString = Environment.GetEnvironmentVariable("ConnectionStrings__Cache");
        options.SchemaName = "cache";
        options.TableName = "hybrid_entries";
        options.DisableRemoveExpired = true;
    });
    services.AddHybridCache();
    return builder.Build();
}

await using var first = BuildNode();
await using var second = BuildNode();
await using var third = BuildNode();
var writer = first.Services.GetRequiredService<HybridCache>();
var reader = second.Services.GetRequiredService<HybridCache>();
var fresh = third.Services.GetRequiredService<HybridCache>();
var key = Guid.NewGuid().ToString();
int calls = 0;
var gate = new TaskCompletionSource<string>(TaskCreationOptions.RunContinuationsAsynchronously);
var requests = Enumerable.Range(0, 8).Select(_ => writer.GetOrCreateAsync<string>(key, token =>
{
    Interlocked.Increment(ref calls);
    return new ValueTask<string>(gate.Task.WaitAsync(token));
}).AsTask()).ToArray();
gate.SetResult("stored");
if ((await Task.WhenAll(requests)).Any(v => v != "stored") || calls != 1)
    throw new Exception("Concurrent local misses should share one factory invocation.");
// The factory result can reach callers before the secondary write finishes.
var shared = first.Services.GetRequiredService<Microsoft.Extensions.Caching.Distributed.IDistributedCache>();
using var timeout = new CancellationTokenSource(TimeSpan.FromSeconds(10));
while (await shared.GetAsync(key, timeout.Token) is null)
    await Task.Delay(25, timeout.Token);
if (await reader.GetOrCreateAsync<string>(key, _ => throw new Exception("L2 miss")) != "stored")
    throw new Exception("Second node could not read the shared payload.");
await writer.RemoveAsync(key);
if (await fresh.GetOrCreateAsync(key, _ => ValueTask.FromResult("new")) != "new")
    throw new Exception("Removal did not invalidate L2.");
while (await shared.GetAsync(key, timeout.Token) is null)
    await Task.Delay(25, timeout.Token);
await fresh.RemoveAsync(key);
Console.WriteLine("Defaults, coalescing, shared reads and invalidation passed.");
