// ***********************************************************************
// <copyright file="DeploymentManager.cs" company="Microsoft Corporation">
//     Copyright (c) . All rights reserved.
// </copyright>
// <summary></summary>
// ***********************************************************************

namespace Management.MessageProcessing.Implementations
{
    using System;
    using System.Collections;
    using System.Collections.Generic;
    using System.Globalization;
    using System.IO;
    using System.Linq;
    using System.Net;
    using System.Text;
    using System.Threading.Tasks;
    using Management.Deployment;
    using Management.Helpers;
    using Management.Logging;
    using Management.ManagedApplication;
    using Management.MessageProcessing.Contracts;
    using Management.Models.Deployment;
    using Management.Models.Functions;
    using Management.Models.ManagedApplication;
    using Management.MSI;
    using Management.Notifications;
    using Management.RequestValidation;
    using Microsoft.ApplicationInsights;
    using Microsoft.ApplicationInsights.DataContracts;
    using Microsoft.Azure.WebJobs;
    using Microsoft.Extensions.Logging;
    using Microsoft.WindowsAzure.Storage.Queue;
    using Microsoft.WindowsAzure.Storage.Table;
    using Newtonsoft.Json;

    /// <summary>
    /// Class DeploymentManager
    /// </summary>
    public class DeploymentManager : IDeploymentManager
    {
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

        /// <summary>
        /// Gets or sets the deployment information storage table
        /// </summary>
        private CloudQueue deploymentsToUpdateQueue;

        #region Public methods

        /// <summary>
        /// Initializes a new instance of the <see cref="DeploymentManager" /> class
        /// </summary>
        /// <param name="loggerInstance">Logger instance</param>
        /// <param name="telemetryClientInstance">Telemetry client instance</param>
        /// <param name="deploymentInformationTable">Deployment information table</param>
        /// <param name="deploymentsToUpdateQueue">Deployments to update queue</param>
        public DeploymentManager(
            ILogger loggerInstance, 
            TelemetryClient telemetryClientInstance, 
            CloudTable deploymentInformationTable,
            CloudQueue deploymentsToUpdateQueue)
        {
            this.logger = loggerInstance;
            this.telemetryClient = telemetryClientInstance;
            this.deploymentInformationTable = deploymentInformationTable;
            this.deploymentsToUpdateQueue = deploymentsToUpdateQueue;
        }

        /// <summary>
        /// Update deployment
        /// </summary>
        /// <param name="deploymentUpdateQueueMessage">Deployment update queue message</param>
        /// <returns>Boolean value defining whether the deployment update was successfully started</returns>
        public async Task<bool> UpdateDeployment(string deploymentUpdateQueueMessage)
        {
            if (string.IsNullOrWhiteSpace(deploymentUpdateQueueMessage))
            {
                this.logger.LogInvalidDeploymentDataForUpdate(deploymentUpdateQueueMessage);
                return false;
            }

            DeploymentUpdateMessage deploymentUpdateMessage;
            try
            {
                deploymentUpdateMessage = JsonConvert.DeserializeObject<DeploymentUpdateMessage>(deploymentUpdateQueueMessage);

                if (string.IsNullOrWhiteSpace(deploymentUpdateMessage.DeploymentName) || string.IsNullOrWhiteSpace(deploymentUpdateMessage.PackageUrl))
                {
                    this.logger.LogInvalidDeploymentDataForUpdate(deploymentUpdateQueueMessage);
                    return false;
                }

                Deployment deploymentInformation = await DeploymentHelper.GetDeploymentBasedOnWebsiteNameAsync(deploymentUpdateMessage.DeploymentName, deploymentInformationTable);

                if (deploymentInformation == null)
                {
                    this.logger.LogDeploymentInformationMissingError(deploymentUpdateMessage.DeploymentName);
                    return false;
                }

                if (string.IsNullOrWhiteSpace(deploymentInformation.SubscriptionId) ||
                    string.IsNullOrWhiteSpace(deploymentInformation.ManagedResourceGroupName) ||
                    string.IsNullOrWhiteSpace(deploymentInformation.FunctionAppName))
                {
                    this.logger.LogDeploymentInformationMissingError(deploymentUpdateMessage.DeploymentName);
                    return false;
                }

                //// Generating a deployment Id for each deployment update run for easier tracking
                string deploymentId = Guid.NewGuid().ToString();

                bool triggerStatus = await this.TriggerDeploymentUpdateAzureFunction(deploymentInformation.SubscriptionId, deploymentInformation.ManagedResourceGroupName, deploymentInformation.FunctionAppName, deploymentId, deploymentUpdateMessage.PackageUrl);
                if (triggerStatus)
                {
                    this.telemetryClient.TrackDeploymentUpdateStartEvent(deploymentUpdateMessage.DeploymentName, deploymentId);
                }

                return triggerStatus;
            }
            catch (Exception ex)
            {
                this.telemetryClient.TrackDeploymentUpdateException(deploymentUpdateQueueMessage, ex);
                return false;
            }
        }

