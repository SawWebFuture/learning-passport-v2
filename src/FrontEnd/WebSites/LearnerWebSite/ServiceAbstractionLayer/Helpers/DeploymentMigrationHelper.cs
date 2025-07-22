// <copyright file="DeploymentMigrationHelper.cs" company="Microsoft Corporation">
// Copyright (c) Microsoft Corporation. All rights reserved.
// </copyright>
// <summary></summary>
// ***********************************************************************

namespace Microsoft.Learning.Mlx.SAL.Helpers
{
    using System;
    using System.Collections.Generic;
    using System.Configuration;
    using System.Diagnostics.CodeAnalysis;
    using System.Linq;
    using System.Security.Cryptography.X509Certificates;
    using System.Threading.Tasks;
    using System.Web;
    using global::Azure.Messaging.EventGrid;
    using Microsoft.Extensions.Logging;
    using Microsoft.Learning.Mlx.Commons;
    using Microsoft.Learning.Mlx.Commons.Helpers;
    using Microsoft.Learning.Mlx.DAL;
    using Microsoft.Learning.Mlx.DAL.Cache;
    using Microsoft.Learning.Mlx.DAL.Helpers;
    using Microsoft.Learning.Mlx.DAL.Offline;
    using Microsoft.Learning.Mlx.DAL.Queues;
    using Microsoft.Learning.Mlx.DataAccess.Entities;
    using Microsoft.Learning.Mlx.Diagnostics;
    using Microsoft.Learning.Mlx.Models;
    using Microsoft.Learning.Mlx.Models.Offline;
    using Microsoft.Learning.Mlx.Models.QueueContract;
    using Microsoft.Learning.Mlx.StAL;

    using Newtonsoft.Json;

    using static Microsoft.Learning.Mlx.Diagnostics.LoggingConstants;

    /// <summary>
    /// Migration logic implementation.
    /// </summary>
    public class DeploymentMigrationHelper
    {
        /// <summary>
        /// Logger.
        /// </summary>
        private readonly ILogger<DeploymentMigrationHelper> logger;

        /// <summary>
        /// Instance of IDataAccessFactory
        /// </summary>
        private readonly IDataAccessFactory dataAccessFactory;

        /// <summary>
        /// Instance of CloudStorageHelper
        /// </summary>
        private readonly CloudStorageHelper cloudStorageHelper;

        /// <summary>
        /// Instance of VideoCertificateHelper
        /// </summary>
        private readonly VideoCertificateHelper videoCertificateHelper;

        /// <summary>
        /// Instance of CertificateRetrievalHelper
        /// </summary>
        private readonly VideoCertificateRetrievalHelper certificateRetrievalHelper;

        /// <summary>
        /// Instance of QueueServiceProvider.
        /// </summary>
        private readonly QueueServiceProvider queueServiceProvider;

        /// <summary>
        /// Instance of iotHubConnectionHelper.
        /// </summary>
        private readonly IOTHubConnectionHelper iotHubConnectionHelper;

        /// <summary>
        /// Instance of OrganizationHelper.
        /// </summary>
        private readonly OrganizationHelper organizationHelper;

        /// <summary>
        /// Initializes a new instance of the <see cref="DeploymentMigrationHelper"/> class.
        /// </summary>
        /// <param name="logger">Logger.</param>
        /// <param name="dataAccessFactory">Instance of IDataAccessFactory.</param>
        /// <param name="cloudStorageHelper">Instance of CloudStorageHelper</param>
        /// <param name="videoCertificateHelper">Instance of VideoCertificateHelper</param>
        /// <param name="certificateRetrievalHelper">Instance of CertificateRetrievalHelper</param>
        /// <param name="queueServiceProvider">Instance of QueueServiceProvider.</param>
        /// <param name="iotHubConnectionHelper">Instance of iotHubConnectionHelper</param>
        /// <param name="organizationHelper">Instance of OrganizationHelper.</param>
        public DeploymentMigrationHelper(
            ILogger<DeploymentMigrationHelper> logger,
            IDataAccessFactory dataAccessFactory,
            CloudStorageHelper cloudStorageHelper,
            VideoCertificateHelper videoCertificateHelper,
            VideoCertificateRetrievalHelper certificateRetrievalHelper,
            QueueServiceProvider queueServiceProvider,
            IOTHubConnectionHelper iotHubConnectionHelper,
            OrganizationHelper organizationHelper)
        {
            this.logger = logger;
            this.dataAccessFactory = dataAccessFactory;
            this.cloudStorageHelper = cloudStorageHelper;
            this.videoCertificateHelper = videoCertificateHelper;
            this.certificateRetrievalHelper = certificateRetrievalHelper;
            this.queueServiceProvider = queueServiceProvider;
            this.iotHubConnectionHelper = iotHubConnectionHelper;
            this.organizationHelper = organizationHelper;
        }

