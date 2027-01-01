namespace Community.Microsoft.Extensions.Caching.PostgreSql;

/// <summary>PostgreSQL command templates. Use only trusted schema and table identifiers.</summary>
public class SqlCommands
{
    private readonly string _schemaName;
    private readonly string _tableName;

    /// <summary>Builds templates for a trusted schema and table.</summary>
    public SqlCommands(string schemaName, string tableName)
    {
        _schemaName = schemaName;
        _tableName = tableName;
    }

    /// <summary>Creates the schema and cache table if absent.</summary>
    public string CreateSchemaAndTableSql =>
        $"""
        CREATE SCHEMA IF NOT EXISTS "{_schemaName}";
        CREATE TABLE IF NOT EXISTS "{_schemaName}"."{_tableName}"
        (
            "Id" text COLLATE pg_catalog."default" NOT NULL,
            "Value" bytea,
            "ExpiresAtTime" timestamp with time zone,
            "SlidingExpirationInSeconds" double precision,
            "AbsoluteExpiration" timestamp with time zone,
            PRIMARY KEY ("Id")
        )
        """;

    /// <summary>Returns the payload for a live key.</summary>
    public string GetCacheItemSql =>
        $"""
        SELECT "Value"
        FROM "{_schemaName}"."{_tableName}"
        WHERE "Id" = @Id AND @UtcNow < "ExpiresAtTime"
        """;

    /// <summary>Inserts an entry or replaces its payload and deadlines on conflict.</summary>
    public string SetCacheSql =>
        $"""
        INSERT INTO "{_schemaName}"."{_tableName}" ("Id", "Value", "ExpiresAtTime", "SlidingExpirationInSeconds", "AbsoluteExpiration")
            VALUES (@Id, @Value, @ExpiresAtTime, @SlidingExpirationInSeconds, @AbsoluteExpiration)
        ON CONFLICT("Id") DO
        UPDATE SET
            "Value" = EXCLUDED."Value",
            "ExpiresAtTime" = EXCLUDED."ExpiresAtTime",
            "SlidingExpirationInSeconds" = EXCLUDED."SlidingExpirationInSeconds",
            "AbsoluteExpiration" = EXCLUDED."AbsoluteExpiration"
        """;

    /// <summary>Extends a live sliding entry up to its absolute deadline.</summary>
    public string UpdateCacheItemSql =>
        $"""
        UPDATE "{_schemaName}"."{_tableName}"
        SET "ExpiresAtTime" = LEAST("AbsoluteExpiration", @UtcNow + "SlidingExpirationInSeconds" * interval '1 second')
        WHERE "Id" = @Id
            AND @UtcNow < "ExpiresAtTime"
            AND "SlidingExpirationInSeconds" IS NOT NULL
            AND ("AbsoluteExpiration" IS NULL OR "AbsoluteExpiration" <> "ExpiresAtTime")
        """;

    /// <summary>Removes a key.</summary>
    public string DeleteCacheItemSql =>
        $"""
        DELETE FROM "{_schemaName}"."{_tableName}"
        WHERE "Id" = @Id
        """;

    /// <summary>Removes expired rows.</summary>
    public string DeleteExpiredCacheSql =>
        $"""
        DELETE FROM "{_schemaName}"."{_tableName}"
        WHERE @UtcNow >= "ExpiresAtTime"
        """;
}