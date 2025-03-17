// ***********************************************************************
// <copyright file="DeploymentVersionManager.cs" company="Microsoft Corporation">
// Copyright (c) Microsoft Corporation. All rights reserved.
// </copyright>
// <summary></summary>
// ***********************************************************************

namespace Microsoft.Learning.Mlx.SAL.Helpers
{
    using System;
    using System.Threading.Tasks;
    using Microsoft.Extensions.Logging;
    using Microsoft.Learning.Mlx.DAL;
    using Microsoft.Learning.Mlx.DAL.Cache;
    using Microsoft.Learning.Mlx.Diagnostics;
    using Microsoft.Learning.Mlx.Models;

    using Newtonsoft.Json;

    using static Microsoft.Learning.Mlx.Diagnostics.LoggingConstants;

    /// <summary>
    /// Util class for Deployment Version Management
    /// </summary>
    public class DeploymentVersionManager
    {
        /// <summary>
        /// Logger.
        /// </summary>
        private readonly ILogger<DeploymentVersionManager> logger;

        /// <summary>
        /// Private instance of the injected DataAccessFactory
        /// </summary>
        private readonly IDataAccessFactory dataAccessFactory;

        /// <summary>
        /// Private instance of the injected DeploymentMigrationHelper
        /// </summary>
        private readonly DeploymentMigrationHelper deploymentMigrationHelper;

        /// <summary>
        /// Instance to manage organizations during service startup
        /// </summary>
        private readonly OrganizationHelper organizationHelper;

        /// <summary>
        /// Initializes a new instance of the <see cref="DeploymentVersionManager" /> class.
        /// </summary>
        /// <param name="logger">Logger.</param>
        /// <param name="dataAccessFactory">Instance of Data Access Factory injected via Dependency Injection</param>
        /// <param name="deploymentMigrationHelper">Instance of deployment migrations helper injected via Dependency Injection</param>
        /// <param name="organizationHelper">Instance of organization helper injected via Dependency Injection</param>
        public DeploymentVersionManager(ILogger<DeploymentVersionManager> logger, IDataAccessFactory dataAccessFactory, DeploymentMigrationHelper deploymentMigrationHelper, OrganizationHelper organizationHelper)
        {
            this.logger = logger;
            this.dataAccessFactory = dataAccessFactory;
            this.deploymentMigrationHelper = deploymentMigrationHelper;
            this.organizationHelper = organizationHelper;
        }

        /// <summary>
        /// Upgrades the current deployment version to the latest deployment version asynchronously.
        /// </summary>
        public async Task UpgradeAsync()
        {
            logger.LogInformation("Initiating asynchronous version upgrade ...");
            await organizationHelper.CreateDefaultOrganizationConfigAsync();
            logger.LogInformation("Initiating asynchronous version upgrade ...");

            VersionModel oldVersionModel, newVersionModel;
            string oldVersion;
            IOrganizationConfig organizationConfig;

            try
            {
                logger.LogInformation("Retrieving existing version metadata ...");
                oldVersionModel = await dataAccessFactory.GetGlobalConfigInstance().GetVersionAsync();

                // If instance is not yet migrated to GlobalConfig table, Use version from old table
                // Or if version is yet to be initialized, then initialize
                // [todo]: move to new table in subsequent releases (yash)
                if (oldVersionModel == null)
                {
                    organizationConfig = dataAccessFactory.GetOrganizationConfigInstance();
                    oldVersion = organizationConfig.GetOrganizationConfig().Version;
                    if (!string.IsNullOrWhiteSpace(oldVersion))
                    {
                        oldVersionModel = JsonConvert.DeserializeObject<VersionModel>(oldVersion);
                    }
                    else
                    {
                        logger.LogInformation("Initializing default version model ...");

                        // Redeploying with version code for the first time
                        oldVersionModel = new VersionModel
                        {
                            Version = Commons.Constants.DefaultVersion,
                            AppVersion = Commons.ConfigHelper.AppVersion,
                            DatabaseVersion = Commons.ConfigHelper.AppVersion,
                            VideoCertificateVersion = new VideoCertificate
                            {
                                Id = string.Empty,
                                SecretId = string.Empty,
                                KeyId = string.Empty
                            },
                            PackageBuildDate = Commons.ConfigHelper.PackageBuildDate,
                            DatabaseBuildDate = Commons.ConfigHelper.DatabaseBuildDate
                        };
                    }
                }

                VideoCertificate videoCertificate = oldVersionModel.VideoCertificateVersion;
                oldVersion = oldVersionModel.Version;
                logger.LogInformation("Existing version metadata retrieved successfully.");

                // Migrate and get new version model
                newVersionModel = await UpgradeMajorAsync(oldVersionModel);

                logger.LogInformation("Saving upgraded version metadata ...");
                dataAccessFactory.GetGlobalConfigInstance().UpdateVersion(newVersionModel);
                logger.LogInformation("Upgraded version metadata saved successfully.");
            }
            catch (Exception e)
            {
                logger.LogError(e, LoggerHelper.PrepareLogMessage(e, null, ScenarioTags.Versioning));
            }

            logger.LogInformation("Version upgrade completed successfully.");
        }

