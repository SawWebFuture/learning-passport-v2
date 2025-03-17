// ***********************************************************************
// <copyright file="Constants.cs" company="Microsoft Corporation">
//     Copyright (c) . All rights reserved.
// </copyright>
// <summary></summary>
// ***********************************************************************

namespace Management
{
    using System.Collections.Generic;

    /// <summary>
    /// Class Constants
    /// </summary>
    public static class Constants
    {
        #region Storage Entities

        /// <summary>
        /// Logs queue name
        /// </summary>
        public const string LogsQueueName = "logsqueue";

        /// <summary>
        /// Notifications queue name
        /// </summary>
        public const string NotificationsQueueName = "amanotifications";

        /// <summary>
        /// Invalid notifications queue name
        /// </summary>
        public const string InvalidNotificationsQueueName = "invalidamanotifications";

        /// <summary>
        /// Queue name for deployments for update
        /// </summary>
        public const string DeploymentsToUpdateQueueName = "deploymentstoupdate";

        /// <summary>
        /// Queue name for bulk deployments for update
        /// </summary>
        public const string BulkDeploymentsToUpdateQueueName = "bulkupdate";

        /// <summary>
        /// Queue name for invalid deployments for update
        /// </summary>
        public const string InvalidDeploymentsToUpdateQueueName = "invaliddeploymentstoupdate";

        /// <summary>
        /// Queue name for invalid deployments for sync
        /// </summary>
        public const string InvalidDeploymentsToSyncQueueName = "invaliddeploymentstosync";

        /// <summary>
        /// Queue name for invalid bulk deployments for update
        /// </summary>
        public const string InvalidBulkUpdateDeploymentsQueueName = "invalidbulkupdate";

        /// <summary>
        /// Name of the table containing deployment information
        /// </summary>
        public const string DeploymentInformationTableName = "Deployments";

        /// <summary>
        /// Name of the table containing health information
        /// </summary>
        public const string HealthInformationTableName = "HealthInfo";

        /// <summary>
        /// Queue name for deployments for sync
        /// </summary>
        public const string DeploymentsToSyncQueueName = "deploymentstosync";

        /// <summary>
        /// Queue name for deployments migration
        /// </summary>
        public const string DeploymentsToMigrateQueueName = "deploymentstomigrate";

        #endregion

        #region Telemetry

        /// <summary>
        /// Gets or sets the Storage Access Policy Duration in days
        /// </summary>
        public const int StorageAccessPolicyDuration = 365;

        /// <summary>
        /// Gets or sets the Table name for Customer Details table
        /// </summary>
        public const string CustomerDetailsTable = "CustomerDetails";

        /// <summary>
        /// Gets or sets the Table name for telemetry table
        /// </summary>
        public const string TelemetryTableName = "TelemetryData";

        /// <summary>
        /// Gets or sets the Table name for logs table
        /// </summary>
        public const string LogsTableName = "Logs";

        /// <summary>
        /// Gets or sets the Table name for error traces
        /// </summary>
        public const string ErrorTracesTableName = "ErrorTraces";

        /// <summary>
        /// Gets or sets the Customer Name Field Name
        /// </summary>
        public const string CustomerDataFieldName = "CustomerName";

        /// <summary>
        /// Gets or sets the Customer Id Field Name
        /// </summary>
        public const string CustomerIdFieldName = "CustomerId";

        /// <summary>
        /// Site root Constant.
        /// </summary>
        public const string SiteRoot = "SiteRoot";

        #endregion

        #region Insights constants

        /// <summary>
        /// Deployment event name
        /// </summary>
        public const string DeploymentEventName = "Deployment";

        /// <summary>
        /// Deployment update start event name
        /// </summary>
        public const string DeploymentUpdateStartEventName = "DeploymentUpdateStarted";

        /// <summary>
        /// Id key
        /// </summary>
        public const string IdKey = "Id";

        /// <summary>
        /// Website name key
        /// </summary>
        public const string WebsiteNameKey = "WebsiteName";

        /// <summary>
        /// Status key
        /// </summary>
        public const string StatusKey = "Status";

        /// <summary>
        /// Template provisioning status key
        /// </summary>
        public const string TemplateProvisiongStatusKey = "TemplateProvisioningStatus";

        /// <summary>
        /// Template provisioning error
        /// </summary>
        public const string TemplateProvisioningError = "TemplateProvisioningError";

        /// <summary>
        /// Success status
        /// </summary>
        public const string SuccessStatus = "Success";

        /// <summary>
        /// Failure status
        /// </summary>
        public const string FailureStatus = "Failure";

        /// <summary>
        /// Entity key
        /// </summary>
        public const string EntityKey = "Entity";

        /// <summary>
        /// Error key
        /// </summary>
        public const string ErrorKey = "Error";

