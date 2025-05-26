// ***********************************************************************
// <copyright file="ConfigHelper.cs" company="Microsoft Corporation">
// Copyright (c) Microsoft Corporation. All rights reserved.
// </copyright>
// <summary></summary>
// ***********************************************************************

namespace Microsoft.Learning.Mlx.Commons
{
    using System;
    using System.Collections.Generic;
    using System.Linq;
    using Microsoft.Extensions.Configuration;
    using Microsoft.Learning.Mlx.Models;

    /// <summary>
    /// Class containing global app configuration constants
    /// </summary>
    /// [TODO] need more refactoring work config helper.
    public class ConfigHelper
    {
        /// <summary>
        /// Gets a value indicating whether user progress retention is enabled on the platform in course de-assignment scenarios
        /// </summary>
        public static bool UserProgressRetentionEnabled { get; private set; } = false;

        /// <summary>
        /// Gets a value indicating whether certificates earned metrics are to be shown on learner metrics dashboard
        /// </summary>
        public static bool IsCertificatesEarnedMetricsEnabled { get; private set; } = true;

        /// <summary>
        /// Gets a value indicating whether courses completed today metrics are to be shown on learner metrics dashboard
        /// </summary>
        public static bool IsCourseCompletionsTodayMetricsEnabled { get; private set; } = false;

        /// <summary>
        /// Gets a value indicating whether to block lower priority courses view if High priority courses are not completed.
        /// </summary>
        public static bool IsLowerPriorityCourseViewBlockedForLearner { get; private set; } = false;

        /// <summary>
        /// Gets a value indicating whether priority feature is enabled or not.
        /// </summary>
        public static bool EnablePriorityForCourse { get; private set; } = true;

        /// <summary>
        /// Gets a value indicating whether key vault is integrated
        /// </summary>
        public static bool KeyVaultIntegrated { get; private set; } = true;

        /// <summary>
        /// Gets a value indicating whether learner notifications are enabled
        /// </summary>
        public static bool NotificationDisabled { get; private set; } = false;

        /// <summary>
        /// Gets a value indicating whether admin notifications are enabled
        /// TODO: Enable override from app service
        /// </summary>
        public static bool AdminNotificationDisabled { get; private set; } = false;

        /// <summary>
        /// Gets a value indicating whether learner forum comments are enabled
        /// </summary>
        public static bool IsCommentDisabled { get; private set; } = false;

        /// <summary>
        /// Gets a value indicating whether the deployment can be embedded within an iframe or another website.
        /// This should be set to true for teams deployment and for customers that want to embed the deployment in existing services.
        /// </summary>
        public static bool AllowSiteEmbedding { get; private set; } = false;

        /// <summary>
        /// Gets a value indicating whether the deployment is an offline hub device
        /// </summary>
        public static bool HubDevice { get; private set; } = false;

        /// <summary>
        /// Gets a value indicating whether zero rating is enabled
        /// </summary>
        public static bool ZeroRating { get; private set; } = false;

        /// <summary>
        /// Gets a value indicating whether the deployment is an offline cloud instance
        /// </summary>
        public static bool OfflineCloud { get; private set; } = false;

        /// <summary>
        /// Gets a value indicating whether browser application insights are enabled
        /// </summary>
        public static bool BrowserAppInsightsDisabled { get; private set; } = false;

        /// <summary>
        /// Gets a value indicating whether Swagger doc is enabled
        /// </summary>
        public static bool EnableSwagger { get; private set; } = false;

        /// <summary>
        /// Gets a value indicating whether Service <!--Auth--> is enabled
        /// </summary>
        public static bool ServiceAuthEnabled { get; private set; } = false;

        /// <summary>
        /// Gets a value indicating whether suppress XFrame options header is enabled
        /// </summary>
        public static bool SuppressXFrameOptionsHeader { get; private set; } = false;

        /// <summary>
        /// Gets a value indicating whether customer content is to be secured
        /// </summary>
        public static bool SecureContent { get; private set; } = true;

        /// <summary>
        /// Gets a value indicating whether [send course start event].
        /// </summary>
        /// <value>
        ///   <c>true</c> if [send course start event]; otherwise, <c>false</c>.
        /// </value>
        public static bool SendCourseStartEvent { get; private set; } = false;

        /// <summary>
        /// Gets a value indicating whether [send module completion event].
        /// </summary>
        /// <value>
        ///   <c>true</c> if [send module completion event]; otherwise, <c>false</c>.
        /// </value>
        public static bool SendModuleCompletionEvent { get; private set; } = false;

        /// <summary>
        /// Gets a value indicating whether [send course completion event].
        /// </summary>
        /// <value>
        ///   <c>true</c> if [send course completion event]; otherwise, <c>false</c>.
        /// </value>
        public static bool SendCourseCompletionEvent { get; private set; } = false;

        /// <summary>
        /// Gets a value indicating whether [send login event].
        /// </summary>
        /// <value>
        ///   <c>true</c> if [send login event]; otherwise, <c>false</c>.
        /// </value>
        public static bool SendLoginEvent { get; private set; } = false;

        /// <summary>
        /// Gets a value indicating whether [send home page view event].
        /// </summary>
        /// <value>
        ///   <c>true</c> if [send home page view event]; otherwise, <c>false</c>.
        /// </value>
        public static bool SendHomePageViewEvent { get; private set; } = false;

        /// <summary>
        /// Gets the frequency in hours by which job will pull OpenID configuration
        /// </summary>
        public static int OpenIDJobFrequencyInHours { get; private set; } = 12;

        /// <summary>
        /// Gets the number of days until videos can be streamed
        /// </summary>
        public static int AMSVideoAccessibleDays { get; private set; } = 3000;

        /// <summary>
        /// Gets the IDP selection configured for the deployment
        /// </summary>
        public static int IdpSelection { get; private set; } = 2;

        /// <summary>
        /// Gets the value indicating whether it is a Teams deployment
        /// </summary>
        public static DeploymentType DeploymentType { get; private set; } = DeploymentType.Default;

        /// <summary>
        /// Gets the Default Country tuple.
        /// </summary>
        //// Default country code is US as the library returns US if its unable to resolve the IP Address.
        public static (bool UseDefault, string Default) DefaultCountry { get; private set; } = (false, "US");

        /// <summary>
        /// Gets the key vault base URL
        /// </summary>
        public static string KeyVaultBaseUrl { get; private set; }

        /// <summary>
        /// Gets the Android data scheme for deep linking
        /// </summary>
        public static string AndroidDataScheme { get; private set; }

        /// <summary>
        /// Gets the list of space separated frame ancestors to allow
        /// </summary>
        public static string AllowedFrameAncestors { get; private set; }

