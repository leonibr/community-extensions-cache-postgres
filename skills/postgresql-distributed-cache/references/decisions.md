# Decision guide

Paths below are relative to the installed package root.

- **Setup** — Require SchemaName, TableName and ConnectionString or DataSourceFactory. Use fixed identifiers. Reuse an application-owned NpgsqlDataSource for rotating credentials. See README.md and docs/configuration.md.
- **Staleness** — Use an absolute limit to cap a sliding window. UpdateOnGetCacheItem=false requires explicit RefreshAsync for renewal. ReadOnlyMode skips writes and renewal. See docs/usage.md.
- **Growth** — Check the cleanup owner. DisableRemoveExpired controls physical deletion, never the visibility of expired keys. See docs/operations.md.
- **Multiple nodes** — Register Microsoft.Extensions.Caching.Hybrid separately. L1 hits bypass PostgreSQL. Other replicas can retain local copies after invalidation. See docs/integrations.md.
- **Unexpected behavior** — Check docs/support.md. Search [existing reports](https://github.com/leonibr/community-extensions-cache-postgres/issues?q=is%3Aissue), then draft versions, redacted settings, minimal reproduction and expected versus actual behavior. Remove secrets, endpoints, keys, payloads and personal data. Show the draft and get explicit approval before submitting. Route suspected vulnerabilities to [private reporting](https://github.com/leonibr/community-extensions-cache-postgres/security/advisories/new).
