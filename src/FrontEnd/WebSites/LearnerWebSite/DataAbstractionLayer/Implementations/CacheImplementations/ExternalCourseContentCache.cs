// <copyright file="ExternalCourseContentCache.cs" company="Microsoft Corporation">
// Copyright (c) Microsoft Corporation. All rights reserved.
// </copyright>
// <summary></summary>
// ***********************************************************************

namespace Microsoft.Learning.Mlx.DAL.Implementations.CacheImplementations
{
    using System;
    using System.Collections.Generic;
    using System.Globalization;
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
        /// Cache time for the all content provider.
        /// </summary>
        private const int CacheTimeInHour = 1;

        /// <summary>
        /// Logger.
        /// </summary>
        private readonly ILogger logger;

        /// <summary>
        /// Injected in the constructor
        /// </summary>
        private readonly ICache cacheService;

        /// <summary>
        /// Initializes a new instance of the <see cref="ExternalCourseContentCache" /> class.
        /// </summary>
        /// <param name="logger">Logger.</param>
        /// <param name="cacheService">Cache object by DI</param>
        public ExternalCourseContentCache(ILogger logger, ICache cacheService)
        {
            this.logger = logger;
            this.cacheService = cacheService;
        }

        /// <inheritdoc/>
        public List<ExternalContentCourseModel> Get(int contentProviderId)
        {
            string key = string.Concat(CacheConstants.ExternalCourseKeyNamePrefix, CacheConstants.CacheKeyNameDelimiter, contentProviderId.ToString(CultureInfo.InvariantCulture));
            return this.cacheService.Get<List<ExternalContentCourseModel>>(logger, key);
        }

        /// <inheritdoc/>
        public void Set(List<ExternalContentCourseModel> externalDigitalContentCourseModels, int contentProviderId)
        {
            string key = string.Concat(CacheConstants.ExternalCourseKeyNamePrefix, CacheConstants.CacheKeyNameDelimiter, contentProviderId.ToString(CultureInfo.InvariantCulture));
            this.cacheService.Add(logger, key, externalDigitalContentCourseModels, new TimeSpan(CacheTimeInHour, 0, 0));
        }
    }
}