        /// <summary>
        /// Gets the audience value for media services tokens
        /// </summary>
        public static string MediaServicesTokenAudience { get; set; }

        /// <summary>
        /// Gets the media services rest endpoint
        /// </summary>
        public static string MediaServicesRestEndpoint { get; private set; }

        /// <summary>
        /// Gets the name of the Azure website
        /// </summary>
        public static string WebsiteName { get; private set; }

        /// <summary>
        /// Gets the name of the self signed media certificate
        /// </summary>
        public static string CertificateName { get; private set; }

        /// <summary>
        /// Blocked Countries List
        /// Sample config is comma saperated country code "AF,IN,BN"
        /// </summary>
        public static string BlockedCountriesList { get; private set; } = "EU,EH,AC,TA";

        /// <summary>
        /// Gets the common content endpoint
        /// </summary>
        public static string ContentEndpoint { get; private set; }

        /// <summary>
        /// Gets the HubDevice content endpoint for downloading from blobedge
        /// </summary>
        public static string HubDeviceContentDownloadEndpoint { get; private set; }

        /// <summary>
        /// Gets the Iot Hub Hostname for connecting through MSI
        /// </summary>
        public static string IotHubHostname { get; private set; }

        /// <summary>
        /// Gets the name of the parent resource group
        /// </summary>
        public static string ResourceGroupName { get; private set; }

        /// <summary>
        /// Gets the name of the Media Services Account.
        /// </summary>
        public static string MediaServicesAccountName { get; private set; }

        /// <summary>
        /// Gets the parent subscription id
        /// </summary>
        public static string SubscriptionId { get; private set; }

        /// <summary>
        /// Gets the Publisher authorization token.
        /// </summary>
        public static string PublisherAuthorizationToken { get; set; }
        
        /// <summary>
        /// Gets the connection string for Application Insights
        /// </summary>
        public static string AppInsightsConnectionString { get; private set; }

        /// <summary>
        /// Gets the date time version denoting when the deployment was updated
        /// </summary>
        public static string AppVersion { get; private set; }

        /// <summary>
        /// Gets the package build date
        /// </summary>
        public static string PackageBuildDate { get; private set; }

        /// <summary>
        /// Gets the database build date
        /// </summary>
        public static string DatabaseBuildDate { get; private set; }

        /// <summary>
        /// Gets the name of the Cognitive search service
        /// </summary>
        public static string SearchServiceName { get; private set; }

        /// <summary>
        /// Gets the search service admin API key
        /// </summary>
        public static string SearchServiceAdminApiKey { get; private set; }

        /// <summary>
        /// Gets the cognitive services API key
        /// </summary>
        public static string CognitiveServicesApiKey { get; private set; }

        /// <summary>
        /// Gets the list of space separated frame ancestors to allow
        /// </summary>
        public static string AllowAdditionalEmbedDomains { get; private set; }

        /// <summary>
        /// Gets the service bus namespace FQDN.
        /// It will be in format <ServiceBusNamespace/>.servicebus.windows.net
        /// </summary>
        /// <value>
        /// The service bus namespace FQDN.
        /// </value>
        public static string ServiceBusNamespaceFQDN { get; private set; }

        /// <summary>
        /// Gets the service bus namespace used for FFMpegEncoding.
        /// </summary>
        public static string FFMpegEncodingServiceBusNamespace { get; private set; }

        /// <summary>
        /// Gets the name of the service bus topic.
        /// </summary>
        /// <value>
        /// The name of the service bus topic.
        /// </value>
        public static string ServiceBusTopicName { get; private set; }

        /// <summary>
        /// Gets a value indicating whether the top navigation bar is
        /// </summary>
        public static bool HideTopNavBarInLearner { get; private set; } = false;

        /// <summary>
        /// Get the Azure AD tenant
        /// </summary>
        public static string AzureADTenant { get; private set; }

        /// <summary>
        /// Get the Azure AD Client Id
        /// </summary>
        public static string AzureADClientId { get; private set; }

        /// <summary>
        /// Gets a value indicating whether the deployment is for multiple organizations or not
        /// </summary>
        public static bool IsMultiOrgDeployment { get; private set; } = false;

        /// <summary>
        /// Gets a value indicating whether hide courses or not in landing page
        /// </summary>
        public static bool HideCoursesInLandingPage { get; private set; } = false;

        /// <summary>
        /// Gets a value indicating whether hide course library or not
        /// </summary>
        public static bool HideCourseLibrary { get; private set; } = false;

        /// <summary>
        /// Gets a value indicating whether auto enroll course enabled or not
        /// </summary>
        public static bool AutoEnrollCourseEnabled { get; private set; } = true;

        /// <summary>
        /// URL of the external website
        /// </summary>
        public static string ExternalWebsiteURL { get; private set; }

        /// <summary>
        /// Name of the external website
        /// </summary>
        public static string ExternalWebsiteName { get; private set; }

        /// <summary>
        /// Flag to enable seeking of videos
        /// </summary>
        public static bool EnableSeekVideo { get; private set; } = false;

        /// <summary>
        /// Gets a value indicating whether to hide the default footer in learner or not
        /// </summary>
        public static bool HideDefaultFooterInLearner { get; private set; } = false;

        /// <summary>
        /// Gets a value indicating whether to hide the branding in footer on learner UI or not
        /// </summary>
        public static bool HideBrandingInLearner { get; private set; } = false;

        /// <summary>
        /// Flag to disable Asynchronous operations
        /// </summary>
        public static bool IsAsyncDisabled { get; private set; } = true;

        /// <summary>
        /// Configuration that represents if distributed caching is enabled.
        /// </summary>
        public static bool DistributedCacheEnabled { get; private set; } = false;

        /// <summary>
        /// Gets a value indicating whether to show custom nav bar
        /// </summary>
        public static bool EnableCustomNavbar { get; private set; } = false;

        /// <summary>
        /// Gets a value indicating whether to enable the logo of the application in the nav bar
        /// </summary>
        public static bool EnableNavbarLogo { get; private set; } = true;

        /// <summary>
        /// Gets a value indicating whether to enable the search box in the nav bar
        /// </summary>
        public static bool EnableNavbarSearch { get; private set; } = true;

        /// <summary>
        /// Gets a value indicating whether to enable the language selection dropdown in the nav bar
        /// </summary>
        public static bool EnableNavbarLanguageSelection { get; private set; } = true;

        /// <summary>
        /// Gets a value indicating whether to enable the notice/announcements option in the nav bar
        /// </summary>
        public static bool EnableNavbarNoticeBoard { get; private set; } = true;

        /// <summary>
        /// Gets a value indicating whether to enable the notifications option in the nav bar
        /// </summary>
        public static bool EnableNavbarNotification { get; private set; } = true;

