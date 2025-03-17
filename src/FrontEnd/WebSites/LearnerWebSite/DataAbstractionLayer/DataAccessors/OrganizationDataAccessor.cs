// ***********************************************************************
// <copyright file="OrganizationDataAccessor.cs" company="Microsoft Corporation">
// Copyright (c) Microsoft Corporation. All rights reserved.
// </copyright>
// <summary></summary>
// ***********************************************************************

namespace Microsoft.Learning.Mlx.DAL.DataAccessors
{
    using System.Collections.Generic;
    using System.Threading.Tasks;
    using Microsoft.Extensions.Logging;
    using Microsoft.Learning.Mlx.Commons;
    using Microsoft.Learning.Mlx.Commons.Helpers;
    using Microsoft.Learning.Mlx.DAL.Cache;
    using Microsoft.Learning.Mlx.DAL.Contracts.CacheContracts;
    using Microsoft.Learning.Mlx.DAL.Contracts.DatabaseContracts;
    using Microsoft.Learning.Mlx.DAL.Implementations.CacheImplementations;
    using Microsoft.Learning.Mlx.DAL.Implementations.DatabaseImplementations;
    using Microsoft.Learning.Mlx.DAL.Validators;
    using Microsoft.Learning.Mlx.DataAccess.Entities;
    using Microsoft.Learning.Mlx.Models;

    /// <summary>
    /// Data Contract class for Organization table
    /// </summary>
    public class OrganizationDataAccessor : IOrganization
    {
        /// <summary>
        /// Instance of DB Organization service
        /// </summary>
        public virtual IOrganization DatabaseOrganization { get; private set; }

        /// <summary>
        /// Instance of Cache Organization service
        /// </summary>
        public virtual ICOrganization CacheOrganization { get; private set; }

        /// <summary>
        /// Initializes a new instance of the <see cref="OrganizationDataAccessor"/> class.
        /// </summary>
        /// <param name="logger">Logger</param>
        /// <param name="dataAccessFactory">Instance of IDataAccessFactory.</param>
        /// <param name="type">Database type</param>
        public OrganizationDataAccessor(ILogger<DataAccessFactory> logger, IDataAccessFactory dataAccessFactory, DatabaseType type = DatabaseType.MSSQL)
        {
            if (type == DatabaseType.MSSQL)
            {
                this.DatabaseOrganization = new SqlOrganization(dataAccessFactory);
            }

            this.CacheOrganization = new CacheOrganization(logger, CacheFactory.GetCacheInstance());
        }

        /// <summary>
        /// Get all organizations
        /// </summary>
        /// <returns>IEnumerable object of all organizations</returns>
        public IEnumerable<OrganizationDTO> GetAllOrganizations()
        {
            IEnumerable<OrganizationDTO> organizations = this.CacheOrganization.GetAllOrganizations();
            if (organizations == null)
            {
                organizations = this.DatabaseOrganization.GetAllOrganizations();
                this.CacheOrganization.SetAllOrganizations(organizations);
            }

            return organizations;
        }

        /// <inheritdoc/>
        public IEnumerable<OrganizationDTO> ListOrganizations()
        {
            return this.DatabaseOrganization.ListOrganizations();
        }

        /// <summary>
        /// Create an organization
        /// </summary>
        /// <param name="userId">The user identifier who initiated the action</param>
        /// <param name="name">The organization name</param>
        /// <param name="description">The organization description</param>
        /// <returns>The identifier of the newly created organization.</returns>
        public int AddOrganization(int userId, string name, string description)
        {
            this.CacheOrganization.RemoveAllOrganizations();
            return this.DatabaseOrganization.AddOrganization(userId, name, description);
        }

        /// <summary>
        /// Update organization
        /// </summary>
        /// <param name="userId">The user identifier who initiated the action</param>
        /// <param name="orgId">The organization identifier</param>
        /// <param name="name">The updated organization name</param>
        /// <param name="description">The updated organization description</param>
        public void UpdateOrganization(int userId, int orgId, string name, string description)
        {
            this.CacheOrganization.RemoveAllOrganizations();
            this.DatabaseOrganization.UpdateOrganization(userId, orgId, name, description);
        }

        /// <summary>
        /// Delete organization
        /// </summary>
        /// <param name="userId">The user identifier who initiated the action</param>
        /// <param name="orgId">The organization identifier</param>
        public void DeleteOrganization(int userId, int orgId)
        {
            this.CacheOrganization.RemoveAllOrganizations();
            this.DatabaseOrganization.DeleteOrganization(userId, orgId);
        }

        /// <summary>
        /// Gets the organization by identifier.
        /// </summary>
        /// <param name="orgId">The org identifier.</param>
        /// <returns>
        /// Organization Object
        /// </returns>
        public OrganizationDTO GetOrganizationByIdNew(int orgId)
        {
            return DatabaseOrganization.GetOrganizationByIdNew(orgId);
        }

