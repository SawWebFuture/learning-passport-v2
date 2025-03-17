// ***********************************************************************
// <copyright file="OrganizationHelper.cs" company="Microsoft Corporation">
// Copyright (c) Microsoft Corporation. All rights reserved.
// </copyright>
// <summary></summary>
// ***********************************************************************

namespace Microsoft.Learning.Mlx.SAL.Helpers
{
    using System.Collections.Generic;
    using System.Linq;
    using System.Threading.Tasks;
    using Microsoft.Extensions.Logging;
    using Microsoft.Learning.Mlx.Commons;
    using Microsoft.Learning.Mlx.DAL;
    using Microsoft.Learning.Mlx.DAL.Helpers;
    using Microsoft.Learning.Mlx.DAL.Models;
    using Microsoft.Learning.Mlx.DataAccess.Entities;
    using Microsoft.Learning.Mlx.Diagnostics;
    using Microsoft.Learning.Mlx.Models;
    using Microsoft.Learning.Mlx.Models.ProfileFields;
    using Microsoft.Learning.Mlx.SAL.Async;
    using Newtonsoft.Json;

    /// <summary>
    /// Helper class for organization related functionalities
    /// </summary>
    public class OrganizationHelper
    {
        /// <summary>
        /// Logger.
        /// </summary>
        private readonly ILogger<OrganizationHelper> logger;

        /// <summary>
        /// Private instance of the injected DataAccessFactory
        /// </summary>
        private readonly IDataAccessFactory dataAccessFactory;

        /// <summary>
        /// Initializes a new instance of the <see cref="OrganizationHelper"/> class.
        /// </summary>
        /// <param name="logger">Logger.</param>
        /// <param name="dataAccessFactory">Instance of IDataAccessFactory</param>
        public OrganizationHelper(ILogger<OrganizationHelper> logger, IDataAccessFactory dataAccessFactory)
        {
            this.logger = logger;
            this.dataAccessFactory = dataAccessFactory;
        }

        /// <summary>
        /// Updates the Organization settings changed by user, creates the OrganizationConfig if it is not already there..
        /// </summary>
        /// <param name="orgModel">Organization Model </param>
        /// <param name="userId">Current user who is doing the operation </param>
        /// <returns>returns previous OrganizationSettings </returns>
        public virtual async Task<(OrganizationSetting, bool)> UpdateOrganizationAsync(OrganizationModel orgModel, int userId)
        {
            if (orgModel == null)
            {
                return (null, false);
            }
            ////TODO MAYUKH trigger DAL level async jobs here 
            IOrganizationConfig organizationConfig = dataAccessFactory.GetOrganizationConfigInstance();
            OrganizationModel currentOrgModel = organizationConfig.GetOrganization();
            if (currentOrgModel != null)
            {
                OrganizationConfig newOrgConfig = CommonHelper.ConvertToOrganizationConfig(orgModel);
                newOrgConfig.OrganizationID = orgModel.OrganizationId;
                return organizationConfig.UpdateOrganization(newOrgConfig, userId);
            }
            else
            {
                await CreateDefaultOrganizationConfigAsync();
                return (null, false);
            }
        }

        /// <summary>
        /// Gets the organization id
        /// </summary>
        /// <returns>The organization id</returns>
        public int GetOrgID()
        {
            IOrganizationConfig organizationConfig = dataAccessFactory.GetOrganizationConfigInstance();
            return organizationConfig.GetOrganizationConfig().OrganizationID;
        }