        /// <summary>
        /// Data key
        /// </summary>
        public const string DataKey = "Data";

        /// <summary>
        /// Queue name
        /// </summary>
        public const string QueueNameKey = "QueueName";

        /// <summary>
        /// Error type key
        /// </summary>
        public const string ErrorTypeKey = "ErrorType";

        /// <summary>
        /// Error code key
        /// </summary>
        public const string ErrorCodeKey = "ErrorCode";

        /// <summary>
        /// Scenario key
        /// </summary>
        public const string ScenarioKey = "Scenario";

        /// <summary>
        /// Managed application Id key
        /// </summary>
        public const string ManagedApplicationIdKey = "ApplicationId";

        /// <summary>
        /// Resource group Id key
        /// </summary>
        public const string ResourceGroupIdKey = "ResourceGroupId";

        /// <summary>
        /// Resource group location key
        /// </summary>
        public const string ResourceGroupLocationKey = "ResourceGroupLocation";

        /// <summary>
        /// Package URL key
        /// </summary>
        public const string PackageURLKey = "PackageURL";

        /// <summary>
        /// Subscription Id key
        /// </summary>
        public const string SubscriptionIdKey = "SubscriptionId";

        /// <summary>
        /// Managed resource group name key
        /// </summary>
        public const string ManagedResourceGroupNameKey = "ManagedResourceGroupName";

        /// <summary>
        /// Function name key
        /// </summary>
        public const string FunctionNameKey = "FunctionName";

        /// <summary>
        /// Front door name key
        /// </summary>
        public const string FrontDoorNameKey = "FrontDoorName";

        /// <summary>
        /// Status code key
        /// </summary>
        public const string StatusCodeKey = "StatusCode";

        /// <summary>
        /// Table name key
        /// </summary>
        public const string TableNameKey = "Table";

        /// <summary>
        /// Table entity key
        /// </summary>
        public const string TableEntityKey = "TableEntity";

        /// <summary>
        /// Gets or sets the partition key
        /// </summary>
        public const string PartitionKey = "PartitionKey";

        /// <summary>
        /// Gets or sets the row key
        /// </summary>
        public const string RowKey = "RowKey";

        /// <summary>
        /// Deployment name key
        /// </summary>
        public const string DeploymentNameKey = "DeploymentName";

        /// <summary>
        /// Deployment name key
        /// </summary>
        public const string DeploymentIdKey = "DeploymentId";

        /// <summary>
        /// Deployment update queue message
        /// </summary>
        public const string DeploymentUpdateQueueMessageKey = "DeploymentUpdateQueueMessage";

        /// <summary>
        /// Bulk update deployments queue message key
        /// </summary>
        public const string BulkUpdateDeploymentsQueueMessageKey = "BulkUpdateDeploymentsQueueMessage";

        /// <summary>
        /// Application Insights Setting name
        /// </summary>
        public const string ApplicationInsightsSettingName = "APPINSIGHTS_INSTRUMENTATIONKEY";

        #endregion

        #region Notifications constants

        /// <summary>
        /// Signature query parameter key for the notifications request
        /// </summary>
        public const string NotificationsSignatureKey = "sig";

        /// <summary>
        /// Subscription notification name
        /// </summary>
        public const string SubscriptionNotificationName = "subscription";

        /// <summary>
        /// Resource notification name
        /// </summary>
        public const string ResourceNotificationName = "resource";

        /// <summary>
        /// Management endpoint
        /// </summary>
        public const string ManagementEndpoint = "https://management.azure.com";

        /// <summary>
        /// Managed application endpoint
        /// </summary>
        public const string ManagedApplicationEndpoint = "https://management.azure.com{0}?api-version=2018-06-01";

        /// <summary>
        /// Endpoint to retrieve Managed applications in a subscription
        /// </summary>
        public const string ManagedApplicationsInSubscriptionEndpoint = "https://management.azure.com/subscriptions/{0}/providers/Microsoft.Solutions/applications?api-version=2018-06-01";

        /// <summary>
        /// Function information endpoint
        /// </summary>
        public const string FunctionInformationEndpoint = "https://management.azure.com{0}/providers/Microsoft.Web/sites/{1}?api-version=2018-02-01";

        /// <summary>
        /// Front Door information endpoint
        /// </summary>
        public const string FrontDoorInformationEndpoint = "https://management.azure.com{0}/providers/Microsoft.Network/frontDoors/{1}?api-version=2019-05-01";

        /// <summary>
        /// Endpoint to get resources in a resource group
        /// </summary>
        public const string ResourceGroupResourcesEndpoint = "https://management.azure.com{0}/resources?api-version=2019-10-01";