        /// <summary>
        /// Bulk Update deployments
        /// </summary>
        /// <param name="bulkDeploymentUpdateMessage">Bulk deployment update message</param>
        /// <returns>Status defining whether the bulk deployment update was successfully triggered</returns>
        public async Task<BulkUpdateStatus> BulkUpdateDeployments(string bulkDeploymentUpdateMessage)
        {
            if (string.IsNullOrWhiteSpace(bulkDeploymentUpdateMessage))
            {
                this.logger.LogInvalidBulkUpdateDeploymentData(bulkDeploymentUpdateMessage);
                return this.GetBulkUpdateStatus(bulkDeploymentUpdateMessage, Status.Failure);
            }

            BulkUpdateDeploymentsMessage bulkUpdateDeploymentsSelector;
            try
            {
                bulkUpdateDeploymentsSelector = JsonConvert.DeserializeObject<BulkUpdateDeploymentsMessage>(bulkDeploymentUpdateMessage);

                bool invalidStartTime = 
                    !bulkUpdateDeploymentsSelector.StartTimeType.HasValue
                    || (bulkUpdateDeploymentsSelector.StartTimeType == BulkUpdateStartTime.Custom
                    && (!bulkUpdateDeploymentsSelector.StartTime.HasValue 
                    || DateTime.UtcNow.AddDays(Constants.MaxAllowedUpdateDelayInDays) < bulkUpdateDeploymentsSelector.StartTime));

                if (!bulkUpdateDeploymentsSelector.SelectorType.HasValue 
                    || invalidStartTime 
                    || !this.CheckValidPackageUrl(bulkUpdateDeploymentsSelector.PackageUrl))
                {
                    return this.GetBulkUpdateStatus(bulkDeploymentUpdateMessage, Status.Failure);
                }

                List<BulkUpdateDeploymentResult> deploymentsToUpdate = null;
                List<string> missingDeployments = new List<string>();
                switch (bulkUpdateDeploymentsSelector.SelectorType)
                {
                    case BulkUpdateSelectorType.Region:
                        if (string.IsNullOrWhiteSpace(bulkUpdateDeploymentsSelector.Region))
                        {
                            return this.GetBulkUpdateStatus(bulkDeploymentUpdateMessage, Status.Failure);
                        }

                        deploymentsToUpdate = await this.GetDeploymentsBasedOnRegionAsync(bulkUpdateDeploymentsSelector.Region);
                        break;

                    case BulkUpdateSelectorType.Identity:
                        if (!bulkUpdateDeploymentsSelector.Identity.HasValue)
                        {
                            return this.GetBulkUpdateStatus(bulkDeploymentUpdateMessage, Status.Failure);
                        }

                        deploymentsToUpdate = await this.GetDeploymentsBasedOnIdentityAsync(bulkUpdateDeploymentsSelector.Identity.Value);
                        break;

                    case BulkUpdateSelectorType.Priority:
                        if (!bulkUpdateDeploymentsSelector.Priority.HasValue)
                        {
                            return this.GetBulkUpdateStatus(bulkDeploymentUpdateMessage, Status.Failure);
                        }

                        deploymentsToUpdate = await this.GetDeploymentsBasedOnPriorityAsync(bulkUpdateDeploymentsSelector.Priority.Value);
                        break;

                    case BulkUpdateSelectorType.None:
                        if (bulkUpdateDeploymentsSelector.DeploymentNames == null || bulkUpdateDeploymentsSelector.DeploymentNames.Count == 0)
                        {
                            return this.GetBulkUpdateStatus(bulkDeploymentUpdateMessage, Status.Failure);
                        }

                        var deploymentsBasedOnName = await this.GetDeploymentsBasedOnDeploymentNamesAsync(bulkUpdateDeploymentsSelector.DeploymentNames);
                        deploymentsToUpdate = deploymentsBasedOnName.Item1;
                        missingDeployments.AddRange(deploymentsBasedOnName.Item2);
                        break;

                    case BulkUpdateSelectorType.All:
                        deploymentsToUpdate = await this.GetAllDeploymentsAsync();
                        break;
                }

                if (deploymentsToUpdate == null || deploymentsToUpdate.Count == 0)
                {
                    return this.GetBulkUpdateStatus(bulkDeploymentUpdateMessage, Status.Failure);
                }
                else
                {
                    List<CloudQueueMessage> storageQueueMessages = new List<CloudQueueMessage>();

                    foreach (BulkUpdateDeploymentResult deployment in deploymentsToUpdate)
                    {
                        DeploymentUpdateMessage deploymentUpdateMessage = new DeploymentUpdateMessage()
                        {
                            DeploymentName = deployment.WebsiteName,
                            PackageUrl = bulkUpdateDeploymentsSelector.PackageUrl
                        };
                        CloudQueueMessage message = new CloudQueueMessage(JsonConvert.SerializeObject(deploymentUpdateMessage));

                        //// If start time is immediate or if the resource group location is not found, update immediately
                        if (bulkUpdateDeploymentsSelector.StartTimeType.Equals(BulkUpdateStartTime.Immediate))
                        {
                            await this.deploymentsToUpdateQueue.AddMessageAsync(message);
                        }
                        else
                        {
                            DateTime deploymentDateTime = this.GetDateTimeBasedOnRegion(deployment.ResourceGroupLocation, bulkUpdateDeploymentsSelector.StartTime.Value);
                            if (DateTime.UtcNow > deploymentDateTime)
                            {
                                //// If the current time is already greater than the planned deployment time, update immediately
                                await this.deploymentsToUpdateQueue.AddMessageAsync(message);
                            }
                            else
                            {
                                //// Add a message with delay where delay is planned time subtract current time
                                await this.deploymentsToUpdateQueue.AddMessageAsync(message, null, deploymentDateTime.Subtract(DateTime.UtcNow), null, null);
                            }
                        }
                    }

                    if (missingDeployments == null || missingDeployments.Count == 0)
                    {
                        return this.GetBulkUpdateStatus(bulkDeploymentUpdateMessage, Status.Success);
                    }
                    else
                    {
                        //// If some deployments could not be found, creating a new custom message with only these deployments
                        bulkUpdateDeploymentsSelector.DeploymentNames = missingDeployments;
                        return this.GetBulkUpdateStatus(bulkDeploymentUpdateMessage, Status.Failure, JsonConvert.SerializeObject(bulkUpdateDeploymentsSelector));
                    }                 
                }
            }
            catch (Exception ex)
            {
                this.telemetryClient.TrackBulkUpdateDeploymentsException(bulkDeploymentUpdateMessage, ex);
                return this.GetBulkUpdateStatus(bulkDeploymentUpdateMessage, Status.Failure);
            }
        }