        /// <summary>
        /// Gets a value indicating whether to enable the profile icon in the nav bar
        /// </summary>
        public static bool EnableNavbarProfile { get; private set; } = true;

        /// <summary>
        /// Gets a value indicating whether to enable the info icon in the nav bar
        /// </summary>
        public static bool EnableCustomNavbarProfile { get; private set; } = false;

        /// <summary>
        /// Configuration that represents if meeting scheduling is enabled
        /// </summary>
        public static bool EnableMeetings { get; private set; } = false;

        /// <summary>
        /// Configuration that represents if the current startup was triggered after a deployment
        /// </summary>
        public static bool IsDeploymentStartup { get; private set; } = false;

        /// <summary>
        /// Configuration that represents if PII data should be included in reports or not
        /// </summary>
        public static bool ReportsIncludePiiData { get; private set; } = false;

        /// <summary>
        /// Client Id of meeting application
        /// </summary>
        public static string MeetingClientId { get; private set; }

        /// <summary>
        /// Gets a value indicating the maximum parallelism for Async operations
        /// </summary>
        public static int MaxParallelismForAsync { get; private set; } = 1;

        /// <summary>
        /// Gets a value indicating whether profile edit is allowed for non super admins
        /// </summary>
        public static bool DisableProfileEditForNonSuperAdmin { get; private set; } = false;

        /// <summary>
        /// The phone authentication idp endpoint
        /// </summary>
        public static string PhoneAuthenticationIdpEndpoint { get; private set; } = string.Empty;

        /// <summary>
        /// Flag to enable Add To Home Screen Prompt for PWA
        /// </summary>
        public static bool EnableWebAppInstall { get; private set; } = false;

        /// <summary>
        /// Commercial license key for IronPdf SDK
        /// </summary>
        public static string IronPdfLicenseKey { get; private set; } = string.Empty;

        /// <summary>
        /// API key for OpenAI service
        /// </summary>
        public static string QnAAPIKey { get; private set; } = string.Empty;

        /// <summary>
        /// URL for OpenAI service
        /// </summary>
        public static string OpenAIURL { get; private set; } = string.Empty;

        /// <summary>
        /// Temperature for OpenAI service APIs
        /// </summary>
        public static int OpenAITemperature { get; private set; } = 1;

        /// <summary>
        /// Video Indexer Account Id
        /// </summary>
        public static string VideoIndexerAccountId { get; private set; } = string.Empty;

        /// <summary>
        /// Video Indexer Account Name
        /// </summary>
        public static string VideoIndexerAccountName { get; private set; } = string.Empty;

        /// <summary>
        /// Video Indexer Resourse Group Name
        /// </summary>
        public static string VideoIndexerResourceGroupName { get; private set; } = string.Empty;

        /// <summary>
        /// Video Indexer Index Video API URL
        /// </summary>
        public static string VideoIndexerUploadVideoUrl { get; private set; } = string.Empty;

        /// <summary>
        /// Video Indexer Get Video API URL
        /// </summary>
        public static string VideoIndexerGetVideoAPIUrl { get; private set; } = string.Empty;

        /// <summary>
        /// Video Indexer Get Token API URL
        /// </summary>
        public static string VideoIndexerGetTokenAPIUrl { get; private set; } = string.Empty;

        /// <summary>
        /// Video Indexer Location
        /// </summary>
        public static string VideoIndexerLocation { get; private set; } = string.Empty;

        /// <summary>
        /// Flag to check if Content Summarization is enabled
        /// </summary>
        public static bool IsContentSummarizationEnabled { get; private set; } = false;

        /// <summary>
        /// Search Service name of Cognitive Search for documents
        /// </summary>
        public static string CognitiveSearchServiceName { get; private set; } = string.Empty;
        
        /// <summary>
        /// Index for doc content
        /// </summary>
        public static string DocContentIndexName { get; private set; } = string.Empty;

        /// <summary>
        /// Indexer for doc content
        /// </summary>
        public static string DocContentIndexerName { get; private set; } = string.Empty;

        /// <summary>
        /// Custom login parameters to be added to authorize URL.
        /// </summary>
        public static string CustomLoginParameters { get; private set; }

        /// <summary>
        /// Flag to enable ignoring Anti forgery token
        /// </summary>
        public static bool SkipAntiForgeryCheck { get; private set; } = false;

        /// <summary>
        /// Flag to enable PDF download in Course player.
        /// </summary>
        public static bool EnablePDFLessonDownload { get; private set; } = false;

        /// <summary>
        /// Flag to enable PDF viewer which can view pages with variable height without overlap
        /// </summary>
        public static bool EnableVariableHeightPDFViewer { get; set; } = false;

        /// <summary>
        /// Flag to enable Global Content Feature.
        /// </summary>
        public static bool IsGlobalContentEnabled { get; private set; } = false;

        /// <summary>
        /// Flag to set minimum number of threads
        /// </summary>
        public static int MinNumThreads { get; private set; } = Constants.MinNumberOfThreads;

        /// <summary>
        /// Flag to set minimum number of I/O threads
        /// </summary>
        public static int MinNumIOThreads { get; private set; } = Constants.MinNumberOfThreads;

        /// <summary>
        /// Flag to enable or disable Redis tracking
        /// </summary>
        public static bool DisableRedisTracking { get; private set; } = false;

        /// <summary>
        /// Flag to set max local download size
        /// </summary>
        public static int MaxFileSizeForOfflineDownloads { get; private set; } = Constants.MaxFileSizeForOfflineDownloads;

        /// <summary>
        /// Flag to set video trace level
        /// </summary>
        public static int VideoTraceLevel { get; set; } = 0;

        /// <summary>
        /// Flag to enable profile field masking
        /// </summary>
        public static bool IsProfileFieldsMaskEnabled { get; private set; } = false;

        /// <summary>
        /// List of profile fields for masking
        /// </summary>
        public static List<string> MaskedProfileFields { get; private set; } = new List<string> { };

        /// <summary>
        /// Gets a value indicating whether logging is enabled for iron PDF library or not
        /// </summary>
        public static bool IsIronPDFLoggingEnabled { get; private set; } = false;

        /// <summary>
        /// Gets a value indicating the maximum parallelism for Asynchronous certificate generation operations
        /// </summary>
        public static int MaxParallelismForCertificateGeneration { get; private set; } = Math.Max(1, Environment.ProcessorCount - 1);

        /// <summary>
        /// Maximum attempts to process a message
        /// </summary>
        public static int MaxRetryCountForWebJobs { get; private set; } = 4;

        /// <summary>
        /// The email address of the default superadmin in offline
        /// </summary>
        public static string EdgeDeviceAdminUsername { get; private set; }

        /// <summary>
        /// The password of the default superadmin in offline
        /// </summary>
        public static string EdgeDeviceAdminPassword { get; private set; }

