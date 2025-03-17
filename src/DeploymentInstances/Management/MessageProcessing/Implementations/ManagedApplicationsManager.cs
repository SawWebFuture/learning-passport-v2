// ***********************************************************************
// <copyright file="ManagedApplicationsManager.cs" company="Microsoft Corporation">
//     Copyright (c) . All rights reserved.
// </copyright>
// <summary></summary>
// ***********************************************************************

namespace Management.MessageProcessing.Implementations
{
    using System;
    using System.Collections.Generic;
    using System.Globalization;
    using System.IO;
    using System.Linq;
    using System.Net;
    using System.Threading.Tasks;
    using Management.Deployment;
    using Management.Email.Contracts;
    using Management.Email.Implementations;
    using Management.Error;
    using Management.Health;
    using Management.Helpers;
    using Management.Logging;
    using Management.ManagedApplication;
    using Management.MessageProcessing.Contracts;
    using Management.Models.Deployment;
    using Management.Models.ManagedApplication;
    using Management.Models.Telemetry;
    using Management.MSI;
    using Management.Notifications;
    using Management.RequestValidation;
    using Management.Storage.Contracts;
    using Management.Storage.Implementations;
    using Microsoft.ApplicationInsights;
    using Microsoft.Extensions.Logging;
    using Microsoft.WindowsAzure.Storage.Table;
    using Newtonsoft.Json;
    using Newtonsoft.Json.Linq;

    /// <summary>
    /// Class ManagedApplicationsManager
    /// </summary>
    public class ManagedApplicationsManager : IManagedApplicationsManager
    {
        /// <summary>
        /// Management id of the application in upper case
        /// </summary>
        private const string ManagementIdUpperCase = "Microsoft.Solutions";

        /// <summary>
        /// Management id of the application in lower case
        /// </summary>
        private const string ManagementIdLowerCase = "microsoft.solutions";

        /// <summary>
        /// Gets or sets the logger
        /// </summary>
        private ILogger logger;

        /// <summary>
        /// Gets or sets the telemetry client
        /// </summary>
        private TelemetryClient telemetryClient;

        /// <summary>
        /// Gets or sets the deployment information storage table
        /// </summary>
        private CloudTable deploymentInformationTable;

        #region Public methods

        /// <summary>
        /// Initializes a new instance of the <see cref="ManagedApplicationsManager" /> class
        /// </summary>
        /// <param name="loggerInstance">Logger instance</param>
        /// <param name="telemetryClientInstance">Telemetry client instance</param>
        /// <param name="deploymentInformationTable">Deployment information table</param>
        public ManagedApplicationsManager(
            ILogger loggerInstance,
            TelemetryClient telemetryClientInstance,
            CloudTable deploymentInformationTable)
        {
            this.logger = loggerInstance;
            this.telemetryClient = telemetryClientInstance;
            this.deploymentInformationTable = deploymentInformationTable;
        }

        /// <summary>
        /// Get All Deployment information
        /// </summary>
        /// <param name="functionStartTime">SyncDeployment Function Start Time.</param>
        /// <returns>Return All the rows/entities of the deploymentInformationTable with Timestamp Filter.</returns>
        public async Task<IList<Deployment>> GetDeploymentInformationByTimeAndType(DateTime functionStartTime)
        {
            try
            {
                string timeStampFilter = TableQuery.GenerateFilterConditionForDate(nameof(Deployment.Timestamp), QueryComparisons.LessThan, functionStartTime);
                string customDeploymentFilter = TableQuery.GenerateFilterCondition(nameof(Deployment.DeploymentType), QueryComparisons.NotEqual, DeploymentType.Custom.ToString());

                TableQuery<Deployment> fetchDeploymentInfoQuery = new TableQuery<Deployment>()
                        .Where(TableQuery.CombineFilters(timeStampFilter, TableOperators.And, customDeploymentFilter));

                var deploymentEntities = await this.deploymentInformationTable.ExecuteQuerySegmentedAsync(fetchDeploymentInfoQuery, null);
                return deploymentEntities.Results;
            }
            catch (Exception ex)
            {
                this.telemetryClient.TrackGetAllDeploymentInformationError(ex);
                return null;
            }
        }

        /// <summary>
        /// Delete specified Deployment entity.
        /// </summary>
        /// <param name="applicationResourceId">Managed application Id</param>
        /// <returns>Boolean value defining if deletion of the deployment was successful or not</returns>
        public async Task<bool> SoftDeleteDeploymentAsync(string applicationResourceId)
        {
            try
            {
                Deployment deployment = await this.GetDeploymentDataByApplicationId(applicationResourceId);
                deployment.DeploymentState = DeploymentState.Deleted.ToString();
                TableOperation insertOrUpdateOperation = TableOperation.InsertOrReplace(deployment);
                await this.deploymentInformationTable.ExecuteAsync(insertOrUpdateOperation); 

                // Soft Delete from Secondary Storage table.
                // [ToDo] Move to dependency injection 
                ISecondaryStorage secondaryStorageInstance = new AzureStorage(this.logger, this.telemetryClient);
                await secondaryStorageInstance.SoftDeleteDeploymentEntity(Constants.DeploymentsDashboardTableName, deployment, Constants.DeploymentsDashboardArchiveTableName);

                // Soft Delete from telemetry table.
                // [TODO] Move to dependency injection
                IStorageTable telemetryStorageInstance = new StorageTable(Environment.GetEnvironmentVariable(Constants.TelemetryStoreConnectionString));
                CustomerEntity customerInformation = await telemetryStorageInstance.GetElementAsync(Constants.CustomerDataFieldName, deployment.WebsiteName, Constants.CustomerDetailsTable);
                telemetryStorageInstance.SoftDeleteCustomerEntity(customerInformation, Constants.CustomerDetailsTable);
                return true;
            }
            catch (Exception ex)
            {
                this.telemetryClient.TrackDeleteDeploymentError(applicationResourceId, ex);
                return false;
            }
        }

        /// <summary>
        /// Insert or update deployment data to storage tables
        /// </summary>
        /// <param name="managedApplicationId">Managed application Id</param>
        /// <param name="newDeployment">Boolean value defining whether the deployment is a new deployment</param>
        /// <param name="error">Error occurred</param>
        /// <returns>Boolean value defining whether the deployment data was successfully inserted or updated</returns>
        public async Task<bool> UpsertDeploymentDataToStorageTables(string managedApplicationId, bool newDeployment, string error)
        {
            try
            {
                ManagedApplication managedApplication = await this.GetManagedApplication(managedApplicationId, newDeployment);

                if (managedApplication == null)
                {
                    return false;
                }

                return await this.UpsertDeploymentDataToStorageTables(
                    managedApplication,
                    newDeployment,
                    error);
            }
            catch (Exception ex)
            {
                this.telemetryClient.TrackInvalidManagedApplicationParametersException(managedApplicationId, newDeployment ? Scenario.NewDeployment : Scenario.SyncDeployment, ex);
                return false;
            }
        }

        /// <summary>
        /// Insert or update deployment data to storage tables
        /// </summary>
        /// <param name="managedApplication">Managed application instance</param>
        /// <param name="newDeployment">Boolean value defining whether the deployment is a new deployment</param>
        /// <param name="error">Error occurred</param>
        /// <returns>Boolean value defining whether the deployment data was successfully inserted or updated</returns>
        public async Task<bool> UpsertDeploymentDataToStorageTables(ManagedApplication managedApplication, bool newDeployment, string error)
        {
            try
            {
                // Migrate the application id
                managedApplication.Id = GetManagedApplicationId(managedApplication.Id);

                Deployment existingDeploymentData = await this.GetDeploymentDataByApplicationId(managedApplication.Id);

                if (existingDeploymentData != null)
                {
                    // If there is any activity for a deployment, mark it as Active
                    existingDeploymentData.DeploymentState = DeploymentState.Active.ToString();
                }

                // Check if deployment has custom configuration (migrated deployment, any other custom deployment)
                if (existingDeploymentData != null
                    && !string.IsNullOrWhiteSpace(existingDeploymentData.DeploymentType)
                    && existingDeploymentData.DeploymentType.Equals(DeploymentType.Custom.ToString()))
                {
                    return await this.UpdateCustomDeploymentDataToStorageTables(managedApplication, existingDeploymentData);
                }
                else
                {
                    return await this.InsertOrUpdateGenericDeploymentDataToStorageTables(managedApplication, existingDeploymentData, newDeployment, error);
                }
            }
            catch (Exception ex)
            {
                this.telemetryClient.TrackInvalidManagedApplicationParametersException(managedApplication.Id, newDeployment ? Scenario.NewDeployment : Scenario.SyncDeployment, ex);
                return false;
            }
        }