        /// <summary>
        /// Migrate all database URLs from absolute to relative
        /// </summary>
        public void RelativeContentUrlMigration()
        {
            this.dataAccessFactory.GetMigrationsInstance().RelativeContentUrlMigration(
                this.cloudStorageHelper.Storage.BlobEndpoint, Constants.ContentEndpointPlaceholder);
        }

        /// <summary>
        /// Migrate organization settings
        /// </summary>
        public void MigrateOrganizationSettings()
        {
            IOrganizationConfig organizationConfigInstance = dataAccessFactory.GetOrganizationConfigInstance();
            OrganizationConfig organizationConfig = organizationConfigInstance.GetOrganizationConfig();
            OrganizationSetting currentSettings = JsonConvert.DeserializeObject<OrganizationSetting>(organizationConfig.Settings, new JsonSerializerSettings { TypeNameHandling = TypeNameHandling.None });
            for (var i = 0; i < 10; ++i)
            {
                Utils.HtmlDecodeSettings(currentSettings);
            }

            if (string.IsNullOrWhiteSpace(currentSettings.LanguagesEnabled))
            {
                if (!string.IsNullOrWhiteSpace(ConfigurationManager.AppSettings[Constants.LanguagesSupportedString]))
                {
                    currentSettings.LanguagesEnabled = ConfigurationManager.AppSettings[Constants.LanguagesSupportedString];
                }
                else
                {
                    currentSettings.LanguagesEnabled = Constants.DefaultLanguage;
                }
            }

            if (currentSettings.CertificateTemplateConfig == null)
            {
                if (!string.IsNullOrWhiteSpace(ConfigurationManager.AppSettings["CertificateTemplate"]))
                {
                    currentSettings.CertificateTemplateConfig = new CertificateTemplateConfig()
                    {
                        URL = ConfigurationManager.AppSettings["CertificateTemplate"],
                        Language = Constants.DefaultLanguage
                    };
                }
            }

            organizationConfig.Settings = JsonConvert.SerializeObject(currentSettings, new JsonSerializerSettings { TypeNameHandling = TypeNameHandling.None });
            organizationConfigInstance.UpdateOrganization(organizationConfig, Constants.DefaultUserId);
        }

        /// <summary>
        /// Update profile fields - migration.
        /// This reads from database and sets Hidden attribute to false(default) for each of the fields and stores it back in the database.
        /// </summary>
        public void MigrateProfileFields()
        {
            OrganizationConfig organizationConfig = dataAccessFactory.GetOrganizationConfigInstance().GetOrganizationConfig();

            List<DBProfileField> profileFields = new List<DBProfileField>();
            if (organizationConfig != null && organizationConfig.CustomProfileFields != null)
            {
                profileFields.AddRange(JsonConvert.DeserializeObject<List<DBProfileField>>(organizationConfig.CustomProfileFields, new JsonSerializerSettings { TypeNameHandling = TypeNameHandling.None }));
            }

            this.dataAccessFactory.GetOrganizationConfigInstance().MigrateProfileFields(profileFields);
        }

        /// <summary>
        /// Update certificate template config - migration.
        /// </summary>
        public void UpdateCertificateConfig()
        {
            IOrganizationConfig organizationConfigInstance = dataAccessFactory.GetOrganizationConfigInstance();
            OrganizationConfig organizationConfig = organizationConfigInstance.GetOrganizationConfig();
            OrganizationSetting settings = JsonConvert.DeserializeObject<OrganizationSetting>(organizationConfig.Settings);
            dynamic oldConfig = JsonConvert.DeserializeObject(organizationConfig.Settings);
            if (settings.CertificateTemplateConfig == null)
            {
                if (!string.IsNullOrWhiteSpace(Convert.ToString(oldConfig.CertificateTemplateURL)))
                {
                    settings.CertificateTemplateConfig = new CertificateTemplateConfig()
                    {
                        URL = HttpUtility.UrlDecode(HttpUtility.HtmlDecode(Convert.ToString(oldConfig.CertificateTemplateURL))),
                        Language = Constants.DefaultLanguage
                    };
                }
            }

            // As part of https://msazure.visualstudio.com/One/_git/DI-ProjectSangam/pullrequest/3210189
            // Change language from ar-SA to ar-BH for those customers, who have already enabled arabic language
            if (!string.IsNullOrWhiteSpace(settings.LanguagesEnabled))
            {
                settings.LanguagesEnabled = Convert.ToString(settings.LanguagesEnabled).Replace("ar-SA", "ar-BH");
            }

            Utils.HtmlDecodeSettings(settings);

            organizationConfig.Settings = JsonConvert.SerializeObject(settings, new JsonSerializerSettings { TypeNameHandling = TypeNameHandling.None });
            organizationConfigInstance.UpdateOrganization(organizationConfig, Constants.DefaultUserId);
        }