        /// <summary>
        /// Edge device content sync timeout in seconds
        /// </summary>
        public static int EdgeDeviceContentSyncTimeout { get; private set; } = 7200;

        /// <summary>
        /// Edge device course item sync timeout in seconds
        /// </summary>
        public static int EdgeDeviceCourseItemSyncTimeout { get; private set; } = 600;

        /// <summary>
        /// Configuration setting to enable verbose authentication logging
        /// </summary>
        public static bool VerboseAuthenticationLoggingEnabled { get; set; } = false;

        /// <summary>
        /// Edge device Content Sync job interval in seconds.
        /// </summary>
        public static int EdgeDeviceContentSyncJobInterval { get; private set; } = 120;

        /// <summary>
        /// Message count limit in desired properties
        /// </summary>
        public static int DesiredPropertiesMessageLimit { get; private set; } = 10;

        /// <summary>
        /// Flag to check if migration jobs should be run
        /// Will keep it true for now and make it false in the next release
        /// </summary>
        public static bool RunMigrationJob { get; private set; } = true;

        /// <summary>
        /// The s institution type names
        /// </summary>
        private static string[] StaticInstitutionTypeNames = null;

        /// <summary>
        /// Quartz CRON expression for edge device ComputeJob schedule.
        /// </summary>
        public static string EdgeDeviceComputeJobSchedule { get; private set; } = "0 0 22 ? * * *";

        /// <summary>
        /// Configuration for storing whether restricted user access is enabled on the instance
        /// </summary>
        public static bool? RestrictedUserAccessEnabled { get; set; }

        /// <summary>
        /// User Cache Expiry in hour
        /// </summary>
        public static int UserCacheExpiryInHour { get; private set; } = 1;

        /// <summary>
        /// The size limit (in MB) of each log file in Offline
        /// </summary>
        public static int OfflineLogFileSizeLimitInMB { get; private set; } = 100;

        /// <summary>
        /// The number of log files to be retained in Offline
        /// </summary>
        public static int OfflineLogRetainFileCount { get; private set; } = 30;

        /// <summary>
        /// Max retry count for fetching offline sync course list.
        /// </summary>
        public static int OfflineSasRotationCoursesGetRetryCount { get; private set; } = 3;

        /// <summary>
        /// Max retry count for rotating SAS URLs.
        /// </summary>
        public static int OfflineSasRotationOperationRetryCount { get; private set; } = 3;

        /// <summary>
        /// Configuration for openai learner chatbot enablement
        /// </summary>
        public static bool OpenAIChatBotEnabled { get; set; } = false;

        /// <summary>
        /// Configuration for openai learner chatbot enablement
        /// </summary>
        public static string OpenAIFunctionAppUrl { get; set; } = string.Empty;

        /// <summary>
        /// Configuration for openai learner chatbot enablement
        /// </summary>
        public static string ChatGptModelUrl { get; set; } = string.Empty;

        /// <summary>
        /// Service Tree ID
        /// </summary>
        public static Guid ServiceTreeId { get; set; } = Guid.Empty;

        /// <summary>
        /// Configuration for adding additional extensions for directly downloading the blob instead of redirecting
        /// </summary>
        public static List<string> AdditionalExtensionsForBlobDownload { get; set; } = new List<string> { };

        /// <summary>
        /// Phone Auth Base Endpoint
        /// </summary>
        public static string PhoneBaseEndpoint { get; set; } = string.Empty;

        /// <summary>
        /// Phone Auth OTP Generation Path
        /// </summary>
        public static string PhoneOTPGenerationPath { get; set; } = string.Empty;

        /// <summary>
        /// Phone Auth OTP Validation Path
        /// </summary>
        public static string PhoneOTPValidationPath { get; set; } = string.Empty;

        /// <summary>
        /// Phone Auth Token Generation Path
        /// </summary>
        public static string PhoneTokenPath { get; set; } = string.Empty;

        /// <summary>
        /// Valid Base Key for OTP API
        /// </summary>
        public static string ValidBaseKey { get; set; } = string.Empty;

        /// <summary>
        /// Phone Auth Client ID
        /// </summary>
        public static string PhoneAuthClientId { get; set; } = string.Empty;

        /// <summary>
        /// Enable Phone Auth Migration For a CT Instance
        /// </summary>
        public static bool PhoneAuthMigrationEnabled { get; set; } = false;

        /// <summary>
        /// Enable Phone Auth Migration For a CT Instance
        /// </summary>
        public static DateTime PhoneAuthMigrationEnabledDate { get; set; }

        /// <summary>
        /// Library for Certificate Generation
        /// 0 -> PDFSharp+QuestPDF, 1-> IronPDF
        /// </summary>
        public static int CertificateProvider { get; set; } = 0;

        /// <summary>
        /// IronPDF Licensse Encryption Key
        /// </summary>
        public static string IronPdfLicenseEncryptionKey { get; set; } = string.Empty;
        
        /// <summary>
        /// Gets the media streaming SAS token expiry duration in seconds.
        /// </summary>
        public static int MediaSASTokenExpiryDuration { get; private set; } = Constants.MediaSASTokenExpiryDuration;

        /// <summary>
        /// Client id of the Azure Managed Identity for the application
        /// </summary>
        public static string ManagedIdentityClientId { get; set; } = string.Empty;

