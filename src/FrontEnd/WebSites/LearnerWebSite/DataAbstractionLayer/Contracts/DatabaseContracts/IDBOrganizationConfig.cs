// ***********************************************************************
// <copyright file="IDBOrganizationConfig.cs" company="Microsoft Corporation">
// Copyright (c) Microsoft Corporation. All rights reserved.
// </copyright>
// <summary>Tenant interface to create, update and get Tenant(organization) data</summary>
// ***********************************************************************

namespace Microsoft.Learning.Mlx.DAL.Contracts.DatabaseContracts
{
    using System.Collections.Generic;

    using Microsoft.Learning.Mlx.DataAccess.Entities;
    using Microsoft.Learning.Mlx.Models;

    /// <summary>
    /// An interface IDBOrganizationConfig that defines necessary methods for Database Organization config data 
    /// </summary>
    public interface IDBOrganizationConfig
    {
        /// <summary>
        /// Get The OrganizationConfig Data.
        /// </summary>
        /// <returns>Returns OrganizationConfig</returns>
        OrganizationConfig GetOrganizationConfig();

        /// <summary>
        /// Get The OrganizationConfig Data for a specific OrgId.
        /// </summary>
        /// <param name="orgId">Organization identifier</param>
        /// <returns>Returns OrganizationConfig</returns>
        OrganizationConfig GetOrganizationConfig(int orgId);

        /// <summary>
        /// Create the the default OrganizationConfig if it does not exist.
        /// </summary>
        /// <returns>Returns true if new organization is created, false otherwise</returns>
        bool CreateDefaultOrganizationConfig();

        /// <summary>
        /// Update the Organization settings both in OrganizationConfig as well Organization schema.It logs the entry in Audit table also.
        /// </summary>
        /// <param name="newConfig">OrganizationConfig data</param>
        /// <param name="userId">User id to log who created the Organization</param>
        /// <returns>Returns old OrganizationSetting and certificate update flag</returns>
        (OrganizationSetting, bool) UpdateOrganizationConfig(OrganizationConfig newConfig, int userId);

        /// <summary>
        /// Updates the version in the database
        /// </summary>
        /// <param name="versionModel">The version model to update in database</param>
        void UpdateVersion(VersionModel versionModel);

        /// <summary>
        /// Update custom profile fields metadata
        /// </summary>
        /// <param name="profileFields">List of custom profile fields to be updated.</param>
        void MigrateProfileFields(List<DBProfileField> profileFields);

        /// <summary>
        /// Update CustomProfileFieldsMigrated column.
        /// </summary>
        int UpdateCustomProfileFieldsMigrated(int orgId, bool value);
    }
}