        /// <summary>
        /// Get managed application parameters
        /// </summary>
        /// <param name="applicationResourceId">Managed application Id</param>
        /// <param name="newDeployment">Boolean value defining whether the deployment is a new deployment</param>
        /// <returns>Application parameters</returns>
        public async Task<ManagedApplication> GetManagedApplication(string applicationResourceId, bool newDeployment)
        {
            Stream responseStream = null;
            try
            {
                string msiToken = await TokenHelper.GetMSIToken(ResourceType.ManagementEndpoint);

                if (string.IsNullOrWhiteSpace(msiToken))
                {
                    this.logger.LogInvalidMSIToken();
                    return null;
                }

                WebRequest managedApplicationRequest = WebRequest.Create(string.Format(CultureInfo.InvariantCulture, Constants.ManagedApplicationEndpoint, applicationResourceId));
                managedApplicationRequest.Method = "GET";
                managedApplicationRequest.Headers.Add(RequestValidationConstants.AuthorizationHeaderName, string.Format(CultureInfo.InvariantCulture, RequestValidationConstants.AuthorizationTokenHeaderValue, msiToken));

                WebResponse response = await managedApplicationRequest.GetResponseAsync();
                if (((HttpWebResponse)response).StatusCode == HttpStatusCode.OK)
                {
                    responseStream = response.GetResponseStream();
                    using (StreamReader streamReader = new StreamReader(responseStream))
                    {
                        string body = streamReader.ReadToEnd();
                        return JsonConvert.DeserializeObject<ManagedApplication>(body);
                    }
                }
                else
                {
                    this.logger.LogInvalidManagedApplicationResponse(applicationResourceId, ((HttpWebResponse)response).StatusCode);
                }
            }
            catch (Exception ex)
            {
                this.telemetryClient.TrackInvalidManagedApplicationParametersException(applicationResourceId, newDeployment ? Scenario.NewDeployment : Scenario.SyncDeployment, ex);
            }
            finally
            {
                responseStream?.Dispose();
            }

            return null;
        }

        /// <summary>
        /// Update health status for a deployment
        /// </summary>
        /// <param name="websiteName">Website name</param>
        /// <param name="healthSummary">Health status summary</param>
        /// <returns>Task wrapper for void return type</returns>
        public async Task UpdateDeploymentHealthStatus(string websiteName, DeploymentHealthSummary healthSummary)
        {
            Deployment deploymentEntry = await DeploymentHelper.GetDeploymentBasedOnWebsiteNameAsync(websiteName, deploymentInformationTable);

            if (deploymentEntry != null)
            {
                deploymentEntry.HealthStatus = JsonConvert.SerializeObject(healthSummary);
                TableOperation insertOperation = TableOperation.InsertOrReplace(deploymentEntry);
                await this.deploymentInformationTable.ExecuteAsync(insertOperation);

                //// Commenting below code to stop copying of data to secondary table, as it is already done by sync FA.
                //// This was causing copying of priority data from primary to secondary.
                // this.CopyDeploymentData(deploymentEntry);
            }
        }

        /// <summary>
        /// Copy data to a secondary table without private information like contact address
        /// </summary>
        /// <param name="deploymentInstance">Deployment instance</param>
        public async void CopyDeploymentDataToSecondaryTable(Deployment deploymentInstance)
        {
            try
            {
                //// [ToDo] Move to dependency injection 
                ISecondaryStorage storage = new AzureStorage(this.logger, this.telemetryClient);
                DeploymentBase deploymentFilteredData = new DeploymentBase()
                {
                    DeploymentState = deploymentInstance.DeploymentState,
                    WebsiteName = deploymentInstance.WebsiteName,
                    OrganizationName = deploymentInstance.OrganizationName,
                    Identity = deploymentInstance.Identity,
                    ProvisioningStatus = deploymentInstance.ProvisioningStatus,
                    SubscriptionId = deploymentInstance.SubscriptionId,
                    PartitionKey = deploymentInstance.PartitionKey,
                    RowKey = deploymentInstance.RowKey,
                    ResourceGroupName = deploymentInstance.ResourceGroupName,
                    ResourceGroupLocation = deploymentInstance.ResourceGroupLocation,
                    ManagedApplicationName = deploymentInstance.ManagedApplicationName,
                    ManagedResourceGroupName = deploymentInstance.ManagedResourceGroupName,
                    Id = deploymentInstance.Id,
                    CreatedDateTime = deploymentInstance.CreatedDateTime,
                    DeploymentType = deploymentInstance.DeploymentType,
                    Priority = deploymentInstance.Priority,
                    PackageVersion = deploymentInstance.PackageVersion,
                    ServiceUpdateDate = deploymentInstance.ServiceUpdateDate,
                    DatabaseUpdateDate = deploymentInstance.DatabaseUpdateDate,
                    ServiceBuildDate = deploymentInstance.ServiceBuildDate,
                    DatabaseBuildDate = deploymentInstance.DatabaseBuildDate,
                    ManagedResourceGroupStatus = deploymentInstance.ManagedResourceGroupStatus,
                    ManagedResourcesStatus = deploymentInstance.ManagedResourcesStatus,
                    HealthStatus = deploymentInstance.HealthStatus,
                    CustomDomain = deploymentInstance.CustomDomain,
                    IsTeamsDeployment = deploymentInstance.IsTeamsDeployment,
                };

                await storage.InsertOrUpdateTableEntity(Constants.DeploymentsDashboardTableName, deploymentFilteredData);
            }
            catch (Exception ex)
            {
                this.telemetryClient.TrackCopyTableDataException(deploymentInstance.WebsiteName, ex);
            }
        }

        /// <summary>
        /// Get deployment data from a secondary table
        /// </summary>
        /// <param name="partitionKey">The partition key of the instance</param>
        /// <returns>The deployment data</returns>
        public async Task<Deployment> GetDeploymentData(string partitionKey)
        {
            try
            {
                //// [ToDo] Move to dependency injection 
                ISecondaryStorage storage = new AzureStorage(this.logger, this.telemetryClient);

                return await storage.GetDeploymentEntity(Constants.DeploymentsDashboardTableName, partitionKey, partitionKey);
            }
            catch (Exception ex)
            {
                this.telemetryClient.TrackGetAllDeploymentInformationError(ex);
            }

            return null;
        }

        #endregion

        #region Private methods

        /// <summary>
        /// Get deployment data by application Id
        /// </summary>
        /// <param name="applicationResourceId">Application resource Id</param>
        /// <returns>Deployment data</returns>
        private async Task<Deployment> GetDeploymentDataByApplicationId(string applicationResourceId)
        {
            string key = CryptoHelper.CalculateRowKey(applicationResourceId);

            string partitionKeyFilter = TableQuery.GenerateFilterCondition(nameof(TableEntity.PartitionKey), QueryComparisons.Equal, key);
            string rowKeyFilter = TableQuery.GenerateFilterCondition(nameof(TableEntity.RowKey), QueryComparisons.Equal, key);

            TableQuery<Deployment> deploymentInformationQuery = new TableQuery<Deployment>()
                    .Where(TableQuery.CombineFilters(partitionKeyFilter, TableOperators.And, rowKeyFilter));

            var deployments = await this.deploymentInformationTable.ExecuteQuerySegmentedAsync<Deployment>(deploymentInformationQuery, null);

            if (deployments == null || deployments.Results == null || deployments.Results.Count < 1)
            {
                return null;
            }
            else
            {
                return deployments.Results[0];
            }
        }