        /// <summary>
        /// Get organization config for single tenant
        /// </summary>
        /// <returns>OrganizationModel object</returns>
        public OrganizationModel GetOrganizationConfig()
        {
            OrganizationModel defaultOrganizationModel = GetDefaultOrganizationSettings();
            IOrganizationConfig config = dataAccessFactory.GetOrganizationConfigInstance();
            OrganizationModel organizationModel = config.GetOrganization();
            if (organizationModel != null && organizationModel.OrganizationSetting != null)
            {
                //// AppTitle and Banner Image can not be set empty, rest all parameters can be empty
                if (!string.IsNullOrWhiteSpace(organizationModel.OrganizationSetting.AppTitle))
                {
                    defaultOrganizationModel.OrganizationSetting.AppTitle = organizationModel.OrganizationSetting.AppTitle;
                }

                if (!string.IsNullOrWhiteSpace(organizationModel.OrganizationSetting.BannerBgImage))
                {
                    defaultOrganizationModel.OrganizationSetting.BannerBgImage = organizationModel.OrganizationSetting.BannerBgImage;
                }

                if (organizationModel.OrganizationSetting.BannerTitle != null)
                {
                    defaultOrganizationModel.OrganizationSetting.BannerTitle = organizationModel.OrganizationSetting.BannerTitle;
                }

                if (organizationModel.OrganizationSetting.FooterTitle != null)
                {
                    defaultOrganizationModel.OrganizationSetting.FooterTitle = organizationModel.OrganizationSetting.FooterTitle;
                }

                if (organizationModel.OrganizationSetting.FooterText != null)
                {
                    defaultOrganizationModel.OrganizationSetting.FooterText = organizationModel.OrganizationSetting.FooterText;
                }

                if (organizationModel.OrganizationSetting.PrimaryColourTheme != null)
                {
                    defaultOrganizationModel.OrganizationSetting.PrimaryColourTheme = organizationModel.OrganizationSetting.PrimaryColourTheme;
                }

                if (organizationModel.OrganizationSetting.LogoUrl != null)
                {
                    defaultOrganizationModel.OrganizationSetting.LogoUrl = organizationModel.OrganizationSetting.LogoUrl;
                }

                if (organizationModel.OrganizationSetting.LanguagesEnabled != null)
                {
                    defaultOrganizationModel.OrganizationSetting.LanguagesEnabled = organizationModel.OrganizationSetting.LanguagesEnabled;
                }

                if (organizationModel.OrganizationSetting.CertificateTemplateConfig != null)
                {
                    defaultOrganizationModel.OrganizationSetting.CertificateTemplateConfig = organizationModel.OrganizationSetting.CertificateTemplateConfig;
                }
            }

            return defaultOrganizationModel;
        }

        /// <summary>
        /// Create the the default OrganizationConfig if it does not exist.
        /// </summary>
        /// <returns>Returns true if new organization is created, false otherwise</returns>
        public async Task<bool> CreateDefaultOrganizationConfigAsync()
        {
            // Old config initialization. Should be removed in later releases.
            IOrganizationConfig orgConfig = dataAccessFactory.GetOrganizationConfigInstance();
            bool wasNewOrgCreated = true;
            if (orgConfig != null)
            {
                wasNewOrgCreated = orgConfig.CreateDefaultOrganizationConfig();

                // If this is existing deployment, only then it should migrate the org config to the new format.
                // Else, it should create new default global and org config
                if (wasNewOrgCreated == false)
                {
                    // Run Migration only if global config doesn't exist
                    if (await this.dataAccessFactory.GetGlobalConfigInstance().GetGlobalSettingsAsync() == null)
                    {
                        logger.LogInformation("Running Migration during startup ...");

                        this.MigrateOrganizationSettingsFromOrganizationConfig();
                        this.MigrateGlobalSettingsFromOrganizationConfig();
                    }
                }

                await MigrateCustomProfileFieldsToOrganizationConfigNewAsync(orgConfig);
            }

            if (wasNewOrgCreated == true)
            {
                logger.LogInformation("Creating default config as it doesn't already exist ...");

                // Initializes Settings of default organization if not already set
                dataAccessFactory.GetOrganizationInstance().CreateDefaultOrganizationForDefaultSettings();

                // Initializes Global Config
                dataAccessFactory.GetGlobalConfigInstance().CreateDefaultGlobalConfig();
            }

            return orgConfig != null;
        }

        /// <summary>
        /// Migrate Organization specific settings from OrganizationConfig table to Organization table
        /// </summary>
        public void MigrateOrganizationSettingsFromOrganizationConfig()
        {
            string settings = this.dataAccessFactory.GetOrganizationConfigInstance().GetOrganizationConfig().Settings;
            OrganizationSetting orgSetting = JsonConvert.DeserializeObject<OrganizationSetting>(settings, new JsonSerializerSettings { TypeNameHandling = TypeNameHandling.None });

            var orgDAO = this.dataAccessFactory.GetOrganizationInstance();
            var organizations = orgDAO.GetAllOrganizations().ToList();
            organizations.Add(new OrganizationDTO() { Id = Constants.DefaultOrganizationId, Name = Constants.DefaultOrganizationName });

            foreach (OrganizationDTO org in organizations)
            {
                if (orgDAO.GetOrganizationSettings(org.Id) == null)
                {
                    orgDAO.UpdateOrganizationSettings(org.Id, orgSetting);
                }
            }
        }

