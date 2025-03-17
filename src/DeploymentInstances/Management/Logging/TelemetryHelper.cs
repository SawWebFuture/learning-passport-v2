// ***********************************************************************
// <copyright file="TelemetryHelper.cs" company="Microsoft Corporation">
//     Copyright (c) . All rights reserved.
// </copyright>
// <summary></summary>
// ***********************************************************************

namespace Management.Logging
{
    using System;
    using System.Collections.Generic;
    using Management.Error;
    using Management.Models.Deployment;
    using Management.Models.Notifications;
    using Management.Notifications;
    using Microsoft.ApplicationInsights;
    using Microsoft.WindowsAzure.Storage.Table;
    using Newtonsoft.Json;

    /// <summary>
    /// Class TelemetryHelper
    /// </summary>
    public static class TelemetryHelper
    {
        /// <summary>
        /// Log Invalid Queue Message exception
        /// </summary>
        /// <param name="telemetryClient">Telemetry Client</param>
        /// <param name="queueName">Queue name</param>
        /// <param name="queueMessage">Queue message</param>
        /// <param name="ex">Exception object</param>
        public static void TrackInvalidQueueMessageException(this TelemetryClient telemetryClient, string queueName, string queueMessage, Exception ex)
        {
            Dictionary<string, string> properties = new Dictionary<string, string>()
            {
                { Constants.ErrorTypeKey, ErrorResources.InvalidQueueMessage },
                { Constants.DataKey, queueMessage },
                { Constants.QueueNameKey, queueName }
            };

            telemetryClient.TrackException(ex, properties);
        }

        /// <summary>
        /// Track deployment event
        /// </summary>
        /// <param name="telemetryClient">Telemetry client</param>
        /// <param name="websiteName">Website name</param>
        /// <param name="success">Boolean value defining whether the deployment step succeeded</param>
        /// <param name="deploymentId">Deployment Id</param>
        /// <param name="entity">Entity type</param>
        /// <param name="error">Error details</param>
        public static void TrackDeploymentEvent(this TelemetryClient telemetryClient, string websiteName, bool success, string deploymentId, string entity, string error = null)
        {
            Dictionary<string, string> properties = new Dictionary<string, string>()
            {
                { Constants.IdKey, deploymentId },
                { Constants.WebsiteNameKey, websiteName },
                { Constants.StatusKey, success ? Constants.SuccessStatus : Constants.FailureStatus },
                { Constants.EntityKey, entity },
                { Constants.ErrorKey, error ?? string.Empty }
            };

            telemetryClient.TrackEvent(Constants.DeploymentEventName, properties);
        }

        /// <summary>
        /// Track invalid managed application parameters exception
        /// </summary>
        /// <param name="telemetryClient">Telemetry client instance</param>
        /// <param name="applicationId">Application Id</param>
        /// <param name="scenario">Error scenario</param>
        /// <param name="ex">Exception occurred</param>
        public static void TrackInvalidManagedApplicationParametersException(this TelemetryClient telemetryClient, string applicationId, Scenario scenario, Exception ex)
        {
            Dictionary<string, string> properties = new Dictionary<string, string>()
            {
                { Constants.ErrorTypeKey, ErrorResources.InvalidManagedApplicationParameters },
                { Constants.ScenarioKey, scenario.ToString() },
                { Constants.ManagedApplicationIdKey, applicationId }
            };

            telemetryClient.TrackException(ex, properties);
        }

        /// <summary>
        /// Track invalid function exception
        /// </summary>
        /// <param name="telemetryClient">Telemetry client</param>
        /// <param name="resourceGroupId">Resource group Id</param>
        /// <param name="functionName">Function name</param>
        /// <param name="ex">Exception occurred</param>
        public static void TrackInvalidFunctionParametersException(this TelemetryClient telemetryClient, string resourceGroupId, string functionName, Exception ex)
        {
            Dictionary<string, string> properties = new Dictionary<string, string>()
            {
                { Constants.ErrorTypeKey, ErrorResources.InvalidFunctionParameters },
                { Constants.ResourceGroupIdKey, resourceGroupId },
                { Constants.FunctionNameKey, functionName }
            };

            telemetryClient.TrackException(ex, properties);
        }