        /// <summary>
        /// Migrate certificate template config to be of type <see cref="CertificateTemplateConfig"/>
        /// </summary>
        public void MigrateCertificateConfig()
        {
            IOrganizationConfig organizationConfigInstance = dataAccessFactory.GetOrganizationConfigInstance();
            OrganizationConfig organizationConfig = organizationConfigInstance.GetOrganizationConfig();
            OrganizationSetting settings = JsonConvert.DeserializeObject<OrganizationSetting>(organizationConfig.Settings);

            // if CertificateTemplateConfig is null, restructure it to include URL as null and Language as default language(en-US)
            if (settings.CertificateTemplateConfig == null)
            {
                settings.CertificateTemplateConfig = new CertificateTemplateConfig { Language = Constants.DefaultLanguage };
            }
            else
            {
                settings.CertificateTemplateConfig = new CertificateTemplateConfig
                {
                    URL = string.IsNullOrWhiteSpace(settings.CertificateTemplateConfig.URL) ?
                        null : settings.CertificateTemplateConfig.URL,
                    Language = string.IsNullOrWhiteSpace(settings.CertificateTemplateConfig.Language) ?
                        Constants.DefaultLanguage : settings.CertificateTemplateConfig.Language
                };
            }

            /* We still store App title and few other settings in HTML encoded form 
             * Until we get rid of HTML encoding, we always have to call this function
             * in any organization setting migration otherwise multiple encoding issue will arise
            */
            Utils.HtmlDecodeSettings(settings);

            organizationConfig.Settings = JsonConvert.SerializeObject(settings);
            organizationConfigInstance.UpdateOrganization(organizationConfig, Constants.DefaultUserId);
        }

        /// <summary>
        /// Migrate cache control headers with relevant caching duration values.
        /// </summary>
        public async Task MigrateCacheControlHeadersAsync()
        {
            this.cloudStorageHelper.UpdatePublicBlobsCacheControl();

            // Fetch all the BlobUrls for media content for which cache control headers need to be migrated.
            List<string> secureBlobUrls = new List<string>();
            List<DataAccess.Entities.Lesson> lessons = this.dataAccessFactory.GetLessonInstance().FetchSecureLessons().ToList();
            foreach (DataAccess.Entities.Lesson lesson in lessons)
            {
                try
                {
                    this.TransformUrlAndAppend(secureBlobUrls, lesson.DownloadUrl);

                    if (lesson.FileType == FileType.Video.ToString() || lesson.FileType == FileType.Audio.ToString())
                    {
                        this.TransformUrlAndAppend(secureBlobUrls, lesson.ThumbnailUrl);

                        if (!string.IsNullOrWhiteSpace(lesson.VideoAsset))
                        {
                            continue;
                        }

                        if (!string.IsNullOrWhiteSpace(lesson.VideoTextTracks))
                        {
                            VideoTextTracks videoTextTracks = JsonConvert.DeserializeObject<VideoTextTracks>(lesson.VideoTextTracks);
                            foreach (TextTrack textTrack in videoTextTracks.TextTracks)
                            {
                                this.TransformUrlAndAppend(secureBlobUrls, textTrack.Source);
                            }
                        }
                    }
                }
                catch (Exception ex)
                {
                    logger.LogError(ex, LoggerHelper.PrepareLogMessage(ex, null, ScenarioTags.UpdateCacheControl));
                }
            }

            this.cloudStorageHelper.UpdateBlobsCacheControl(secureBlobUrls);
        }

