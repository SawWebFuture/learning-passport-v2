// ***********************************************************************
// <copyright file="IOrganization.cs" company="Microsoft Corporation">
// Copyright (c) Microsoft Corporation. All rights reserved.
// </copyright>
// <summary></summary>
// ***********************************************************************

namespace Microsoft.Learning.Mlx.DAL
{
    using System.Collections.Generic;
    using System.Threading.Tasks;
    using Microsoft.Learning.Mlx.DataAccess.Entities;
    using Microsoft.Learning.Mlx.Models;

    /// <summary>
    /// Interface IOrganization
    /// </summary>
    public interface IOrganization
    {
        /// <summary>
        /// Get all organizations
        /// </summary>
        /// <returns>IEnumerable object of all organizations</returns>
        IEnumerable<OrganizationDTO> GetAllOrganizations();

        /// <summary>
        /// Get all organizations
        /// </summary>
        /// <returns>IEnumerable object of all organizations</returns>
        IEnumerable<OrganizationDTO> ListOrganizations();

        /// <summary>
        /// Create an organization
        /// </summary>
        /// <param name="userId">The user identifier who initiated the action</param>
        /// <param name="name">The organization name</param>
        /// <param name="description">The organization description</param>
        /// <returns>The identifier of the newly created organization.</returns>
        int AddOrganization(int userId, string name, string description);

        /// <summary>
        /// Update organization
        /// </summary>
        /// <param name="userId">The user identifier</param>
        /// <param name="orgId">The organization identifier</param>
        /// <param name="name">the updated organization name</param>
        /// <param name="description">The updated organization description</param>
        void UpdateOrganization(int userId, int orgId, string name, string description);

        /// <summary>
        /// Delete organization
        /// </summary>
        /// <param name="userId">The user identifier</param>
        /// <param name="orgId">The organization identifier</param>
        void DeleteOrganization(int userId, int orgId);

        /// <summary>
        /// Get organization details
        /// </summary>
        /// <param name="organizationName">The organization name</param>
        /// <returns>Organization Object </returns>
        OrganizationDTO GetOrganizationByName(string organizationName);

        /// <summary>
        /// Gets the organization by identifier.
        /// </summary>
        /// <param name="orgId">The org identifier.</param>
        /// <returns>Organization Object </returns>
        Organization GetOrganizationById(int orgId);

        /// <summary>
        /// Gets the tenant by identifier.
        /// </summary>
        /// <param name="tenantId">The tenant identifier.</param>
        /// <returns>Tenant Object </returns>
        Task<Tenant> GetTenantByIdAsync(string tenantId);

        /// <summary>
        /// Gets the organization by identifier.
        /// </summary>
        /// <param name="orgId">The org identifier.</param>
        /// <returns>Organization Object </returns>
        OrganizationDTO GetOrganizationByIdNew(int orgId);

        /// <summary>
        /// Creates a new tenant, an organization and add mapping between them.
        /// </summary>
        /// <param name="userId">The user identifier.</param>
        /// <param name="tenantId">The tenant identifier.</param>
        /// <param name="orgName">Name of the org.</param>
        /// <param name="description">The description.</param>
        /// <returns>The identifier of the newly created organization.</returns>
        int AddOrgTenantMapping(int userId, string tenantId, string orgName = "", string description = "");

        /// <summary>
        /// Gets the organization by tenant identifier.
        /// </summary>
        /// <param name="tenantId">The tenant identifier.</param>
        /// <returns>Organization Object </returns>
        Organization GetOrganizationByTenantId(string tenantId);

        /// <summary>
        /// Gets the organization settings 
        /// </summary>
        /// <param name="orgId">Organization Id</param>
        /// <returns>OrganizationSetting object</returns>
        OrganizationSetting GetOrganizationSettings(int orgId);

        /// <summary>
        /// Updates the Organization Settings
        /// </summary>
        /// <param name="orgId">Organization Id</param>
        /// <param name="newSettings">New Organization Settings</param>
        /// <returns>Returns updated OrganizationSetting object</returns>
        OrganizationSetting UpdateOrganizationSettings(int orgId, OrganizationSetting newSettings);

        /// <summary>
        /// Populates default settings for default organization
        /// </summary>
        public void CreateDefaultOrganizationForDefaultSettings();

        /// <summary>
        /// Return default language code.
        /// First language code stored in OrganizationConfig.Settings.LanguagesEnabled is default language.
        /// If no language is found 'en-US' is returned as default.
        /// </summary>
        /// <param name="organizationId">Ogranization Id</param>
        /// <returns>Default language code.</returns>
        public string GetDefaultLanguageCode(int organizationId);
    }
}