        /// <summary>
        /// Update deployment data for migrated deployment
        /// </summary>
        /// <param name="managedApplication">Managed application</param>
        /// <param name="existingDeploymentData">Existing deployment data</param>
        /// <returns>Boolean value defining whether the data was successfully updated</returns>
        private async Task<bool> UpdateCustomDeploymentDataToStorageTables(ManagedApplication managedApplication, Deployment existingDeploymentData)
        {
            try
            {
                //// Get priority/ring from secondary storage table
                string priorityFromSecondaryTable = await this.GetDeploymentPriorityFromSecondaryTable(existingDeploymentData.Id);

                string newPriority =
                        string.IsNullOrWhiteSpace(priorityFromSecondaryTable) ? Priority.P1.ToString()
                        : priorityFromSecondaryTable;

                string managedResourceGroupId = managedApplication.Properties.ManagedResourceGroupId;
                if (!string.IsNullOrWhiteSpace(existingDeploymentData.FunctionAppName))
                {
                    // Fetch tenantId and objectId of the Azure function.
                    JObject functionInformation = await this.GetWebAppInformation(managedResourceGroupId, existingDeploymentData.FunctionAppName);
                    existingDeploymentData.TenantId = functionInformation != null ? (string)functionInformation[Constants.AppServiceIdentityKey][Constants.AppServiceTenantIdKey] : string.Empty;
                    existingDeploymentData.ObjectId = functionInformation != null ? (string)functionInformation[Constants.AppServiceIdentityKey][Constants.AppServicePrincipalIdKey] : string.Empty;
                }

                ManagedResourcesStatus managedResourcesStatus = await this.GetManagedResourcesStatus(managedApplication.Properties.ManagedResourceGroupId, existingDeploymentData);
                existingDeploymentData.ManagedResourcesStatus = JsonConvert.SerializeObject(managedResourcesStatus);

                //// Keeping this value outside the individual resource status, to get overall status view
                existingDeploymentData.ManagedResourceGroupStatus = this.GetManagedResourceGroupStatus(managedResourcesStatus).ToString();

                // Updating value of the custom domain column
                existingDeploymentData.CustomDomain = await this.GetCustomDomainInfo(managedResourceGroupId, existingDeploymentData.WebsiteName);

                // Updating if the deployment is teams deployment or not
                JObject applicationSettings = await this.GetApplicationSettings(existingDeploymentData.SubscriptionId, existingDeploymentData.ManagedResourceGroupName, existingDeploymentData.WebsiteName);
                existingDeploymentData.IsTeamsDeployment = this.IsTeamsDeployment(applicationSettings);

                //// In case of migrated deployments, parameters like website name, function app name etc. are 
                //// different than what exists in the resource group. So skipping over-writing them and only updating priority
                existingDeploymentData.Priority = newPriority;

                // Migrating case
                existingDeploymentData.WebsiteName = existingDeploymentData.WebsiteName.ToLower();

                DeploymentInfo deploymentInfo = this.GetDeploymentInfo(existingDeploymentData.WebsiteName);
                existingDeploymentData.PackageVersion = (deploymentInfo != null) ? deploymentInfo.PackageVersion : string.Empty;
                existingDeploymentData.ServiceUpdateDate = (deploymentInfo != null) ? deploymentInfo.ServiceUpdateDate : null;
                existingDeploymentData.DatabaseUpdateDate = (deploymentInfo != null) ? deploymentInfo.DatabaseUpdateDate : null;
                existingDeploymentData.ServiceBuildDate = (deploymentInfo != null) ? deploymentInfo.ServiceBuildDate : null;
                existingDeploymentData.DatabaseBuildDate = (deploymentInfo != null) ? deploymentInfo.DatabaseBuildDate : null;

                TableOperation insertOperation = TableOperation.InsertOrReplace(existingDeploymentData);
                await this.deploymentInformationTable.ExecuteAsync(insertOperation);

                //// Adding this below line as a safe-side to make sure contact is removed even if the method CopyDeploymentData is changed
                existingDeploymentData.Contact = string.Empty;
                this.CopyDeploymentDataToSecondaryTable(existingDeploymentData);
            }
            catch (Exception ex)
            {
                //// Since this is custom deployment, the scenario would be SyncDeployment
                this.telemetryClient.TrackInvalidManagedApplicationParametersException(existingDeploymentData.Id, Scenario.SyncDeployment, ex);
                return false;
            }

            return true;
        }

        /// <summary>
        /// Insert or update deployment data for generic deployment
        /// </summary>
        /// <param name="managedApplication">Managed application instance</param>
        /// <param name="existingDeploymentData">Existing deployment data</param>
        /// <param name="newDeployment">Boolean value defining whether this is a new deployment</param>
        /// <param name="error">Error occurred, if any</param>
        /// <returns>Boolean value defining whether the deployment data was successfully inserted or updated</returns>
        private async Task<bool> InsertOrUpdateGenericDeploymentDataToStorageTables(ManagedApplication managedApplication, Deployment existingDeploymentData, bool newDeployment, string error = null)
        {
            Deployment deploymentInstance = null;
            try
            {
                JObject applicationParameters = managedApplication.Properties.Parameters;

                string identityType = this.GetManagedApplicationParameterOrEmpty(applicationParameters, Constants.ManagedApplicationIdentityTypeParameter);
                string webSiteName = this.GetManagedApplicationParameterOrEmpty(applicationParameters, Constants.ManagedApplicationWebsiteParameter);

                DeploymentInfo deploymentInfo = this.GetDeploymentInfo(webSiteName);

                //// Get priority/ring from secondary storage table
                string priorityFromSecondaryTable = await this.GetDeploymentPriorityFromSecondaryTable(managedApplication.Id);
                //// TODO get deployment info data by calling the API
                // Migrating case
                deploymentInstance = new Deployment()
                {
                    DeploymentState = DeploymentState.Active.ToString(),
                    WebsiteName = this.GetManagedApplicationParameterOrEmpty(applicationParameters, Constants.ManagedApplicationWebsiteParameter).ToLower(),
                    Contact = this.GetManagedApplicationParameterOrEmpty(applicationParameters, Constants.ManagedApplicationContactAddressesParameter),
                    OrganizationName = this.GetManagedApplicationParameterOrEmpty(applicationParameters, Constants.ManagedApplicationOrganizationNameParameter),
                    Id = managedApplication.Id,
                    CreatedDateTime = existingDeploymentData != null ?
                        (existingDeploymentData.CreatedDateTime.HasValue ? existingDeploymentData.CreatedDateTime.Value : DateTime.UtcNow)
                        : DateTime.UtcNow,
                    SubscriptionId = managedApplication.Id.Trim().Split('/')[2],
                    ResourceGroupName = managedApplication.Id.Trim().Split('/')[4],
                    ManagedApplicationName = managedApplication.Id.Trim().Split('/')[8],
                    FunctionAppName = this.GetManagedApplicationParameterOrEmpty(applicationParameters, Constants.ManagedApplicationFunctionAppNameParameter),
                    ResourceGroupLocation = this.GetManagedApplicationParameterOrEmpty(applicationParameters, Constants.ManagedApplicationLocationParameter).ToLower(),
                    ManagedResourceGroupName = managedApplication.Properties.ManagedResourceGroupId.Trim().Split('/')[4],
                    Priority = !string.IsNullOrWhiteSpace(priorityFromSecondaryTable) ? priorityFromSecondaryTable : Priority.P1.ToString(),
                    Identity = identityType.Equals("Phone", StringComparison.InvariantCultureIgnoreCase) ? IdentityType.Phone.ToString() :
                                identityType.Equals("AzureAD", StringComparison.InvariantCultureIgnoreCase) ? IdentityType.AzureAD.ToString() : IdentityType.AzureADB2C.ToString(),
                    ProvisioningStatus = managedApplication.Properties.ProvisioningState.ToString(),
                    DeploymentType = DeploymentType.Standard.ToString(),

                    PackageVersion = (deploymentInfo != null) ? deploymentInfo.PackageVersion : string.Empty,
                    ServiceUpdateDate = (deploymentInfo != null) ? deploymentInfo.ServiceUpdateDate : null,
                    DatabaseUpdateDate = (deploymentInfo != null) ? deploymentInfo.DatabaseUpdateDate : null,
                    ServiceBuildDate = (deploymentInfo != null) ? deploymentInfo.ServiceBuildDate : null,
                    DatabaseBuildDate = (deploymentInfo != null) ? deploymentInfo.DatabaseBuildDate : null,

                    SQLServerName = this.GetManagedApplicationParameterOrEmpty(applicationParameters, Constants.ManagedApplicationSqlServerNameParameter),
                    ProductionDatabaseName = this.GetManagedApplicationParameterOrEmpty(applicationParameters, Constants.ManagedApplicationProductionDatabaseNameParameter),
                    StagingDatabaseName = this.GetManagedApplicationParameterOrEmpty(applicationParameters, Constants.ManagedApplicationStagingDatabaseParameter),
                    KeyVaultName = this.GetManagedApplicationParameterOrEmpty(applicationParameters, Constants.ManagedApplicationKeyVaultNameParameter),
                    ApplicationInsightsName = this.GetManagedApplicationParameterOrEmpty(applicationParameters, Constants.ManagedApplicationAppInsightsNameParameter),
                    CDNProfileName = this.GetManagedApplicationParameterOrEmpty(applicationParameters, Constants.ManagedApplicationCDNProfileNameParameter),
                    MediaServicesName = this.GetManagedApplicationParameterOrEmpty(applicationParameters, Constants.ManagedApplicationMediaServicesAccountNameParameter),
                    StorageAccountName = this.GetManagedApplicationParameterOrEmpty(applicationParameters, Constants.ManagedApplicationStorageAccountNameParameter),
                    HealthStatus = existingDeploymentData != null ? existingDeploymentData.HealthStatus : string.Empty
                };

                string managedResourceGroupId = managedApplication.Properties.ManagedResourceGroupId;
                if (string.IsNullOrWhiteSpace(managedResourceGroupId) || string.IsNullOrWhiteSpace(deploymentInstance.FunctionAppName))
                {
                    this.logger.LogInvalidFunctionParameters(managedApplication.Id);
                    return false;
                }

                // Fetch tenantId and objectId of the Azure function
                JObject functionInformation = await this.GetWebAppInformation(managedResourceGroupId, deploymentInstance.FunctionAppName);
                deploymentInstance.TenantId = functionInformation != null ? (string)functionInformation[Constants.AppServiceIdentityKey][Constants.AppServiceTenantIdKey] : string.Empty;
                deploymentInstance.ObjectId = functionInformation != null ? (string)functionInformation[Constants.AppServiceIdentityKey][Constants.AppServicePrincipalIdKey] : string.Empty;
                deploymentInstance.PartitionKey = CryptoHelper.CalculateRowKey(managedApplication.Id);
                deploymentInstance.RowKey = deploymentInstance.PartitionKey;

                ManagedResourcesStatus managedResourcesStatus = await this.GetManagedResourcesStatus(managedResourceGroupId, deploymentInstance, functionInformation);
                deploymentInstance.ManagedResourcesStatus = JsonConvert.SerializeObject(managedResourcesStatus);

                //// Keeping this value outside the individual resource status, to get overall status view
                deploymentInstance.ManagedResourceGroupStatus = this.GetManagedResourceGroupStatus(managedResourcesStatus).ToString();

                // Updating value of the custom domain column
                deploymentInstance.CustomDomain = await this.GetCustomDomainInfo(managedResourceGroupId, deploymentInstance.WebsiteName);

                // Updating if the deployment is teams deployment or not
                JObject applicationSettings = await this.GetApplicationSettings(deploymentInstance.SubscriptionId, deploymentInstance.ManagedResourceGroupName, deploymentInstance.WebsiteName);
                deploymentInstance.IsTeamsDeployment = this.IsTeamsDeployment(applicationSettings);

                TableOperation insertOperation = TableOperation.InsertOrReplace(deploymentInstance);
                await this.deploymentInformationTable.ExecuteAsync(insertOperation);

                if (newDeployment)
                {
                    this.SendDeploymentNotificationMail(managedApplication.Properties.ProvisioningState.Equals(TemplateProvisioningState.Succeeded) ? true : false, managedApplication.Id, deploymentInstance.WebsiteName, deploymentInstance.Contact, deploymentInstance.OrganizationName, error);
                }

                //// Adding this below line as a safe-side to make sure contact is removed even if the method CopyDeploymentData is changed
                deploymentInstance.Contact = string.Empty;
                this.CopyDeploymentDataToSecondaryTable(deploymentInstance);
            }
            catch (Exception ex)
            {
                if (newDeployment)
                {
                    this.SendDeploymentNotificationMail(managedApplication.Properties.ProvisioningState.Equals(TemplateProvisioningState.Succeeded) ? true : false, managedApplication.Id, deploymentInstance?.WebsiteName, deploymentInstance?.Contact, deploymentInstance?.OrganizationName, error, ex.Message);
                }

                this.telemetryClient.TrackInvalidManagedApplicationParametersException(managedApplication.Id, newDeployment ? Scenario.NewDeployment : Scenario.SyncDeployment, ex);
                return false;
            }

            return true;
        }

