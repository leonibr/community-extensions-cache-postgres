using Microsoft.Extensions.Internal;
using Microsoft.Extensions.Options;
using System;
using Npgsql;

namespace Community.Microsoft.Extensions.Caching.PostgreSql
{
    /// <summary>Configures the singleton PostgreSQL distributed cache. Set schema, table and a connection source.</summary>
    public class PostgreSqlCacheOptions : IOptions<PostgreSqlCacheOptions>
    {
        /// <summary>Returns the same application-owned Npgsql data source for each connection request. Takes precedence over ConnectionString. Dispose the source at shutdown.</summary>
        public Func<NpgsqlDataSource> DataSourceFactory { get; set; }

        /// <summary>PostgreSQL connection string. Required unless DataSourceFactory supplies a data source. Keep credentials outside source control.</summary>
        public string ConnectionString { get; set; }

        /// <summary>Clock used to calculate expiration. Override in tests to control UTC time.</summary>
        public ISystemClock SystemClock { get; set; } = new SystemClock();

        /// <summary>Interval between cleanup scans. Null uses 30 minutes. Use at least 5 minutes when cleanup is enabled.</summary>
        public TimeSpan? ExpiredItemsDeletionInterval { get; set; }

        /// <summary>Required, case-sensitive schema identifier. Use a trusted constant because it is interpolated into SQL.</summary>
        public string SchemaName { get; set; }

        /// <summary>Required, case-sensitive table identifier within the schema. Use a trusted constant because it is interpolated into SQL.</summary>
        public string TableName { get; set; }

        /// <summary>Create missing schema and table when the cache is resolved. Disable for pre-provisioned databases. Does not migrate existing tables.</summary>
        public bool CreateInfrastructure { get; set; } = true;

        /// <summary>Positive sliding window used only when the entry has no explicit absolute, relative or sliding expiration.</summary>
        public TimeSpan DefaultSlidingExpiration { get; set; } = TimeSpan.FromMinutes(20);

        /// <summary>Skip background deletion on this instance. Arrange cleanup elsewhere. Expired entries still miss.</summary>
        public bool DisableRemoveExpired { get; set; } = false;

        /// <summary>Refresh sliding expiration on reads. When disabled, use Refresh or RefreshAsync explicitly to extend the window.</summary>
        public bool UpdateOnGetCacheItem { get; set; } = true;

        /// <summary>Skip infrastructure creation, cleanup, refresh and writes. Set and Remove have no effect. Reads never extend expiration.</summary>
        public bool ReadOnlyMode { get; set; } = false;

        PostgreSqlCacheOptions IOptions<PostgreSqlCacheOptions>.Value => this;
    }
}
