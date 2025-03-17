// <copyright file="ExternalCourseContentCache.cs" company="Microsoft Corporation">
// Copyright (c) Microsoft Corporation. All rights reserved.
// </copyright>
// <summary></summary>
// ***********************************************************************

namespace Microsoft.Learning.Mlx.DAL.Implementations.CacheImplementations
{
    using System;
    using System.Collections.Generic;
    using Microsoft.Extensions.Logging;
    using Microsoft.Learning.Mlx.DAL.Cache;
    using Microsoft.Learning.Mlx.DAL.Contracts.CacheContracts;
    using Microsoft.Learning.Mlx.Models;

    /// <summary>
    /// Implementation for IExternalCourseContentCache
    /// </summary>
    public class ExternalCourseContentCache : IExternalCourseContentCache
    {
        /// <summary>
        /// Cache time for the ms learn content.
        /// </summary>
        private const int CacheTimeInHour = 1;

        /// <summary>
        /// Logger.
        /// </summary>
        private readonly ILogger logger;

        /// <summary>
        /// The cache key
        /// </summary>
        private readonly string CacheKey;

        /// <summary>
        /// Injected in the constructor
        /// </summary>
        private readonly ICache cacheService;

        /// <summary>
        /// Initializes a new instance of the <see cref="ExternalCourseContentCache" /> class.
        /// </summary>
        /// <param name="logger">Logger.</param>
        /// <param name="cacheService">Cache object by DI</param>
        /// <param name="cacheKey">The cache key.</param>
        public ExternalCourseContentCache(ILogger logger, ICache cacheService, string cacheKey)
        {
            this.logger = logger;
            this.cacheService = cacheService;
            CacheKey = cacheKey;
        }

        /// <inheritdoc/>
        public List<ExternalContentCourseModel> Get()
        {
            string key = string.Concat(CacheConstants.ExternalCourseMSLearnKeyNamePrefix, CacheConstants.CacheKeyNameDelimiter, CacheKey);
            return this.cacheService.Get<List<ExternalContentCourseModel>>(logger, key);
        }

        /// <inheritdoc/>
        public void Set(List<ExternalContentCourseModel> externalDigitalContentCourseModels)
        {
            string key = string.Concat(CacheConstants.ExternalCourseMSLearnKeyNamePrefix, CacheConstants.CacheKeyNameDelimiter, CacheKey);
            this.cacheService.Add(logger, key, externalDigitalContentCourseModels, new TimeSpan(CacheTimeInHour, 0, 0));
        }
    }
}