        /// <summary>
        /// Track invalid front door request exception
        /// </summary>
        /// <param name="telemetryClient">Telemetry client</param>
        /// <param name="resourceGroupId">Resource group Id</param>
        /// <param name="frontDoorName">Front door name</param>
        /// <param name="ex">Exception occurred</param>
        public static void TrackInvalidFrontDoorParametersException(this TelemetryClient telemetryClient, string resourceGroupId, string frontDoorName, Exception ex)
        {
            Dictionary<string, string> properties = new Dictionary<string, string>()
            {
                { Constants.ErrorTypeKey, ErrorResources.InvalidFrontDoorResponse },
                { Constants.ResourceGroupIdKey, resourceGroupId },
                { Constants.FrontDoorNameKey, frontDoorName }
            };

            telemetryClient.TrackException(ex, properties);
        }

        /// <summary>
        /// Track invalid application settings exception
        /// </summary>
        /// <param name="telemetryClient">Telemetry client</param>
        /// <param name="managedResourceGroupName">managed resource group name</param>
        /// <param name="websiteName">website name</param>
        /// <param name="ex">Exception occurred</param>
        public static void TrackInvalidApplicationSettingsException(this TelemetryClient telemetryClient, string managedResourceGroupName, string websiteName, Exception ex)
        {
            Dictionary<string, string> properties = new Dictionary<string, string>()
            {
                { Constants.ErrorTypeKey, ErrorResources.InvalidApplicationSettingsResponse },
                { Constants.ManagedResourceGroupNameKey, managedResourceGroupName },
                { Constants.WebsiteNameKey, websiteName }
            };

            telemetryClient.TrackException(ex, properties);
        }

        /// <summary>
        /// Track Get all Deployment Information Error.
        /// </summary>
        /// <param name="telemetryClient">Telemetry client</param>
        /// <param name="ex">Exception occurred</param>
        public static void TrackGetAllDeploymentInformationError(this TelemetryClient telemetryClient, Exception ex)
        {
            Dictionary<string, string> properties = new Dictionary<string, string>()
            {
                { Constants.ErrorTypeKey, ErrorResources.NotAbleToFetchDeploymentsInformation }
            };

            telemetryClient.TrackException(ex, properties);
        }

        /// <summary>
        /// Track Deployment Key Creation Error.
        /// </summary>
        /// <param name="telemetryClient">Telemetry client</param>
        /// <param name="ex">Exception occurred</param>
        public static void TrackDeploymentKeyCreationError(this TelemetryClient telemetryClient, Exception ex)
        {
            Dictionary<string, string> properties = new Dictionary<string, string>()
            {
                { Constants.ErrorTypeKey, ErrorResources.ErrorWhileDeploymentKeyCreation }
            };

            telemetryClient.TrackException(ex, properties);
        }

        /// <summary>
        /// Track Get all Deployment Information Error.
        /// </summary>
        /// <param name="telemetryClient">Telemetry client</param>
        /// <param name="applicationResourceId">Application Resource Id</param>
        /// <param name="ex">Exception occurred</param>
        public static void TrackDeleteDeploymentError(this TelemetryClient telemetryClient, string applicationResourceId, Exception ex)
        {
            Dictionary<string, string> properties = new Dictionary<string, string>()
            {
                { Constants.ErrorTypeKey, ErrorResources.NotAbleToDeleteDeploymentInformation },
                { Constants.ManagedApplicationIdKey, applicationResourceId }
            };

            telemetryClient.TrackException(ex, properties);
        }

        /// <summary>
        /// Track deployment notification event
        /// </summary>
        /// <param name="telemetryClient">Telemetry client</param>
        /// <param name="applicationId">Application Id</param>
        /// <param name="provisioningState">Provisioning state</param>
        /// <param name="error">Notification error</param>
        public static void TrackDeploymentNotificationEvent(this TelemetryClient telemetryClient, string applicationId, TemplateProvisioningState provisioningState, NotificationError error = null)
        {
            Dictionary<string, string> properties = new Dictionary<string, string>()
            {
                { Constants.ManagedApplicationIdKey, applicationId },
                { Constants.TemplateProvisiongStatusKey, provisioningState.ToString() },
                { Constants.TemplateProvisioningError, error != null ? JsonConvert.SerializeObject(error) : string.Empty }
            };

            telemetryClient.TrackEvent(Constants.DeploymentEventName, properties);
        }

