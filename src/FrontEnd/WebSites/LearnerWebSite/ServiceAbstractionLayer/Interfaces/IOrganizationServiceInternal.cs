// ***********************************************************************
// <copyright file="IOrganizationServiceInternal.cs" company="Microsoft Corporation">
// Copyright (c) Microsoft Corporation. All rights reserved.
// </copyright>
// <summary></summary>
// ***********************************************************************

namespace Microsoft.Learning.Mlx.SAL.Interfaces
{
    using System.Collections.Generic;
    using System.Threading.Tasks;
    using Microsoft.AspNetCore.Http;
    using Microsoft.Learning.Mlx.Models;

    /// <summary>
    /// Interface IOrganizationServiceInternal
    /// </summary>
    public interface IOrganizationServiceInternal
    {
        /// <summary>
        /// Get all organizations.
        /// </summary>
        /// <returns>List of all organizations</returns>
        List<OrganizationDTO> GetAllOrganizations();

        /// <summary>
        /// Get all organizations.
        /// </summary>
        /// <returns>List of all organizations</returns>
        List<OrganizationDTO> ListOrganizations();

        /// <summary>
        /// Get organization by id.
        /// </summary>
        /// <returns>List of all organizations</returns>
        OrganizationDTO GetOrganizationById(int orgId);

        /// <summary>
        /// Get organization by name.
        /// </summary>
        /// <returns>List of all organizations</returns>
        OrganizationDTO GetOrganizationByName(string organizationName);

        /// <summary>
        /// Checks if organization by given organization id exists.
        /// </summary>
        OrganizationDTO FindOrganizationById(int orgId);

        /// <summary>
        /// Checks if organization by given organization name exists.
        /// </summary>
        OrganizationDTO FindOrganizationByName(string orgName);

        /// <summary>
        /// Create an Organization
        /// </summary>
        /// <param name="userId">The user identifier who initiated the action</param>
        /// <param name="data">The organization data <see cref="OrganizationDTO"/></param>
        /// <returns>The identifier for newly created organization</returns>
        int AddOrganization(int userId, OrganizationDTO data);

        /// <summary>
        /// Update Organization
        /// </summary>
        /// <param name="userId">The user identifier</param>
        /// <param name="orgId">The organization identifier</param>
        /// <param name="data">The updated organization data <see cref="OrganizationDTO"/></param>
        void UpdateOrganization(int userId, int orgId, OrganizationDTO data);

        /// <summary>
        /// Delete organization
        /// </summary>
        /// <param name="userId">The user identifier</param>
        /// <param name="orgId">The organization identifier</param>
        void DeleteOrganization(int userId, int orgId);

        /// <summary>
        /// Gets the Organization settings for a given organization id.
        /// </summary>
        /// <param name="orgId">Organization Id</param>
        /// <returns>Returns OrganizationModel</returns>
        OrganizationSetting GetOrganizationSetting(int orgId);

        /// <summary>
        /// Updates the organization.
        /// </summary>
        /// <param name="orgId">The organization identifier.</param>
        /// <param name="orgData">The org data.</param>
        /// <param name="bannerImg">The banner image.</param>
        /// <param name="logoImg">The logo image.</param>
        /// <param name="mobileLogoImg">The square logo image received for mobile.</param>
        /// <param name="adminUser">The Admin user.</param>
        Task UpdateOrganizationSettingAsync(int orgId, OrganizationSetting orgData, IFormFile bannerImg, IFormFile logoImg, IFormFile mobileLogoImg, MlxUser adminUser);
    }
}