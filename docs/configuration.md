# PostgreSqlCacheOptions

Community.Microsoft.Extensions.Caching.PostgreSql 6.1.1. Generated from the provider source.
Use [options.json](options.json) for machine-readable defaults. Durations use hh:mm:ss.

| Option | Type | Default | Behavior |
| --- | --- | --- | --- |
| `DataSourceFactory` | `Func<NpgsqlDataSource>` | `null` | Returns the same application-owned Npgsql data source for each connection request. Takes precedence over ConnectionString. Dispose the source at shutdown. |
| `ConnectionString` | `string` | `null` | PostgreSQL connection string. Required unless DataSourceFactory supplies a data source. Keep credentials outside source control. |
| `SystemClock` | `ISystemClock` | `SystemClock` | Clock used to calculate expiration. Override in tests to control UTC time. |
| `ExpiredItemsDeletionInterval` | `TimeSpan?` | `null` | Interval between cleanup scans. Null uses 30 minutes. Use at least 5 minutes when cleanup is enabled. |
| `SchemaName` | `string` | `null` | Required, case-sensitive schema identifier. Use a trusted constant because it is interpolated into SQL. |
| `TableName` | `string` | `null` | Required, case-sensitive table identifier within the schema. Use a trusted constant because it is interpolated into SQL. |
| `CreateInfrastructure` | `bool` | `true` | Create missing schema and table when the cache is resolved. Disable for pre-provisioned databases. Does not migrate existing tables. |
| `DefaultSlidingExpiration` | `TimeSpan` | `00:20:00` | Positive sliding window used only when the entry has no explicit absolute, relative or sliding expiration. |
| `DisableRemoveExpired` | `bool` | `false` | Skip background deletion on this instance. Arrange cleanup elsewhere. Expired entries still miss. |
| `UpdateOnGetCacheItem` | `bool` | `true` | Refresh sliding expiration on reads. When disabled, use Refresh or RefreshAsync explicitly to extend the window. |
| `ReadOnlyMode` | `bool` | `false` | Skip infrastructure creation, cleanup, refresh and writes. Set and Remove have no effect. Reads never extend expiration. |
