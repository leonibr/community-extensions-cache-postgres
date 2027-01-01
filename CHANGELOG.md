# Changelog

## 6.1.1

- Add IntelliSense documentation and package guides for developers and AI assistants. Include configuration defaults, troubleshooting and an optional agent skill.
- Verify usage examples and PostgreSQL-backed HybridCache integration on .NET 8 through 11. The library retains its existing runtime dependencies and behavior.
- Correct the samples' CreateInfrastructure handling. The web sample respects false and both samples use true when omitted.

## Earlier releases

These entries describe historical versions. See the current README for installation and deployment.

1.  v6.1.0 - Add .NET 11 with Npgsql 11 while retaining .NET 8, 9 and 10.
    1.  Document managed identity and rotating passwords with `DataSourceFactory`.
1.  v6.0.3 - Cache expiration and table creation fixes
    1.  Cap sliding expiration at the absolute deadline even when automatic refresh is disabled.
    1.  Treat entries as expired at their deadline and accept absolute timestamps with any UTC offset.
    1.  Allow multiple cache tables in one schema. Infrastructure creation errors now surface during initialization.
1.  v6.0.2 - Use framework-specific Npgsql versions.
1.  v6.0.1 - Removed Dapper dependency
    1.  Replaced Dapper with native Npgsql parameter handling
    1.  Improved performance with custom NpgsqlCommandExtensions
    1.  Reduced package size by removing external dependency
1.  v6.0.0 - Added support for .NET 10
    1.  [BREAKING CHANGE] - Dropped support for .NET 6 (end-of-life)
    1.  [BREAKING CHANGE] - Supports .NET 10, .NET 9, and .NET 8
1.  v5.0.0 - Added support for .NET 9
    1.  [BREAKING CHANGE] - Dropped support for .NETStandard2.0
    1.  [BREAKING CHANGE] - Supports .NET 9, .NET 8 and .NET 6
1.  v4.0.1 - Added support for .NET 7
    1.  [BREAKING CHANGE] - Dropped support for .NET 5
    2.  [BREAKING CHANGE] - Now uses stored procedures (won't work with PostgreSQL <= 10, use version 3)
1.  v3.1.2 - Removed dependency for `IHostApplicationLifetime` if not supported on the platform (e.g., AWS) - issue #28
1.  v3.1.0 - Added log messages on `Debug` Level, multitarget .NET 5 and .NET 6, dropped support for netstandard2.0, fixed sample to match multi-targeting and sample database.
1.  v3.0.2 - `CreateInfrastructure` also creates the schema - issue #8
1.  v3.0.1 - Added `DisableRemoveExpired` configuration; if `TRUE`, the cache instance won't delete expired items.
1.  v3.0
    1.  [BREAKING CHANGE] - Direct instantiation not preferred.
    2.  Single-threaded loop remover.
1.  v2.0.x - Updated everything to .NET 5.0, more detailed sample project.
1.  v1.0.8 - Updated to the latest dependencies.