        /// <summary>
        /// Track send mail exception
        /// </summary>
        /// <param name="telemetryClient">Telemetry client</param>
        /// <param name="ex">Exception occurred</param>
        public static void TrackSendEmailException(this TelemetryClient telemetryClient, Exception ex)
        {
            Dictionary<string, string> properties = new Dictionary<string, string>()
            {
                { Constants.ErrorTypeKey, ErrorResources.InvalidMail }
            };

            telemetryClient.TrackException(ex, properties);
        }

        /// <summary>
        /// Track invalid table data exception
        /// </summary>
        /// <param name="telemetryClient">Telemetry client</param>
        /// <param name="websiteName">Website name</param>
        /// <param name="ex">Exception occurred</param>
        public static void TrackCopyTableDataException(this TelemetryClient telemetryClient, string websiteName, Exception ex)
        {
            Dictionary<string, string> properties = new Dictionary<string, string>()
            {
                { Constants.ErrorTypeKey, ErrorResources.InvalidTableData },
                { Constants.WebsiteNameKey, websiteName }
            };

            telemetryClient.TrackException(ex, properties);
        }

        /// <summary>
        /// Track invalid storage connection connection string exception
        /// </summary>
        /// <param name="telemetryClient">Telemetry client</param>
        /// <param name="ex">Exception occurred</param>
        public static void TrackInvalidStorageConnectionStringException(this TelemetryClient telemetryClient, Exception ex)
        {
            Dictionary<string, string> properties = new Dictionary<string, string>()
            {
                { Constants.ErrorTypeKey, ErrorResources.InvalidStorageConnectionString }
            };

            telemetryClient.TrackException(ex, properties);
        }

        /// <summary>
        /// Track invalid storage connection connection string exception
        /// </summary>
        /// <param name="telemetryClient">Telemetry client</param>
        /// <param name="tableName">Table name</param>
        /// <param name="tableEntity">Table Entity</param>
        /// <param name="ex">Exception occurred</param>
        public static void TrackInsertTableEntryException(this TelemetryClient telemetryClient, string tableName, TableEntity tableEntity, Exception ex)
        {
            Dictionary<string, string> properties = new Dictionary<string, string>()
            {
                { Constants.ErrorTypeKey, ErrorResources.InvalidTableData },
                { Constants.TableNameKey, string.IsNullOrWhiteSpace(tableName) ? string.Empty : tableName },
                { Constants.TableEntityKey, tableEntity == null ? string.Empty : JsonConvert.SerializeObject(tableEntity) }
            };

            telemetryClient.TrackException(ex, properties);
        }

        /// <summary>
        /// Track invalid function keys parameters exception
        /// </summary>
        /// <param name="telemetryClient">Telemetry client</param>
        /// <param name="subscriptionId">Subscription Id</param>
        /// <param name="managedResourceGroupName">Managed resource group name</param>
        /// <param name="functionName">Function name</param>
        /// <param name="ex">Exception occurred</param>
        public static void TrackInvalidFunctionKeysParametersException(this TelemetryClient telemetryClient, string subscriptionId, string managedResourceGroupName, string functionName, Exception ex)
        {
            Dictionary<string, string> properties = new Dictionary<string, string>()
            {
                { Constants.ErrorTypeKey, ErrorResources.InvalidFunctionKeysParameters },
                { Constants.SubscriptionIdKey, string.IsNullOrWhiteSpace(subscriptionId) ? string.Empty : subscriptionId },
                { Constants.ManagedResourceGroupNameKey, string.IsNullOrWhiteSpace(managedResourceGroupName) ? string.Empty : managedResourceGroupName },
                { Constants.FunctionNameKey, string.IsNullOrWhiteSpace(functionName) ? string.Empty : functionName },
            };

            telemetryClient.TrackException(ex, properties);
        }