        /// <summary>
        /// Initializes static members of the <see cref="ConfigHelper"/> class.
        /// </summary>
        /// <param name="configuration">The application configuration properties</param>
        public static void Init(IConfiguration configuration)
        {
            if (bool.TryParse(configuration["UserProgressRetentionEnabled"], out bool userProgressRetentionEnabled))
            {
                UserProgressRetentionEnabled = userProgressRetentionEnabled;
            }

            if (bool.TryParse(configuration["Features:CertificatesEarnedMetricsEnabled"], out bool certificatesEarnedMetricsEnabled))
            {
                IsCertificatesEarnedMetricsEnabled = certificatesEarnedMetricsEnabled;
            }

            if (bool.TryParse(configuration["Features:CourseCompletionsTodayMetricsEnabled"], out bool courseCompletionsTodayMetricsEnabled))
            {
                IsCourseCompletionsTodayMetricsEnabled = courseCompletionsTodayMetricsEnabled;
            }

            if (bool.TryParse(configuration["Features:ShowOnlyRequiredCourses"], out bool lowerPriorityCourseViewBlockedForLearner))
            {
                IsLowerPriorityCourseViewBlockedForLearner = lowerPriorityCourseViewBlockedForLearner;
            }

            if (bool.TryParse(configuration["Features:EnablePriorityForCourse"], out bool enablePriorityForCourse))
            {
                EnablePriorityForCourse = enablePriorityForCourse;
            }

            if (bool.TryParse(configuration["HubDevice"], out bool hubDevice))
            {
                HubDevice = hubDevice;
            }

            if (bool.TryParse(configuration["ZeroRating"], out bool zeroRating))
            {
                ZeroRating = zeroRating;
            }

            if (bool.TryParse(configuration["OfflineCloud"], out bool offlineCloud))
            {
                OfflineCloud = offlineCloud;
            }

            if (bool.TryParse(configuration["EnableSwagger"], out bool enableSwagger))
            {
                EnableSwagger = enableSwagger;
            }

            if (int.TryParse(configuration["MaxParallelismForAsync"], out int maxParallelismForAsync))
            {
                MaxParallelismForAsync = maxParallelismForAsync;
            }

            if (bool.TryParse(configuration["Features:SuppressXFrameOptionsHeader"], out bool suppressXFrameOptionsHeader))
            {
                SuppressXFrameOptionsHeader = suppressXFrameOptionsHeader;
            }

            if (bool.TryParse(configuration["Features:AdminNotificationDisabled"], out bool adminNotificationDisabled))
            {
                AdminNotificationDisabled = adminNotificationDisabled;
            }

            if (bool.TryParse(configuration["Features:NotificationDisabled"], out bool notificationDisabled))
            {
                NotificationDisabled = notificationDisabled;
            }

            if (bool.TryParse(configuration["Features:CommentDisabled"], out bool commentDisabled))
            {
                IsCommentDisabled = commentDisabled;
            }

            if (bool.TryParse(configuration["ServiceAuthEnabled"], out bool serviceAuthEnabled))
            {
                ServiceAuthEnabled = serviceAuthEnabled;
            }

            if (bool.TryParse(configuration["BrowserAppInsightsDisabled"], out bool browserAppInsightsDisabled))
            {
                BrowserAppInsightsDisabled = browserAppInsightsDisabled;
            }

            if (bool.TryParse(configuration["KeyVaultIntegrated"], out bool keyVaultIntegrated))
            {
                KeyVaultIntegrated = keyVaultIntegrated;
            }

            if (bool.TryParse(configuration["SecureContent"], out bool secureContent))
            {
                SecureContent = secureContent;
            }

            if (bool.TryParse(configuration["Features:Events:CourseStart"], out bool sendCourseStartEvent))
            {
                SendCourseStartEvent = sendCourseStartEvent;
            }

            if (bool.TryParse(configuration["Features:Events:ModuleCompletion"], out bool sendModuleCompletionEvent))
            {
                SendModuleCompletionEvent = sendModuleCompletionEvent;
            }

            if (bool.TryParse(configuration["Features:Events:CourseCompletion"], out bool sendCourseCompletionEvent))
            {
                SendCourseCompletionEvent = sendCourseCompletionEvent;
            }

            if (bool.TryParse(configuration["Features:Events:Login"], out bool sendLoginEvent))
            {
                SendLoginEvent = sendLoginEvent;
            }

            if (bool.TryParse(configuration["Features:Events:HomePageView"], out bool sendHomePageViewEvent))
            {
                SendHomePageViewEvent = sendHomePageViewEvent;
            }

            if (int.TryParse(configuration["OpenIDJobFrequencyInHours"], out int openIDJobFrequencyInHours))
            {
                OpenIDJobFrequencyInHours = openIDJobFrequencyInHours;
            }

            if (int.TryParse(configuration["AMSVideoAccessibleDays"], out int videoAccessibleDays))
            {
                AMSVideoAccessibleDays = videoAccessibleDays;
            }

            if (int.TryParse(configuration["idpSelection"], out int idpSelection))
            {
                IdpSelection = idpSelection;
            }

            if (Enum.TryParse<DeploymentType>(configuration["deploymentType"], out DeploymentType deploymentType))
            {
                DeploymentType = deploymentType;
            }

            if (!string.IsNullOrWhiteSpace(configuration["DefaultCountry"]))
            {
                DefaultCountry = (true, configuration["DefaultCountry"]);
            }

            if (bool.TryParse(configuration["Features:AllowSiteEmbedding"], out bool allowSiteEmbedding))
            {
                AllowSiteEmbedding = allowSiteEmbedding;
            }

            if (bool.TryParse(configuration["Features:Navbar:HideInLearner"], out bool hideTopNavBarInLearner))
            {
                HideTopNavBarInLearner = hideTopNavBarInLearner;
            }

            if (bool.TryParse(configuration["Features:IsMultiOrgDeployment"], out bool isMultiOrgDeployment))
            {
                IsMultiOrgDeployment = isMultiOrgDeployment;
            }

            if (bool.TryParse(configuration["Features:HideCoursesInLandingPage"], out bool hideCoursesInLandingPage))
            {
                HideCoursesInLandingPage = hideCoursesInLandingPage;
            }

            if (bool.TryParse(configuration["Features:HideCourseLibrary"], out bool hideCourseLibrary))
            {
                HideCourseLibrary = hideCourseLibrary;
            }

            if (bool.TryParse(configuration["Features:AutoEnrollCourseEnabled"], out bool autoEnrollCourseEnabled))
            {
                AutoEnrollCourseEnabled = autoEnrollCourseEnabled;
            }

            if (bool.TryParse(configuration["Features:EnableSeekingInVideos"], out bool enableSeekVideo))
            {
                EnableSeekVideo = enableSeekVideo;
            }

            if (bool.TryParse(configuration["Features:HideDefaultFooterInLearner"], out bool hideDefaultFooterInLearner))
            {
                HideDefaultFooterInLearner = hideDefaultFooterInLearner;
            }

            if (bool.TryParse(configuration["Features:HideBrandingInLearner"], out bool hideBrandingInLearner))
            {
                HideBrandingInLearner = hideBrandingInLearner;
            }

            if (bool.TryParse(configuration["IsAsyncDisabled"], out bool isAsyncDisabled))
            {
                IsAsyncDisabled = isAsyncDisabled;
            }

            if (bool.TryParse(configuration["DistributedCacheEnabled"], out bool distributedCacheEnabled))
            {
                DistributedCacheEnabled = distributedCacheEnabled;
            }

            if (bool.TryParse(configuration["Features:Navbar:EnableCustomNavbar"], out bool enableCustomNavbar))
            {
                EnableCustomNavbar = enableCustomNavbar;
            }

            if (bool.TryParse(configuration["Features:Navbar:EnableLogo"], out bool enableNavbarLogo))
            {
                EnableNavbarLogo = enableNavbarLogo;
            }

            if (bool.TryParse(configuration["Features:Navbar:EnableSearch"], out bool enableNavbarSearch))
            {
                EnableNavbarSearch = enableNavbarSearch;
            }

            if (bool.TryParse(configuration["Features:Navbar:EnableLanguageSelection"], out bool enableNavbarLanguageSelection))
            {
                EnableNavbarLanguageSelection = enableNavbarLanguageSelection;
            }

            if (bool.TryParse(configuration["Features:Navbar:EnableNoticeBoard"], out bool enableNavbarNoticeBoard))
            {
                EnableNavbarNoticeBoard = enableNavbarNoticeBoard;
            }

            if (bool.TryParse(configuration["Features:Navbar:EnableNotification"], out bool enableNavbarNotification))
            {
                EnableNavbarNotification = enableNavbarNotification;
            }

            if (bool.TryParse(configuration["Features:Navbar:EnableProfile"], out bool enableNavbarProfile))
            {
                EnableNavbarProfile = enableNavbarProfile;
            }

            if (bool.TryParse(configuration["Features:Navbar:EnableCustomProfile"], out bool enableCustomNavbarProfile))
            {
                EnableCustomNavbarProfile = enableCustomNavbarProfile;
            }

            if (bool.TryParse(configuration["Features:Meetings:EnableMeetings"], out bool enableMeetings))
            {
                EnableMeetings = enableMeetings;
            }

            if (bool.TryParse(configuration["Features:disableProfileEditForNonSuperAdmin"], out bool disableProfileEditForNonSuperAdmin))
            {
                DisableProfileEditForNonSuperAdmin = disableProfileEditForNonSuperAdmin;
            }

            if (bool.TryParse(configuration["IsDeploymentStartup"], out bool isDeploymentStartup))
            {
                IsDeploymentStartup = isDeploymentStartup;
            }

            if (bool.TryParse(configuration["Features:ReportsIncludePiiData"], out bool reportsIncludePiiData))
            {
                ReportsIncludePiiData = reportsIncludePiiData;
            }

            if (bool.TryParse(configuration["Features:EnableWebAppInstall"], out bool enableWebAppInstall))
            {
                EnableWebAppInstall = enableWebAppInstall;
            }

            if (bool.TryParse(configuration["SkipAntiForgeryCheck"], out bool skipAntiForgeryCheck))
            {
                SkipAntiForgeryCheck = skipAntiForgeryCheck;
            }

            if (bool.TryParse(configuration["EnablePDFLessonDownload"], out bool enablePDFLessonDownload))
            {
                EnablePDFLessonDownload = enablePDFLessonDownload;
            }

            if (bool.TryParse(configuration["EnableVariableHeightPDFViewer"], out bool enableVariableHeightPDFViewer))
            {
                EnableVariableHeightPDFViewer = enableVariableHeightPDFViewer;
            }

            if (bool.TryParse(configuration["Features:IsGlobalContentEnabled"], out bool isGlobalContentEnabled))
            {
                IsGlobalContentEnabled = isGlobalContentEnabled;
            }

            if (bool.TryParse(configuration["Features:AI:IsContentSummarizationEnabled"], out bool isContentSummarizationEnabled))
            {
                IsContentSummarizationEnabled = isContentSummarizationEnabled;
            }

            if (int.TryParse(configuration["MinNumThreads"], out int minNumThreads))
            {
                MinNumThreads = minNumThreads;
            }

            if (int.TryParse(configuration["MinNumIOThreads"], out int minNumIOThreads))
            {
                MinNumIOThreads = minNumIOThreads;
            }

            if (bool.TryParse(configuration["DisableRedisTracking"], out bool disableRedisTracking))
            {
                DisableRedisTracking = disableRedisTracking;
            }

            if (int.TryParse(configuration["MaxLocalLessonDownloadSize"], out int maxFileSizeForOfflineDownloads))
            {
                MaxFileSizeForOfflineDownloads = maxFileSizeForOfflineDownloads;
            }

            if (int.TryParse(configuration["VideoTraceLevel"], out int videoTraceLevel))
            {
                VideoTraceLevel = videoTraceLevel;
            }

            if (bool.TryParse(configuration["Features:Masking:IsProfileFieldsMaskEnabled"], out bool isProfileFieldsMaskEnabled))
            {
                IsProfileFieldsMaskEnabled = isProfileFieldsMaskEnabled;
            }

            if (bool.TryParse(configuration["Logging:IronPDFLoggingEnabled"], out bool isIronPDFLoggingEnabled))
            {
                IsIronPDFLoggingEnabled = isIronPDFLoggingEnabled;
            }

            if (int.TryParse(configuration["MaxParallelismForCertificateGeneration"], out int maxParallelismForAsyncCertificate))
            {
                MaxParallelismForCertificateGeneration = maxParallelismForAsyncCertificate;
            }

            if (int.TryParse(configuration["MaxRetryCountForWebJobs"], out int maxRetryCountForWebJobs))
            {
                MaxRetryCountForWebJobs = maxRetryCountForWebJobs;
            }

            if (bool.TryParse(configuration["VerboseAuthenticationLoggingEnabled"], out bool verboseAuthenticationLoggingEnabled))
            {
                VerboseAuthenticationLoggingEnabled = verboseAuthenticationLoggingEnabled;
            }

            if (int.TryParse(configuration["EdgeDeviceContentSyncJobInterval"], out int edgeDeviceContentSyncJobInterval))
            {
                EdgeDeviceContentSyncJobInterval = edgeDeviceContentSyncJobInterval;
            }

            if (int.TryParse(configuration["DesiredPropertiesMessageLimit"], out int desiredPropertiesMessageLimit))
            {
                DesiredPropertiesMessageLimit = desiredPropertiesMessageLimit;
            }

            if (int.TryParse(configuration["EdgeDeviceContentSyncTimeout"], out int edgeDeviceContentSyncTimeout))
            {
                EdgeDeviceContentSyncTimeout = edgeDeviceContentSyncTimeout;
            }

            if (int.TryParse(configuration["EdgeDeviceCourseItemSyncTimeout"], out int edgeDeviceCourseItemSyncTimeout))
            {
                EdgeDeviceCourseItemSyncTimeout = edgeDeviceCourseItemSyncTimeout;
            }

            if (bool.TryParse(configuration["RunMigrationJob"], out bool runMigrationJob))
            {
                RunMigrationJob = runMigrationJob;
            }

            if (bool.TryParse(configuration["Features:AI:OpenAIChatBotEnabled"], out bool openAIChatBotEnabled))
            {
                OpenAIChatBotEnabled = openAIChatBotEnabled;
            }

            if (int.TryParse(configuration["UserCacheExpiryInHour"], out int userCacheExpiryInHour))
            {
                UserCacheExpiryInHour = userCacheExpiryInHour;
            }

            if (int.TryParse(configuration["OfflineLogFileSizeLimitInMB"], out int offlineLogFileSizeLimitInMB))
            {
                OfflineLogFileSizeLimitInMB = offlineLogFileSizeLimitInMB;
            }

            if (int.TryParse(configuration["OfflineLogRetainFileCount"], out int offlineLogRetainFileCount))
            {
                OfflineLogRetainFileCount = offlineLogRetainFileCount;
            }

            if (int.TryParse(configuration["OfflineSasRotationCoursesGetRetryCount"], out int offlineSasRotationCoursesGetRetryCount))
            {
                OfflineSasRotationCoursesGetRetryCount = offlineSasRotationCoursesGetRetryCount;
            }

            if (int.TryParse(configuration["OfflineSasRotationOperationRetryCount"], out int offlineSasRotationOperationRetryCount))
            {
                OfflineSasRotationOperationRetryCount = offlineSasRotationOperationRetryCount;
            }

            if (int.TryParse(configuration["OpenAI:Temperature"], out int openAITemperature))
            {
                OpenAITemperature = openAITemperature;
            }

            if (bool.TryParse(configuration["PhoneAuthMigrationEnabled"], out bool phoneAuthMigrationEnabled))
            {
                PhoneAuthMigrationEnabled = phoneAuthMigrationEnabled;
            }

            if (DateTime.TryParse(configuration["PhoneAuthMigrationEnabledDate"], out DateTime phoneAuthMigrationEnabledDate))
            {
                PhoneAuthMigrationEnabledDate = phoneAuthMigrationEnabledDate;
            }

            if (int.TryParse(configuration["CertificateProvider"], out int certificateProvider))
            {
                CertificateProvider = certificateProvider;
            }

            if (int.TryParse(configuration["MediaSASTokenExpiryDurationInSeconds"], out int mediaSASTokenExpiryDurationInSeconds))
            {
                MediaSASTokenExpiryDuration = mediaSASTokenExpiryDurationInSeconds;
            }

            IronPdfLicenseEncryptionKey = configuration["IronPdfLicenseEncryptionKey"] ?? string.Empty;
            ValidBaseKey = configuration["ValidBaseKey"] ?? string.Empty;
            PhoneAuthClientId = configuration["idp:PhoneExternalAuthClientId"] ?? string.Empty;
            PhoneBaseEndpoint = configuration["PhoneBaseEndpoint"] ?? string.Empty;
            PhoneOTPGenerationPath = configuration["PhoneOTPGenerationPath"] ?? string.Empty;
            PhoneOTPValidationPath = configuration["PhoneOTPValidationPath"] ?? string.Empty;
            PhoneTokenPath = configuration["PhoneTokenPath"] ?? string.Empty;
            AndroidDataScheme = configuration["AndroidDataScheme"] ?? string.Empty;
            AllowedFrameAncestors = configuration["Features:AllowedFrameAncestors"] ?? string.Empty;
            MediaServicesTokenAudience = configuration["ida:AuthClientId"] ?? string.Empty;
            MediaServicesRestEndpoint = configuration["MediaServicesRestEndpoint"] ?? string.Empty;
            KeyVaultBaseUrl = configuration["KeyVaultBaseUrl"] ?? string.Empty;
            WebsiteName = configuration["WebSiteName"] ?? string.Empty;
            CertificateName = configuration["CertificateName"] ?? string.Empty;
            ResourceGroupName = configuration["ResourceGroupName"] ?? string.Empty;
            MediaServicesAccountName = configuration["MediaServicesAccountName"] ?? string.Empty;
            SubscriptionId = configuration["SubscriptionId"] ?? string.Empty;
            PublisherAuthorizationToken = configuration["PublisherAuthorizationToken"] ?? string.Empty;
            ContentEndpoint = configuration["ContentEndpoint"] ?? string.Empty;
            HubDeviceContentDownloadEndpoint = configuration["HubDeviceContentDownloadEndpoint"] ?? Constants.HubDeviceContentDownloadEndpoint;
            IotHubHostname = configuration["IotHubHostname"] ?? string.Empty;
            AppInsightsConnectionString = configuration["APPLICATIONINSIGHTS_CONNECTION_STRING"] ?? string.Empty;
            AllowAdditionalEmbedDomains = configuration["AllowEmbedDomains"] ?? string.Empty;
            ServiceBusNamespaceFQDN = configuration["ServiceBusNamespaceFQDN"] ?? "DefaultNamespaceName.servicebus.windows.net";
            ServiceBusTopicName = configuration["ServiceBusTopicName"] ?? Constants.DefaultServiceBusTopicName;

            AppVersion = configuration["AppVersion"] ?? string.Empty;
            PackageBuildDate = configuration["PackageBuildDate"] ?? string.Empty;
            DatabaseBuildDate = configuration["DatabaseBuildDate"] ?? string.Empty;

            ExternalWebsiteURL = configuration["Features:ExternalWebsite:URL"] ?? string.Empty;
            ExternalWebsiteName = configuration["Features:ExternalWebsite:Name"] ?? string.Empty;

            SearchServiceName = configuration["SearchServiceName"] ?? string.Empty;
            SearchServiceAdminApiKey = configuration["SearchServiceAdminApiKey"] ?? string.Empty;
            CognitiveServicesApiKey = configuration["CognitiveServicesApiKey"] ?? string.Empty;

            // [ToDo] Need to do some refactoring in the Webjobs code to inject configuration instead of using static variables
            AzureADTenant = configuration["idp:AzureADExternalAuthTenant"] ?? string.Empty;
            AzureADClientId = configuration["idp:AzureADExternalAuthClientId"] ?? string.Empty;
            PhoneAuthenticationIdpEndpoint = configuration["PhoneAuthenticationIdpEndpoint"] ?? "https://phoneverification.azurefd.net";
            CustomLoginParameters = configuration["CustomLoginParameters"] ?? (DeploymentType == DeploymentType.MicrosoftTeams ? "login_hint;" : string.Empty);

            MeetingClientId = configuration["Features:Meetings:ClientId"] ?? string.Empty;
            IronPdfLicenseKey = configuration["IronPdfLicenseKey"] ?? string.Empty;

            QnAAPIKey = configuration["QnAAPIKey"] ?? string.Empty;
   
            VideoIndexerAccountId = configuration["VideoIndexer:AccountId"] ?? string.Empty;
            VideoIndexerAccountName = configuration["VideoIndexer:AccountName"] ?? string.Empty;
            VideoIndexerResourceGroupName = configuration["VideoIndexer:ResourceGroupName"] ?? string.Empty;
            VideoIndexerGetTokenAPIUrl = configuration["VideoIndexer:GetTokenAPIUrl"] ?? string.Empty;
            VideoIndexerUploadVideoUrl = configuration["VideoIndexer:IndexAPIUrl"] ?? string.Empty;
            VideoIndexerGetVideoAPIUrl = configuration["VideoIndexer:GetVideoAPIUrl"] ?? string.Empty;
            VideoIndexerLocation = configuration["VideoIndexer:Location"] ?? string.Empty;
            OpenAIURL = configuration["OpenAI:URL"] ?? string.Empty;
            CognitiveSearchServiceName = configuration["CognitiveSearch:ServiceName"] ?? string.Empty;
            DocContentIndexerName = configuration["CognitiveSearch:IndexerName"] ?? string.Empty;
            DocContentIndexName = configuration["CognitiveSearch:IndexName"] ?? string.Empty; 
            var maskedProfileFieldConfigValue = configuration["Features:Masking:ProfileFields"] ?? string.Empty;
            MaskedProfileFields = string.IsNullOrWhiteSpace(maskedProfileFieldConfigValue) ? new List<string> { } : maskedProfileFieldConfigValue.Split(',').ToList();
            OpenAIFunctionAppUrl = configuration["OpenAI:OpenAIFunctionAppUrl"] ?? string.Empty;
            ChatGptModelUrl = configuration["OpenAI:ChatGptModelUrl"] ?? string.Empty;
            EdgeDeviceAdminUsername = configuration["EdgeDeviceAdminUsername"] ?? string.Empty;
            EdgeDeviceAdminPassword = configuration["EdgeDeviceAdminPassword"] ?? string.Empty;
            EdgeDeviceComputeJobSchedule = configuration["EdgeDeviceComputeJobSchedule"] ?? string.Empty;
            ServiceTreeId = Guid.TryParse(configuration["Logging:ServiceTreeId"], out Guid parsedGuid) ? parsedGuid : Guid.Empty;

            var additionalExtensionsForBlobDownload = configuration["AdditionalExtensionsForBlobDownload"] ?? string.Empty;
            AdditionalExtensionsForBlobDownload = string.IsNullOrWhiteSpace(additionalExtensionsForBlobDownload) ? new List<string> { } : additionalExtensionsForBlobDownload.Split(',').ToList();
            FFMpegEncodingServiceBusNamespace = configuration["FFMpegEncodingServiceBusNamespace"] ?? string.Empty;
            ManagedIdentityClientId = configuration["AZURE_CLIENT_ID"] ?? string.Empty;
        }