        /// <summary>
        /// Migrate Global settings from OrganizationConfig table to GlobalConfig table
        /// </summary>
        public void MigrateGlobalSettingsFromOrganizationConfig()
        {
            var orgConfig = this.dataAccessFactory.GetOrganizationConfigInstance().GetOrganizationConfig();
            GlobalSettings globalSettings = JsonConvert.DeserializeObject<GlobalSettings>(orgConfig.Settings, new JsonSerializerSettings { TypeNameHandling = TypeNameHandling.None, MissingMemberHandling = MissingMemberHandling.Ignore });

            GlobalConfig globalConfig = new GlobalConfig
            {
                Settings = JsonConvert.SerializeObject(globalSettings, new JsonSerializerSettings { TypeNameHandling = TypeNameHandling.None }),
                Idp = orgConfig.Idp,
                Version = orgConfig.Version
            };

            this.dataAccessFactory.GetGlobalConfigInstance().UpdateGlobalConfig(globalConfig);
        }

        /// <summary>
        /// Get default organization settings
        /// </summary>
        /// <returns>OrganizationModel object</returns>
        private static OrganizationModel GetDefaultOrganizationSettings()
        {
            return new OrganizationModel
            {
                OrganizationSetting = new OrganizationSetting
                {
                    AppTitle = Constants.DefaultAppTitle,
                    LanguagesEnabled = Constants.DefaultLanguage,
                    CertificateTemplateConfig = null,
                    BannerBgImage = Constants.DefaultBannerImageUrl,
                    BannerTitle = Constants.DefaultBannerTitle,
                    PrimaryColourTheme = Constants.DefaultPrimaryColourTheme,
                    FooterTitle = LocResources.GenericResource.Generic_Sub_Text,
                    FooterText = LocResources.GenericResource.Generic_Sub_Text_Content
                },
                OrganizationCode = Constants.BaseDomainReferrerValue
            };
        }

        /// <summary>
        /// Migrates existing CustomProfileFields from [OrganizationConfig] to [OrganizationConfigNew].
        /// Right now we have a single configuration entry for all the organization.
        /// Certain fields which are part of global config now needs to be defined at organization level,
        /// CustomProfileFields being one of them.
        /// </summary>
        private async Task MigrateCustomProfileFieldsToOrganizationConfigNewAsync(IOrganizationConfig orgConfigDbAccessor)
        {
            var orgConfig = orgConfigDbAccessor.GetOrganizationConfig();

            // If custom profile fields were migrated once.
            if (orgConfig.CustomProfileFieldsMigrated)
            {
                return;
            }

            var oldCPFs = new List<DBProfileField>();
            if (orgConfig != null && orgConfig.CustomProfileFields != null)
            {
                oldCPFs.AddRange(JsonConvert.DeserializeObject<List<DBProfileField>>(orgConfig.CustomProfileFields, new JsonSerializerSettings { TypeNameHandling = TypeNameHandling.None }));
            }

            // Find out max value of mapping id in current profile fields created on default organization.
            int nextMappingID = 0;

            // If no custom profile fields are present. Treat it as a new deployment.
            // Create custom profile fields id generator sequence and mark the custom profile fields as migrated.
            if (oldCPFs.Count == 0)
            {
                // Create sequence which generates new mapping ids.
                dataAccessFactory.GetOrganizationConfigNewInstance().CreateCustomerProfileFieldMappingIdSequence(nextMappingID + 1);

                // Mark profile fields as migrated.
                orgConfigDbAccessor.UpdateCustomProfileFieldsMigrated(orgConfig.OrganizationID, true);
                return;
            }

            // Transform existing CustomProfileFields to new CustomProfileFields types.
            var dafaultLanguageCode = orgConfigDbAccessor.GetDefaultLanguageCode();
            var newCPFs = new List<ProfileField>();

            foreach (var oldCPF in oldCPFs)
            {
                switch (oldCPF.Type)
                {
                    case ProfileFieldType.String:
                        newCPFs.Add(new TextfieldType(oldCPF, dafaultLanguageCode));
                        break;
                    case ProfileFieldType.Dropdown:
                        newCPFs.Add(new DropdownType(oldCPF, dafaultLanguageCode));
                        break;
                    case ProfileFieldType.Multiselect:
                        newCPFs.Add(new MultiselectType(oldCPF, dafaultLanguageCode));
                        break;
                }

                if (nextMappingID < oldCPF.MappingId)
                {
                    nextMappingID = oldCPF.MappingId;
                }
            }

            // Store the transformed profile fields in new org config table.
            var orgConfigNewAccessor = dataAccessFactory.GetOrganizationConfigNewInstance();
            await orgConfigNewAccessor.UpdateCustomProfileFieldsAsync(Constants.DefaultOrganizationId, newCPFs);

            orgConfigDbAccessor.UpdateCustomProfileFieldsMigrated(orgConfig.OrganizationID, true);

            // Create mapping id sequence.
            orgConfigNewAccessor.CreateCustomerProfileFieldMappingIdSequence(nextMappingID + 1);
        }
    }
}