        /// <summary>
        /// Sync current deployments with storage table deployments
        /// </summary>
        /// <param name="telemetryClient">The Telemetry Client</param>
        /// <param name="deploymentsToSyncQueue">Queue for syncing deployments</param>
        /// <returns>Sync status</returns>
        public async Task<SyncDeploymentStatus> SyncDeployments(TelemetryClient telemetryClient, ICollector<string> deploymentsToSyncQueue)
        {
            List<string> subscriptionIds = new List<string>();

            //// Get all subscriptions
            using (var operation = telemetryClient.StartOperation<DependencyTelemetry>("GET_ACCESSIBLE_SUBSCRIPTIONS"))
            {
                subscriptionIds = await this.GetAccessibleSubscriptionsAsync();
            }

            if (subscriptionIds == null || subscriptionIds.Count == 0)
            {
                return new SyncDeploymentStatus(Status.Failure);
            }

            // Add to queue
            foreach (string subscriptionId in subscriptionIds)
            {
                deploymentsToSyncQueue.Add(subscriptionId);
            }

            return new SyncDeploymentStatus(Status.Success);
        }

        /// <summary>
        /// Sync current deployments with storage table deployments
        /// </summary>
        /// <param name="subscriptionId">The subscription Id for the deplyoments to be synced</param>
        /// <param name="telemetryClient">The Telemetry Client</param>
        /// <returns>Sync status</returns>
        public async Task<SyncDeploymentStatus> SyncDeploymentData(string subscriptionId, TelemetryClient telemetryClient)
        {
            var functionStartTimestamp = DateTime.Now;
            List<string> invalidSyncDeployments = new List<string>();

            //// [ToDo] Move to dependency injection
            IManagedApplicationsManager managedApplicationsManager = new ManagedApplicationsManager(this.logger, this.telemetryClient, this.deploymentInformationTable);

            //// Get Managed applications in each subscription
           
            using (var operation = telemetryClient.StartOperation<DependencyTelemetry>("GET_MANAGED_APPLICATIONS_AND UPSERT"))
            {
                List<ManagedApplication> managedApplications = await this.GetManagedApplicationsInSubscription(subscriptionId);
                if (managedApplications == null || managedApplications.Count == 0)
                {
                    invalidSyncDeployments.Add(JsonConvert.SerializeObject(new SyncDeploymentFailure(SyncDeploymentFailureEntityType.Subscription, subscriptionId)));
                }
                else
                {
                    foreach (ManagedApplication managedApplication in managedApplications)
                    {
                        try
                        {
                            bool status = await managedApplicationsManager.UpsertDeploymentDataToStorageTables(
                                managedApplication,
                                false,
                                null);

                            if (!status)
                            {
                                this.logger.LogInvalidSyncDeploymentApplication(managedApplication.Id);
                                invalidSyncDeployments.Add(JsonConvert.SerializeObject(new SyncDeploymentFailure(SyncDeploymentFailureEntityType.ManagedApplication, managedApplication.Id)));
                            }
                        }
                        catch (Exception ex)
                        {
                            this.telemetryClient.TrackInvalidSyncApplicationDataException(managedApplication.Id, ex);
                            invalidSyncDeployments.Add(JsonConvert.SerializeObject(new SyncDeploymentFailure(SyncDeploymentFailureEntityType.ManagedApplication, managedApplication.Id)));
                        }
                    }
                }
            }
            
            if (invalidSyncDeployments.Count == 0)
            {
                return new SyncDeploymentStatus(Status.Success);
            }
            else
            {
                return new SyncDeploymentStatus(Status.Failure, invalidSyncDeployments);
            }
        }

