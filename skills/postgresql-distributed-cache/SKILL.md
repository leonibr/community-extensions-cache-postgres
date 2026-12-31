---
name: postgresql-distributed-cache
description: Configure, troubleshoot and review Community.Microsoft.Extensions.Caching.PostgreSql in .NET apps using IDistributedCache, ASP.NET Core sessions, Npgsql credentials or HybridCache. Use when diagnosing expiration, cleanup or cache deployment problems and drafting provider issues.
---

# PostgreSQL distributed cache

1. Inspect the project file, resolved package version, framework and registrations. Confirm the exact provider before suggesting code. Keep GlacialCache and other PostgreSQL providers separate.
2. Start with the packaged README and [decision guide](references/decisions.md). Read `docs/options.json` at the package root for exact names and defaults. Use the matching package version when available. For a standalone copy, consult the [upstream index](https://raw.githubusercontent.com/leonibr/community-extensions-cache-postgres/master/llms.txt) and check its version.
3. Prefer a minimal change. Import `Community.Microsoft.Extensions.Caching.PostgreSql`, register `AddDistributedPostgreSqlCache` and inject `IDistributedCache`. Never request real credentials. Show placeholders or environment variable names.
4. Explain which operations touch the database and what happens on a miss or failure. Validate examples with a build and an isolated PostgreSQL round trip when available. State what was actually tested.
5. If behavior still contradicts the documented contract, follow the reporting checklist in the decision guide. Obtain explicit approval before posting anything.