        /// <summary>
        /// Fills the institution names map.
        /// </summary>
        /// <param name="viewBag">The view bag.</param>
        public static void FillInstitutionNamesMap(dynamic viewBag)
        {
            EnsureInitializeInstitutionTypeNames();
            var hasSubCollege = StaticInstitutionTypeNames.Length >= 8;
            viewBag.UniversitiesMap = StaticInstitutionTypeNames[0];
            viewBag.UniversityMap = StaticInstitutionTypeNames[1];
            viewBag.CollegesMap = StaticInstitutionTypeNames[2];
            viewBag.CollegeMap = StaticInstitutionTypeNames[3];
            viewBag.SubCollegesMap = hasSubCollege ? StaticInstitutionTypeNames[4] : viewBag.CollegesMap;
            viewBag.SubCollegeMap = hasSubCollege ? StaticInstitutionTypeNames[5] : viewBag.CollegeMap;
            viewBag.CoursesMap = StaticInstitutionTypeNames[hasSubCollege ? 6 : 4];
            viewBag.CourseMap = StaticInstitutionTypeNames[hasSubCollege ? 7 : 5];
        }

        /// <summary>
        /// Gets the Lower priority blocking flag.
        /// </summary>
        public virtual bool GetLowerPriorityCourseViewBlockedForLearner()
        {
            return IsLowerPriorityCourseViewBlockedForLearner;
        }

