# Production deployment

## Provisioning

1. Provision the database separately. Choose fixed, trusted schema and table names. They are quoted, case-sensitive SQL identifiers interpolated into commands. Never derive them from request data.
2. In development, `CreateInfrastructure=true` runs synchronous schema and table creation on first resolution. It creates no database functions and performs no schema upgrades. Concurrent startup can contend on DDL.
3. For production, review the output of `new SqlCommands("cache", "entries").CreateSchemaAndTableSql` in a deployment tool and apply it as a migration before rollout. Set `CreateInfrastructure=false`. Check the primary key on `"Id"` and the exact column names.
4. Grant the runtime role database CONNECT, schema USAGE and table SELECT, INSERT, UPDATE and DELETE for normal operation. A read-only deployment can use SELECT with `ReadOnlyMode=true` and `DisableRemoveExpired=true`. Test a write, read and removal using a disposable key before directing traffic.

## Connections and credentials

Use a secret store and verify the server certificate. For rotating credentials, configure one long-lived `NpgsqlDataSource` with a periodic password provider. Return that same instance from `DataSourceFactory`. The application owns disposal. Creating a pool per request can exhaust PostgreSQL connections. See the README for managed identity and Azure Key Vault examples.

Budget connections across pools and replicas. Set timeouts, propagate cancellation, and define whether each workload can fall back to its origin during an outage. Bound retries and protect the origin from concurrent misses. An unavailable database can also prevent initial cache resolution.

## Cleanup and load

Each writable cache instance can run its own cleanup loop. For a shared table, leave one reliable worker enabled and set `DisableRemoveExpired=true` on the others. Provide failover or a scheduled deletion job if needed. Deleting expired rows uses `"ExpiresAtTime"`. Monitor row growth, dead tuples, autovacuum and scan duration. Test any extra index under your write load.

Default reads can issue UPDATE then SELECT. For fixed lifetimes consider `UpdateOnGetCacheItem=false` to reduce round trips. Measure read latency, write volume, pool wait time, hit ratio and serialized sizes. Large values increase database and network costs. Use representative payloads before choosing thresholds. Use UTC and synchronize application clocks.

Avoid sensitive values in keys. Debug logging can include keys. Limit access to logs, backups and the cache table. Plan invalidation when data changes and keep authoritative state outside the cache.

## Repository samples

For the console worker, configure `ConnectionString`, `SchemaName`, `TableName` and `CreateInfrastructure` in the PostgreSqlCacheSample environment and run `dotnet run --project PostgreSqlCacheSample`. Inspect the database preparation scripts in that directory before using them against an isolated development database.

For WebSample set the same variables prefixed with `PgCache__`. Use Node.js 24 or later. Run `npm ci` in `WebSample/ClientApp`, then run `dotnet run --project WebSample` from the repository root. The development profile launches Vite via the SPA proxy. Trust the local ASP.NET Core development certificate before starting.
