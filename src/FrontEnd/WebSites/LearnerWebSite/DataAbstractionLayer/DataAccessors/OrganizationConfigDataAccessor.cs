// <copyright file="OrganizationConfigDataAccessor.cs" company="Microsoft Corporation">
// Copyright (c) Microsoft Corporation. All rights reserved.
// </copyright>
// <summary></summary>
// ***********************************************************************

namespace Microsoft.Learning.Mlx.DAL.DataAccessors
{
    using System;
    using System.Collections.Generic;
    using Microsoft.Extensions.Logging;
    using Microsoft.Learning.Mlx.Commons;
    using Microsoft.Learning.Mlx.Commons.Helpers;
    using Microsoft.Learning.Mlx.DAL.Cache;
    using Microsoft.Learning.Mlx.DAL.Contracts.CacheContracts;
    using Microsoft.Learning.Mlx.DAL.Contracts.DatabaseContracts;
    using Microsoft.Learning.Mlx.DAL.Implementations.CacheImplementations;
    using Microsoft.Learning.Mlx.DAL.Implementations.DatabaseImplementations;
    using Microsoft.Learning.Mlx.DAL.Models;
    using Microsoft.Learning.Mlx.DataAccess.Entities;
    using Microsoft.Learning.Mlx.Models;
    using Newtonsoft.Json;

    /// <summary>
    /// OrganizationConfig Data Accessor.
    /// </summary>
    public class OrganizationConfigDataAccessor : IOrganizationConfig
    {
        /// <summary>
        /// Instance of Cache Organization service.
        /// </summary>
        public virtual ICOrganizationConfig CacheOrganizationConfig { get; private set; }

        /// <summary>
        /// Instance of Cache CertificateTemplate service
        /// </summary>
        public virtual ICCertificateTemplate CacheCertificateTemplate { get; private set; }

        /// <summary>
        /// Instance of database Organization service.
        /// </summary>
        public virtual IDBOrganizationConfig DatabaseOrganizationConfig { get; private set; }

        /// <summary>
        /// Initializes a new instance of the <see cref="OrganizationConfigDataAccessor"/> class.
        /// </summary>
        /// <param name="logger">Logger.</param>
        /// <param name="dataAccessFactory">Instance of IDataAccessFactory.</param>
        /// <param name="connectionTimeout">Database connection timeout</param>
        /// <param name="type">Database type</param>
        public OrganizationConfigDataAccessor(ILogger<DataAccessFactory> logger, IDataAccessFactory dataAccessFactory, int? connectionTimeout = null, DatabaseType type = DatabaseType.MSSQL)
        {
            if (type == DatabaseType.MSSQL)
            {
                this.DatabaseOrganizationConfig = new SqlOrganizationConfig(logger, dataAccessFactory);
            }

            this.CacheOrganizationConfig = new CacheOrganizationConfig(logger, CacheFactory.GetCacheInstance());
            this.CacheCertificateTemplate = new CacheCertificateTemplate(logger, CacheFactory.GetCacheInstance());
        }

        /// <summary>
        /// Create the the default OrganizationConfig if it does not exist.
        /// </summary>
        /// <returns>Returns true if new organization is created, false otherwise</returns>
        public bool CreateDefaultOrganizationConfig()
        {
            this.CacheOrganizationConfig.RemoveOrganizationConfig();
            this.CacheCertificateTemplate.RemoveTemplateBinaryData(Constants.DefaultCertificateTemplateId);
            return this.DatabaseOrganizationConfig.CreateDefaultOrganizationConfig();
        }

        /// <summary>
        /// Get The OrganizationConfig Data for a given OrganizationCode.
        /// </summary>
        /// <returns>Returns OrganizationConfig</returns>
        public OrganizationConfig GetOrganizationConfig()
        {
            OrganizationConfig currentConfig = this.CacheOrganizationConfig.GetOrganizationConfig();
            if (currentConfig == null)
            {
                currentConfig = this.DatabaseOrganizationConfig.GetOrganizationConfig();
                this.CacheOrganizationConfig.SetOrganizationConfig(currentConfig);
            }

            return currentConfig;
        }

        /// <summary>
        /// Get The OrganizationConfig Data for a specific OrgId.
        /// </summary>
        /// <param name="orgId">Organization identifier</param>
        /// <returns>Returns OrganizationConfig</returns>
        public OrganizationConfig GetOrganizationConfig(int orgId)
        {
            return this.DatabaseOrganizationConfig.GetOrganizationConfig(orgId);
        }

        /// <summary>
        /// Get The OrganizationConfig Data for a given OrganizationCode.
        /// </summary>
        /// <returns>Returns OrganizationConfig</returns>
        public OrganizationModel GetOrganization()
        {
            OrganizationConfig currentConfig = this.GetOrganizationConfig();
            OrganizationModel organizationModel = new OrganizationModel()
            {
                OrganizationId = currentConfig.OrganizationID,
                OrganizationCode = currentConfig.OrganizationCode,
                Idp = currentConfig.Idp,
                Settings = currentConfig.Settings,
            };

            organizationModel.OrganizationSetting.BannerBgImage = ContentDeliveryHelper.GetAbsoluteContentUrl(organizationModel.OrganizationSetting.BannerBgImage);
            organizationModel.OrganizationSetting.LogoUrl = ContentDeliveryHelper.GetAbsoluteContentUrl(organizationModel.OrganizationSetting.LogoUrl);
            organizationModel.OrganizationSetting.MobileLogoUrl = ContentDeliveryHelper.GetAbsoluteContentUrl(organizationModel.OrganizationSetting.MobileLogoUrl);
            if (organizationModel.OrganizationSetting.CertificateTemplateConfig != null)
            {
                organizationModel.OrganizationSetting.CertificateTemplateConfig.URL = ContentDeliveryHelper.GetAbsoluteContentUrl(organizationModel.OrganizationSetting.CertificateTemplateConfig.URL);
            }

            Utils.HtmlDecodeSettings(organizationModel.OrganizationSetting);
            return organizationModel;
        }