        /// <summary>
        /// Get all deployments
        /// </summary>
        /// <returns>List of deployments</returns>
        public async Task<List<BulkUpdateDeploymentResult>> GetAllDeploymentsAsync()
        {
            TableQuery<BulkUpdateDeploymentResult> deploymentInformationQuery = new TableQuery<BulkUpdateDeploymentResult>()
                .Where(this.GetValidDeploymentsFilter())
                .Select(new List<string>() { nameof(Deployment.WebsiteName), nameof(Deployment.ResourceGroupLocation) });

            TableQuerySegment<BulkUpdateDeploymentResult> deployments = null;
            if (this.deploymentInformationTable != null)
            {
                deployments = await this.deploymentInformationTable.ExecuteQuerySegmentedAsync<BulkUpdateDeploymentResult>(deploymentInformationQuery, null);
            }
            else
            {
                this.logger.LogDeploymentInfoTableFailure();
            }

            if (deployments == null || deployments.Results == null || deployments.Results.Count < 1)
            {
                return new List<BulkUpdateDeploymentResult>();
            }
            else
            {
                return deployments.Results;
            }
        }

        #endregion

        #region Private methods

        /// <summary>
        /// Trigger update deployment function
        /// </summary>
        /// <param name="subscriptionId">Subscription Id</param>
        /// <param name="managedResourceGroupName">Managed resource group name</param>
        /// <param name="functionName">Function app name</param>
        /// <param name="deploymentId">Deployment ID</param>
        /// <param name="packageUrl">Package URL for the function</param>
        /// <returns>Boolean value defining whether the update was successfully triggered</returns>
        private async Task<bool> TriggerDeploymentUpdateAzureFunction(string subscriptionId, string managedResourceGroupName, string functionName, string deploymentId, string packageUrl)
        {
            //// Fetch master key for triggering Function
            string masterKey = await this.GetFunctionMasterKey(subscriptionId, managedResourceGroupName, functionName);
            if (string.IsNullOrWhiteSpace(masterKey))
            {
                return false;
            }

            //// Trigger a queue triggered update function residing in the managed resource group                   
            return await this.TriggerUpdateFunction(functionName, masterKey, deploymentId, packageUrl);
        }