        /// <summary>
        /// Get Azure web app properties
        /// </summary>
        /// <param name="resourceGroupId">Resource group Id</param>
        /// <param name="functionName">Web app name</param>
        /// <returns>Web app information</returns>
        private async Task<JObject> GetWebAppInformation(string resourceGroupId, string functionName)
        {
            Stream responseStream = null;
            try
            {
                string msiToken = await TokenHelper.GetMSIToken(ResourceType.ManagementEndpoint);

                if (string.IsNullOrWhiteSpace(msiToken))
                {
                    this.logger.LogInvalidMSIToken();
                    return null;
                }

                string funtionInformationEndpoint = string.Format(CultureInfo.InvariantCulture, Constants.FunctionInformationEndpoint, resourceGroupId, functionName);
                WebRequest managedApplicationRequest = WebRequest.Create(funtionInformationEndpoint);
                managedApplicationRequest.Method = "GET";
                managedApplicationRequest.Headers.Add(RequestValidationConstants.AuthorizationHeaderName, string.Format(CultureInfo.InvariantCulture, RequestValidationConstants.AuthorizationTokenHeaderValue, msiToken));

                WebResponse response = await managedApplicationRequest.GetResponseAsync();
                if (((HttpWebResponse)response).StatusCode == HttpStatusCode.OK)
                {
                    responseStream = response.GetResponseStream();
                    using (StreamReader streamReader = new StreamReader(responseStream))
                    {
                        string body = streamReader.ReadToEnd();
                        return JObject.Parse(body);
                    }
                }
                else
                {
                    this.logger.LogInvalidFunctionResponse(resourceGroupId, functionName, ((HttpWebResponse)response).StatusCode);
                }
            }
            catch (Exception ex)
            {
                this.telemetryClient.TrackInvalidFunctionParametersException(resourceGroupId, functionName, ex);
            }
            finally
            {
                responseStream?.Dispose();
            }

            return null;
        }

        /// <summary>
        /// Get Front Door properties
        /// </summary>
        /// <param name="resourceGroupId">Resource group Id</param>
        /// <param name="frontDoorName">Front door name</param>
        /// <returns>Front door information</returns>
        private async Task<JObject> GetFrontDoorInformation(string resourceGroupId, string frontDoorName)
        {
            Stream responseStream = null;
            try
            {
                string msiToken = await TokenHelper.GetMSIToken(ResourceType.ManagementEndpoint);

                if (string.IsNullOrWhiteSpace(msiToken))
                {
                    this.logger.LogInvalidMSIToken();
                    return null;
                }

                string frontDoorInformationEndpoint = string.Format(CultureInfo.InvariantCulture, Constants.FrontDoorInformationEndpoint, resourceGroupId, frontDoorName);
                WebRequest managedApplicationRequest = WebRequest.Create(frontDoorInformationEndpoint);
                managedApplicationRequest.Method = "GET";
                managedApplicationRequest.Headers.Add(RequestValidationConstants.AuthorizationHeaderName, string.Format(CultureInfo.InvariantCulture, RequestValidationConstants.AuthorizationTokenHeaderValue, msiToken));

                WebResponse response = await managedApplicationRequest.GetResponseAsync();
                if (((HttpWebResponse)response).StatusCode == HttpStatusCode.OK)
                {
                    responseStream = response.GetResponseStream();
                    using (StreamReader streamReader = new StreamReader(responseStream))
                    {
                        string body = streamReader.ReadToEnd();
                        return JObject.Parse(body);
                    }
                }
                else
                {
                    this.logger.LogInvalidFrontDoorResponse(resourceGroupId, frontDoorName, ((HttpWebResponse)response).StatusCode);
                }
            }
            catch (Exception ex)
            {
                this.telemetryClient.TrackInvalidFrontDoorParametersException(resourceGroupId, frontDoorName, ex);
            }
            finally
            {
                responseStream?.Dispose();
            }

            return null;
        }