        /// <summary>
        /// Function keys endpoint
        /// </summary>
        public const string FunctionKeysEndpoint = "https://management.azure.com/subscriptions/{0}/resourceGroups/{1}/providers/Microsoft.Web/sites/{2}/host/default/listkeys?api-version=2018-02-01";

        /// <summary>
        /// Application Settings endpoint
        /// </summary>
        public const string ApplicationSettingsEndpoint = "https://management.azure.com/subscriptions/{0}/resourceGroups/{1}/providers/Microsoft.Web/sites/{2}/config/appsettings/list?api-version=2019-08-01";

        /// <summary>
        /// Gets or sets the function trigger endpoint
        /// </summary>
        public const string DeploymentUpdateFunctionEndpoint = "https://{0}.azurewebsites.net/admin/functions/RefreshFunction";

        /// <summary>
        /// Gets or sets the function key header
        /// </summary>
        public const string FunctionKeyHeader = "x-functions-key";

        /// <summary>
        /// Gets or sets the content type header
        /// </summary>
        public const string ContentTypeHeader = "Content-Type";

        /// <summary>
        /// Gets or sets the JSON content type header value
        /// </summary>
        public const string JSONContentTypeHeadervalue = "application/json;";

        /// <summary>
        /// Gets or sets the subscriptions endpoint
        /// </summary>
        public const string SubscriptionsEndpoint = "https://management.azure.com/subscriptions?api-version=2019-06-01";

        #endregion

        #region Email constants

        /// <summary>
        /// Website URL
        /// </summary>
        public const string WebsiteUrl = "https://{0}.azurewebsites.net";

        /// <summary>
        /// Deployment succeeded message subject
        /// </summary>
        public const string DeploymentSucceededMessageSubject = "Deployment succeeded";

        /// <summary>
        /// Deployment succeeded message body
        /// </summary>
        public const string DeploymentSucceededMessageBody = "\nName: {0}\n\nWebsite: {1}\n\nContact address: {2}\n\nOrganization: {3}";

        /// <summary>
        /// Deployment failed message subject
        /// </summary>
        public const string DeploymentFailedMessageSubject = "Deployment Failed";

        /// <summary>
        /// Deployment failed message body
        /// </summary>
        public const string DeploymentFailedMessageBody = "\nName: {0}\n\nWebsite: {1}\n\nContact address: {2}\n\nOrganization: {3}\n\nError: {4}";

        /// <summary>
        /// Error occurred populating deployment information
        /// </summary>
        public const string DeploymentInformationRetrievalError = "\n\nError occurred while populating deployment information: {0}";

        /// <summary>
        /// Deployment Notification Email Recipient
        /// </summary>
        public const string DeploymentNotificationEmailRecipient = "EmailAlertsRecipients";

        /// <summary>
        /// Logic Apps HTTP endpoint
        /// </summary>
        public const string LogicAppsHTTPEndpointWithSignature = "LogicAppsEndpoint";
        #endregion

        #region Secondary table

        /// <summary>
        /// Secondary Storage Connection string
        /// </summary>
        public const string SecondaryStorageConnectionString = "SecondaryStorageConnectionString";

        /// <summary>
        /// Telemetry Storage Table Connection string
        /// </summary>
        public const string TelemetryStoreConnectionString = "TelemetryStoreConnectionString";

        /// <summary>
        /// Deployments Dashboard Table Name
        /// </summary>
        public const string DeploymentsDashboardTableName = "DeploymentsDashboard";

        /// <summary>
        /// Deployments Dashboard Archive Table Name
        /// </summary>
        public const string DeploymentsDashboardArchiveTableName = "DeploymentsDashboardArchive";

        #endregion

        #region App Service constants

        /// <summary>
        /// Gets or sets the app service running state
        /// </summary>
        public const string AppServiceRunningState = "Running";

        /// <summary>
        /// Gets or sets the app service identity key
        /// </summary>
        public const string AppServiceIdentityKey = "identity";

        /// <summary>
        /// Gets or sets the app service tenant Id key
        /// </summary>
        public const string AppServiceTenantIdKey = "tenantId";

        /// <summary>
        /// Gets or sets the app service principal Id key
        /// </summary>
        public const string AppServicePrincipalIdKey = "principalId";

        #endregion

        #region Managed Application parameters

        /// <summary>
        /// Managed Application Website Parameter
        /// </summary>
        public const string ManagedApplicationWebsiteParameter = "webSiteName";

        /// <summary>
        /// Managed Application Identity Type Parameter
        /// </summary>
        public const string ManagedApplicationIdentityTypeParameter = "identityType";

        /// <summary>
        /// Managed Application Contact Email Addresses Parameter
        /// </summary>
        public const string ManagedApplicationContactAddressesParameter = "contactEmailAddresses";