        /// <summary>
        /// Migrate the custom certificate template data into the new CertificateTemplates table with generic name
        /// </summary>
        public void MigrateCertificateTemplateData()
        {
            IOrganizationConfig organizationConfigInstance = dataAccessFactory.GetOrganizationConfigInstance();
            OrganizationConfig organizationConfig = organizationConfigInstance.GetOrganizationConfig();
            OrganizationSetting settings = JsonConvert.DeserializeObject<OrganizationSetting>(organizationConfig.Settings);

            // Ideally no instances should have the CertificateTemplateConfig object as null
            // This is just an extra sanity check to ensure that any non migrated instances do not encounter NPE.
            if (settings.CertificateTemplateConfig != null)
            {
                // Custom template exists only if the URL field is not null/empty
                if (!string.IsNullOrWhiteSpace(settings.CertificateTemplateConfig.URL))
                {
                    CertificateTemplate certificateTemplateData = new CertificateTemplate
                    {
                        Name = "Certificate Template",
                        Language = !string.IsNullOrWhiteSpace(settings.CertificateTemplateConfig.Language) ? settings.CertificateTemplateConfig.Language : Constants.DefaultLanguage,
                        TemplateUrl = ContentDeliveryHelper.GetRelativeContentUrl(settings.CertificateTemplateConfig.URL)
                    };

                    ICertificateTemplate certificateDAO = dataAccessFactory.GetCertificateTemplateInstance();
                    int templateId = certificateDAO.AddTemplate(certificateTemplateData);
                    this.dataAccessFactory.GetMigrationsInstance().MigrateCourseCertificateTemplates(templateId);
                }
            }
        }

        /// <summary>
        /// Migrate super Administrator Bitmask.
        /// </summary>
        [ExcludeFromCodeCoverage]
        public void MigrateSuperAdminBitmask()
        {
            this.dataAccessFactory.GetMigrationsInstance().MigrateSuperAdminBitmask();
        }

        /// <summary>
        /// Migrate to the new course specific content key policies using the latest certificate fetched from keyvault.
        /// </summary>
        /// <returns>Upgraded video certificate version references model.</returns>
        public async Task<VideoCertificate> MigrateAMSv3Async()
        {
            if (ConfigHelper.HubDevice || !ConfigHelper.SecureContent)
            {
                // Migration is not required on an offline hub device and when content protection is turned off.
                return null;
            }

            // Fetch the latest certificate version from keyvault
            (VideoCertificate videoCertificate, X509Certificate2 x509Certificate) = certificateRetrievalHelper.GetLatestKeyvaultCertificate();

            // Fetch, iterate and migrate all media assets one by one.
            List<MediaCourseItem> mediaCourseItems = this.dataAccessFactory.GetLessonInstance().GetMediaCourseItems().ToList();
            List<Exception> migrateAMSv3Exceptions = new List<Exception>();
            foreach (MediaCourseItem mediaCourseItem in mediaCourseItems)
            {
                try
                {
                    // await this.ffmpegHelper.MigrateAssetAMSv3Async(mediaCourseItem, x509Certificate);
                    this.dataAccessFactory.GetMigrationsInstance().MigrateAMSv3Lesson(mediaCourseItem);
                }
                catch (Exception ex)
                {
                    migrateAMSv3Exceptions.Add(ex);
                    logger.LogError(
                        new SangamException(
                        string.Format(ErrorResource.ErrorAMSv3MigrationLesson, mediaCourseItem.CourseId, mediaCourseItem.LessonId),
                        ErrorResourceCode.ErrorAMSv3MigrationLesson,
                        System.Net.HttpStatusCode.InternalServerError,
                        Severity.Significant,
                        ex), ErrorResource.ErrorAMSv3MigrationLesson);
                }
            }

            // Update certificate references in the database
            await this.videoCertificateHelper.UpdateVideoCertificateAsync(videoCertificate);

            // Update local certificate thumbprint cache if applicable
            Secrets.SetCertificateThumbprint(await videoCertificateHelper.GetX5TFromKeyVaultAsync());

            // Remove old content key policies
            // await this.ffmpegHelper.DeleteOldContentKeyPoliciesAsync();

            // Assuming most assets will successfully migrate, this exception is thus thrown after update the certificate
            // references in the database and local caches.
            if (migrateAMSv3Exceptions.Any())
            {
                throw new SangamException(
                        ErrorResource.ErrorAMSv3Migration,
                        ErrorResourceCode.ErrorAMSv3Migration,
                        System.Net.HttpStatusCode.InternalServerError,
                        Severity.Significant,
                        new AggregateException(migrateAMSv3Exceptions));
            }

            return videoCertificate;
        }

