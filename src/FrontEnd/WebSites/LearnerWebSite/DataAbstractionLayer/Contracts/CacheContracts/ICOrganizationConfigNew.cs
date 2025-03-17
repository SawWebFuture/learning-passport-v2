// <copyright file="ICOrganizationConfigNew.cs" company="Microsoft Corporation">
// Copyright (c) Microsoft Corporation. All rights reserved.
// </copyright>

namespace Microsoft.Learning.Mlx.DAL.Contracts.CacheContracts
{
    using Microsoft.Learning.Mlx.Models.ProfileFields.Cache;

    /// <summary>
    /// Interface to interact with cached CachedOrganizationConfigNew objects.
    /// </summary>
    public interface ICOrganizationConfigNew
    {
        /// <summary>
        /// Gets CacheOrganiztionConfigNew from cache identified by organization id.
        /// </summary>
        /// <param name="orgId">Organization id.</param>
        /// <returns>Returns CacheOrganiztionConfigNew object.</returns>
        CachedOrganizationConfigNew Get(int orgId);

        /// <summary>
        /// Adds new CacheOrganiztionConfigNew object to cache.
        /// </summary>
        /// <param name="orgConfig">Organization Config New</param>
        void Add(CachedOrganizationConfigNew orgConfig);

        /// <summary>
        /// Removes CacheOrganiztionConfigNew object  identified by organization id from cache.
        /// </summary>
        /// <param name="orgId">Organization id.</param>
        void Remove(int orgId);
    }
}
