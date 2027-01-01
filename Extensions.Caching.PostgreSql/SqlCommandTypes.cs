using System;

namespace Community.Microsoft.Extensions.Caching.PostgreSql;

/// <summary>Key and instant for reading or refreshing an entry.</summary>
public record ItemIdUtcNow
{
    /// <summary>Cache key.</summary>
    public string Id { get; internal set; }

    /// <summary>Operation time in UTC.</summary>
    public DateTimeOffset UtcNow { get; internal set; }
}

/// <summary>Parameters for writing a cache entry.</summary>
public record ItemFull
{
    /// <summary>Cache key.</summary>
    public string Id { get; internal set; }
    /// <summary>Current expiration deadline.</summary>
    public DateTimeOffset ExpiresAtTime { get; internal set; }
    /// <summary>Serialized payload.</summary>
    public byte[] Value { get; internal set; }
    /// <summary>Sliding window in seconds, if set.</summary>
    public double? SlidingExpirationInSeconds { get; internal set; }
    /// <summary>Fixed expiration limit, if set.</summary>
    public DateTimeOffset? AbsoluteExpiration { get; internal set; }
}

/// <summary>Time parameter for expiration cleanup.</summary>
public record CurrentUtcNow
{
    /// <summary>Operation time in UTC.</summary>
    public DateTimeOffset UtcNow { get; internal set; }
}

/// <summary>Key parameter for deletion.</summary>
public record ItemIdOnly
{
    /// <summary>Cache key.</summary>
    public string Id { get; internal set; }
}