        /// <summary>
        /// Managed Application Organization Name Parameter
        /// </summary>
        public const string ManagedApplicationOrganizationNameParameter = "organizationName";

        /// <summary>
        /// Managed Application Function App Name Parameter
        /// </summary>
        public const string ManagedApplicationFunctionAppNameParameter = "functionAppName";

        /// <summary>
        /// Managed Application Location Parameter
        /// </summary>
        public const string ManagedApplicationLocationParameter = "location";

        /// <summary>
        /// Managed Application SQL Server Name Parameter
        /// </summary>
        public const string ManagedApplicationSqlServerNameParameter = "sqlserverName";

        /// <summary>
        /// Managed Application Production Database Name Parameter
        /// </summary>
        public const string ManagedApplicationProductionDatabaseNameParameter = "databaseName";

        /// <summary>
        /// Managed Application Staging Database Name Parameter
        /// </summary>
        public const string ManagedApplicationStagingDatabaseParameter = "stagingDatabaseName";

        /// <summary>
        /// Managed Application Key Vault Name Parameter
        /// </summary>
        public const string ManagedApplicationKeyVaultNameParameter = "keyVaultName";

        /// <summary>
        /// Managed Application App Insights Name Parameter
        /// </summary>
        public const string ManagedApplicationAppInsightsNameParameter = "appInsightsName";

        /// <summary>
        /// Managed Application CDN Profile Name Parameter
        /// </summary>
        public const string ManagedApplicationCDNProfileNameParameter = "cdnProfileName";

        /// <summary>
        /// Managed Application Media Services Account Name Parameter
        /// </summary>
        public const string ManagedApplicationMediaServicesAccountNameParameter = "mediaServicesAccountName";

        /// <summary>
        /// Managed Application Storage Account Name Parameter
        /// </summary>
        public const string ManagedApplicationStorageAccountNameParameter = "defaultStorageAccountName";

        /// <summary>
        /// Storage table name for Deployment Logs Table
        /// </summary>
        public const string DeploymentLogsTable = "DeploymentLogs";

        /// <summary>
        /// The list of properties in Application Settings
        /// </summary>
        public const string Properties = "properties";

        /// <summary>
        /// The deployment type present in Application Settings 
        /// </summary>
        public const string DeploymentType = "deploymentType";

        /// <summary>
        /// The constant to identify if the deployment is teams deployment
        /// </summary>
        public const string TeamsDeployment = "1";

        #endregion

        #region Resource Status constants

        /// <summary>
        /// Gets or sets the staging slot name
        /// </summary>
        public const string StagingSlotName = "{0}/staging";

        /// <summary>
        /// Gets or sets the database name
        /// </summary>
        public const string DatabaseName = "{0}/{1}";

        /// <summary>
        /// Gets or sets the resource prefix
        /// </summary>
        public const string ResourcePrefix = "{0}/";

        /// <summary>
        /// Gets or sets the default CDN name
        /// </summary>
        public const string DefaultCDNName = "AzureMediaStreamingPlatformCdnProfile-StandardVerizon";

        #endregion

        #region Dashboard constants

        /// <summary>
        /// Gets or sets the deployment info API endpoint
        /// </summary>
        public const string DeploymentInfoApiEndpoint = "https://{0}.azurewebsites.net/api/v1/deployment/info";

        /// <summary>
        /// Gets or sets the health status endpoint
        /// </summary>
        public const string HealthApiEndpoint = "https://{0}.azurewebsites.net/api/v1/health";
        #endregion

        #region Bulk update constants

        /// <summary>
        /// Gets or sets the max allowed update delay, in days 
        /// </summary>
        public const int MaxAllowedUpdateDelayInDays = 5;

        /// <summary>
        /// Gets the time zones for deployments regions
        /// </summary>
        public static Dictionary<string, string> DeploymentRegionTimeZones { get; } = new Dictionary<string, string>()
        {
            { "australiaeast", "AUS Eastern Standard Time" },
            { "australiasoutheast", "AUS Eastern Standard Time" },
            { "brazilsouth", "E. South America Standard Time" },
            { "canadacentral", "Eastern Standard Time" },
            { "centralindia", "India Standard Time" },
            { "centralus", "Central Standard Time" },
            { "eastasia", "China Standard Time" },
            { "eastus", "Eastern Standard Time" },
            { "eastus2", "Eastern Standard Time" },
            { "japaneast", "Tokyo Standard Time" },
            { "northcentralus", "Central Standard Time" },
            { "northeurope", "GMT Standard Time" },
            { "southcentralus", "Central Standard Time" },
            { "southeastasia", "Singapore Standard Time" },
            { "westeurope", "Central Europe Standard Time" },
            { "westus", "Pacific Standard Time" }
        };

        #endregion
    }
}
