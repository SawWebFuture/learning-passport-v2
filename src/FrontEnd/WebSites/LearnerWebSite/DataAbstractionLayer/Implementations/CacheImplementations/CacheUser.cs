// <copyright file="CacheUser.cs" company="Microsoft Corporation">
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
    /// Implementation for ICUser
    /// </summary>
    public class CacheUser : ICUser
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
        /// Initializes a new instance of the <see cref="CacheUser"/> class.
        /// </summary>
        /// <param name="logger">Logger.</param>
        /// <param name="cacheService">Cache object by DI</param>
        public CacheUser(ILogger logger, ICache cacheService)
        {
            this.logger = logger;
            this.cacheService = cacheService;
        }

        /// <summary>
        /// Get an instance of the MLX User
        /// </summary>
        /// <param name="uniqueIdentifier">Unique identifier</param>
        /// <returns>MLX User object</returns>
        public MLXUser GetUserBasedOnContact(string uniqueIdentifier)
        {
            return this.cacheService.Get<MLXUser>(logger, this.GetUserContactCacheKey(uniqueIdentifier));
        }

        /// <summary>
        /// Sets an instance of the MLX User in memory cache
        /// </summary>
        /// <param name="uniqueIdentifier">The Unique identifier</param>
        /// <param name="user">The MLX User object</param>
        public void SetUserBasedOnContact(string uniqueIdentifier, MLXUser user)
        {
            this.cacheService.Add(logger, this.GetUserContactCacheKey(uniqueIdentifier), user, TimeSpan.FromHours(ConfigHelper.UserCacheExpiryInHour));
        }

        /// <summary>
        /// Removes an instance of the MLX User in cache
        /// </summary>
        /// <param name="uniqueIdentifier">The Unique identifier</param>
        public void RemoveUserBasedOnContact(string uniqueIdentifier)
        {
            try
            {
                this.cacheService.Remove(this.GetUserContactCacheKey(uniqueIdentifier));
            }
            catch (Exception ex)
            {
                throw new SangamException(string.Format(ErrorResource.ErrorUserContactRemovalCache), ErrorResourceCode.ErrorUserContactRemovalCache, HttpStatusCode.InternalServerError, LoggingConstants.Severity.Critical, ex);
            }
        }

        /// <summary>
        /// Gets the cache key used for retrieving users based on their contact info.
        /// </summary>
        /// <param name="uniqueIdentifier">The Unique identifier</param>
        /// <returns>The cache key</returns>
        private string GetUserContactCacheKey(string uniqueIdentifier)
        {
            return string.Concat(CacheConstants.UserContactKey, CacheConstants.CacheKeyNameDelimiter, uniqueIdentifier);
        }
    }
}