        /// <summary>
        /// Get function's master key
        /// </summary>
        /// <param name="subscriptionId">Subscription Id</param>
        /// <param name="managedResourceGroupName">Managed resource group name</param>
        /// <param name="functionName">Function name</param>
        /// <returns>Master key</returns>
        private async Task<string> GetFunctionMasterKey(string subscriptionId, string managedResourceGroupName, string functionName)
        {
            Stream responseStream = null;
            try
            {
                string token = await TokenHelper.GetMSIToken(ResourceType.ManagementEndpoint);

                if (string.IsNullOrWhiteSpace(token))
                {
                    this.logger.LogInvalidMSIToken();
                    return null;
                }

                string funtionKeysEndpoint = string.Format(CultureInfo.InvariantCulture, Constants.FunctionKeysEndpoint, subscriptionId, managedResourceGroupName, functionName);
                WebRequest functionsKeysRequest = WebRequest.Create(funtionKeysEndpoint);
                functionsKeysRequest.Method = "POST";
                functionsKeysRequest.Headers.Add(RequestValidationConstants.AuthorizationHeaderName, string.Format(CultureInfo.InvariantCulture, RequestValidationConstants.AuthorizationTokenHeaderValue, token));

                WebResponse response = await functionsKeysRequest.GetResponseAsync();
                if (((HttpWebResponse)response).StatusCode == HttpStatusCode.OK)
                {
                    responseStream = response.GetResponseStream();
                    using (StreamReader streamReader = new StreamReader(responseStream))
                    {
                        string body = streamReader.ReadToEnd();
                        if (string.IsNullOrWhiteSpace(body))
                        {
                            this.logger.LogInvalidFunctionKeysResponse(subscriptionId, managedResourceGroupName, functionName, ((HttpWebResponse)response).StatusCode);
                            return null;
                        }

                        dynamic bodyObject = JsonConvert.DeserializeObject<dynamic>(body, new JsonSerializerSettings { TypeNameHandling = TypeNameHandling.None });
                        return (string)bodyObject.masterKey;
                    }
                }
                else
                {
                    this.logger.LogInvalidFunctionKeysResponse(subscriptionId, managedResourceGroupName, functionName, ((HttpWebResponse)response).StatusCode);
                }
            }
            catch (Exception ex)
            {
                this.telemetryClient.TrackInvalidFunctionKeysParametersException(subscriptionId, managedResourceGroupName, functionName, ex);
            }
            finally
            {
                responseStream?.Dispose();
            }

            return null;
        }

        /// <summary>
        /// Trigger Update Function
        /// </summary>
        /// <param name="functionName">Function name</param>
        /// <param name="masterKey">Master key</param>
        /// <param name="deploymentId">Deployment ID</param>
        /// <param name="packageUrl">Package URL for the function</param>
        /// <returns>Boolean value defining whether the update function was successfully triggered</returns>
        private async Task<bool> TriggerUpdateFunction(string functionName, string masterKey, string deploymentId, string packageUrl)
        {
            try
            {
                string functionKeysEndpoint = string.Format(CultureInfo.InvariantCulture, Constants.DeploymentUpdateFunctionEndpoint, functionName);
                WebRequest functionsKeysRequest = WebRequest.Create(functionKeysEndpoint);
                functionsKeysRequest.Method = "POST";
                functionsKeysRequest.Headers.Add(Constants.FunctionKeyHeader, masterKey);
                functionsKeysRequest.ContentType = "application/json";

                DeploymentUpdateObject deploymentUpdateObject = new DeploymentUpdateObject()
                {
                    ID = deploymentId,
                    PackageUrl = packageUrl
                };

                TriggerObject functionTriggerObject = new TriggerObject()
                {
                    Body = JsonConvert.SerializeObject(deploymentUpdateObject)
                };

                string body = JsonConvert.SerializeObject(functionTriggerObject);
                byte[] postBytes = Encoding.ASCII.GetBytes(body);

                using (Stream postStream = functionsKeysRequest.GetRequestStream())
                {
                    postStream.Write(postBytes, 0, postBytes.Length);
                    postStream.Close();
                }

                WebResponse response = await functionsKeysRequest.GetResponseAsync();
                if (((HttpWebResponse)response).StatusCode == HttpStatusCode.Accepted)
                {
                    return true;
                }
                else
                {
                    this.logger.LogInvalidFunctionTriggerResponse(functionName, ((HttpWebResponse)response).StatusCode);
                    return false;
                }
            }
            catch (Exception ex)
            {
                this.telemetryClient.TrackFunctionTriggerException(functionName, ex);
                return false;
            }
        }

        /// <summary>
        /// Get deployments based on resource group location
        /// </summary>
        /// <param name="region">Resource group location</param>
        /// <returns>List of deployments</returns>
        private async Task<List<BulkUpdateDeploymentResult>> GetDeploymentsBasedOnRegionAsync(string region)
        {
            string regionFilter = TableQuery.GenerateFilterCondition(nameof(Deployment.ResourceGroupLocation), QueryComparisons.Equal, region);
            string validDeploymentFilter = this.GetValidDeploymentsFilter();

            TableQuery<BulkUpdateDeploymentResult> deploymentInformationQuery = new TableQuery<BulkUpdateDeploymentResult>()
                .Where(TableQuery.CombineFilters(regionFilter, TableOperators.And, validDeploymentFilter))
                .Select(new List<string>() { nameof(Deployment.WebsiteName), nameof(Deployment.ResourceGroupLocation) });

            var deployments = await this.deploymentInformationTable.ExecuteQuerySegmentedAsync<BulkUpdateDeploymentResult>(deploymentInformationQuery, null);

            if (deployments == null || deployments.Results == null || deployments.Results.Count < 1)
            {
                return new List<BulkUpdateDeploymentResult>();
            }
            else
            {
                return deployments.Results;
            }
        }

