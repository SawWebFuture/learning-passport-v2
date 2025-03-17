// ***********************************************************************
// <copyright file="IOrganizationConfig.cs" company="Microsoft Corporation">
// Copyright (c) Microsoft Corporation. All rights reserved.
// </copyright>
// <summary>Tenant interface to create, update and get Tenant(organization) data</summary>
// ***********************************************************************

namespace Microsoft.Learning.Mlx.DAL
{
    using System.Collections.Generic;
    using Microsoft.Learning.Mlx.DAL.Models;
    using Microsoft.Learning.Mlx.DataAccess.Entities;
    using Microsoft.Learning.Mlx.Models;

    /// <summary>
    /// An interface IOrganizationConfig that defines necessary methods for Organization config data
    /// </summary>
    public interface IOrganizationConfig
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
        /// Get The Organization Data joined with Organization schema
        /// </summary>
        /// <returns>Returns OrganizationModel</returns>
        OrganizationModel GetOrganization();

        /// <summary>
        /// Get The Organization Setting for a given Organization Id.
        /// </summary>
        /// <returns>Returns Organization Setting</returns>
        OrganizationSetting GetOrganizationSetting();

        /// <summary>
        /// Return default language code.
        /// First language code stored in OrganizationConfig.Settings.LanguagesEnabled is default language.
        /// If no language is found 'en-US' is returned as default.
        /// </summary>
        /// <returns>Default language code.</returns>
        public string GetDefaultLanguageCode();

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
        (OrganizationSetting, bool) UpdateOrganization(OrganizationConfig newConfig, int userId);

        /// <summary>
        /// Gets the deployment version metadata
        /// </summary>
        /// <returns>The deployment version model.</returns>
        VersionModel GetVersion();

        /// <summary>
        /// Updates the version in the database
        /// </summary>
        /// <param name="versionModel">The version model to update in database</param>
        void UpdateVersion(VersionModel versionModel);

        /// <summary>
        /// Check if restrict group course flag is enabled
        /// </summary>
        /// <returns>RestrictedGroupType Enum</returns>
        RestrictedGroupType IsRestrictGroupCourseFlagEnabled();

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