        /// <summary>
        /// Track deployment update exception
        /// </summary>
        /// <param name="telemetryClient">Telemetry client</param>
        /// <param name="deploymentUpdateQueueMessage">Deployment name</param>
        /// <param name="ex">Exception occurred</param>
        public static void TrackDeploymentUpdateException(this TelemetryClient telemetryClient, string deploymentUpdateQueueMessage, Exception ex)
        {
            Dictionary<string, string> properties = new Dictionary<string, string>()
            {
                { Constants.ErrorTypeKey, ErrorResources.DeploymentUpdateException },
                { Constants.DeploymentUpdateQueueMessageKey, string.IsNullOrWhiteSpace(deploymentUpdateQueueMessage) ? string.Empty : deploymentUpdateQueueMessage }
            };

            telemetryClient.TrackException(ex, properties);
        }

        /// <summary>
        /// Track invalid storage connection string exception for Delete Entity.
        /// </summary>
        /// <param name="telemetryClient">Telemetry client</param>
        /// <param name="tableName">Table name</param>
        /// <param name="tableEntity">Table Entity</param>
        /// <param name="ex">Exception occurred</param>
        public static void TrackDeleteTableEntryException(this TelemetryClient telemetryClient, string tableName, TableEntity tableEntity, Exception ex)
        {
            Dictionary<string, string> properties = new Dictionary<string, string>()
            {
                { Constants.ErrorTypeKey, ErrorResources.DeleteTableEntry },
                { Constants.TableNameKey, string.IsNullOrWhiteSpace(tableName) ? string.Empty : tableName },
                { Constants.TableEntityKey, tableEntity == null ? string.Empty : JsonConvert.SerializeObject(tableEntity) }
            };

            telemetryClient.TrackException(ex, properties);
        }

        /// <summary>
        /// Track bulk update deployments exception
        /// </summary>
        /// <param name="telemetryClient">Telemetry client</param>
        /// <param name="bulkUpdateDeploymentsQueueMessage">Bulk update deployments message</param>
        /// <param name="ex">Exception occurred</param>
        public static void TrackBulkUpdateDeploymentsException(this TelemetryClient telemetryClient, string bulkUpdateDeploymentsQueueMessage, Exception ex)
        {
            Dictionary<string, string> properties = new Dictionary<string, string>()
            {
                { Constants.ErrorTypeKey, ErrorResources.BulkUpdateDeploymentsException },
                { Constants.BulkUpdateDeploymentsQueueMessageKey, string.IsNullOrWhiteSpace(bulkUpdateDeploymentsQueueMessage) ? string.Empty : bulkUpdateDeploymentsQueueMessage }
            };

            telemetryClient.TrackException(ex, properties);
        }

        /// <summary>
        /// Track deployment update start event
        /// </summary>
        /// <param name="telemetryClient">Telemetry client</param>
        /// <param name="deploymentName">Deployment name</param>
        /// <param name="deploymentId">Deployment ID</param>
        public static void TrackDeploymentUpdateStartEvent(this TelemetryClient telemetryClient, string deploymentName, string deploymentId)
        {
            Dictionary<string, string> properties = new Dictionary<string, string>()
            {
                { Constants.DeploymentNameKey, deploymentName },
                { Constants.DeploymentIdKey, deploymentId }
            };

            telemetryClient.TrackEvent(Constants.DeploymentUpdateStartEventName, properties);
        }

        /// <summary>
        /// Track function trigger exception
        /// </summary>
        /// <param name="telemetryClient">Telemetry client</param>
        /// <param name="functionName">Function name</param>
        /// <param name="ex">Exception occurred</param>
        public static void TrackFunctionTriggerException(this TelemetryClient telemetryClient, string functionName, Exception ex)
        {
            Dictionary<string, string> properties = new Dictionary<string, string>()
            {
                { Constants.ErrorTypeKey, ErrorResources.DeploymentUpdateException },
                { Constants.FunctionNameKey, functionName }
            };

            telemetryClient.TrackException(ex, properties);
        }

