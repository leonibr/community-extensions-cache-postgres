// Copyright (c) .NET Foundation. All rights reserved.
// Licensed under the Apache License, Version 2.0. See License.txt in the project root for license information.

using System.Threading;
using System.Threading.Tasks;
using Microsoft.Extensions.Caching.Distributed;

namespace Community.Microsoft.Extensions.Caching.PostgreSql
{
    /// <summary>Storage operations used by the PostgreSQL cache. Applications normally inject IDistributedCache.</summary>
    public interface IDatabaseOperations
    {
        /// <summary>Reads a live value or returns null for a miss.</summary>
        byte[] GetCacheItem(string key);

        /// <summary>Reads a live value or returns null for a miss.</summary>
        Task<byte[]> GetCacheItemAsync(string key, CancellationToken cancellationToken);

        /// <summary>Refreshes sliding expiration for a live key.</summary>
        void RefreshCacheItem(string key);

        /// <summary>Refreshes sliding expiration for a live key.</summary>
        Task RefreshCacheItemAsync(string key, CancellationToken cancellationToken);

        /// <summary>Removes the specified key.</summary>
        void DeleteCacheItem(string key);

        /// <summary>Removes the specified key.</summary>
        Task DeleteCacheItemAsync(string key, CancellationToken cancellationToken);

        /// <summary>Stores or replaces a value with its expiration policy.</summary>
        void SetCacheItem(string key, byte[] value, DistributedCacheEntryOptions options);

        /// <summary>Stores or replaces a value with its expiration policy.</summary>
        Task SetCacheItemAsync(string key, byte[] value, DistributedCacheEntryOptions options, CancellationToken cancellationToken);

        /// <summary>Deletes expired rows from the cache table.</summary>
        Task DeleteExpiredCacheItemsAsync(CancellationToken cancellationToken);
    }
}