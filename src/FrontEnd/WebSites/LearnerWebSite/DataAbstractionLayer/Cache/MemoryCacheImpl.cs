//-------------------------------------------------------------------------------------
// <copyright file="MemoryCacheImpl.cs" company="Microsoft Corporation">
// Copyright (c) Microsoft Corporation. All rights reserved.
// </copyright>
//-------------------------------------------------------------------------------------

namespace Microsoft.Learning.Mlx.DAL.Cache
{
    using System;
    using System.Runtime.Caching;
    using Microsoft.Extensions.Logging;
    using Microsoft.Learning.Mlx.Diagnostics;
    using static Microsoft.Learning.Mlx.Diagnostics.LoggingConstants;

    /// <summary>
    /// MemoryCache implementation for Caching
    /// </summary>
    public class MemoryCacheImpl : ICache
    {
        /// <summary>
        /// Object of MemoryCache.
        /// </summary>
        private readonly MemoryCache cache;

        /// <summary>
        /// cache policy.
        /// </summary>
        private readonly CacheItemPolicy cachePolicy;

        /// <summary>
        /// Initializes a new instance of the <see cref="MemoryCacheImpl"/> class.
        /// </summary>
        /// <param name="memCacheObj">MemoryCache Object.</param>
        public MemoryCacheImpl(MemoryCache memCacheObj)
        {
            this.cache = memCacheObj;
            this.cachePolicy = new CacheItemPolicy();
        }

        /// <summary>
        /// Check whether a key exists in the Cache or not.
        /// </summary>
        /// <param name="key">Name of the key.</param>
        /// <returns>Whether the key exists in the Cache or not</returns>
        public bool Contains(string key)
        {
            return this.cache.Contains(key);
        }

        /// <summary>
        /// Add the object for key in Cache.
        /// </summary>
        /// <typeparam name="T">The Class Type</typeparam>
        /// <param name="logger">Logger.</param>
        /// <param name="key">Name of the key.</param>
        /// <param name="value">Value Object.</param>
        /// <param name="expiry">Expiration time span for caching policy configuration.</param>
        public void Add<T>(ILogger logger, string key, T value, TimeSpan? expiry = null)
        {
            expiry = expiry ?? CacheConstants.DefaultExpiration;
            try
            {
                this.cache.Add(
                    new CacheItem(key, value),
                    expiry.HasValue ? new CacheItemPolicy() { AbsoluteExpiration = DateTimeOffset.UtcNow.Add(expiry.Value) } : this.cachePolicy);
            }
            catch (Exception ex)
            {
                logger.LogError(ex, LoggerHelper.PrepareLogMessage(ex, null, ScenarioTags.CacheKeyAddition));
            }
        }

        /// <summary>
        /// Gets the object stored for key in Cache.
        /// </summary>
        /// <typeparam name="T">The Class Type</typeparam>
        /// <param name="logger">Logger.</param>
        /// <param name="key">Name of the key.</param>
        /// <returns>The value object</returns>
        public T Get<T>(ILogger logger, string key)
        {
            object value = null;
            try
            {
                value = this.cache.Get(key);
            }
            catch (Exception ex)
            {
                logger.LogError(ex, LoggerHelper.PrepareLogMessage(ex, null, ScenarioTags.CacheValueRetrieval));
            }

            return (T)value;
        }

        /// <summary>
        /// Delete a key from the cache.
        /// </summary>
        /// <param name="key">Name of the key.</param>
        public void Remove(string key)
        {
            if (this.Contains(key))
            {
                this.cache.Remove(key);
            }
        }

        /// <summary>
        /// Dispose Cache Object.
        /// </summary>
        public void Dispose()
        {
            this.cache.Dispose();
        }
    }
}