        /// <summary>
        /// Get organization details
        /// </summary>
        /// <param name="organizationName">The organization name</param>
        /// <returns>Organization Object </returns>
        public OrganizationDTO GetOrganizationByName(string organizationName)
        {
            return this.DatabaseOrganization.GetOrganizationByName(organizationName);
        }

        /// <summary>
        /// Gets the organization by identifier.
        /// </summary>
        /// <param name="orgId">The org identifier.</param>
        /// <returns>
        /// Organization Object
        /// </returns>
        public Organization GetOrganizationById(int orgId)
        {
            return DatabaseOrganization.GetOrganizationById(orgId);
        }

        /// <summary>
        /// Gets the tenant by identifier.
        /// </summary>
        /// <param name="tenantId">The tenant identifier.</param>
        /// <returns>Tenant Object </returns>
        public async Task<Tenant> GetTenantByIdAsync(string tenantId)
        {
            return await DatabaseOrganization.GetTenantByIdAsync(tenantId);
        }

        /// <summary>
        /// Creates a new tenant, an organization and add mapping between them.
        /// </summary>
        /// <param name="userId">The user identifier.</param>
        /// <param name="tenantId">The tenant identifier.</param>
        /// <param name="orgName">Name of the org.</param>
        /// <param name="description">The description.</param>
        /// <returns>The identifier of the newly created organization.</returns>
        public int AddOrgTenantMapping(int userId, string tenantId, string orgName = "", string description = "")
        {
            this.CacheOrganization.RemoveAllOrganizations();
            return DatabaseOrganization.AddOrgTenantMapping(userId, tenantId, orgName, description);
        }

        /// <summary>
        /// Gets the organization by tenant identifier.
        /// </summary>
        /// <param name="tenantId">The tenant identifier.</param>
        /// <returns>Organization Object </returns>
        public Organization GetOrganizationByTenantId(string tenantId)
        {
            return DatabaseOrganization.GetOrganizationByTenantId(tenantId);
        }

        /// <inheritdoc/>
        public OrganizationSetting GetOrganizationSettings(int orgId)
        {
            OrganizationSetting organizationSetting = DatabaseOrganization.GetOrganizationSettings(orgId);

            if (organizationSetting == null)
            {
                return null;
            }

            organizationSetting.BannerBgImage = ContentDeliveryHelper.GetAbsoluteContentUrl(organizationSetting.BannerBgImage);
            organizationSetting.LogoUrl = ContentDeliveryHelper.GetAbsoluteContentUrl(organizationSetting.LogoUrl);
            organizationSetting.MobileLogoUrl = ContentDeliveryHelper.GetAbsoluteContentUrl(organizationSetting.MobileLogoUrl);
            
            Utils.HtmlDecodeSettings(organizationSetting);
            return organizationSetting;
        }

        /// <inheritdoc/>
        public OrganizationSetting UpdateOrganizationSettings(int orgId, OrganizationSetting newSettings)
        {
            this.HtmlEncodeSettings(newSettings);
            newSettings = DatabaseOrganization.UpdateOrganizationSettings(orgId, newSettings);
            return newSettings;
        }

        /// <summary>
        /// Populates default settings for default organization
        /// </summary>
        public void CreateDefaultOrganizationForDefaultSettings()
        {
            DatabaseOrganization.CreateDefaultOrganizationForDefaultSettings();
        }

        /// <inheritdoc/>
        public string GetDefaultLanguageCode(int organizationId)
        {
            return DatabaseOrganization.GetDefaultLanguageCode(organizationId);
        }

        /// <summary>
        /// Encode OrganizationSetting object to avoid XSS attacks.
        /// </summary>
        /// <param name="settings">Organization settings</param>
        private void HtmlEncodeSettings(OrganizationSetting settings)
        {
            if (settings != null)
            {
                if (!string.IsNullOrWhiteSpace(settings.AppTitle))
                {
                    settings.AppTitle = HtmlValidator.Encode(settings.AppTitle);
                }

                if (!string.IsNullOrWhiteSpace(settings.BannerTitle))
                {
                    settings.BannerTitle = HtmlValidator.Encode(settings.BannerTitle);
                }

                if (!string.IsNullOrWhiteSpace(settings.FooterTitle))
                {
                    settings.FooterTitle = HtmlValidator.Encode(settings.FooterTitle);
                }

                if (!string.IsNullOrWhiteSpace(settings.PrimaryColourTheme))
                {
                    settings.PrimaryColourTheme = HtmlValidator.Encode(settings.PrimaryColourTheme);
                }

                if (!string.IsNullOrWhiteSpace(settings.FooterText))
                {
                    settings.FooterText = HtmlValidator.Encode(settings.FooterText);
                }

                if (!string.IsNullOrWhiteSpace(settings.LanguagesEnabled))
                {
                    settings.LanguagesEnabled = HtmlValidator.Encode(settings.LanguagesEnabled);
                }
            }
        }
    }
}