        /// <summary>
        /// Get deployments based on identity type for the deployment
        /// </summary>
        /// <param name="identityType">Identity type of the deployment</param>
        /// <returns>List of deployments</returns>
        private async Task<List<BulkUpdateDeploymentResult>> GetDeploymentsBasedOnIdentityAsync(IdentityType identityType)
        {
            string identityFilter = TableQuery.GenerateFilterCondition(nameof(Deployment.Identity), QueryComparisons.Equal, identityType.ToString());
            string validDeploymentFilter = this.GetValidDeploymentsFilter();

            TableQuery<BulkUpdateDeploymentResult> deploymentInformationQuery = new TableQuery<BulkUpdateDeploymentResult>()
                .Where(TableQuery.CombineFilters(identityFilter, TableOperators.And, validDeploymentFilter))
                .Select(new List<string>() { nameof(Deployment.WebsiteName), nameof(Deployment.ResourceGroupLocation) });

            var deployments = await this.deploymentInformationTable.ExecuteQuerySegmentedAsync<BulkUpdateDeploymentResult>(deploymentInformationQuery, null);

            if (deployments == null || deployments.Results == null || deployments.Results.Count < 1)
            {
                return new List<BulkUpdateDeploymentResult>();
            }
            else
            {
                return deployments.Results;
            }
        }

        /// <summary>
        /// Get deployments based on deployment priority
        /// </summary>
        /// <param name="priority">Deployment priority</param>
        /// <returns>List of deployments</returns>
        private async Task<List<BulkUpdateDeploymentResult>> GetDeploymentsBasedOnPriorityAsync(Priority priority)
        {
            string priorityFilter = TableQuery.GenerateFilterCondition(nameof(Deployment.Priority), QueryComparisons.Equal, priority.ToString());
            string validDeploymentFilter = this.GetValidDeploymentsFilter();

            TableQuery<BulkUpdateDeploymentResult> deploymentInformationQuery = new TableQuery<BulkUpdateDeploymentResult>()
                .Where(TableQuery.CombineFilters(priorityFilter, TableOperators.And, validDeploymentFilter))
                .Select(new List<string>() { nameof(Deployment.WebsiteName), nameof(Deployment.ResourceGroupLocation) });

            var deployments = await this.deploymentInformationTable.ExecuteQuerySegmentedAsync<BulkUpdateDeploymentResult>(deploymentInformationQuery, null);

            if (deployments == null || deployments.Results == null || deployments.Results.Count < 1)
            {
                return new List<BulkUpdateDeploymentResult>();
            }
            else
            {
                return deployments.Results;
            }
        }

        /// <summary>
        /// Get deployments based on deployment names
        /// </summary>
        /// <param name="deployments">Deployment names</param>
        /// <returns>Returns a tuple containing 2 items: data for rows found in the storage table, list of deployments which were not found in the storage table</returns>
        private async Task<ValueTuple<List<BulkUpdateDeploymentResult>, List<string>>> GetDeploymentsBasedOnDeploymentNamesAsync(List<string> deployments)
        {
            string deploymentNameFilter = string.Empty;
            string validDeploymentFilter = this.GetValidDeploymentsFilter();

            List<BulkUpdateDeploymentResult> deploymentsList = new List<BulkUpdateDeploymentResult>();
            List<string> missingDeployments = new List<string>();
            TableQuery<BulkUpdateDeploymentResult> deploymentInformationQuery;
            foreach (string deploymentName in deployments)
            {
                deploymentNameFilter = TableQuery.GenerateFilterCondition(nameof(Deployment.WebsiteName), QueryComparisons.Equal, deploymentName);

                deploymentInformationQuery = new TableQuery<BulkUpdateDeploymentResult>()
                    .Where(TableQuery.CombineFilters(deploymentNameFilter, TableOperators.And, validDeploymentFilter))
                    .Select(new List<string>() { nameof(Deployment.WebsiteName), nameof(Deployment.ResourceGroupLocation) });

                var deploymentsQueryResult = await this.deploymentInformationTable.ExecuteQuerySegmentedAsync<BulkUpdateDeploymentResult>(deploymentInformationQuery, null);

                if (deploymentsQueryResult == null || deploymentsQueryResult.Results == null || deploymentsQueryResult.Results.Count < 1)
                {
                    missingDeployments.Add(deploymentName);
                }
                else if (deploymentsQueryResult.Results.Count > 1)
                {
                    //// If more than one deployments with the same website name, take the latest instance
                    var maxTimestamp = deploymentsQueryResult.Results.Max(d => d.Timestamp);
                    deploymentsList.Add(deploymentsQueryResult.Results.Where(d => d.Timestamp == maxTimestamp).FirstOrDefault());
                }
                else
                {
                    deploymentsList.Add(deploymentsQueryResult.Results[0]);
                }
            }

            return ValueTuple.Create<List<BulkUpdateDeploymentResult>, List<string>>(deploymentsList, missingDeployments);
        }

