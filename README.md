# PostgreSQL Distributed Cache for .NET | Community Edition

[![Nuget](https://img.shields.io/nuget/v/Community.Microsoft.Extensions.Caching.PostgreSql)](https://www.nuget.org/packages/Community.Microsoft.Extensions.Caching.PostgreSql)

> [!NOTE]
> **Introducing [GlacialCache](https://github.com/leonibr/glacial-cache)**
>
> We're developing a new .NET caching library with PostgreSQL support, typed cache entries, batch operations, and configurable retries. GlacialCache supports `IDistributedCache` and is currently in preview.
>
> This package remains supported on .NET 8 through 11. You can keep using it without changing your application. We'll share migration guidance once we've verified compatibility with existing deployments.

## Getting started

Use PostgreSQL 11 or later as shared storage for `IDistributedCache` on .NET 8, 9, 10 or 11. Start with an ASP.NET Core empty project and an existing PostgreSQL database.

```sh
dotnet add package Community.Microsoft.Extensions.Caching.PostgreSql --version 6.1.1
```

Set `ConnectionStrings__Cache` through your environment or secret store. For local development give the role permission to create a schema and table. For production see the [deployment guide](https://github.com/leonibr/community-extensions-cache-postgres/blob/master/docs/operations.md). Replace `Program.cs` with this smoke test and run `dotnet run`.

```csharp
using Community.Microsoft.Extensions.Caching.PostgreSql;
using Microsoft.Extensions.Caching.Distributed;

var builder = WebApplication.CreateBuilder(args);
builder.Services.AddDistributedPostgreSqlCache(options =>
{
    options.ConnectionString = builder.Configuration.GetConnectionString("Cache")
        ?? throw new InvalidOperationException("Configure ConnectionStrings:Cache.");
    options.SchemaName = "cache";
    options.TableName = "entries";
    options.CreateInfrastructure = builder.Configuration.GetValue("Cache:CreateInfrastructure", true);
});

await using var app = builder.Build();
var cache = app.Services.GetRequiredService<IDistributedCache>();
var key = $"demo:v1:{Guid.NewGuid():N}";
await cache.SetStringAsync(key, "hello", new DistributedCacheEntryOptions
{
    SlidingExpiration = TimeSpan.FromMinutes(5),
    AbsoluteExpirationRelativeToNow = TimeSpan.FromHours(1)
});
Console.WriteLine(await cache.GetStringAsync(key)); // hello
await cache.RemoveAsync(key);
```

In a web service, inject `IDistributedCache` into your handlers and pass the request cancellation token. This example exits after the round trip. A missing or expired key returns `null`. A database error can throw.

## Documentation

Browse the [online guide](https://leonibr.github.io/community-extensions-cache-postgres/guide/) or select a topic below.

- [API, registration and expiration](https://github.com/leonibr/community-extensions-cache-postgres/blob/master/docs/usage.md) and [all configuration defaults](https://github.com/leonibr/community-extensions-cache-postgres/blob/master/docs/configuration.md)
- [HybridCache and ASP.NET Core sessions](https://github.com/leonibr/community-extensions-cache-postgres/blob/master/docs/integrations.md)
- [Production, cleanup and performance](https://github.com/leonibr/community-extensions-cache-postgres/blob/master/docs/operations.md) and [troubleshooting and bug reports](https://github.com/leonibr/community-extensions-cache-postgres/blob/master/docs/support.md)
- [Release history](https://github.com/leonibr/community-extensions-cache-postgres/blob/master/CHANGELOG.md) and [contributing](https://github.com/leonibr/community-extensions-cache-postgres/blob/master/CONTRIBUTING.md)

## Common decisions

| Goal | Recommended starting point |
| --- | --- |
| Bound stale reads | Set an absolute lifetime. The default 20-minute sliding window can keep frequently read values alive. |
| Avoid DDL on startup | Provision the schema and table in a migration and set `CreateInfrastructure=false`. |
| Reduce database writes | For fixed lifetimes, set `UpdateOnGetCacheItem=false`. Renew sliding entries explicitly with `RefreshAsync`. |
| Share a table across replicas | Assign cleanup to a reliable worker. Set `DisableRemoveExpired=true` on the others. |
| Add a local memory layer | Add Microsoft.Extensions.Caching.Hybrid separately. Plan for stale local copies on other replicas. |

## For AI assistants

Give your assistant [llms.txt](https://raw.githubusercontent.com/leonibr/community-extensions-cache-postgres/master/llms.txt) to select a topic or [llms-full.txt](https://raw.githubusercontent.com/leonibr/community-extensions-cache-postgres/master/llms-full.txt) for a single Markdown document. The NuGet package includes both files, [options.json](https://raw.githubusercontent.com/leonibr/community-extensions-cache-postgres/master/docs/options.json), XML IntelliSense and an optional [agent skill](https://github.com/leonibr/community-extensions-cache-postgres/blob/master/skills/postgresql-distributed-cache/SKILL.md). For offline use, open these files in the installed package directory. Skill discovery varies by tool. No MCP server is required. Match the guide version to the installed package before applying advice.

## Managed identity and password rotation

Use `DataSourceFactory` to supply a shared [Npgsql data source](https://www.npgsql.org/doc/security.html). The cache calls the factory for each connection request. Register the data source once so the application owns its lifetime and connection pool. Npgsql can refresh a password or token for new connections while the cache keeps running.

Choose **one** credential example below, then add the shared registration. Both examples use a system-assigned managed identity and require the `Azure.Identity` package in your application. The cache library has no Azure SDK dependency.

On .NET 8 and 9, the Azure SDKs can bring in an older `System.Text.Json` package. If your app resolves a 10.x version earlier than [10.0.16](https://github.com/advisories/GHSA-mr7c-36pq-2g89), add a direct reference to 10.0.16 or a newer patched release. Run `dotnet list package --vulnerable --include-transitive` to check the resolved dependencies.

### Azure Database for PostgreSQL

[Configure Microsoft Entra authentication](https://learn.microsoft.com/en-us/azure/postgresql/security/security-connect-with-managed-identity) and create a database principal for the managed identity. Use that principal as the PostgreSQL username. This token scope is for Azure public cloud.

```csharp
using Azure.Core;
using Azure.Identity;
using Community.Microsoft.Extensions.Caching.PostgreSql;
using Microsoft.Extensions.DependencyInjection;
using Npgsql;

var identity = new ManagedIdentityCredential(ManagedIdentityId.SystemAssigned);
var request = new TokenRequestContext(["https://ossrdbms-aad.database.windows.net/.default"]);

async ValueTask<string> GetPassword(CancellationToken cancellationToken)
{
    var token = await identity.GetTokenAsync(request, cancellationToken);
    return token.Token;
}
```

### Rotating a PostgreSQL password with Azure Key Vault

Install `Azure.Security.KeyVault.Secrets` and grant the identity permission to read the [Key Vault secret](https://learn.microsoft.com/en-us/azure/key-vault/secrets/quick-create-net). Set `KeyVaultUri` to your vault URL. Store only the database password in `postgres-cache-password`. The application reads its latest version. Your rotation process must update PostgreSQL and the vault.

```csharp
using Azure.Identity;
using Azure.Security.KeyVault.Secrets;
using Community.Microsoft.Extensions.Caching.PostgreSql;
using Microsoft.Extensions.DependencyInjection;
using Npgsql;

var identity = new ManagedIdentityCredential(ManagedIdentityId.SystemAssigned);
var vault = new SecretClient(new Uri(builder.Configuration["KeyVaultUri"]
    ?? throw new InvalidOperationException("Configure KeyVaultUri.")), identity);

async ValueTask<string> GetPassword(CancellationToken cancellationToken)
{
    var secret = await vault.GetSecretAsync("postgres-cache-password",
        cancellationToken: cancellationToken);
    return secret.Value.Value;
}
```

### Shared registration

In an ASP.NET Core application, place the chosen credential setup after creating `builder` and before this registration. Put the using directives at the top of the file. Configure `ConnectionStrings:Cache` with the server hostname, database, username and `SSL Mode=VerifyFull`. Omit the password and passfile.

```csharp
var connectionString = builder.Configuration.GetConnectionString("Cache")
    ?? throw new InvalidOperationException("Configure ConnectionStrings:Cache.");

builder.Services.AddSingleton(_ =>
{
    var source = new NpgsqlDataSourceBuilder(connectionString);
    source.UsePeriodicPasswordProvider(
        (_, cancellationToken) => GetPassword(cancellationToken),
        TimeSpan.FromMinutes(5), TimeSpan.FromSeconds(30));
    return source.Build();
});

builder.Services.AddDistributedPostgreSqlCache((services, options) =>
{
    var source = services.GetRequiredService<NpgsqlDataSource>();
    options.DataSourceFactory = () => source;
    options.SchemaName = "cache";
    options.TableName = "distributed_cache";
    options.CreateInfrastructure = false;
});
```

This example assumes the table already exists and the application can read, insert, update and delete rows. Adjust the five-minute refresh interval and 30-second retry interval to your credential lifetime and rotation schedule. Existing pooled connections do not reauthenticate on each operation. Test rotation with fresh connections. Changing the host, database or username requires a new data source.

Originally forked from [Extensions.Caching.PostgreSQL](https://github.com/wullemsb/Extensions.Caching.PostgreSQL).
