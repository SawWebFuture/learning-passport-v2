//-------------------------------------------------------------------------------------
// <copyright file="ICache.cs" company="Microsoft Corporation">
// Copyright (c) Microsoft Corporation. All rights reserved.
// </copyright>
//-------------------------------------------------------------------------------------

namespace Microsoft.Learning.Mlx.DAL.Cache
{
    using System;
    using Microsoft.Extensions.Logging;

    /// <summary>
    /// Interface for Caching
    /// </summary>
    public interface ICache
    {
        /// <summary>
        /// Check whether a key exists in the Cache or not.
        /// </summary>
        /// <param name="key">Name of the key.</param>
        /// <returns>Whether the key exists in the Cache or not</returns>
        bool Contains(string key);

        /// <summary>
        /// Add the object for key in Cache.
        /// </summary>
        /// <typeparam name="T">The Class Type</typeparam>
        /// <param name="logger">Logger.</param>
        /// <param name="key">Name of the key.</param>
        /// <param name="value">Value Object.</param>
        /// <param name="expiry">Optional expiry time span for caching policy configuration.</param>
        void Add<T>(ILogger logger, string key, T value, TimeSpan? expiry = null);

        /// <summary>
        /// Gets the object stored for key in Cache.
        /// </summary>
        /// <typeparam name="T">The Class Type</typeparam>
        /// <param name="logger">Logger.</param>
        /// <param name="key">Name of the key.</param>
        /// <returns>The value object</returns>
        T Get<T>(ILogger logger, string key);

        /// <summary>
        /// Delete a key from the cache.
        /// </summary>
        /// <param name="key">Name of the key.</param>
        void Remove(string key);

        /// <summary>
        /// Dispose Cache Object.
        /// </summary>
        void Dispose();
    }
}
