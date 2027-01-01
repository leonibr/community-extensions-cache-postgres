# HybridCache and ASP.NET Core sessions

## HybridCache

Install `Microsoft.Extensions.Caching.Hybrid` separately in your app. Register the PostgreSQL provider as the shared secondary cache (L2), then add HybridCache for process-local memory (L1) and coalescing concurrent factory calls within that process. Use compatible package versions for your framework.

```csharp
using Community.Microsoft.Extensions.Caching.PostgreSql;
using Microsoft.Extensions.Caching.Hybrid;

var builder = WebApplication.CreateBuilder(args);
builder.Services.AddDistributedPostgreSqlCache(options =>
{
    options.ConnectionString = builder.Configuration.GetConnectionString("Cache")
        ?? throw new InvalidOperationException("Configure ConnectionStrings:Cache.");
    options.SchemaName = "cache";
    options.TableName = "hybrid_entries";
});
builder.Services.AddHybridCache();
await using var app = builder.Build();
var cache = app.Services.GetRequiredService<HybridCache>();
var value = await cache.GetOrCreateAsync("catalog:v1:42",
    static token => ValueTask.FromResult("example"),
    new HybridCacheEntryOptions
    {
        LocalCacheExpiration = TimeSpan.FromSeconds(30),
        Expiration = TimeSpan.FromMinutes(5)
    });
Console.WriteLine(value);
```

Replace the factory with your origin lookup and pass its token downstream. Keep the local lifetime short enough for stale reads. A local hit bypasses PostgreSQL. A factory result can reach its caller before the shared write is visible. Another node can still miss during that interval. Keep the factory safe to repeat. After a successful origin update call `HybridCache.RemoveAsync` for the key. This removes the local copy and shared entry. Other processes can retain local copies until their own deadlines. Do not mix raw `IDistributedCache` payloads with HybridCache keys or assume a cross-server lock. See [Microsoft's HybridCache guide](https://learn.microsoft.com/aspnet/core/performance/caching/hybrid).

## Session state

Use a separate table or application for session data. Register sessions against the writable distributed provider. Place session middleware before endpoints that access it.

```csharp
using Community.Microsoft.Extensions.Caching.PostgreSql;

var builder = WebApplication.CreateBuilder(args);
builder.Services.AddDistributedPostgreSqlCache(options =>
{
    options.ConnectionString = builder.Configuration.GetConnectionString("Cache")
        ?? throw new InvalidOperationException("Configure ConnectionStrings:Cache.");
    options.SchemaName = "cache";
    options.TableName = "sessions";
});
builder.Services.AddSession(options => options.IdleTimeout = TimeSpan.FromMinutes(20));
var app = builder.Build();
app.UseRouting();
app.UseSession();
app.MapGet("/", async (HttpContext context) =>
{
    await context.Session.LoadAsync(context.RequestAborted);
    context.Session.SetString("lastPage", "home");
    return Results.Ok();
});
app.Run();
```

Share ASP.NET Core Data Protection keys and the application name across replicas that must read the same session cookie. Verify unchanged requests renew the session before disabling automatic refresh. Keep durable business data in the origin store.
