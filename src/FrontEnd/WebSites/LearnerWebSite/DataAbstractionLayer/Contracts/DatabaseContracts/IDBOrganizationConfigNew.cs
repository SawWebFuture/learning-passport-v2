// <copyright file="IDBOrganizationConfigNew.cs" company="Microsoft Corporation">
// Copyright (c) Microsoft Corporation. All rights reserved.
// </copyright>

namespace Microsoft.Learning.Mlx.DAL.Contracts.DatabaseContracts
{
    using System.Collections.Generic;
    using System.Threading.Tasks;

    using Microsoft.Learning.Mlx.DataAccess.Entities;
    using Microsoft.Learning.Mlx.Models.ProfileFields;

    /// <summary>
    /// IDBOrganizationConfigNew defines how to interact with OrganizationConfigNew object stored in DB.
    /// </summary>
    public interface IDBOrganizationConfigNew
    {
        /// <summary>
        /// Gets organizationConfigNew object from db.
        /// </summary>
        /// <param name="orgId">Organization id.</param>
        /// <returns>Returns OrganizationConfigNew data access entity.</returns>
        Task<OrganizationConfigNew> GetAsync(int orgId);

        /// <summary>
        /// Adds organizationConfigNew object in the db.
        /// </summary>
        /// <param name="orgConfig">OrganizationConfigNew.</param>
        /// <returns>Added OrganizationConfigNew entity.</returns>
        Task<OrganizationConfigNew> AddAsync(OrganizationConfigNew orgConfig);

        /// <summary>
        /// Updated OrganizationConfigNew.CustomProfileFields in the db.
        /// </summary>
        /// <param name="orgId">Organization id.</param>
        /// <param name="customProfileFields">Updated custom ProfileFields json string.</param>
        /// <returns>Returns updated OrganizationConfigNew data access entity.</returns>
        Task<OrganizationConfigNew> UpdateCustomProfileFieldsAsync(int orgId, string customProfileFields);

        /// <summary>
        /// Update custom ProfileFields types.
        /// </summary>
        /// <param name="nextMappingId">Value of next mapping id.</param>
        void CreateCustomerProfileFieldMappingIdSequence(int nextMappingId);

        /// <summary>
        /// Returns value of next mapping id.
        /// </summary>
        int GetNextMappingId();
    }
}
