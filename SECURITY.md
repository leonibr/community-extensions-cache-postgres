# Security Policy

## Supported Versions

We maintain security updates for the following versions of Community.Microsoft.Extensions.Caching.PostgreSql:

| Version | Supported          |
| ------- | ------------------ |
| 6.1.x   | :white_check_mark: |
| 6.0.x   | :white_check_mark: |
| 5.x.x   | :x:                |
| 4.0.x   | :x:                |
| < 4.0   | :x:                |

## Reporting a Vulnerability

We take security vulnerabilities seriously. If you discover a security issue, please follow these steps:

1. **Do Not** open a public GitHub issue for the vulnerability.

1. Send a detailed report to our security team by opening a [private security advisory](https://github.com/leonibr/community-extensions-cache-postgres/security/advisories/new)

### What to Include in Your Report

- A clear description of the vulnerability
- Steps to reproduce the issue
- Versions affected
- Potential impact
- Any possible mitigations you've identified

### What to Expect

1. **Acknowledgment**: We aim to acknowledge receipt of your report within 48 hours.

2. **Updates**: We will keep you informed about:

   - Our progress in investigating the issue
   - Any questions we have about the report
   - The timeline for releasing a fix

3. **Fix Development**: Once validated, we will:

   - Develop and test a fix
   - Prepare security advisory documentation
   - Release the fix following our standard release process

4. **Public Disclosure**: We will coordinate with you on the timing of public disclosure.

## Security best practices

- Use fixed, trusted schema and table identifiers and a dedicated database role. Pre-provision the table and set `CreateInfrastructure=false` to avoid granting DDL privileges during normal operation.
- Store credentials outside source control. Use [Npgsql TLS certificate validation](https://www.npgsql.org/doc/security.html) with `SSL Mode=VerifyFull`. For rotating credentials see [the shared data source example](README.md#managed-identity-and-password-rotation). Return the same application-owned data source from `DataSourceFactory`.
- Configure pool limits and timeouts with [Npgsql connection parameters](https://www.npgsql.org/doc/connection-string-parameters.html) such as `Maximum Pool Size` and `Command Timeout`. These belong to Npgsql.
- Keep sensitive data out of keys and restrict access to cache values and backups. Debug logs may include keys. Use dedicated database auditing when required. Redact connection details, payloads and tokens before sharing diagnostics.

## Security Updates

- Security updates are released as soon as possible after validation
- Updates follow semantic versioning
- Breaking changes in security updates are avoided when possible
- Security advisories will be published on our GitHub repository

## Contributing Security Improvements

If you want to contribute security improvements:

1. Follow the standard contribution process in CONTRIBUTING.md
2. Include security impact in pull request descriptions
3. Add tests for security-related changes
4. Update security documentation as needed

## License

Security-related contributions are subject to the same MIT License as the main project.