        /// <summary>
        /// Migrates the language codes as per the new localization changes.
        /// </summary>
        public void MigrateLanguageCodes()
        {
            try
            {
                IOrganizationConfig organizationConfigInstance = this.dataAccessFactory.GetOrganizationConfigInstance();
                OrganizationConfig organizationConfig = organizationConfigInstance.GetOrganizationConfig();
                OrganizationSetting settings = JsonConvert.DeserializeObject<OrganizationSetting>(organizationConfig.Settings);

                if (!string.IsNullOrWhiteSpace(settings.LanguagesEnabled))
                {
                    settings.LanguagesEnabled = Convert.ToString(settings.LanguagesEnabled).Replace("tl-PH", "fil-PH");
                }

                organizationConfig.Settings = JsonConvert.SerializeObject(settings, new JsonSerializerSettings { TypeNameHandling = TypeNameHandling.None });
                organizationConfigInstance.UpdateOrganization(organizationConfig, Constants.DefaultUserId);
            }
            catch (Exception ex)
            {
                logger.LogError(ex, LoggerHelper.PrepareLogMessage(ex, null, ScenarioTags.UpdateLanguageCode));
            }
        }

        /// <summary>
        ///  Update the parent course id and sets the value equal to the course id for all parent courses.
        /// </summary>
        /// <param name="initialParentCourseId">Initial parent course id values that needs to be migrated.</param>
        public void UpdateParentCourseIds(int initialParentCourseId)
        {
            try
            {
                this.dataAccessFactory.GetMigrationsInstance().UpdateParentCourseIds(initialParentCourseId);
            }
            catch (Exception ex)
            {
                logger.LogError(ex, LoggerHelper.PrepareLogMessage(ex, null, ScenarioTags.UpdateParentCourseIds));
            }
        }

        /// <summary>
        ///  Update the scoring strategy with default value for certificate templates.
        /// </summary>
        public void UpdateCertificateTemplates()
        {
            try
            {
                this.dataAccessFactory.GetMigrationsInstance().UpdateCertificateTemplates();
            }
            catch (Exception ex)
            {
                logger.LogError(ex, LoggerHelper.PrepareLogMessage(ex, null, ScenarioTags.UpdateParentCourseIds));
            }
        }

        /// <summary>
        /// Populate the lesson type column in the lesson table.
        /// </summary>
        public void PopulateLessonTypeAndExtension()
        {
            try
            {
                this.dataAccessFactory.GetMigrationsInstance().PopulateLessonTypeAndExtension();
                CacheFactory.Purge();
            }
            catch (Exception ex)
            {
                logger.LogError(ex, LoggerHelper.PrepareLogMessage(ex, null, ScenarioTags.PopulateLessonTypeAndExtension));
            }
        }

        /// <summary>
        /// Register identity of existing edge devices with offline cloud instance.
        /// </summary>
        public async Task ExistingEdgeDevicesIdentityRegistrationAsync()
        {
            try
            {
                logger.LogInformation("Checking if migration script needs to be run for edge device registration.");
                string IotHubHostname = ConfigHelper.IotHubHostname;
                string iotHubConnectionString = Secrets.GetIotHubConnectionString();
                if (ConfigHelper.OfflineCloud && (!string.IsNullOrWhiteSpace(IotHubHostname) || !string.IsNullOrWhiteSpace(iotHubConnectionString)))
                {
                    logger.LogInformation("Instance is an offline cloud. Running migration for edge device registration...");
                    List<Azure.Devices.Shared.Twin> deviceList = await iotHubConnectionHelper.FetchEdgeDeviceTwinsAsync();
                    logger.LogInformation($"Found device list: {deviceList.Select(device => device.DeviceId).ToJsonString()}");

                    IQueue queue = queueServiceProvider.GetQueueService();

                    foreach (Azure.Devices.Shared.Twin device in deviceList)
                    {
                        EdgeDeviceRegistrationData registrationData = new EdgeDeviceRegistrationData
                        {
                            DeviceId = device.DeviceId
                        };

                        EdgeDeviceUpdateMessage edgeDeviceUpdateMessage = new EdgeDeviceUpdateMessage
                        {
                            EventType = SystemEventNames.IotHubDeviceCreated,
                            Data = registrationData
                        };

                        queue.InsertIntoQueue(Constants.EdgeDeviceUpdateQueue, JsonConvert.SerializeObject(edgeDeviceUpdateMessage));
                    }
                }
                else
                {
                    logger.LogInformation("Instance is not an offlineCloud or connection string missing. Skipping migration.");
                }
            }
            catch (Exception ex)
            {
                logger.LogError(ex, LoggerHelper.PrepareLogMessage(ex, null, ScenarioTags.EdgeDeviceIdentityRegistration));
            }
        }