        /// <summary>
        /// Function to sequentially upgrade through the versions
        /// </summary>
        /// <param name="oldVersion">The old version model</param>
        /// <returns>The final upgraded version model</returns>
        private async Task<VersionModel> UpgradeMajorAsync(VersionModel oldVersion)
        {
            VersionModel newVersion = new VersionModel
            {
                Version = oldVersion.Version,
                AppVersion = Commons.ConfigHelper.AppVersion,
                DatabaseVersion = oldVersion.DatabaseVersion,
                VideoCertificateVersion = oldVersion.VideoCertificateVersion,
                PackageBuildDate = Commons.ConfigHelper.PackageBuildDate,
                DatabaseBuildDate = Commons.ConfigHelper.DatabaseBuildDate
            };

            try
            {
                RESWITCH:
                logger.LogInformation($"Upgraded to version {newVersion.Version} successfully ...");
                switch (newVersion.Version)
                {
                    case "0.0.0":
                    case "0.5.0":
                    case "1.0.0":
                    case "1.1.0":
                    case "1.2.0":
                        // Since all new deployments will have latest encoding and image compression
                        // These version migrations are now redundant and have been reduced to a no-op
                        newVersion.Version = "1.3.0";
                        goto RESWITCH;

                    case "1.3.0":
                        // Update organization settings to include languages enabled and certificate template url.
                        this.deploymentMigrationHelper.MigrateOrganizationSettings();
                        newVersion.Version = "1.4.0";
                        goto RESWITCH;

                    case "1.4.0":
                        // Migrating all existing absolute content URLs to relative URLs
                        this.deploymentMigrationHelper.RelativeContentUrlMigration();
                        newVersion.Version = "1.5.0";
                        goto RESWITCH;

                    case "1.5.0":
                        // Migrating all profile fields to have a hidden attribute
                        this.deploymentMigrationHelper.MigrateProfileFields();
                        newVersion.Version = "1.6.0";
                        goto RESWITCH;

                    /* New major update cases to be added here
                     * Should ensure no operation becomes a no-op, like re-encoding twice
                     * goto ensures the same switch block is used for the entire upgrade process
                     */
                    case "1.6.0":
                        this.deploymentMigrationHelper.UpdateCertificateConfig();
                        newVersion.Version = "1.7.0";
                        goto RESWITCH;

                    /* Migrating Certificate Template Config to have default language as en-US
                     * Currently, if there is no custom certificate template present,
                     * the certificate template config object is NULL which is breaking APIs and
                     * renders the certificate localization feature unusable for default template certificates
                     */
                    case "1.7.0":
                        this.deploymentMigrationHelper.MigrateCertificateConfig();
                        newVersion.Version = "1.7.1";
                        goto RESWITCH;

                    // Migrating all edited content URLs back to relative URLs
                    case "1.7.1":
                        this.deploymentMigrationHelper.RelativeContentUrlMigration();
                        newVersion.Version = "1.7.2";
                        goto RESWITCH;

                    // Add Cache Control headers for all existing storage assets
                    case "1.7.2":
                        await this.deploymentMigrationHelper.MigrateCacheControlHeadersAsync();
                        newVersion.Version = "1.7.3";
                        goto RESWITCH;

                    // Migrate custom certificate template data to the new CertificateTemplates table
                    case "1.7.3":
                        this.deploymentMigrationHelper.MigrateCertificateTemplateData();
                        newVersion.Version = "1.7.4";
                        goto RESWITCH;

                    // Migrate Role type bitmask for Super administrators
                    case "1.7.4":
                        this.deploymentMigrationHelper.MigrateSuperAdminBitmask();
                        newVersion.Version = "1.7.5";
                        goto RESWITCH;

                    // Migrate Azure media services workloads to the new v3 APIs
                    case "1.7.5":
                        newVersion.VideoCertificateVersion = await this.deploymentMigrationHelper.MigrateAMSv3Async() ?? newVersion.VideoCertificateVersion;
                        newVersion.Version = "1.7.6";
                        goto RESWITCH;

                    // Migrate Language code as per the new localization pipeline
                    case "1.7.6":
                        this.deploymentMigrationHelper.MigrateLanguageCodes();
                        newVersion.Version = "1.7.7";
                        goto RESWITCH;

                    // Migrate ParentCourseId changes.
                    case "1.7.7":
                        this.deploymentMigrationHelper.UpdateParentCourseIds(-1);
                        newVersion.Version = "1.7.8";
                        goto RESWITCH;
                    case "1.7.8":
                        this.deploymentMigrationHelper.UpdateParentCourseIds(0);
                        newVersion.Version = "1.7.9";
                        goto RESWITCH;

                    // Migrate certificate template texts.
                    case "1.7.9":
                        this.deploymentMigrationHelper.UpdateCertificateTemplates();
                        newVersion.Version = "1.7.10";
                        goto RESWITCH;

                    // Populate lesson type and extension.
                    case "1.7.10":
                    case "1.7.11":
                        this.deploymentMigrationHelper.PopulateLessonTypeAndExtension();
                        newVersion.Version = "1.7.12";
                        goto RESWITCH;

                    // Migrate learning paths for localization
                    case "1.7.12":
                        this.deploymentMigrationHelper.MigrateLearningPathData();
                        newVersion.Version = "1.7.13";
                        goto RESWITCH;

                    case "1.7.13":
                        this.deploymentMigrationHelper.MigrateCategoryNames();
                        newVersion.Version = "1.7.14";
                        goto RESWITCH;

                    case "1.7.14":
                    case "1.8.1":
                        //// 1.8.1 is also handled as the previous production released version is 1.8.1
                        await this.deploymentMigrationHelper.MigrateCustomProfileFieldOptionsOrValidationLogicAsync();
                        newVersion.Version = "1.7.15";
                        goto RESWITCH;

                    case "1.7.15":
                        await this.deploymentMigrationHelper.MigrateCustomProfileFieldValidationLogicAsync();
                        newVersion.Version = "1.7.16";
                        goto RESWITCH;

                    case "1.7.16":
                        await this.deploymentMigrationHelper.ExistingEdgeDevicesIdentityRegistrationAsync();
                        newVersion.Version = "1.7.17";
                        goto RESWITCH;

                    case "1.7.17":
                        await this.deploymentMigrationHelper.MigrateMSLearnCourseURLsAsync();
                        newVersion.Version = "1.8.2";
                        goto RESWITCH;

                    case "1.8.2":
                        this.deploymentMigrationHelper.MigrateOrganizationSettingsFromOrganizationConfig();
                        this.deploymentMigrationHelper.MigrateGlobalSettingsFromOrganizationConfig();
                        newVersion.Version = "1.8.3";
                        goto RESWITCH;

                    case "1.8.3":
                        await this.deploymentMigrationHelper.OfflineCreateCustomProfileFieldMappingIDSequenceIfNotExistsAsync();
                        newVersion.Version = "1.8.4";
                        goto RESWITCH;

                    case "1.8.4":
                        this.deploymentMigrationHelper.StandardizeLanguageCodes();
                        newVersion.Version = "1.8.5";
                        goto RESWITCH;

                    default:
                        break;
                }

                // any data migration that was run can make the cached data stale and cache needs to be purged.
                if (!newVersion.Version.Equals(oldVersion.Version))
                {
                    CacheFactory.Purge();
                }
            }
            catch (Exception ex)
            {
                logger.LogError(ex, LoggerHelper.PrepareLogMessage(ex, null, ScenarioTags.Versioning));
            }

            return newVersion;
        }
    }
}