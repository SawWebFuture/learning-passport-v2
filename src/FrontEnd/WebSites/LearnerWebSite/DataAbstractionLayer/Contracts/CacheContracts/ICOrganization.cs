// ***********************************************************************
// <copyright file="ICOrganization.cs" company="Microsoft Corporation">
// Copyright (c) Microsoft Corporation. All rights reserved.
// </copyright>
// <summary></summary>
// ***********************************************************************

namespace Microsoft.Learning.Mlx.DAL.Contracts.CacheContracts
{
    using System.Collections.Generic;
    using Microsoft.Learning.Mlx.Models;    

    /// <summary>
    /// Interface ICOrganization
    /// </summary>
    public interface ICOrganization
    {
        /// <summary>
        /// Get all organizations from cache
        /// </summary>
        /// <returns>The list of all organizations</returns>
        IEnumerable<OrganizationDTO> GetAllOrganizations();

        /// <summary>
        /// Set organization data in cache
        /// </summary>
        /// <param name="organizationList">The organization list <see cref="OrganizationDTO"/></param>
        void SetAllOrganizations(IEnumerable<OrganizationDTO> organizationList);

        /// <summary>
        /// Remove all organization data from cache
        /// </summary>
        void RemoveAllOrganizations();
    }
}