        /// <summary>
        /// Migrate to new URLs of MS Learn in the courses table.
        /// </summary>
        public async Task MigrateMSLearnCourseURLsAsync()
        {
            try
            {
                await this.dataAccessFactory.GetMigrationsInstance().MigrateMSLearnCourseURLsAsync();
                CacheFactory.Purge();
            }
            catch (Exception ex)
            {
                logger.LogError(ex, LoggerHelper.PrepareLogMessage(ex, null, ScenarioTags.MigrateMSLearnURLFormat));
            }
        }

        /// <summary>
        /// Migrates the learning path names and descriptions.
        /// </summary>
        public void MigrateLearningPathData()
        {
            IOrganizationConfig orgConfigDbAccessor = this.dataAccessFactory.GetOrganizationConfigInstance();
            this.dataAccessFactory.GetMigrationsInstance().MigrateLearningPathData(orgConfigDbAccessor);
        }

        /// <summary>
        /// Migrates the category names for localization
        /// </summary>
        public void MigrateCategoryNames()
        {
            IOrganizationConfig orgConfigDbAccessor = this.dataAccessFactory.GetOrganizationConfigInstance();
            this.dataAccessFactory.GetMigrationsInstance().MigrateCategoryNames(orgConfigDbAccessor);
        }

        /// <summary>
        /// Migrates custom profile fields to support nested fields
        /// </summary>        
        public Task MigrateCustomProfileFieldOptionsOrValidationLogicAsync()
        {
            IOrganizationConfigNew orgConfigNewDao = this.dataAccessFactory.GetOrganizationConfigNewInstance();
            return this.dataAccessFactory.GetMigrationsInstance().MigrateCustomProfileFieldOptionsOrValidationLogicAsync(orgConfigNewDao);
        }

        /// <summary>
        /// Fixes the validation logic property data for text field type custom PFs
        /// </summary>        
        public Task MigrateCustomProfileFieldValidationLogicAsync()
        {
            return this.dataAccessFactory.GetMigrationsInstance().ValidationLogicDataFixAsync();
        }

        /// <summary>
        /// Migrate Organization specific settings from OrganizationConfig table to Organization table
        /// </summary>
        public void MigrateOrganizationSettingsFromOrganizationConfig()
        {
            if (this.dataAccessFactory.GetGlobalConfigInstance().GetGlobalSettings() == null)
            {
                this.organizationHelper.MigrateOrganizationSettingsFromOrganizationConfig();
            }
        }

        /// <summary>
        /// Migrate Global settings from OrganizationConfig table to GlobalConfig table
        /// </summary>
        public void MigrateGlobalSettingsFromOrganizationConfig()
        {
            if (this.dataAccessFactory.GetGlobalConfigInstance().GetGlobalSettings() == null)
            {
                this.organizationHelper.MigrateGlobalSettingsFromOrganizationConfig();
            }
        }

        /// <summary>
        /// Create the mapping ID sequence object used for custom profile fields if it's not already present in the DB
        /// </summary>
        public async Task OfflineCreateCustomProfileFieldMappingIDSequenceIfNotExistsAsync()
        {
            try
            {
                logger.LogInformation("Checking if CPF Sequence needs to be created for offline...");
                if (ConfigHelper.HubDevice)
                {
                    logger.LogInformation("Instance is an edge device! Attempting sequence creation...");
                    var orgConfig = this.dataAccessFactory.GetOrganizationConfigInstance().GetOrganizationConfig();

                    var existingCPFs = await this.dataAccessFactory.GetOrganizationConfigNewInstance().GetCustomProfileFieldsAsync(Constants.DefaultOrganizationId);

                    // Find out max value of mapping id in current profile fields created on default organization.
                    int nextMappingID = 0;
                    var orgConfigNewAccessor = dataAccessFactory.GetOrganizationConfigNewInstance();

                    if (existingCPFs.Count > 0)
                    {
                        foreach (var existingCPF in existingCPFs)
                        {
                            if (nextMappingID < existingCPF.MappingId)
                            {
                                nextMappingID = existingCPF.MappingId;
                            }
                        }

                        logger.LogInformation($"Existing profile fields found. Attempting to create sequence with seed mapping ID - {nextMappingID + 1}");

                        // TODO: Add the sequence to DB schema
                        // Create mapping id sequence.
                        orgConfigNewAccessor.CreateCustomerProfileFieldMappingIdSequence(nextMappingID + 1);

                        return;
                    }
                    else if (orgConfig.CustomProfileFieldsMigrated)
                    {
                        logger.LogInformation($"No existing profile fields found. Attmepting to create new sequence with seed mapping ID - {nextMappingID + 1}");

                        // TODO: Add the sequence to DB schema
                        orgConfigNewAccessor.CreateCustomerProfileFieldMappingIdSequence(nextMappingID + 1);
                    }
                }
            }
            catch (Exception ex)
            {
                logger.LogError(ex, LoggerHelper.PrepareLogMessage(ex, null, ScenarioTags.EdgeDeviceCreateCPFMappingIDSequence));
            }
        }