        /// <summary>
        /// Send email notification when the success/failure end state has been reached
        /// </summary>
        /// <param name="deploymentSucceeded">Boolean value defining whether the deployment succeeded</param>
        /// <param name="applicationId">Application resource Id</param>
        /// <param name="website">Website URL</param>
        /// <param name="contactAddress">Contact address</param>
        /// <param name="organizationName">Organization name</param>
        /// <param name="deploymentError">Error message</param>
        /// <param name="errorPopulatingInfo">Error occurred while populating deployment information</param>
        private void SendDeploymentNotificationMail(
            bool deploymentSucceeded,
            string applicationId,
            string website,
            string contactAddress,
            string organizationName,
            string deploymentError,
            string errorPopulatingInfo = null)
        {
            //// [ToDo] Move to dependency injection
            IEmailer emailer = new LogicAppsEmailer(this.logger, this.telemetryClient);

            string websiteName = string.IsNullOrWhiteSpace(website) ? string.Empty : string.Format(Constants.WebsiteUrl, website);
            string contactAddressValue = string.IsNullOrWhiteSpace(contactAddress) ? string.Empty : contactAddress;
            string organizationValue = string.IsNullOrWhiteSpace(organizationName) ? string.Empty : organizationName;
            string errorValue = string.IsNullOrWhiteSpace(deploymentError) ? string.Empty : deploymentError;

            string subject = null;
            string messageBody = null;

            if (deploymentSucceeded)
            {
                subject = Constants.DeploymentSucceededMessageSubject;
                messageBody = string.Format(Constants.DeploymentSucceededMessageBody, applicationId, websiteName, contactAddressValue, organizationValue);
            }
            else
            {
                subject = Constants.DeploymentFailedMessageSubject;
                messageBody = string.Format(Constants.DeploymentFailedMessageBody, applicationId, websiteName, contactAddressValue, organizationValue, errorValue);
            }

            if (!string.IsNullOrWhiteSpace(errorPopulatingInfo))
            {
                messageBody = string.Concat(messageBody, string.Format(Constants.DeploymentInformationRetrievalError, errorPopulatingInfo));
            }

            emailer.SendEmail(new List<string> { Environment.GetEnvironmentVariable(Constants.DeploymentNotificationEmailRecipient) }, subject, messageBody);
        }

        /// <summary>
        /// Get deployment priority/ring from secondary table
        /// </summary>
        /// <param name="managedApplicationId">Managed application Id</param>
        /// <returns>Deployment priority/ring</returns>
        private async Task<string> GetDeploymentPriorityFromSecondaryTable(string managedApplicationId)
        {
            try
            {
                //// [ToDo] Move to dependency injection 
                ISecondaryStorage storage = new AzureStorage(this.logger, this.telemetryClient);

                string computedRowKey = CryptoHelper.CalculateRowKey(managedApplicationId);

                Deployment entity = await storage.GetDeploymentEntity(
                    Constants.DeploymentsDashboardTableName,
                    computedRowKey,
                    computedRowKey);

                if (entity == null)
                {
                    return null;
                }
                else
                {
                    return entity.Priority;
                }
            }
            catch (Exception ex)
            {
                this.telemetryClient.TrackDeploymentPriorityFetchException(managedApplicationId, ex);
                return null;
            }
        }

        /// <summary>
        /// Get deployment info of a website
        /// </summary>
        /// <param name="websiteName">Website name</param>
        /// <returns>Deployment Information</returns>
        private DeploymentInfo GetDeploymentInfo(string websiteName)
        {
            DeploymentInfo deploymentInfo = null;
            Stream responseStream = null;
            try
            {
                string deploymentApiEndpoint = string.Format(CultureInfo.InvariantCulture, Constants.DeploymentInfoApiEndpoint, websiteName);
                WebRequest deploymentApiRequest = WebRequest.Create(deploymentApiEndpoint);
                deploymentApiRequest.Method = "GET";
                deploymentApiRequest.ContentType = Constants.JSONContentTypeHeadervalue;

                WebResponse response = deploymentApiRequest.GetResponse();
                if (((HttpWebResponse)response).StatusCode == HttpStatusCode.OK)
                {
                    responseStream = response.GetResponseStream();
                    using (StreamReader streamReader = new StreamReader(responseStream))
                    {
                        string body = streamReader.ReadToEnd();

                        if (string.IsNullOrWhiteSpace(body))
                        {
                            this.logger.LogDeploymentInfoRetrievalFailure(websiteName, ((HttpWebResponse)response).StatusCode);
                        }
                        else
                        {
                            deploymentInfo = JsonConvert.DeserializeObject<DeploymentInfo>(body);
                        }
                    }
                }
                else
                {
                    this.logger.LogDeploymentInfoRetrievalFailure(websiteName, ((HttpWebResponse)response).StatusCode);
                }
            }
            catch (Exception ex)
            {
                this.telemetryClient.TrackDeploymentInfoRetrievalException(websiteName, ex);
            }
            finally
            {
                responseStream?.Dispose();
            }

            return deploymentInfo;
        }

        /// <summary>
        /// Get managed resource status
        /// </summary>
        /// <param name="managedResourceGroupId">Managed resource group Id</param>
        /// <param name="deploymentData">Deployment data</param>
        /// <param name="functionApp">Function app information</param>
        /// <returns>Managed resources' status</returns>
        private async Task<ManagedResourcesStatus> GetManagedResourcesStatus(string managedResourceGroupId, Deployment deploymentData, JObject functionApp = null)
        {
            ResourceGroup resourceGroupData = await this.GetResourceGroupResources(managedResourceGroupId);

            if (resourceGroupData == null
                || resourceGroupData.Resources == null
                || resourceGroupData.Resources.Count == 0)
            {
                return new ManagedResourcesStatus()
                {
                    AppService = ManagedResourceStatus.Error.ToString(),
                    AppServiceStagingSlot = ManagedResourceStatus.Error.ToString(),
                    FunctionApp = ManagedResourceStatus.Error.ToString(),
                    ProductionDatabase = ManagedResourceStatus.Error.ToString(),
                    StagingDatabase = ManagedResourceStatus.Error.ToString(),
                    KeyVault = ManagedResourceStatus.Error.ToString(),
                    ApplicationInsights = ManagedResourceStatus.Error.ToString(),
                    CDNProfile = ManagedResourceStatus.Error.ToString(),
                    CDNEndpoint = ManagedResourceStatus.Error.ToString(),
                    MediaServices = ManagedResourceStatus.Error.ToString(),
                    StreamingEndpoint = ManagedResourceStatus.Error.ToString(),
                    StorageAccount = ManagedResourceStatus.Error.ToString(),
                    FrontDoor = ManagedResourceStatus.Error.ToString()
                };
            }

            ValueTuple<ManagedResourceStatus, ManagedResourceStatus, ManagedResourceStatus> sqlStatus = this.GetSQLStatus(deploymentData.SQLServerName, deploymentData.ProductionDatabaseName, deploymentData.StagingDatabaseName, resourceGroupData);
            ValueTuple<ManagedResourceStatus, ManagedResourceStatus> cdnStatus = this.GetCDNStatus(deploymentData.CDNProfileName, resourceGroupData);
            ValueTuple<ManagedResourceStatus, ManagedResourceStatus> mediaStatus = this.GetMediaAccountStatus(deploymentData.MediaServicesName, resourceGroupData);

            return new ManagedResourcesStatus()
            {
                AppService = (await this.GetWebAppResourceStatus(managedResourceGroupId, deploymentData.WebsiteName, resourceGroupData)).ToString(),
                AppServiceStagingSlot = this.GetStagingWebAppResourceStatus(deploymentData.WebsiteName, resourceGroupData).ToString(),
                FunctionApp = (await this.GetFunctionAppResourceStatus(managedResourceGroupId, deploymentData.FunctionAppName, resourceGroupData, functionApp)).ToString(),
                SQLServer = sqlStatus.Item1.ToString(),
                ProductionDatabase = sqlStatus.Item2.ToString(),
                StagingDatabase = sqlStatus.Item3.ToString(),
                KeyVault = this.GetKeyVaultStatus(deploymentData.KeyVaultName, resourceGroupData).ToString(),
                ApplicationInsights = this.GetApplicationInsightsStatus(deploymentData.ApplicationInsightsName, resourceGroupData).ToString(),
                CDNProfile = cdnStatus.Item1.ToString(),
                CDNEndpoint = cdnStatus.Item2.ToString(),
                MediaServices = mediaStatus.Item1.ToString(),
                StreamingEndpoint = mediaStatus.Item2.ToString(),
                StorageAccount = this.GetStorageAccountStatus(deploymentData.StorageAccountName, resourceGroupData).ToString(),
                FrontDoor = this.GetFrontDoorStatus(deploymentData.WebsiteName, resourceGroupData).ToString()
            };
        }