        /// <summary>
        /// Gets the flag for async disabled.
        /// </summary>
        public virtual bool GetAsyncDisabled()
        {
            return IsAsyncDisabled;
        }

        /// <summary>
        /// Gets the flag for sending module completion event.
        /// </summary>
        public virtual bool ShouldSendModuleCompletionEvent()
        {
            return SendModuleCompletionEvent;
        }

        /// <summary>
        /// Gets the flag for sending course completion event.
        /// </summary>
        public virtual bool ShouldSendCourseCompletionEvent()
        {
            return SendCourseCompletionEvent;
        }

        /// <summary>
        /// Gets the flag for sending course start event.
        /// </summary>
        public virtual bool ShouldSendCourseStartEvent()
        {
            return SendCourseStartEvent;
        }

        /// <summary>
        /// Gets the flag for sending home page view event.
        /// </summary>
        public virtual bool ShouldSendHomePageViewEvent()
        {
            return SendHomePageViewEvent;
        }

        /// <summary>
        /// Gets the flag whether the current device is HubDevice or not.
        /// </summary>
        public virtual bool IsHubDevice()
        {
            return HubDevice;
        }

        /// <summary>
        /// Gets the content of the global.
        /// </summary>
        public virtual bool GetGlobalContent()
        {
            return IsGlobalContentEnabled;
        }

