// <copyright file="LessonCache.cs" company="Microsoft Corporation">
// Copyright (c) Microsoft Corporation. All rights reserved.
// </copyright>

namespace Microsoft.Learning.Mlx.DAL.Implementations.CacheImplementations
{
    using System;
    using Microsoft.Extensions.Logging;
    using Microsoft.Learning.Mlx.DAL.Cache;
    using Microsoft.Learning.Mlx.DAL.Contracts.CacheContracts;
    using Microsoft.Learning.Mlx.DataAccess.Entities;    

    /// <summary>
    /// Lesson cache service methods
    /// </summary>
    public class LessonCache : ILessonCache
    {
        /// <summary>
        /// Lesson cache TTL
        /// </summary>
        private const int LessonCacheExpirationInDays = 90;

        /// <summary>
        /// Logger.
        /// </summary>
        private readonly ILogger logger;

        /// <summary>
        /// Private instance of cache service
        /// </summary>
        private readonly ICache cacheService;

        /// <summary>
        /// Initializes a new instance of the <see cref="LessonCache"/> class.
        /// </summary>
        /// <param name="logger">Logger.</param>
        /// <param name="cacheService">DI instance of Cache</param>
        public LessonCache(
            ILogger logger,
            ICache cacheService)
        {
            this.logger = logger;
            this.cacheService = cacheService;
        }

        /// <inheritdoc/>
        public CourseItems GetByAlternativeMediaId(string alternativeMediaId)
        {
            string key = string.Concat(CacheConstants.LessonDataKeyNamePrefix, CacheConstants.CacheKeyNameDelimiter, alternativeMediaId);
            return this.cacheService.Get<CourseItems>(logger, key);
        }

        /// <inheritdoc/>
        public void SetByAlternativeMediaId(string alternativeMediaId, CourseItems lesson)
        {
            string key = string.Concat(CacheConstants.LessonDataKeyNamePrefix, CacheConstants.CacheKeyNameDelimiter, alternativeMediaId);
            this.cacheService.Add(logger, key, lesson, TimeSpan.FromDays(LessonCacheExpirationInDays));
        }

        /// <inheritdoc/>
        public void RemoveByAlternativeMediaId(string alternativeMediaId)
        {
            string key = string.Concat(CacheConstants.LessonDataKeyNamePrefix, CacheConstants.CacheKeyNameDelimiter, alternativeMediaId);
            this.cacheService.Remove(key);
        }

        /// <inheritdoc />
        public string GetMediaContentKey(string contentKeyId)
        {
            string key = string.Concat(CacheConstants.LessonDataKeyNamePrefix, CacheConstants.CacheKeyNameDelimiter, contentKeyId);
            return this.cacheService.Get<string>(logger, key);
        }

        /// <inheritdoc />
        public void SetMediaContentKey(string contentKeyId, string contentKey)
        {
            string key = string.Concat(CacheConstants.LessonDataKeyNamePrefix, CacheConstants.CacheKeyNameDelimiter, contentKeyId);
            this.cacheService.Add(logger, key, contentKey, TimeSpan.FromDays(LessonCacheExpirationInDays));
        }

        /// <inheritdoc />
        public void RemoveMediaContentKey(string contentKeyId)
        {
            string key = string.Concat(CacheConstants.LessonDataKeyNamePrefix, CacheConstants.CacheKeyNameDelimiter, contentKeyId);
            this.cacheService.Remove(key);
        }
    }
}
