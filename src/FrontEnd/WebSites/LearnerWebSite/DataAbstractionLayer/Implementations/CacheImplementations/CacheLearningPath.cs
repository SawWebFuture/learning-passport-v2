// <copyright file="CacheLearningPath.cs" company="Microsoft Corporation">
// Copyright (c) Microsoft Corporation. All rights reserved.
// </copyright>
// <summary></summary>
// ***********************************************************************

namespace Microsoft.Learning.Mlx.DAL.Implementations.CacheImplementations
{
    using System;
    using System.Net;
    using Microsoft.Extensions.Logging;
    using Microsoft.Learning.Mlx.Commons;
    using Microsoft.Learning.Mlx.DAL.Cache;
    using Microsoft.Learning.Mlx.DAL.Contracts.CacheContracts;
    using Microsoft.Learning.Mlx.DataAccess.Entities;
    using Microsoft.Learning.Mlx.Diagnostics;

    /// <summary>
    /// Implementation for ICLearningPath
    /// </summary>
    public class CacheLearningPath : ICLearningPath
    {
        /// <summary>
        /// Logger.
        /// </summary>
        private readonly ILogger logger;

        /// <summary>
        /// Injected in the constructor
        /// </summary>
        private readonly ICache cacheService;

        /// <summary>
        /// Initializes a new instance of the <see cref="CacheLearningPath"/> class.
        /// </summary>
        /// <param name="logger">Logger.</param>
        /// <param name="cacheService">Cache object by DI</param>
        public CacheLearningPath(ILogger logger, ICache cacheService)
        {
            this.logger = logger;
            this.cacheService = cacheService;
        }

        /// <summary>
        /// Removes a learning path's data from cache.
        /// </summary>
        /// <param name="learningPathId">The learning path identifier.</param>
        public void RemoveLearningPath(int learningPathId)
        {
            string keyName = BuildLearningPathIdKeyname(learningPathId);
            try
            {
                this.cacheService.Remove(keyName);
            }
            catch (Exception ex)
            {
                throw new SangamException(string.Format(ErrorResource.ErrorLearningPathRemovalCache, learningPathId), ErrorResourceCode.ErrorLearningPathRemoval, HttpStatusCode.InternalServerError, LoggingConstants.Severity.Critical, ex);
            }
        }

        /// <summary>
        /// Set a Learning Path's data in cache
        /// </summary>
        /// <param name="learningPathId">Learning Path Id</param>
        /// <param name="learningPath">Learning Path Object</param>
        public void SetLearningPathById(int learningPathId, LearningPath learningPath)
        {
            string keyName = BuildLearningPathIdKeyname(learningPathId);
            this.cacheService.Add(logger, keyName, learningPath);
        }

        /// <summary>
        /// Gets an instance of a learning path from cache 
        /// </summary>
        /// <param name="learningPathId">Learning Path identifier</param>
        /// <returns>Learning Path object</returns>
        public LearningPath GetLearningPathById(int learningPathId)
        {
            string keyName = BuildLearningPathIdKeyname(learningPathId);
            return this.cacheService.Get<LearningPath>(logger, keyName);
        }

        /// <summary>
        /// Builds the key for learning path cache using learning path Id
        /// </summary>
        /// <param name="learningPathId">Learning Path Identifier</param>
        /// <returns>The key for learning path</returns>
        private string BuildLearningPathIdKeyname(int learningPathId)
        {
            return string.Concat(CacheConstants.LearningPathDataKeynamePrefix, CacheConstants.CacheKeyNameDelimiter, learningPathId);
        }
    }
}
