# Contributing to Community.Microsoft.Extensions.Caching.PostgreSql

Thank you for your interest in contributing to our PostgreSQL Distributed Cache implementation for .NET! This document provides guidelines and standards for contributing to the project.

## Development Environment Setup

1. Install the following prerequisites:

   - .NET 11 SDK and .NET 8, 9, 10 and 11 runtimes
   - PostgreSQL 11+
   - Your preferred IDE (Visual Studio, VS Code, Rider, etc.)

1. Clone the repository:

```bash
git clone https://github.com/leonibr/community-extensions-cache-postgres.git
```

## Code Standards

### Project Structure

- Source code goes in `Extensions.Caching.PostgreSql/`
- Sample projects in `PostgreSqlCacheSample/` and `WebSample/`
- Tests should be placed in a corresponding test project

### Coding Conventions

1. **Language Version**

   - Use C# 12 features (`<LangVersion>12</LangVersion>`)
   - Target multiple frameworks: net8.0, net9.0, net10.0, and net11.0

1. **Naming Conventions**

   - Use PascalCase for public members and types
   - Use camelCase for private fields
   - Prefix private fields with underscore (\_)

   ```csharp
   private readonly ILogger<DatabaseOperations> _logger;
   ```

1. **String Interpolation**

   - Use raw string literals for SQL queries

   ```csharp
   public string CreateSchemaAndTableSql =>
       $"""
       CREATE SCHEMA IF NOT EXISTS "{_schemaName}";
       // ...
       """;
   ```

1. **Async/Await**

   - Always provide async versions of methods with CancellationToken support
   - Use the Async suffix for async methods

   ```csharp
   public async Task DeleteCacheItemAsync(string key, CancellationToken cancellationToken)
   ```

1. **Dependency Injection**

   - Use constructor injection
   - Mark dependencies as readonly when possible

   ```csharp
   private readonly ILogger<DatabaseOperations> _logger;
   ```

1. **Error Handling**
   - Use structured logging with ILogger
   - Validate input parameters
   - Throw appropriate exceptions with meaningful messages

### Documentation

1. **XML Comments**

   - Add XML comments for public APIs
   - Include parameter descriptions and examples where appropriate

   ```csharp
   /// <summary>
   /// The factory to create a NpgsqlDataSource instance.
   /// Either <see cref="DataSourceFactory"/> or <see cref="ConnectionString"/> should be set.
   /// </summary>
   public Func<NpgsqlDataSource> DataSourceFactory { get; set; }
   ```

1. **README Updates**
   - Update README.md when adding new features
   - Include usage examples for new functionality

### Documentation checks

Use Python 3.10+ from the repository root. Edit the README, topic guides and provider XML comments. Regenerate the option table, JSON defaults and LLM guides with `python tools/docs/generate.py`. Commit the generated files with their sources.

```sh
python tools/docs/generate.py --check
python tools/docs/evaluate.py
dotnet pack Extensions.Caching.PostgreSql -c Release -o packages
python tools/docs/examples.py packages
```

The last command needs `ConnectionStrings__Cache` pointing at an isolated, disposable PostgreSQL database. It creates tables and writes entries. It uses a fresh NuGet cache, compiles the README and guide examples on each target and tests defaults and shared HybridCache behavior. Azure examples compile without cloud credentials.

For an assistant evaluation, run `python tools/docs/evaluate.py --prompts`. Ask each question in a fresh session with the versioned guide. Save responses as a JSON object keyed by prompt ID and run `python tools/docs/evaluate.py answers.json`. Review each response for correct APIs, actionable advice, safe handling of secrets and unsupported claims. The script checks key concepts only. Reject unsafe advice or invented behavior even if keywords pass.

After verification on master the Documentation workflow updates `guide/` and both LLM files on the existing gh-pages branch. Check the rendered guide and dashboard. For first-time Context7 indexing, configure a write-capable `CONTEXT7_API_KEY` repository secret and dispatch Documentation on master with `register_context7` checked. Verify indexing separately.

### Testing

1. Write unit tests for new functionality
1. Ensure all tests pass before submitting PR
1. Include integration tests for database operations

## Pull Request Process

1. Create a feature branch from `master`
1. Make your changes following the coding standards
1. Update documentation as needed
1. Run the tests and documentation checks
1. Submit a pull request with:
   - Clear description of changes
   - Any related issue numbers
   - Breaking changes noted
   - Documentation updates

### Dependencies

Review dependencies for compatibility with each target framework.

## Release Process

1. Version numbers follow SemVer
1. Update `Version` and `PackageReleaseNotes` in the library project and the installation command in README.md.
1. Regenerate the documentation, check examples against the new package and document breaking changes.

### NuGet Trusted Publishing

Before publishing, sign in as the NuGet package owner `leonibr` and verify the [Trusted Publishing policy](https://www.nuget.org/account/trustedpublishing).

| Setting | Value |
| --- | --- |
| Provider | GitHub Actions |
| Repository owner | `leonibr` |
| Repository | `community-extensions-cache-postgres` |
| Workflow file | `dotnet-core.yml` |
| Environment | Leave blank |
| Package pattern | `Community.Microsoft.Extensions.Caching.PostgreSql` |
| Scope | Push new versions of existing packages |

Check that the policy is active. If NuGet displays a temporary activation window, publish within it or reactivate the policy first.

After the release checks pass, publish a GitHub release from the reviewed commit using the exact package version as its tag (for example, `6.0.3`, without a `v` prefix). The workflow packs the library and passes the artifact to a separate job that exchanges GitHub OIDC credentials for a temporary NuGet key. Pull requests and tag pushes alone do not publish packages.

Verify the version on NuGet.org after the workflow finishes. After the first successful migration, retire the old repository secret `NUGET_API_SECRET` and revoke the old NuGet key if no other workflows use it.

## Questions or Problems?

- Open an issue for bugs or feature requests
- For questions, use GitHub Discussions
- For security issues, please see [SECURITY.md](SECURITY.md)

## License

The NuGet package declares MIT. Preserve the copyright and license notices on inherited sources.
