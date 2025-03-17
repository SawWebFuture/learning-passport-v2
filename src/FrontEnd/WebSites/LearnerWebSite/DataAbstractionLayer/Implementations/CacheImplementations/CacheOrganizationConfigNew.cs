// <copyright file="CacheOrganizationConfigNew.cs" company="Microsoft Corporation">
// Copyright (c) Microsoft Corporation. All rights reserved.
// </copyright>

namespace Microsoft.Learning.Mlx.DAL.Implementations.CacheImplementations
{
    using System.Collections.Concurrent;
    using System.Collections.Generic;
    using Microsoft.Extensions.Logging;
    using Microsoft.Learning.Mlx.DAL.Cache;
    using Microsoft.Learning.Mlx.DAL.Contracts.CacheContracts;
    using Microsoft.Learning.Mlx.Models.ProfileFields.Cache;

    /// <summary>
    /// Implements ICOrganizationConfigNew.
    /// Methods to interact with cached CachedOrganizationConfigNew objects.
    /// </summary>
    public class CacheOrganizationConfigNew : ICOrganizationConfigNew
    {
        /// <summary>
        /// Logger.
        /// </summary>
        private readonly ILogger logger;

        /// <summary>
        /// Cache service object.
        /// </summary>
        private readonly ICache cacheService;

        /// <summary>
        /// Initializes a new instance of the <see cref="CacheOrganizationConfig"/> class.
        /// </summary>
        /// <param name="logger">Logger.</param>
        /// <param name="cacheService">Injected cache service object.</param>
        public CacheOrganizationConfigNew(ILogger logger, ICache cacheService)
        {
            this.logger = logger;
            this.cacheService = cacheService;
        }

        /// <inheritdoc/>
        public CachedOrganizationConfigNew Get(int orgId)
        {
            var orgConfigs = this.cacheService.Get<IDictionary<int, CachedOrganizationConfigNew>>(logger, CacheConstants.OrgConfigNewKeyName);
            if (orgConfigs == null || orgConfigs.Count == 0)
            {
                return null;
            }

            orgConfigs.TryGetValue(orgId, out CachedOrganizationConfigNew orgConfig);

            return orgConfig;
        }

        /// <inheritdoc/>
        public void Add(CachedOrganizationConfigNew orgConfig)
        {
            var orgConfigs = this.cacheService.Get<IDictionary<int, CachedOrganizationConfigNew>>(logger, CacheConstants.OrgConfigNewKeyName);
            if (orgConfigs == null)
            {
                orgConfigs = new ConcurrentDictionary<int, CachedOrganizationConfigNew>();
                this.cacheService.Add(logger, CacheConstants.OrgConfigNewKeyName, orgConfigs);
            }

            // Write/update existing value.
            orgConfigs[orgConfig.OrganizationID] = orgConfig;
        }

        /// <inheritdoc/>
        public void Remove(int orgId)
        {
            var orgConfigs = this.cacheService.Get<IDictionary<int, CachedOrganizationConfigNew>>(logger, CacheConstants.OrgConfigNewKeyName);
            if (orgConfigs == null)
            {
                return;
            }

            orgConfigs.Remove(orgId);
        }
    }
}