        /// <summary>
        /// Gets the multi org deployment.
        /// </summary>
        public virtual bool GetMultiOrgDeployment()
        {
            return IsMultiOrgDeployment;
        }

        /// <summary>
        /// Gets the Content Summarization flag.
        /// </summary>
        public virtual bool GetContentSummarizationEnabledFlag()
        {
            return IsContentSummarizationEnabled;
        }

        /// <summary>
        /// Gets the flag indicating whether the current instance is an OfflineCloud
        /// </summary>
        public virtual bool IsOfflineCloud()
        {
            return OfflineCloud;
        }

        /// <summary>
        /// Gets the list of profile fields to be masked
        /// </summary>
        public virtual List<string> GetMaskedProfileFields()
        {
            return MaskedProfileFields;
        }

        /// <summary>
        /// Gets the flag indicating whether the current instance have Distributed Cache enabled or not
        /// </summary>
        public virtual bool IsDistributedCacheEnabled()
        {
            return DistributedCacheEnabled;
        }

        /// <summary>
        /// Gets the flag indicating whether the current instance have notification enabled or not
        /// </summary>
        public virtual bool IsNotificationDisabled()
        {
            return NotificationDisabled;
        }

        /// <summary>
        /// Gets the flag indicating whether the current instance have notification enabled for admin or not
        /// </summary>
        public virtual bool IsAdminNotificationDisabled()
        {
            return AdminNotificationDisabled;
        }

        /// <summary>
        /// Ensures the initialize institution type names.
        /// </summary>
        private static void EnsureInitializeInstitutionTypeNames()
        {
            if (StaticInstitutionTypeNames != null)
            {
                return;
            }

            StaticInstitutionTypeNames = Constants.InstitutionTypeNames.Split(',').Select(s => s.Trim()).ToArray();
        }
    }
}