        /// <summary>
        /// Migrates the language codes tostandard country-locale format.
        /// </summary>
        public void StandardizeLanguageCodes()
        {
            try
            {
                IOrganization orgDAO = dataAccessFactory.GetOrganizationInstance();
                ILearningPath learningPathDAO = this.dataAccessFactory.GetLearningPathInstance(dataAccessFactory);
                ICategory categoryDAO = this.dataAccessFactory.GetCategoryInstance();
                ICertificateTemplate certificateTemplateDAO = this.dataAccessFactory.GetCertificateTemplateInstance();
                var learningPaths = learningPathDAO.GetAllLearningPaths().ToList();
                var organizations = orgDAO.GetAllOrganizations().ToList();
                var categories = categoryDAO.ListCategories().ToList();
                var certificateTemplates = certificateTemplateDAO.GetAllTemplates().ToList();
                organizations.Add(new OrganizationDTO() { Id = Constants.DefaultOrganizationId, Name = Constants.DefaultOrganizationName });

                foreach (OrganizationDTO org in organizations)
                {
                    // Replace the older languagesEnabled of Settingds to new languages enabled in Org table.
                    OrganizationSetting orgSettings = orgDAO.GetOrganizationSettings(org.Id);
                    if (!string.IsNullOrWhiteSpace(orgSettings.LanguagesEnabled))
                    {
                        var languagesEnabled = Convert.ToString(orgSettings.LanguagesEnabled).Split(";");
                        for (int i = 0; i < languagesEnabled.Length; i++)
                        {
                            languagesEnabled[i] = ReplaceLanguageCode(languagesEnabled[i]);
                        }

                        orgSettings.LanguagesEnabled = string.Join(";", languagesEnabled);
                    }

                    orgDAO.UpdateOrganizationSettings(org.Id, orgSettings);
                }

                if (learningPaths != null && learningPaths.Any())
                {
                    foreach (LearningPathLocalizedMetadataResponseEntity learningPath in learningPaths)
                    {
                        // Replace the older language code of LocalizedNames, LocalizedDescriptions, LocalizedCertificateTemplateIds, DefaultLanguageCode by new language codes in learning path table.
                        if (!string.IsNullOrWhiteSpace(learningPath.LocalizedNames))
                        {
                            var localizedNames = JsonConvert.DeserializeObject<LocalizedData[]>(learningPath.LocalizedNames);
                            for (int i = 0; i < localizedNames.Length; i++)
                            {
                                localizedNames[i].LanguageCode = ReplaceLanguageCode(localizedNames[i].LanguageCode);
                            }

                            learningPath.LocalizedNames = JsonConvert.SerializeObject(localizedNames);
                        }

                        if (!string.IsNullOrWhiteSpace(learningPath.LocalizedDescriptions))
                        {
                            var localizedDescriptions = JsonConvert.DeserializeObject<LocalizedData[]>(learningPath.LocalizedDescriptions);
                            for (int i = 0; i < localizedDescriptions.Length; i++)
                            {
                                localizedDescriptions[i].LanguageCode = ReplaceLanguageCode(localizedDescriptions[i].LanguageCode);
                            }

                            learningPath.LocalizedDescriptions = JsonConvert.SerializeObject(localizedDescriptions);
                        }

                        if (!string.IsNullOrWhiteSpace(learningPath.LocalizedCertificateTemplateIds))
                        {
                            var localizedCertificateTemplateIds = JsonConvert.DeserializeObject<LocalizedCertificateTemplateData[]>(learningPath.LocalizedCertificateTemplateIds);
                            for (int i = 0; i < localizedCertificateTemplateIds.Length; i++)
                            {
                                localizedCertificateTemplateIds[i].LanguageCode = ReplaceLanguageCode(localizedCertificateTemplateIds[i].LanguageCode);
                            }

                            learningPath.LocalizedCertificateTemplateIds = JsonConvert.SerializeObject(localizedCertificateTemplateIds);
                        }

                        if (!string.IsNullOrWhiteSpace(learningPath.DefaultLanguageCode))
                        {
                            learningPath.DefaultLanguageCode = ReplaceLanguageCode(learningPath.DefaultLanguageCode);
                        }

                        learningPathDAO.UpdateLearningPath(learningPath.OrganizationId, Constants.DefaultUserId, learningPath.Id, learningPath);
                    }
                }

                if (categories != null && categories.Any())
                {
                    foreach (CategoryLocalizedMetadata category in categories)
                    {
                        // Replace the older language code of LocalizedCategoryNames, DefaultLanguageCode, by new language codes in Offer table.
                        if (!string.IsNullOrWhiteSpace(category.LocalizedCategoryNames))
                        {
                            var localizedOfferNames = JsonConvert.DeserializeObject<LocalizedData[]>(category.LocalizedCategoryNames);
                            for (int i = 0; i < localizedOfferNames.Length; i++)
                            {
                                localizedOfferNames[i].LanguageCode = ReplaceLanguageCode(localizedOfferNames[i].LanguageCode);
                            }

                            category.LocalizedCategoryNames = JsonConvert.SerializeObject(localizedOfferNames);
                        }

                        if (!string.IsNullOrWhiteSpace(category.DefaultLanguageCode))
                        {
                            category.DefaultLanguageCode = ReplaceLanguageCode(category.DefaultLanguageCode);
                        }

                        categoryDAO.UpdateCategory(category.Id, Constants.DefaultUserId, category);
                    }
                }

                if (certificateTemplates != null && certificateTemplates.Any())
                {
                    foreach (CertificateTemplate certificateTemplate in certificateTemplates)
                    {
                        if (!string.IsNullOrWhiteSpace(certificateTemplate.Language))
                        {
                            certificateTemplate.Language = ReplaceLanguageCode(certificateTemplate.Language);
                        }

                        certificateTemplateDAO.UpdateTemplate(certificateTemplate.TemplateId, certificateTemplate);
                    }
                }
            }
            catch (Exception ex)
            {
                logger.LogError(ex, LoggerHelper.PrepareLogMessage(ex, null, ScenarioTags.UpdateLanguageCode));
            }
        }

