# Working on the PostgreSQL cache

Use the contributor's identity for commits and branch names. Keep release publication separate from code review.

- Start with [the README](README.md) and [contributing guide](CONTRIBUTING.md). For application usage, see the [provider skill](skills/postgresql-distributed-cache/SKILL.md).
- Check the package version and targets in `Extensions.Caching.PostgreSql`. Preserve the public API and existing defaults across patch releases. Keep optional integrations in examples or consumer tests.
- Trace registration, options, expiration and SQL through `PostgreSqlCacheServiceCollectionExtensions.cs`, `PostGreSqlCacheOptions.cs`, `PostgreSqlCache.cs`, `DatabaseOperations.cs`, `SqlCommands.cs` and `DatabaseExpiredItemsRemoverLoop.cs`.
- Run `dotnet test CachingTest -c Release` with Docker available. Use disposable databases only. Follow the documentation checks in CONTRIBUTING.md when editing guides, public APIs or package contents.
- Edit source guides and XML comments, then run `python tools/docs/generate.py`. Do not hand-edit llms.txt, llms-full.txt, docs/configuration.md or docs/options.json.
- Follow [the reporting guide](docs/support.md) for suspected bugs and [the security policy](SECURITY.md) for vulnerabilities. Redact sensitive data and obtain explicit approval before submitting reports.
