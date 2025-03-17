// ***********************************************************************
// <copyright file="IDBOrganization.cs" company="Microsoft Corporation">
// Copyright (c) Microsoft Corporation. All rights reserved.
// </copyright>
// <summary></summary>
// ***********************************************************************

namespace Microsoft.Learning.Mlx.DAL.Contracts.DatabaseContracts
{
    using System.Collections.Generic;
    using Microsoft.Learning.Mlx.Models;

    /// <summary>
    /// Interface IDBOrganization
    /// </summary>
    public interface IDBOrganization
    {
        /// <summary>
        /// Get all organizations
        /// </summary>
        /// <returns>IEnumerable object of organizations</returns>
        IEnumerable<OrganizationDTO> GetAllOrganizations();

        /// <summary>
        /// Create an organization
        /// </summary>
        /// <param name="userId">The user identifier who initiated the action</param>
        /// <param name="name">The organization name</param>
        /// <param name="description">The organization description</param>
        /// <returns>The identifier of newly created organization</returns>
        int AddOrganization(int userId, string name, string description);

        /// <summary>
        /// Update organization
        /// </summary>
        /// <param name="userId">The user identifier who initiated the action</param>
        /// <param name="orgId">The organization identifier</param>
        /// <param name="name">The updated organization name</param>
        /// <param name="description">The updated organization description</param>
        void UpdateOrganization(int userId, int orgId, string name, string description);

        /// <summary>
        /// Delete organization
        /// </summary>
        /// <param name="orgId">The organization identifier</param>
        void DeleteOrganization(int orgId);
    }
}