        /// <summary>
        /// Get DateTime based on Region
        /// </summary>
        /// <param name="region">Resource group location</param>
        /// <param name="deploymentTime">Deployment time at resource group's location</param>
        /// <returns>Deployment time in UTC</returns>
        private DateTime GetDateTimeBasedOnRegion(string region, DateTime deploymentTime)
        {
            if (string.IsNullOrWhiteSpace(region) || !Constants.DeploymentRegionTimeZones.ContainsKey(region))
            {
                return deploymentTime;
            }

            return TimeZoneInfo.ConvertTimeToUtc(deploymentTime, TimeZoneInfo.FindSystemTimeZoneById(Constants.DeploymentRegionTimeZones[region]));
        }

        /// <summary>
        /// Get filter for valid deployments
        /// </summary>
        /// <returns>Filter condition for valid deployments</returns>
        private string GetValidDeploymentsFilter()
        {
            // [ToDo] Currently, we only track template deployment status. When further checks like script status etc
            // are added, they can be added here.
            string successfulDeployments = TableQuery.GenerateFilterCondition(nameof(Deployment.ProvisioningStatus), QueryComparisons.Equal, TemplateProvisioningState.Succeeded.ToString());

            string customDeployments = TableQuery.GenerateFilterCondition(nameof(Deployment.DeploymentType), QueryComparisons.Equal, DeploymentType.Custom.ToString());
            string allResourcesPresent = TableQuery.GenerateFilterCondition(nameof(Deployment.ManagedResourceGroupStatus), QueryComparisons.Equal, ManagedResourceStatus.OK.ToString());
            string activeDeployment = TableQuery.GenerateFilterCondition(nameof(Deployment.DeploymentState), QueryComparisons.Equal, DeploymentState.Active.ToString());

            string successfulOrCustomDeployments = TableQuery.CombineFilters(successfulDeployments, TableOperators.Or, customDeployments);

            return TableQuery.CombineFilters(
                activeDeployment, 
                TableOperators.And,
                TableQuery.CombineFilters(allResourcesPresent, TableOperators.And, successfulOrCustomDeployments));
        }

        /// <summary>
        /// Check if the URL is valid
        /// </summary>
        /// <param name="packageURL">URL to validate</param>
        /// <returns>Boolean value defining whether the URL is valid</returns>
        private bool CheckValidPackageUrl(string packageURL)
        {
            if (string.IsNullOrWhiteSpace(packageURL))
            {
                return false;
            }

            try
            {
                bool validUrl = Uri.TryCreate(packageURL, UriKind.Absolute, out Uri uri);
                if (validUrl && uri.Scheme.Equals(Uri.UriSchemeHttps))
                {
                    return true;
                }
            }
            catch (Exception ex)
            {
                this.telemetryClient.TrackInvalidPackageURLException(packageURL, ex);
            }

            return false;
        }

        /// <summary>
        /// Get Bulk Update Status
        /// </summary>
        /// <param name="bulkDeploymentUpdateMessage">Bulk deployment update message</param>
        /// <param name="status">Update status</param>
        /// <param name="customMessage">Custom message to return</param>
        /// <returns>Bulk update status</returns>
        private BulkUpdateStatus GetBulkUpdateStatus(string bulkDeploymentUpdateMessage, Status status, string customMessage = null)
        {
            if (status.Equals(Status.Failure))
            {
                this.logger.LogInvalidBulkUpdateDeploymentData(bulkDeploymentUpdateMessage);
            }
            
            return new BulkUpdateStatus(status, customMessage);
        }

