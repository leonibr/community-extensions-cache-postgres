# Troubleshooting and reporting

| Symptom | Check first |
| --- | --- |
| Missing relation or permission denied | Confirm database, case-sensitive schema and table, migration, grants and CreateInfrastructure. |
| Writes disappear without an error | Inspect ReadOnlyMode and confirm both processes use the same table, key and provider. |
| Unexpected misses | Check application clocks, expiration cap, UpdateOnGetCacheItem and explicit refresh calls. Cleanup frequency does not change validity. |
| Rows accumulate | Verify a writable cleanup owner, DisableRemoveExpired, interval (minimum five minutes), DELETE permission and worker logs. |
| Connection timeouts | Check reachability, TLS, pool usage, token renewal and whether DataSourceFactory returns a shared instance. |
| Stale data on one replica | Check local HybridCache lifetime and invalidation on each node. |
| Slow reads | Measure payload size, contention and the extra sliding refresh command. |

## When to report a bug

1. Reproduce with a fresh key, a minimal service collection and a disposable database. Compare behavior with the installed package version's documentation. Separate connection failures and expected settings from provider defects.
2. For suspected vulnerabilities use the [private security advisory form](https://github.com/leonibr/community-extensions-cache-postgres/security/advisories/new). Never publish exploit details in issues.
3. Search [open and closed issues](https://github.com/leonibr/community-extensions-cache-postgres/issues?q=is%3Aissue) for the symptom. If it persists, use the [issue forms](https://github.com/leonibr/community-extensions-cache-postgres/issues/new/choose). Choose a bug, documentation correction or feature request.
4. Include package, .NET, Npgsql and PostgreSQL versions, deployment topology, sanitized options, minimal steps, expected and actual results, and a redacted exception if available. Remove credentials, connection strings, tokens, hostnames, customer keys and payloads.
5. Assistants should show the proposed report to the developer and obtain explicit approval before submitting or commenting. If uncertain, explain what remains unverified.

GlacialCache is a separate preview project. Keep this provider's package and API names when diagnosing existing deployments. Migration compatibility has yet to be verified.