        /// <summary>
        /// Get Managed resource group status
        /// </summary>
        /// <param name="managedResourcesStatus">Managed resources' status</param>
        /// <returns>Managed resource group status</returns>
        private ManagedResourceStatus GetManagedResourceGroupStatus(ManagedResourcesStatus managedResourcesStatus)
        {
            if (managedResourcesStatus == null)
            {
                return ManagedResourceStatus.Error;
            }

            if (string.IsNullOrWhiteSpace(managedResourcesStatus.AppService) || !managedResourcesStatus.AppService.Equals(ManagedResourceStatus.OK.ToString())
                || string.IsNullOrWhiteSpace(managedResourcesStatus.AppServiceStagingSlot) || !managedResourcesStatus.AppServiceStagingSlot.Equals(ManagedResourceStatus.OK.ToString())
                || string.IsNullOrWhiteSpace(managedResourcesStatus.FunctionApp) || !managedResourcesStatus.FunctionApp.Equals(ManagedResourceStatus.OK.ToString())
                || string.IsNullOrWhiteSpace(managedResourcesStatus.SQLServer) || !managedResourcesStatus.SQLServer.Equals(ManagedResourceStatus.OK.ToString())
                || string.IsNullOrWhiteSpace(managedResourcesStatus.ProductionDatabase) || !managedResourcesStatus.ProductionDatabase.Equals(ManagedResourceStatus.OK.ToString())
                || string.IsNullOrWhiteSpace(managedResourcesStatus.StagingDatabase) || !managedResourcesStatus.StagingDatabase.Equals(ManagedResourceStatus.OK.ToString())
                || string.IsNullOrWhiteSpace(managedResourcesStatus.KeyVault) || !managedResourcesStatus.KeyVault.Equals(ManagedResourceStatus.OK.ToString())
                || string.IsNullOrWhiteSpace(managedResourcesStatus.ApplicationInsights) || !managedResourcesStatus.ApplicationInsights.Equals(ManagedResourceStatus.OK.ToString())
                || string.IsNullOrWhiteSpace(managedResourcesStatus.CDNProfile) || !managedResourcesStatus.CDNProfile.Equals(ManagedResourceStatus.OK.ToString())
                || string.IsNullOrWhiteSpace(managedResourcesStatus.MediaServices) || !managedResourcesStatus.MediaServices.Equals(ManagedResourceStatus.OK.ToString())
                || string.IsNullOrWhiteSpace(managedResourcesStatus.StreamingEndpoint) || !managedResourcesStatus.StreamingEndpoint.Equals(ManagedResourceStatus.OK.ToString())
                || string.IsNullOrWhiteSpace(managedResourcesStatus.StorageAccount) || !managedResourcesStatus.StorageAccount.Equals(ManagedResourceStatus.OK.ToString()))
            {
                return ManagedResourceStatus.Error;
            }

            return ManagedResourceStatus.OK;
        }

        /// <summary>
        /// Check if resource exists in the resource group
        /// </summary>
        /// <param name="resourceGroupData">Resource group data</param>
        /// <param name="resourceName">Resource name</param>
        /// <param name="resourceType">Resource type</param>
        /// <returns>Resource in a resource group</returns>
        private ResourceGroupResource GetResourceGroupResource(ResourceGroup resourceGroupData, string resourceName, string resourceType)
        {
            string resourceMappedType = ResourceTypeHelper.ResourceType.GetValueOrDefault(resourceType);
            if (string.IsNullOrWhiteSpace(resourceMappedType))
            {
                return null;
            }

            return resourceGroupData.Resources.FirstOrDefault(r => r.Type.Equals(resourceMappedType, StringComparison.InvariantCultureIgnoreCase)
                        && r.Name.Equals(resourceName, StringComparison.InvariantCultureIgnoreCase));
        }

        /// <summary>
        /// Get web app resource status
        /// </summary>
        /// <param name="managedResourceGroupId">Managed Resource Group Id</param>
        /// <param name="webAppName">Web application name</param>
        /// <param name="resourceGroupData">Resource group data</param>
        /// <returns>Resource status for the web app</returns>
        private async Task<ManagedResourceStatus> GetWebAppResourceStatus(string managedResourceGroupId, string webAppName, ResourceGroup resourceGroupData)
        {
            if (string.IsNullOrWhiteSpace(managedResourceGroupId) || string.IsNullOrWhiteSpace(webAppName))
            {
                return ManagedResourceStatus.Error;
            }

            ResourceGroupResource resource = this.GetResourceGroupResource(resourceGroupData, webAppName, nameof(ManagedResourcesStatus.AppService));
            if (resource == null || !resource.Kind.Equals(ResourceTypeHelper.ResourceKind.GetValueOrDefault(nameof(ManagedResourcesStatus.AppService)), StringComparison.InvariantCultureIgnoreCase))
            {
                return ManagedResourceStatus.Error;
            }

            JObject appServiceInformation = await this.GetWebAppInformation(managedResourceGroupId, webAppName);
            return this.GetWebAppRunningStatus(appServiceInformation);
        }

        /// <summary>
        /// Get staging web app resource status
        /// </summary>
        /// <param name="webAppName">Web App name</param>
        /// <param name="resourceGroupData">Resource group data</param>
        /// <returns>Staging web app status</returns>
        private ManagedResourceStatus GetStagingWebAppResourceStatus(string webAppName, ResourceGroup resourceGroupData)
        {
            if (string.IsNullOrWhiteSpace(webAppName))
            {
                return ManagedResourceStatus.Error;
            }

            ResourceGroupResource resource = this.GetResourceGroupResource(resourceGroupData, string.Format(CultureInfo.InvariantCulture, Constants.StagingSlotName, webAppName), nameof(ManagedResourcesStatus.AppServiceStagingSlot));
            if (resource == null || !resource.Kind.Equals(ResourceTypeHelper.ResourceKind.GetValueOrDefault(nameof(ManagedResourcesStatus.AppService)), StringComparison.InvariantCultureIgnoreCase))
            {
                return ManagedResourceStatus.Error;
            }

            return ManagedResourceStatus.OK;
        }

        /// <summary>
        /// Get function app resource status
        /// </summary>
        /// <param name="managedResourceGroupId">Managed resource group Id</param>
        /// <param name="functionAppName">Function app name</param>
        /// <param name="resourceGroupData">Resource group data</param>
        /// <param name="functionAppInformation">Function app information</param>
        /// <returns>Status for the function app</returns>
        private async Task<ManagedResourceStatus> GetFunctionAppResourceStatus(string managedResourceGroupId, string functionAppName, ResourceGroup resourceGroupData, JObject functionAppInformation = null)
        {
            if (string.IsNullOrWhiteSpace(managedResourceGroupId) || string.IsNullOrWhiteSpace(functionAppName))
            {
                return ManagedResourceStatus.Error;
            }

            ResourceGroupResource resource = this.GetResourceGroupResource(resourceGroupData, functionAppName, nameof(ManagedResourcesStatus.FunctionApp));
            if (resource == null || !resource.Kind.Equals(ResourceTypeHelper.ResourceKind.GetValueOrDefault(nameof(ManagedResourcesStatus.FunctionApp)), StringComparison.InvariantCultureIgnoreCase))
            {
                return ManagedResourceStatus.Error;
            }
            
            if (functionAppInformation == null)
            {
                functionAppInformation = await this.GetWebAppInformation(managedResourceGroupId, functionAppName);
            }

            return this.GetWebAppRunningStatus(functionAppInformation);
        }