        /// <summary>
        /// Get list of subscriptions this function app has access to
        /// </summary>
        /// <returns>List of </returns>
        private async Task<List<string>> GetAccessibleSubscriptionsAsync()
        {
            List<string> subscriptions = new List<string>();
            Stream responseStream = null;
            try
            {
                string token = await TokenHelper.GetMSIToken(ResourceType.ManagementEndpoint);

                if (string.IsNullOrWhiteSpace(token))
                {
                    this.logger.LogInvalidMSIToken();
                    return subscriptions;
                }

                WebRequest subscriptionsRequest = WebRequest.Create(Constants.SubscriptionsEndpoint);
                subscriptionsRequest.Method = "GET";
                subscriptionsRequest.Headers.Add(RequestValidationConstants.AuthorizationHeaderName, string.Format(CultureInfo.InvariantCulture, RequestValidationConstants.AuthorizationTokenHeaderValue, token));

                WebResponse response = await subscriptionsRequest.GetResponseAsync();
                if (((HttpWebResponse)response).StatusCode == HttpStatusCode.OK)
                {
                    responseStream = response.GetResponseStream();
                    using (StreamReader streamReader = new StreamReader(responseStream))
                    {
                        string body = streamReader.ReadToEnd();

                        if (string.IsNullOrWhiteSpace(body))
                        {
                            this.logger.LogInvalidSyncDeploymentSubscriptions(((HttpWebResponse)response).StatusCode);
                        }
                        else
                        {
                            DeploymentSubscriptions deploymentSubscriptions = JsonConvert.DeserializeObject<DeploymentSubscriptions>(body);
                            foreach (Subscription subscription in deploymentSubscriptions.Subscriptions)
                            {
                                subscriptions.Add(subscription.Id);
                            }
                        }
                    }
                }
                else
                {
                    this.logger.LogInvalidSyncDeploymentSubscriptions(((HttpWebResponse)response).StatusCode);
                }
            }
            catch (Exception ex)
            {
                this.telemetryClient.TrackInvalidSyncDeploymentSubscriptionsException(ex);
            }
            finally
            {
                responseStream?.Dispose();
            }

            return subscriptions;
        }

        /// <summary>
        /// Get all managed applications in a subscription
        /// </summary>
        /// <param name="subscriptionId">Subscription Id</param>
        /// <returns>List of managed applications</returns>
        private async Task<List<ManagedApplication>> GetManagedApplicationsInSubscription(string subscriptionId)
        {
            List<ManagedApplication> managedApplicationsList = new List<ManagedApplication>();
            Stream responseStream = null;
            try
            {
                string token = await TokenHelper.GetMSIToken(ResourceType.ManagementEndpoint);

                if (string.IsNullOrWhiteSpace(token))
                {
                    this.logger.LogInvalidMSIToken();
                    return managedApplicationsList;
                }

                WebRequest managedApplicationsRequest = WebRequest.Create(string.Format(Constants.ManagedApplicationsInSubscriptionEndpoint, subscriptionId));
                managedApplicationsRequest.Method = "GET";
                managedApplicationsRequest.Headers.Add(RequestValidationConstants.AuthorizationHeaderName, string.Format(CultureInfo.InvariantCulture, RequestValidationConstants.AuthorizationTokenHeaderValue, token));

                WebResponse response = await managedApplicationsRequest.GetResponseAsync();
                if (((HttpWebResponse)response).StatusCode == HttpStatusCode.OK)
                {
                    responseStream = response.GetResponseStream();
                    using (StreamReader streamReader = new StreamReader(responseStream))
                    {
                        string body = streamReader.ReadToEnd();

                        if (string.IsNullOrWhiteSpace(body))
                        {
                            this.logger.LogInvalidSyncDeploymentSubscription(subscriptionId, ((HttpWebResponse)response).StatusCode);
                        }
                        else
                        {
                            ManagedApplications managedApplications = JsonConvert.DeserializeObject<ManagedApplications>(body, new JsonSerializerSettings { TypeNameHandling = TypeNameHandling.None });
                            managedApplicationsList.AddRange(managedApplications.Applications);
                        }

                        return managedApplicationsList;
                    }
                }
                else
                {
                    this.logger.LogInvalidSyncDeploymentSubscription(subscriptionId, ((HttpWebResponse)response).StatusCode);
                }
            }
            catch (Exception ex)
            {
                this.telemetryClient.TrackInvalidSyncDeploymentSubscriptionException(subscriptionId, ex);
            }
            finally
            {
                responseStream?.Dispose();
            }

            return managedApplicationsList;
        }   

        #endregion
    }
}