        /// <summary>
        /// Get The Organization Setting for a given Organization Id.
        /// </summary>
        /// <returns>Returns Organization Setting</returns>
        public OrganizationSetting GetOrganizationSetting()
        {
            OrganizationConfig currentConfig = this.GetOrganizationConfig();
            if (currentConfig == null)
            {
                return null;
            }

            OrganizationSetting orgSetting = JsonConvert.DeserializeObject<OrganizationSetting>(currentConfig.Settings, new JsonSerializerSettings { TypeNameHandling = TypeNameHandling.None });
            orgSetting.BannerBgImage = ContentDeliveryHelper.GetAbsoluteContentUrl(orgSetting.BannerBgImage);
            orgSetting.LogoUrl = ContentDeliveryHelper.GetAbsoluteContentUrl(orgSetting.LogoUrl);
            if (orgSetting.CertificateTemplateConfig != null)
            {
                orgSetting.CertificateTemplateConfig.URL = ContentDeliveryHelper.GetAbsoluteContentUrl(orgSetting.CertificateTemplateConfig.URL);
            }

            Utils.HtmlDecodeSettings(orgSetting);
            return orgSetting;
        }

        /// <inheritdoc/>
        public string GetDefaultLanguageCode()
        {
            var currentConfig = this.GetOrganizationConfig();
            if (currentConfig == null)
            {
                return Constants.DefaultLanguage;
            }

            OrganizationSetting orgSetting = JsonConvert.DeserializeObject<OrganizationSetting>(currentConfig.Settings, new JsonSerializerSettings { TypeNameHandling = TypeNameHandling.None });

            var languageCodes = orgSetting.LanguagesEnabled.Split(';');
            if (languageCodes == null || languageCodes.Length == 0)
            {
                return Constants.DefaultLanguage;
            }

            return languageCodes[0];
        }

        /// <summary>
        /// Update the Organization settings both in OrganizationConfig as well Organization schema.It logs the entry in Audit table also.
        /// </summary>
        /// <param name="newConfig">OrganizationConfig data</param>
        /// <param name="userId">User id to log who created the Organization</param>
        /// <returns>Returns old OrganizationSetting and certificate update flag</returns>
        public (OrganizationSetting, bool) UpdateOrganization(OrganizationConfig newConfig, int userId)
        {
            this.CacheOrganizationConfig.RemoveOrganizationConfig();
            this.CacheCertificateTemplate.RemoveTemplateBinaryData(Constants.DefaultCertificateTemplateId);
            return this.DatabaseOrganizationConfig.UpdateOrganizationConfig(newConfig, userId);
        }

        /// <summary>
        /// Gets the deployment version metadata
        /// </summary>
        /// <returns>The deployment version model.</returns>
        public VersionModel GetVersion()
        {
            VersionModel versionModel = this.CacheOrganizationConfig.GetVersion();
            if (versionModel == null)
            {
                OrganizationConfig orgConfig = this.DatabaseOrganizationConfig.GetOrganizationConfig();
                this.CacheOrganizationConfig.SetOrganizationConfig(orgConfig);

                versionModel = JsonConvert.DeserializeObject<VersionModel>(orgConfig.Version);
                this.CacheOrganizationConfig.SetVersion(versionModel, TimeSpan.FromSeconds(Constants.VersionInfoCacheDuration));
            }

            return versionModel;
        }

        /// <summary>
        /// Updates the version in the database
        /// </summary>
        /// <param name="versionModel">The version model to update in database</param>
        public void UpdateVersion(VersionModel versionModel)
        {
            this.CacheOrganizationConfig.RemoveOrganizationConfig();
            this.CacheCertificateTemplate.RemoveTemplateBinaryData(Constants.DefaultCertificateTemplateId);
            this.DatabaseOrganizationConfig.UpdateVersion(versionModel);
        }

        /// <summary>
        /// Check if restrict group course flag is enabled
        /// </summary>
        /// <returns>RestrictedGroupType Enum</returns>
        public RestrictedGroupType IsRestrictGroupCourseFlagEnabled()
        {
            OrganizationSetting orgSetting = this.GetOrganizationSetting();
            return orgSetting.RestrictedGroup ? RestrictedGroupType.Enabled : RestrictedGroupType.Disabled;
        }

        /// <summary>
        /// Update custom profile fields metadata
        /// </summary>
        /// <param name="profileFields">List of custom profile fields to be updated.</param>
        public void MigrateProfileFields(List<DBProfileField> profileFields)
        {
            this.CacheOrganizationConfig.RemoveOrganizationConfig();
            this.CacheCertificateTemplate.RemoveTemplateBinaryData(Constants.DefaultCertificateTemplateId);
            this.DatabaseOrganizationConfig.MigrateProfileFields(profileFields);
        }

        /// <inheritdoc/>
        public int UpdateCustomProfileFieldsMigrated(int orgId, bool value)
        {
            return this.DatabaseOrganizationConfig.UpdateCustomProfileFieldsMigrated(orgId, value);
        }
    }
}
