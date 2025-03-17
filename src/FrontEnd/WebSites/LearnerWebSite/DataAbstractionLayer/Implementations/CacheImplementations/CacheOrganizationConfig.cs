// <copyright file="CacheOrganizationConfig.cs" company="Microsoft Corporation">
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
    using Microsoft.Learning.Mlx.Models;

    /// <summary>
    /// Implementation for ICOrganization Config
    /// </summary>
    public class CacheOrganizationConfig : ICOrganizationConfig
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
        /// Initializes a new instance of the <see cref="CacheOrganizationConfig"/> class.
        /// </summary>
        /// <param name="logger">Logger.</param>
        /// <param name="cacheService">Cache object by DI</param>
        public CacheOrganizationConfig(ILogger logger, ICache cacheService)
        {
            this.logger = logger;
            this.cacheService = cacheService;
        }

        /// <summary>
        /// Get The OrganizationConfig Data.
        /// </summary>
        /// <returns>Returns OrganizationConfig</returns>
        public OrganizationConfig GetOrganizationConfig()
        {
            return this.cacheService.Get<OrganizationConfig>(logger, CacheConstants.OrgConfigKeyName);
        }

        /// <inheritdoc/>
        public VersionModel GetVersion()
        {
            return this.cacheService.Get<VersionModel>(logger, CacheConstants.VersionInfoKeyName);
        }

        /// <summary>
        /// Set The OrganizationConfig Data.
        /// </summary>
        /// <param name="orgConfig">Organization Config</param>
        public void SetOrganizationConfig(OrganizationConfig orgConfig)
        {
            this.cacheService.Add(logger, CacheConstants.OrgConfigKeyName, orgConfig);
        }

        /// <inheritdoc/>
        public void SetVersion(VersionModel versionModel, TimeSpan? cacheExpiryDuration)
        {
            this.cacheService.Add(logger, CacheConstants.VersionInfoKeyName, versionModel, cacheExpiryDuration);
        }

        /// <summary>
        /// Remove The OrganizationConfig Data.
        /// </summary>
        public void RemoveOrganizationConfig()
        {
            try
            {
                this.cacheService.Remove(CacheConstants.OrgConfigKeyName);
            }
            catch (Exception ex)
            {
                throw new SangamException(ErrorResource.ErrorRemovingOrganizationConfigCache, ErrorResourceCode.ErrorRemovingOrganizationConfig, HttpStatusCode.InternalServerError, LoggingConstants.Severity.Critical, ex);
            }
        }
    }
}
