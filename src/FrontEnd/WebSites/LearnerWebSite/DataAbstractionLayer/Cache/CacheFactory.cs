//-------------------------------------------------------------------------------------
// <copyright file="CacheFactory.cs" company="Microsoft Corporation">
// Copyright (c) Microsoft Corporation. All rights reserved.
// </copyright>
//-------------------------------------------------------------------------------------

namespace Microsoft.Learning.Mlx.DAL.Cache
{    
    using System.Runtime.Caching;
    using Microsoft.Learning.Mlx.Commons;

    /// <summary>
    /// Factory to decide Which Cache implementations to be used
    /// </summary>
    public static class CacheFactory
    {
        /// <summary>
        /// Instance of the cache class.
        /// </summary>
        private static ICache CacheInstance;

        /// <summary>
        /// Get the cache instance to be used.
        /// </summary>
        /// <returns>Cache Object</returns>
        public static ICache GetCacheInstance()
        {
            if (CacheInstance == null) 
            {
                InitializeInstance();
            }

            return CacheInstance;
        }

        /// <summary>
        /// Purge the cache instance.
        /// </summary>
        public static void Purge()
        {
            CacheInstance.Dispose();
            if (!ConfigHelper.DistributedCacheEnabled) 
            {
                InitializeInstance();
            }
        }

        /// <summary>
        /// Initializes cache instance based on configuration.
        /// </summary>
        private static void InitializeInstance()
        {
            CacheInstance = ConfigHelper.DistributedCacheEnabled ? new DistributedCache() : GetNewCacheInstance();
        }

        /// <summary>
        /// Get a new cache instance to be used.
        /// </summary>
        /// <returns>New Cache Object</returns>
        private static ICache GetNewCacheInstance()
        {
            return new MemoryCacheImpl(new MemoryCache(CacheConstants.CacheStoreName));
        }
    }
}