        /// <summary>
        /// Get SQL status
        /// </summary>
        /// <param name="sqlServerName">SQL Server name</param>
        /// <param name="productionDatabaseName">Production Database name</param>
        /// <param name="stagingDatabaseName">Staging Database name</param>
        /// <param name="resourceGroupData">Resource group data</param>
        /// <returns>SQL status</returns>
        private ValueTuple<ManagedResourceStatus, ManagedResourceStatus, ManagedResourceStatus> GetSQLStatus(string sqlServerName, string productionDatabaseName, string stagingDatabaseName, ResourceGroup resourceGroupData)
        {
            if (string.IsNullOrWhiteSpace(sqlServerName) || string.IsNullOrWhiteSpace(productionDatabaseName) || string.IsNullOrWhiteSpace(stagingDatabaseName))
            {
                return ValueTuple.Create<ManagedResourceStatus, ManagedResourceStatus, ManagedResourceStatus>(ManagedResourceStatus.Error, ManagedResourceStatus.Error, ManagedResourceStatus.Error);
            }

            if (this.GetResourceGroupResource(resourceGroupData, sqlServerName, nameof(ManagedResourcesStatus.SQLServer)) != null)
            {
                ManagedResourceStatus productionDatabaseStatus;
                ManagedResourceStatus stagingDatabaseStatus;

                // Validate if production database exists in the SQL server
                string resourceMappedType = ResourceTypeHelper.ResourceType.GetValueOrDefault(nameof(ManagedResourcesStatus.ProductionDatabase));
                if (resourceGroupData.Resources.Any(r => r.Type.Equals(resourceMappedType, StringComparison.InvariantCultureIgnoreCase)
                        && r.Name.Equals(string.Format(CultureInfo.InvariantCulture, Constants.DatabaseName, sqlServerName, productionDatabaseName), StringComparison.InvariantCultureIgnoreCase)))
                {
                    productionDatabaseStatus = ManagedResourceStatus.OK;
                }
                else
                {
                    productionDatabaseStatus = ManagedResourceStatus.Error;
                }

                // Validate if staging database exists in the SQL server
                if (resourceGroupData.Resources.Any(r => r.Type.Equals(resourceMappedType, StringComparison.InvariantCultureIgnoreCase)
                        && r.Name.Equals(string.Format(CultureInfo.InvariantCulture, Constants.DatabaseName, sqlServerName, stagingDatabaseName), StringComparison.InvariantCultureIgnoreCase)))
                {
                    stagingDatabaseStatus = ManagedResourceStatus.OK;
                }
                else
                {
                    stagingDatabaseStatus = ManagedResourceStatus.Error;
                }

                return ValueTuple.Create<ManagedResourceStatus, ManagedResourceStatus, ManagedResourceStatus>(ManagedResourceStatus.OK, productionDatabaseStatus, stagingDatabaseStatus);
            }
            else
            {
                return ValueTuple.Create<ManagedResourceStatus, ManagedResourceStatus, ManagedResourceStatus>(ManagedResourceStatus.Error, ManagedResourceStatus.Error, ManagedResourceStatus.Error);
            }
        }

        /// <summary>
        /// Get key vault status
        /// </summary>
        /// <param name="keyVaultName">Key vault name</param>
        /// <param name="resourceGroupData">Resource group data</param>
        /// <returns>Resource status</returns>
        private ManagedResourceStatus GetKeyVaultStatus(string keyVaultName, ResourceGroup resourceGroupData)
        {
            if (string.IsNullOrWhiteSpace(keyVaultName))
            {
                return ManagedResourceStatus.Error;
            }

            ResourceGroupResource resource = this.GetResourceGroupResource(resourceGroupData, keyVaultName, nameof(ManagedResourcesStatus.KeyVault));
            if (resource == null)
            {
                return ManagedResourceStatus.Error;
            }

            return ManagedResourceStatus.OK;
        }

        /// <summary>
        /// Get Application insights status
        /// </summary>
        /// <param name="applicationInsightsName">Application insights name</param>
        /// <param name="resourceGroupData">Resource group data</param>
        /// <returns>Resource status</returns>
        private ManagedResourceStatus GetApplicationInsightsStatus(string applicationInsightsName, ResourceGroup resourceGroupData)
        {
            if (string.IsNullOrWhiteSpace(applicationInsightsName))
            {
                return ManagedResourceStatus.Error;
            }

            ResourceGroupResource resource = this.GetResourceGroupResource(resourceGroupData, applicationInsightsName, nameof(ManagedResourcesStatus.ApplicationInsights));
            if (resource == null)
            {
                return ManagedResourceStatus.Error;
            }

            return ManagedResourceStatus.OK;
        }

        /// <summary>
        /// Get CDN status
        /// </summary>
        /// <param name="cdnProfileName">CDN profile name</param>
        /// <param name="resourceGroupData">Resource group data</param>
        /// <returns>Resource status</returns>
        private ValueTuple<ManagedResourceStatus, ManagedResourceStatus> GetCDNStatus(string cdnProfileName, ResourceGroup resourceGroupData)
        {
            if (string.IsNullOrWhiteSpace(cdnProfileName))
            {
                return ValueTuple.Create<ManagedResourceStatus, ManagedResourceStatus>(ManagedResourceStatus.Error, ManagedResourceStatus.Error);
            }

            if (this.GetResourceGroupResource(resourceGroupData, cdnProfileName, nameof(ManagedResourcesStatus.CDNProfile)) != null)
            {
                // Validate if an endpoint exists in this CDN profile
                string resourceMappedType = ResourceTypeHelper.ResourceType.GetValueOrDefault(nameof(ManagedResourcesStatus.CDNEndpoint));
                if (resourceGroupData.Resources.Any(r => r.Type.Equals(resourceMappedType, StringComparison.InvariantCultureIgnoreCase) 
                        && r.Name.StartsWith(string.Format(CultureInfo.InvariantCulture, Constants.ResourcePrefix, cdnProfileName), StringComparison.InvariantCultureIgnoreCase)))
                {
                    return ValueTuple.Create<ManagedResourceStatus, ManagedResourceStatus>(ManagedResourceStatus.OK, ManagedResourceStatus.OK);
                }
                else
                {
                    return ValueTuple.Create<ManagedResourceStatus, ManagedResourceStatus>(ManagedResourceStatus.OK, ManagedResourceStatus.Error);
                }
            }

            if (this.GetResourceGroupResource(resourceGroupData, Constants.DefaultCDNName, nameof(ManagedResourcesStatus.CDNProfile)) != null)
            {
                // Validate if an endpoint exists in this CDN profile
                string resourceMappedType = ResourceTypeHelper.ResourceType.GetValueOrDefault(nameof(ManagedResourcesStatus.CDNEndpoint));
                if (resourceGroupData.Resources.Any(r => r.Type.Equals(resourceMappedType, StringComparison.InvariantCultureIgnoreCase)
                        && r.Name.StartsWith(string.Format(CultureInfo.InvariantCulture, Constants.ResourcePrefix, Constants.DefaultCDNName), StringComparison.InvariantCultureIgnoreCase)))
                {
                    return ValueTuple.Create<ManagedResourceStatus, ManagedResourceStatus>(ManagedResourceStatus.OK, ManagedResourceStatus.OK);
                }
                else
                {
                    return ValueTuple.Create<ManagedResourceStatus, ManagedResourceStatus>(ManagedResourceStatus.OK, ManagedResourceStatus.Error);
                }
            }

            return ValueTuple.Create<ManagedResourceStatus, ManagedResourceStatus>(ManagedResourceStatus.Error, ManagedResourceStatus.Error);
        }

        /// <summary>
        /// Get Media account status
        /// </summary>
        /// <param name="mediaServicesAccountName">Media Services account name</param>
        /// <param name="resourceGroupData">Resource group data</param>
        /// <returns>Media account status</returns>
        private ValueTuple<ManagedResourceStatus, ManagedResourceStatus> GetMediaAccountStatus(string mediaServicesAccountName, ResourceGroup resourceGroupData)
        {
            if (string.IsNullOrWhiteSpace(mediaServicesAccountName))
            {
                return ValueTuple.Create<ManagedResourceStatus, ManagedResourceStatus>(ManagedResourceStatus.Error, ManagedResourceStatus.Error);
            }

            if (this.GetResourceGroupResource(resourceGroupData, mediaServicesAccountName, nameof(ManagedResourcesStatus.MediaServices)) != null)
            {
                // Validate if a streaming endpoint exists in this account
                string resourceMappedType = ResourceTypeHelper.ResourceType.GetValueOrDefault(nameof(ManagedResourcesStatus.StreamingEndpoint));
                if (resourceGroupData.Resources.Any(r => r.Type.Equals(resourceMappedType, StringComparison.InvariantCultureIgnoreCase)
                        && r.Name.StartsWith(string.Format(CultureInfo.InvariantCulture, Constants.ResourcePrefix, mediaServicesAccountName), StringComparison.InvariantCultureIgnoreCase)))
                {
                    return ValueTuple.Create<ManagedResourceStatus, ManagedResourceStatus>(ManagedResourceStatus.OK, ManagedResourceStatus.OK);
                }
                else
                {
                    return ValueTuple.Create<ManagedResourceStatus, ManagedResourceStatus>(ManagedResourceStatus.OK, ManagedResourceStatus.Error);
                }
            }

            return ValueTuple.Create<ManagedResourceStatus, ManagedResourceStatus>(ManagedResourceStatus.Error, ManagedResourceStatus.Error);
        }

        /// <summary>
        /// Get storage account status
        /// </summary>
        /// <param name="storageAccountName">Storage account name</param>
        /// <param name="resourceGroupData">Resource group data</param>
        /// <returns>Resource status</returns>
        private ManagedResourceStatus GetStorageAccountStatus(string storageAccountName, ResourceGroup resourceGroupData)
        {
            if (string.IsNullOrWhiteSpace(storageAccountName))
            {
                return ManagedResourceStatus.Error;
            }

            ResourceGroupResource resource = this.GetResourceGroupResource(resourceGroupData, storageAccountName, nameof(ManagedResourcesStatus.StorageAccount));
            if (resource == null)
            {
                return ManagedResourceStatus.Error;
            }

            return ManagedResourceStatus.OK;
        }

