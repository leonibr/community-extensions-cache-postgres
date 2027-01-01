# Registration and cache semantics

Install `Community.Microsoft.Extensions.Caching.PostgreSql`. Import the namespace of the same name. Choose one overload of `AddDistributedPostgreSqlCache` on `IServiceCollection`. The provider registers a singleton `IDistributedCache`. ASP.NET Core supplies logging. In a standalone service collection call `AddLogging()` too.

| Registration | When to use it |
| --- | --- |
| `AddDistributedPostgreSqlCache(options => …)` | Direct configuration as in the README |
| `AddDistributedPostgreSqlCache((services, options) => …)` | Resolve a singleton Npgsql data source from the root service provider |
| `AddDistributedPostgreSqlCache()` | Configure `PostgreSqlCacheOptions` separately via `IConfigureOptions<T>` or `Configure<T>` |

For the last form, put this after creating `builder`. Provide `PgCache__ConnectionString`, `PgCache__SchemaName` and `PgCache__TableName` through configuration. Set delegates in code.

```csharp
using Community.Microsoft.Extensions.Caching.PostgreSql;

var builder = WebApplication.CreateBuilder(args);
builder.Services.Configure<PostgreSqlCacheOptions>(
    builder.Configuration.GetRequiredSection("PgCache"));
builder.Services.AddDistributedPostgreSqlCache();
var app = builder.Build();
app.Run();
```

## Operations

Inject `Microsoft.Extensions.Caching.Distributed.IDistributedCache`. Avoid multiple distributed providers on the same service collection. A single-service resolution normally takes the last registration.

| Sync and async methods | Effect |
| --- | --- |
| `Get`, `GetAsync` | Read bytes or return null for a miss. By default, attempt a sliding refresh before selecting. |
| `Set`, `SetAsync` | Upsert bytes and replace the complete expiration policy. Concurrent writes can overwrite each other. |
| `Refresh`, `RefreshAsync` | Renew a live sliding window without fetching bytes. Cannot revive an expired entry. |
| `Remove`, `RemoveAsync` | Delete by key. Deleting a missing key is harmless. |

Use `GetStringAsync` and `SetStringAsync` for UTF-8 text. For objects, serialize explicitly and change the key version when the format changes. Use bounded keys such as `catalog:v2:product:42`, including tenant scope where appropriate. Do not cache authorization decisions across users. Forward cancellation tokens and treat cancellation separately from misses.

## Expiration

- With no expiration fields set, the provider uses `DefaultSlidingExpiration` (20 minutes). Repeated reads can keep a hot key alive indefinitely.
- Set `AbsoluteExpirationRelativeToNow` for a fixed lifetime from write time or `AbsoluteExpiration` for a future instant. Relative wins if both are present. Use one for clarity.
- Set `SlidingExpiration` for an idle timeout. Combine it with an absolute deadline to bound staleness. A five-minute window read at minute four moves the deadline to minute nine, or earlier if capped.
- A key misses at the exact deadline. Physical deletion happens separately. With `UpdateOnGetCacheItem=false`, call `RefreshAsync` to renew a sliding entry. Absolute-only entries never slide.
- In `ReadOnlyMode` reads cannot extend deadlines and writes have no effect. Use a writable provider for sessions.

## Provider surface

`PostGreSqlCachingServicesExtensions` contains the registration methods. `IDatabaseOperations` exposes the storage layer. `SqlCommands` exposes SQL templates and `ItemIdOnly`, `ItemIdUtcNow`, `CurrentUtcNow` and `ItemFull` describe parameters. Prefer the distributed cache abstraction in application code. See [configuration](configuration.md) for all provider settings.
