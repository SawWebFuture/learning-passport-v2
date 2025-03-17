// ***********************************************************************
// <copyright file="CacheOrganization.cs" company="Microsoft Corporation">
// Copyright (c) Microsoft Corporation. All rights reserved.
// </copyright>
// <summary></summary>
// ***********************************************************************

namespace Microsoft.Learning.Mlx.DAL.Implementations.CacheImplementations
{
    using System;
    using System.Collections.Generic;
    using System.Net;
    using Microsoft.Extensions.Logging;
    using Microsoft.Learning.Mlx.Commons;
    using Microsoft.Learning.Mlx.DAL.Cache;
    using Microsoft.Learning.Mlx.DAL.Contracts.CacheContracts;
    using Microsoft.Learning.Mlx.Diagnostics;
    using Microsoft.Learning.Mlx.Models;

    /// <summary>
    /// Implementation for ICOrganization
    /// </summary>
    public class CacheOrganization : ICOrganization
    {
        /// <summary>
        /// Logger.
        /// </summary>
        private readonly ILogger logger;

        /// <summary>
        /// Injected in Constructor
        /// </summary>
        private readonly ICache cacheService;

        /// <summary>
        /// Initializes a new instance of the <see cref="CacheOrganization"/> class.
        /// </summary>
        /// <param name="logger">Logger.</param>
        /// <param name="cacheService">Cache object by DI</param>
        public CacheOrganization(ILogger logger, ICache cacheService)
        {
            this.logger = logger;
            this.cacheService = cacheService;
        }

        /// <summary>
        /// Get all organizations from cache
        /// </summary>
        /// <returns>The list of all organizations</returns>
        public IEnumerable<OrganizationDTO> GetAllOrganizations()
        {
            return this.cacheService.Get<IEnumerable<OrganizationDTO>>(logger, CacheConstants.OrganizationKeyName);
        }

        /// <summary>
        /// Set organization list in cache
        /// </summary>
        /// <param name="organizationList">The organization list <see cref="OrganizationDTO"/></param>
        public void SetAllOrganizations(IEnumerable<OrganizationDTO> organizationList)
        {
            this.cacheService.Add(logger, CacheConstants.OrganizationKeyName, organizationList);
        }

        /// <summary>
        /// Remove all organization data from cache
        /// </summary>
        public void RemoveAllOrganizations()
        {
            try
            {
                this.cacheService.Remove(CacheConstants.OrganizationKeyName);
            }
            catch (Exception ex)
            {
                throw new SangamException(ErrorResource.ErrorOrganizationRemovalCache, ErrorResourceCode.ErrorOrganizationRemovalCache, HttpStatusCode.InternalServerError, LoggingConstants.Severity.Critical, ex);
            }
        }
    }
}