        /// <summary>
        /// Transforms relative URLs to proper blob URLs and appends them to provided list
        /// </summary>
        /// <param name="blobUrls">List of existing blob URLs</param>
        /// <param name="rawUrl">The raw relative URL</param>
        private void TransformUrlAndAppend(List<string> blobUrls, string rawUrl)
        {
            if (!string.IsNullOrWhiteSpace(rawUrl))
            {
                rawUrl = ContentDeliveryHelper.GetAbsoluteContentUrl(rawUrl.Split('?')[0], cloudStorageHelper.Storage.BlobEndpoint);
                if (rawUrl.StartsWith(cloudStorageHelper.Storage.BlobEndpoint))
                {
                    blobUrls.Add(rawUrl);
                }
            }
        }

        /// <summary>
        /// Returns the value of the corresponding language code key.
        /// </summary>
        private string ReplaceLanguageCode(string languageCode)
        {
            Dictionary<string, string> languagesToBeReplaced = new Dictionary<string, string>
            {
                { "af", "af-ZA" },
                { "am", "am-ET" },
                { "ar", "ar-SA" },
                { "ar-BH", "ar-SA" },
                { "es", "es-ES" },
                { "fil", "fil-PH" },
                { "fr", "fr-FR" },
                { "he", "he-IL" },
                { "hi", "hi-IN" },
                { "id", "id-ID" },
                { "it", "it-IT" },
                { "ja", "ja-JP" },
                { "km", "km-KH" },
                { "lt", "lt-LT" },
                { "ms", "ms-MY" },
                { "pt", "pt-BR" },
                { "ru", "ru-RU" },
                { "te", "te-IN" },
                { "uk", "uk-UA" },
                { "vi", "vi-VN" },
                { "en", "en-US" },
                { "or", "or-IN" },
                { "th", "th-TH" },
                { "fi", "fi-FI" },
                { "sv", "sv-SE" },
                { "nl", "nl-NL" },
                { "bg", "bg-BG" },
                { "ur", "ur-PK" },
                { "ro", "ro-RO" },
                { "sk", "sk-SK" },
                { "hr", "hr-HR" },
                { "rw", "rw-RW" },
                { "ky", "ky-KG" },
                { "rm", "rm-CH" },
                { "bs", "bs-Latn-BA" },
                { "fo", "fo-FO" },
                { "ku-Arab", "ku-Arab-IQ" },
                { "uz-UZ", "uz-Latn-UZ" },
            };

            if (languagesToBeReplaced.ContainsKey(languageCode))
            {
                return languagesToBeReplaced[languageCode];
            }

            return languageCode;
        }
    }
}
