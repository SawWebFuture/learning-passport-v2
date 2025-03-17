// ***********************************************************************
// <copyright file="ICOrganizationConfig.cs" company="Microsoft Corporation">
// Copyright (c) Microsoft Corporation. All rights reserved.
// </copyright>
// <summary>Tenant interface to create, update and get Tenant(organization) data</summary>
// ***********************************************************************

namespace Microsoft.Learning.Mlx.DAL.Contracts.CacheContracts
{
    using System;
    using Microsoft.Learning.Mlx.DataAccess.Entities;
    using Microsoft.Learning.Mlx.Models;

    /// <summary>
    /// An interface ICOrganizationConfig that defines necessary methods for Cached Organization config data 
    /// </summary>
    public interface ICOrganizationConfig
    {
        /// <summary>
        /// Get The OrganizationConfig Data.
        /// </summary>
        /// <returns>Returns OrganizationConfig</returns>
        OrganizationConfig GetOrganizationConfig();

        /// <summary>
        /// Gets the version metadata.
        /// </summary>
        /// <returns>The version model.</returns>
        VersionModel GetVersion();

        /// <summary>
        /// Get The OrganizationConfig Data.
        /// </summary>
        /// <param name="orgConfig">Organization Config</param>
        void SetOrganizationConfig(OrganizationConfig orgConfig);

        /// <summary>
        /// Sets the version metadata.
        /// </summary>
        /// <param name="versionModel">The version metadata model.</param>
        /// <param name="cacheExpiryDuration">Optional expiry duration for the version cache.</param>
        void SetVersion(VersionModel versionModel, TimeSpan? cacheExpiryDuration);

        /// <summary>
        /// Get The OrganizationConfig Data.
        /// </summary>
        void RemoveOrganizationConfig();
    }
}