        /// <summary>
        /// Track invalid deployment region exception
        /// </summary>
        /// <param name="telemetryClient">Telemetry client</param>
        /// <param name="region">Deployment resource group location</param>
        /// <param name="ex">Exception occurred</param>
        public static void TrackInvalidDeploymentRegionException(this TelemetryClient telemetryClient, string region, Exception ex)
        {
            Dictionary<string, string> properties = new Dictionary<string, string>()
            {
                { Constants.ErrorTypeKey, ErrorResources.InvalidDeploymentResourceGroupLocation },
                { Constants.ResourceGroupLocationKey, string.IsNullOrWhiteSpace(region) ? string.Empty : region }
            };

            telemetryClient.TrackException(ex, properties);
        }

        /// <summary>
        /// Track invalid package URL exception
        /// </summary>
        /// <param name="telemetryClient">Telemetry client instance</param>
        /// <param name="packageUrl">Package URL</param>
        /// <param name="ex">Exception occurred</param>
        public static void TrackInvalidPackageURLException(this TelemetryClient telemetryClient, string packageUrl, Exception ex)
        {
            Dictionary<string, string> properties = new Dictionary<string, string>()
            {
                { Constants.ErrorTypeKey, ErrorResources.InvalidPackageURL },
                { Constants.PackageURLKey, string.IsNullOrWhiteSpace(packageUrl) ? string.Empty : packageUrl }
            };

            telemetryClient.TrackException(ex, properties);
        }

        /// <summary>
        /// Track Invalid Sync Deployment Subscriptions exception
        /// </summary>
        /// <param name="telemetryClient">Telemetry client instance</param>
        /// <param name="ex">Exception occurred</param>
        public static void TrackInvalidSyncDeploymentSubscriptionsException(this TelemetryClient telemetryClient, Exception ex)
        {
            Dictionary<string, string> properties = new Dictionary<string, string>()
            {
                { Constants.ErrorTypeKey, ErrorResources.InvalidSyncDeploymentSubscriptions }
            };

            telemetryClient.TrackException(ex, properties);
        }

        /// <summary>
        /// Track Invalid Sync Deployment Subscription exception
        /// </summary>
        /// <param name="telemetryClient">Telemetry client instance</param>
        /// <param name="subscriptionId">Subscription Id</param>
        /// <param name="ex">Exception occurred</param>
        public static void TrackInvalidSyncDeploymentSubscriptionException(this TelemetryClient telemetryClient, string subscriptionId, Exception ex)
        {
            Dictionary<string, string> properties = new Dictionary<string, string>()
            {
                { Constants.ErrorTypeKey, ErrorResources.InvalidSyncDeploymentSubscription },
                { Constants.SubscriptionIdKey, string.IsNullOrWhiteSpace(subscriptionId) ? string.Empty : subscriptionId }
            };

            telemetryClient.TrackException(ex, properties);
        }

        /// <summary>
        /// Track invalid Sync application data exception
        /// </summary>
        /// <param name="telemetryClient">Telemetry client instance</param>
        /// <param name="managedApplicationId">Managed application Id</param>
        /// <param name="ex">Exception occurred</param>
        public static void TrackInvalidSyncApplicationDataException(this TelemetryClient telemetryClient, string managedApplicationId, Exception ex)
        {
            Dictionary<string, string> properties = new Dictionary<string, string>()
            {
                { Constants.ErrorTypeKey, ErrorResources.InvalidSyncDeploymentApplication },
                { Constants.ManagedApplicationIdKey, string.IsNullOrWhiteSpace(managedApplicationId) ? string.Empty : managedApplicationId }
            };

            telemetryClient.TrackException(ex, properties);
        }

        /// <summary>
        /// Track deployment priority fetch exception
        /// </summary>
        /// <param name="telemetryClient">Telemetry client instance</param>
        /// <param name="managedApplicationId">Managed application Id</param>
        /// <param name="ex">Exception occurred</param>
        public static void TrackDeploymentPriorityFetchException(this TelemetryClient telemetryClient, string managedApplicationId, Exception ex)
        {
            Dictionary<string, string> properties = new Dictionary<string, string>()
            {
                { Constants.ErrorTypeKey, ErrorResources.DeploymentPriorityFetchException },
                { Constants.ManagedApplicationIdKey, string.IsNullOrWhiteSpace(managedApplicationId) ? string.Empty : managedApplicationId }
            };

            telemetryClient.TrackException(ex, properties);
        }