        /// <summary>
        /// Get front door status
        /// </summary>
        /// <param name="frontDoorName">Front door resource name</param>
        /// <param name="resourceGroupData">Resource group data</param>
        /// <returns>Resource status</returns>
        private ManagedResourceStatus GetFrontDoorStatus(string frontDoorName, ResourceGroup resourceGroupData)
        {
            if (string.IsNullOrWhiteSpace(frontDoorName))
            {
                return ManagedResourceStatus.Error;
            }

            ResourceGroupResource resource = this.GetResourceGroupResource(resourceGroupData, frontDoorName, nameof(ManagedResourcesStatus.FrontDoor));
            if (resource == null)
            {
                return ManagedResourceStatus.Error;
            }

            return ManagedResourceStatus.OK;
        }

        /// <summary>
        /// Get web app running status
        /// </summary>
        /// <param name="appServiceInformation">App service information</param>
        /// <returns>Web app running status</returns>
        private ManagedResourceStatus GetWebAppRunningStatus(JObject appServiceInformation)
        {
            if (appServiceInformation != null &&
                !string.IsNullOrWhiteSpace((string)appServiceInformation["properties"]["state"]) &&
                ((string)appServiceInformation["properties"]["state"]).Equals(Constants.AppServiceRunningState))
            {
                return ManagedResourceStatus.OK;
            }

            return ManagedResourceStatus.Error;
        }

        /// <summary>
        /// Get resources in a resource group
        /// </summary>
        /// <param name="managedResourceGroupId">Managed resource group Id</param>
        /// <returns>Resource group information</returns>
        private async Task<ResourceGroup> GetResourceGroupResources(string managedResourceGroupId)
        {
            Stream responseStream = null;
            try
            {
                string msiToken = await TokenHelper.GetMSIToken(ResourceType.ManagementEndpoint);

                if (string.IsNullOrWhiteSpace(msiToken))
                {
                    this.logger.LogInvalidMSIToken();
                    return null;
                }

                WebRequest managedApplicationRequest = WebRequest.Create(string.Format(CultureInfo.InvariantCulture, Constants.ResourceGroupResourcesEndpoint, managedResourceGroupId));
                managedApplicationRequest.Method = "GET";
                managedApplicationRequest.Headers.Add(RequestValidationConstants.AuthorizationHeaderName, string.Format(CultureInfo.InvariantCulture, RequestValidationConstants.AuthorizationTokenHeaderValue, msiToken));

                WebResponse response = await managedApplicationRequest.GetResponseAsync();
                if (((HttpWebResponse)response).StatusCode == HttpStatusCode.OK)
                {
                    responseStream = response.GetResponseStream();
                    using (StreamReader streamReader = new StreamReader(responseStream))
                    {
                        string body = streamReader.ReadToEnd();
                        return JsonConvert.DeserializeObject<ResourceGroup>(body);
                    }
                }
                else
                {
                    this.logger.LogInvalidResourceGroupDataResponse(managedResourceGroupId, ((HttpWebResponse)response).StatusCode);
                }
            }
            catch (Exception ex)
            {
                this.telemetryClient.TrackInvalidManagedResourceGroupException(managedResourceGroupId, ex);
            }
            finally
            {
                responseStream?.Dispose();
            }

            return null;
        }

        /// <summary>
        /// Get managed application parameter or empty string
        /// </summary>
        /// <param name="parameters">Managed application parameters</param>
        /// <param name="property">Property value to find</param>
        /// <returns>Parameter value</returns>
        private string GetManagedApplicationParameterOrEmpty(JObject parameters, string property)
        {
            if (parameters.ContainsKey(property))
            {
                return (string)parameters[property]["value"];
            }

            return string.Empty;
        }

        /// <summary>
        /// Get Custom domain if available for the provided deployment 
        /// </summary>
        /// <param name="managedResourceGroupId">The managed resource group id</param>
        /// <param name="websiteName">The website name</param>
        /// <returns>The custom domain name if present</returns>
        private async Task<string> GetCustomDomainInfo(string managedResourceGroupId, string websiteName)
        {
            JObject frontDoorProps = await this.GetFrontDoorInformation(managedResourceGroupId, websiteName);
            if (frontDoorProps != null)
            {
                var frontDoorEndpoints = frontDoorProps["properties"]["frontendEndpoints"];
                var customDomainEndpoint = frontDoorEndpoints.FirstOrDefault(x => !x["properties"]["hostName"].ToString().EndsWith(".azurefd.net"));
                if (customDomainEndpoint != null)
                {
                    return customDomainEndpoint["properties"]["hostName"].ToString();
                }
            }

            JObject webAppProps = await this.GetWebAppInformation(managedResourceGroupId, websiteName);
            if (webAppProps != null)
            {
                var webAppEndpoints = webAppProps["properties"]["enabledHostNames"];
                var customDomainEndpoint = webAppEndpoints.FirstOrDefault(x => !x.ToString().EndsWith(".azurewebsites.net"));
                if (customDomainEndpoint != null)
                {
                    return customDomainEndpoint.ToString();
                }
            }

            return "NA";
        }

        /// <summary>
        /// Gets the application settings.
        /// </summary>
        /// <param name="subscriptionId">The subscription identifier.</param>
        /// <param name="managedResourceGroupName">Name of the managed resource group.</param>
        /// <param name="websiteName">Name of the website.</param>
        /// <returns>The application settings</returns>
        private async Task<JObject> GetApplicationSettings(string subscriptionId, string managedResourceGroupName, string websiteName)
        {
            Stream responseStream = null;
            try
            {
                string msiToken = await TokenHelper.GetMSIToken(ResourceType.ManagementEndpoint);

                if (string.IsNullOrWhiteSpace(msiToken))
                {
                    this.logger.LogInvalidMSIToken();
                    return null;
                }

                string applicationSettingsEndpoint = string.Format(CultureInfo.InvariantCulture, Constants.ApplicationSettingsEndpoint, subscriptionId, managedResourceGroupName, websiteName);
                WebRequest applicationSettingsRequest = WebRequest.Create(applicationSettingsEndpoint);
                applicationSettingsRequest.Method = "POST";
                applicationSettingsRequest.Headers.Add(RequestValidationConstants.AuthorizationHeaderName, string.Format(CultureInfo.InvariantCulture, RequestValidationConstants.AuthorizationTokenHeaderValue, msiToken));

                WebResponse response = await applicationSettingsRequest.GetResponseAsync();
                if (((HttpWebResponse)response).StatusCode == HttpStatusCode.OK)
                {
                    responseStream = response.GetResponseStream();
                    using (StreamReader streamReader = new StreamReader(responseStream))
                    {
                        string body = streamReader.ReadToEnd();
                        return JObject.Parse(body);
                    }
                }
                else
                {
                    this.logger.LogInvalidApplicationSettingsResponse(managedResourceGroupName, websiteName, ((HttpWebResponse)response).StatusCode);
                }
            }
            catch (Exception ex)
            {
                this.telemetryClient.TrackInvalidApplicationSettingsException(managedResourceGroupName, websiteName, ex);
            }
            finally
            {
                responseStream?.Dispose();
            }

            return null;
        }

        /// <summary>
        /// Determines whether [is teams deployment] [the specified application settings].
        /// </summary>
        /// <param name="applicationSettings">The application settings.</param>
        /// <returns>
        ///   <c>true</c> if [is teams deployment] [the specified application settings]; otherwise, <c>false</c>.
        /// </returns>
        private bool? IsTeamsDeployment(JObject applicationSettings)
        {
            try
            {
                if (applicationSettings == null)
                {
                    return null;
                }

                return Constants.TeamsDeployment.Equals((string)applicationSettings[Constants.Properties][Constants.DeploymentType]);
            }
            catch (Exception)
            {
                return null;
            }
        }

        /// <summary>
        /// Get the migrated managed application id
        /// </summary>
        /// <param name="managedApplicationId">The application id</param>
        /// <returns>
        ///  The migrated application id
        /// </returns>
        private string GetManagedApplicationId(string managedApplicationId)
        {
            return managedApplicationId.Replace(ManagementIdUpperCase, ManagementIdLowerCase);
        }

        #endregion
    }
}