        /// <summary>
        /// Track invalid table fetch exception
        /// </summary>
        /// <param name="telemetryClient">Telemetry client instance</param>
        /// <param name="tableName">Table name</param>
        /// <param name="partitionKey">Partition key</param>
        /// <param name="rowKey">Row key</param>
        /// <param name="ex">Exception occurred</param>
        public static void TrackInvalidTableFetchParameters(this TelemetryClient telemetryClient, string tableName, string partitionKey, string rowKey, Exception ex)
        {
            Dictionary<string, string> properties = new Dictionary<string, string>()
            {
                { Constants.ErrorTypeKey, ErrorResources.InvalidTableFetchParameters },
                { Constants.TableNameKey, string.IsNullOrWhiteSpace(tableName) ? string.Empty : tableName },
                { Constants.PartitionKey, string.IsNullOrWhiteSpace(partitionKey) ? string.Empty : partitionKey },
                { Constants.RowKey, string.IsNullOrWhiteSpace(rowKey) ? string.Empty : rowKey },
            };

            telemetryClient.TrackException(ex, properties);
        }

        /// <summary>
        /// Track health status fetch exception
        /// </summary>
        /// <param name="telemetryClient">Telemetry client instance</param>
        /// <param name="websiteName">Website name</param>
        /// <param name="ex">Exception occurred</param>
        public static void TrackHealthStatusRetrievalException(this TelemetryClient telemetryClient, string websiteName, Exception ex)
        {
            Dictionary<string, string> properties = new Dictionary<string, string>()
            {
                { Constants.ErrorTypeKey, ErrorResources.ErrorInHealthStatusRetrieval },
                { Constants.WebsiteNameKey,  websiteName }
            };

            telemetryClient.TrackException(ex, properties);
        }

        /// <summary>
        /// Track deployment Information fetch exception
        /// </summary>
        /// <param name="telemetryClient">Telemetry client instance</param>
        /// <param name="websiteName">Website name</param>
        /// <param name="ex">Exception occurred</param>
        public static void TrackDeploymentInfoRetrievalException(this TelemetryClient telemetryClient, string websiteName, Exception ex)
        {
            Dictionary<string, string> properties = new Dictionary<string, string>()
            {
                { Constants.ErrorTypeKey, ErrorResources.ErrorInDeploymentInfoRetrieval },
                { Constants.WebsiteNameKey,  websiteName }
            };

            telemetryClient.TrackException(ex, properties);
        }

        /// <summary>
        /// Track health status insertion exception
        /// </summary>
        /// <param name="telemetryClient">Telemetry client instance</param>
        /// <param name="websiteName">Website name</param>
        /// <param name="ex">Exception occurred</param>
        public static void TrackHealthStatusInsertionException(this TelemetryClient telemetryClient, string websiteName, Exception ex)
        {
            Dictionary<string, string> properties = new Dictionary<string, string>()
            {
                { Constants.ErrorTypeKey, ErrorResources.ErrorInHealthRecordInsertion },
                { Constants.WebsiteNameKey,  websiteName }
            };

            telemetryClient.TrackException(ex, properties);
        }

        /// <summary>
        /// Track invalid managed resource group Id
        /// </summary>
        /// <param name="telemetryClient">Telemetry client instance</param>
        /// <param name="managedResourceGroupId">Managed Resource Group Id</param>
        /// <param name="ex">Exception occurred</param>
        public static void TrackInvalidManagedResourceGroupException(this TelemetryClient telemetryClient, string managedResourceGroupId, Exception ex)
        {
            Dictionary<string, string> properties = new Dictionary<string, string>()
            {
                { Constants.ErrorTypeKey, ErrorResources.InvalidResourceGroupDataResponse },
                { Constants.ManagedResourceGroupNameKey, managedResourceGroupId }
            };

            telemetryClient.TrackException(ex, properties);
        }
    }
}
