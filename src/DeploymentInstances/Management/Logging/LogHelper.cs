// ***********************************************************************
// <copyright file="LogHelper.cs" company="Microsoft Corporation">
//     Copyright (c) . All rights reserved.
// </copyright>
// <summary></summary>
// ***********************************************************************

namespace Management.Logging
{
    using System;
    using System.Collections.Generic;
    using System.Net;
    using Management.Error;
    using Microsoft.Extensions.Logging;
    using Microsoft.WindowsAzure.Storage.Table;
    using Newtonsoft.Json;

    /// <summary>
    /// Class LogHelper
    /// </summary>
    public static class LogHelper
    {
        /// <summary>
        /// Log request error
        /// </summary>
        /// <param name="logger">Logger instance</param>
        /// <param name="entity">Entity type</param>
        /// <param name="data">Input data</param>
        /// <param name="error">Error data</param>
        /// <param name="errorCode">Error code</param>
        public static void LogRequestError(this ILogger logger, string entity, string data, string error, ErrorCode errorCode)
        {
            Dictionary<string, string> parameters = new Dictionary<string, string>()
            {
                { Constants.EntityKey, entity },
                { Constants.DataKey, data },
                { Constants.ErrorCodeKey, errorCode.ToString() }
            };

            logger.LogError(error, parameters);
        }

        /// <summary>
        /// Log Unauthorized MSI token Error.
        /// </summary>
        /// <param name="logger">Logger instance</param>
        /// <param name="websiteName">Website name</param>
        public static void LogUnauthorizedMSITokenError(this ILogger logger, string websiteName)
        {
            Dictionary<string, string> parameters = new Dictionary<string, string>()
            {
                { Constants.ErrorCodeKey, ErrorCode.UnauthorizedRequest.ToString() },
                { Constants.WebsiteNameKey, websiteName }
            };

            logger.LogError(ErrorResources.UnauthorizedRequest, parameters);
        }

        /// <summary>
        /// Log Deployment Information Missing Error
        /// </summary>
        /// <param name="logger">Logger instance</param>
        /// <param name="websiteName">Website name</param>
        public static void LogDeploymentInformationMissingError(this ILogger logger, string websiteName)
        {
            Dictionary<string, string> parameters = new Dictionary<string, string>()
            {
                { Constants.ErrorCodeKey, ErrorCode.DeploymentInformationMissing.ToString() },
                { Constants.WebsiteNameKey, websiteName }
            };

            logger.LogError(ErrorResources.DeploymentInformationMissing, parameters);
        }

        /// <summary>
        /// Log invalid application plan
        /// </summary>
        /// <param name="logger">Logger instance</param>
        /// <param name="data">Message data</param>
        public static void LogInvalidApplicationPlan(this ILogger logger, string data)
        {
            Dictionary<string, string> parameters = new Dictionary<string, string>()
            {
                { Constants.ErrorCodeKey, ErrorCode.InvalidNotificationPlan.ToString() },
                { Constants.DataKey, data }
            };

            logger.LogError(ErrorResources.InvalidNotificationPlan, parameters);
        }

        /// <summary>
        /// Log invalid application plan
        /// </summary>
        /// <param name="logger">Logger instance</param>
        /// <param name="data">Message data</param>
        public static void LogInvalidManagedApplicationId(this ILogger logger, string data)
        {
            Dictionary<string, string> parameters = new Dictionary<string, string>()
            {
                { Constants.ErrorCodeKey, ErrorCode.InvalidManagedApplicationId.ToString() },
                { Constants.DataKey, data }
            };

            logger.LogError(ErrorResources.InvalidManagedApplicationId, parameters);
        }

        /// <summary>
        /// Log invalid function parameters
        /// </summary>
        /// <param name="logger">Logger instance</param>
        /// <param name="applicationResourceId">Managed Application Resource Id</param>
        /// <param name="statusCode">HTTP Status code</param>
        public static void LogInvalidManagedApplicationResponse(this ILogger logger, string applicationResourceId, HttpStatusCode statusCode)
        {
            Dictionary<string, string> parameters = new Dictionary<string, string>()
            {
                { Constants.ErrorCodeKey, ErrorCode.InvalidManagedApplicationResponse.ToString() },
                { Constants.ManagedApplicationIdKey, applicationResourceId },
                { Constants.StatusCodeKey,  statusCode.ToString() }
            };

            logger.LogError(ErrorResources.InvalidManagedApplicationResponse, parameters);
        }

        /// <summary>
        /// Log invalid function parameters
        /// </summary>
        /// <param name="logger">Logger instance</param>
        /// <param name="resourceGroupId">Resource group Id</param>
        /// <param name="functionName">Function name</param>
        /// <param name="statusCode">HTTP Status code</param>
        public static void LogInvalidFunctionResponse(this ILogger logger, string resourceGroupId, string functionName, HttpStatusCode statusCode)
        {
            Dictionary<string, string> parameters = new Dictionary<string, string>()
            {
                { Constants.ErrorCodeKey, ErrorCode.InvalidFunctionResponse.ToString() },
                { Constants.FunctionNameKey, functionName },
                { Constants.ResourceGroupIdKey, resourceGroupId },
                { Constants.StatusCodeKey,  statusCode.ToString() }
            };

            logger.LogError(ErrorResources.InvalidFunctionResponse, parameters);
        }

        /// <summary>
        /// Log invalid Front Door endpoint response
        /// </summary>
        /// <param name="logger">Logger instance</param>
        /// <param name="resourceGroupId">Resource group Id</param>
        /// <param name="frontDoorName">Front door name</param>
        /// <param name="statusCode">HTTP Status code</param>
        public static void LogInvalidFrontDoorResponse(this ILogger logger, string resourceGroupId, string frontDoorName, HttpStatusCode statusCode)
        {
            Dictionary<string, string> parameters = new Dictionary<string, string>()
            {
                { Constants.ErrorCodeKey, ErrorCode.InvalidFrontDoorResponse.ToString() },
                { Constants.FrontDoorNameKey, frontDoorName },
                { Constants.ResourceGroupIdKey, resourceGroupId },
                { Constants.StatusCodeKey,  statusCode.ToString() }
            };

            logger.LogError(ErrorResources.InvalidFrontDoorResponse, parameters);
        }

        /// <summary>
        /// Log invalid application settings
        /// </summary>
        /// <param name="logger">Logger instance</param>
        /// <param name="managedResourceGroupName">managed resource group name</param>
        /// <param name="websiteName">Website name</param>
        /// <param name="statusCode">HTTP Status code</param>
        public static void LogInvalidApplicationSettingsResponse(this ILogger logger, string managedResourceGroupName, string websiteName, HttpStatusCode statusCode)
        {
            Dictionary<string, string> parameters = new Dictionary<string, string>()
            {
                { Constants.ErrorCodeKey, ErrorCode.InvalidApplicationSettingsResponse.ToString() },
                { Constants.WebsiteNameKey, websiteName },
                { Constants.ManagedResourceGroupNameKey, managedResourceGroupName },
                { Constants.StatusCodeKey, statusCode.ToString() }
            };

            logger.LogError(ErrorResources.InvalidApplicationSettingsResponse, parameters);
        }

        /// <summary>
        /// Log invalid function parameters
        /// </summary>
        /// <param name="logger">Logger instance</param>
        /// <param name="applicationId">Managed application Id</param>
        public static void LogInvalidFunctionParameters(this ILogger logger, string applicationId)
        {
            Dictionary<string, string> parameters = new Dictionary<string, string>()
            {
                { Constants.ErrorCodeKey, ErrorCode.InvalidFunctionParameters.ToString() },
                { Constants.ManagedApplicationIdKey, applicationId }
            };

            logger.LogError(ErrorResources.InvalidFunctionParameters, parameters);
        }

        /// <summary>
        /// Log invalid MSI token
        /// </summary>
        /// <param name="logger">Logger instance</param>
        public static void LogInvalidMSIToken(this ILogger logger)
        {
            Dictionary<string, string> parameters = new Dictionary<string, string>()
            {
                { Constants.ErrorCodeKey, ErrorCode.InvalidMSIToken.ToString() }
            };

            logger.LogError(ErrorResources.InvalidMSIToken, parameters);
        }

        /// <summary>
        /// Log invalid Mail response
        /// </summary>
        /// <param name="logger">Logger instance</param>
        /// <param name="statusCode">HTTP Status code</param>
        public static void LogInvalidMailResponse(this ILogger logger, HttpStatusCode statusCode)
        {
            Dictionary<string, string> parameters = new Dictionary<string, string>()
            {
                { Constants.ErrorCodeKey, ErrorCode.InvalidMail.ToString() },
                { Constants.StatusCodeKey, statusCode.ToString() }
            };

            logger.LogError(ErrorResources.InvalidMail, parameters);
        }

        /// <summary>
        /// Log invalid Mail objects
        /// </summary>
        /// <param name="logger">Logger instance</param>
        public static void LogInvalidMailParameters(this ILogger logger)
        {
            Dictionary<string, string> parameters = new Dictionary<string, string>()
            {
                { Constants.ErrorCodeKey, ErrorCode.InvalidMailParameters.ToString() }
            };

            logger.LogError(ErrorResources.InvalidMailParameters, parameters);
        }

        /// <summary>
        /// Log invalid table entry parameters
        /// </summary>
        /// <param name="logger">Logger instance</param>
        /// <param name="tableName">Table name</param>
        /// <param name="tableEntity">Table entity</param>
        public static void LogInvalidTableEntryParameters(this ILogger logger, string tableName, TableEntity tableEntity)
        {
            Dictionary<string, string> parameters = new Dictionary<string, string>()
            {
                { Constants.ErrorCodeKey, ErrorCode.InvalidTableEntryParamaters.ToString() },
                { Constants.TableNameKey, string.IsNullOrWhiteSpace(tableName) ? string.Empty : tableName },
                { Constants.TableEntityKey, tableEntity == null ? string.Empty : JsonConvert.SerializeObject(tableEntity) }
            };

            logger.LogError(ErrorResources.InvalidTableEntryParamaters, parameters);
        }

        /// <summary>
        /// Log null or empty deployment name passed for update
        /// </summary>
        /// <param name="logger">Logger instance</param>
        /// <param name="deploymentUpdateQueueMessage">Deployment update queue message</param>
        public static void LogInvalidDeploymentDataForUpdate(this ILogger logger, string deploymentUpdateQueueMessage)
        {
            Dictionary<string, string> parameters = new Dictionary<string, string>()
            {
                { Constants.ErrorCodeKey, ErrorCode.InvalidDeploymentDataForUpdate.ToString() },
                { Constants.DeploymentUpdateQueueMessageKey, deploymentUpdateQueueMessage }
            };

            logger.LogError(ErrorResources.InvalidDeploymentDataForUpdate, parameters);
        }

        /// <summary>
        /// Log invalid data passed for bulk update of deployments
        /// </summary>
        /// <param name="logger">Logger instance</param>
        /// <param name="bulkDeploymentUpdateQueueMessage">Bulk deployment update queue message</param>
        public static void LogInvalidBulkUpdateDeploymentData(this ILogger logger, string bulkDeploymentUpdateQueueMessage)
        {
            Dictionary<string, string> parameters = new Dictionary<string, string>()
            {
                { Constants.ErrorCodeKey, ErrorCode.InvalidBulkUpdateDeploymentData.ToString() },
                { Constants.BulkUpdateDeploymentsQueueMessageKey, bulkDeploymentUpdateQueueMessage }
            };

            logger.LogError(ErrorResources.InvalidBulkUpdateDeploymentData, parameters);
        }

        /// <summary>
        /// Log invalid function keys response
        /// </summary>
        /// <param name="logger">Logger instance</param>
        /// <param name="subscriptionId">Subscription Id</param>
        /// <param name="managedResourceGroupName">Managed resource group name</param>
        /// <param name="functionName">Function name</param>
        /// <param name="statusCode">Status code</param>
        public static void LogInvalidFunctionKeysResponse(this ILogger logger, string subscriptionId, string managedResourceGroupName, string functionName, HttpStatusCode statusCode)
        {
            Dictionary<string, string> parameters = new Dictionary<string, string>()
            {
                { Constants.ErrorCodeKey, ErrorCode.InvalidFunctionKeysResponse.ToString() },
                { Constants.SubscriptionIdKey, string.IsNullOrWhiteSpace(subscriptionId) ? string.Empty : subscriptionId },
                { Constants.ManagedResourceGroupNameKey, string.IsNullOrWhiteSpace(managedResourceGroupName) ? string.Empty : managedResourceGroupName },
                { Constants.FunctionNameKey, string.IsNullOrWhiteSpace(functionName) ? string.Empty : functionName },
                { Constants.StatusCodeKey,  statusCode.ToString() }
            };

            logger.LogError(ErrorResources.InvalidFunctionKeysResponse, parameters);
        }

        /// <summary>
        /// Log invalid function trigger response
        /// </summary>
        /// <param name="logger">Logger instance</param>
        /// <param name="functionName">Function name</param>
        /// <param name="statusCode">Status code</param>
        public static void LogInvalidFunctionTriggerResponse(this ILogger logger, string functionName, HttpStatusCode statusCode)
        {
            Dictionary<string, string> parameters = new Dictionary<string, string>()
            {
                { Constants.ErrorCodeKey, ErrorCode.InvalidFunctionTriggerResponse.ToString() },
                { Constants.FunctionNameKey, functionName },
                { Constants.StatusCodeKey,  statusCode.ToString() }
            };

            logger.LogError(ErrorResources.InvalidFunctionTriggerResponse, parameters);
        }

        /// <summary>
        /// Log failure on syncing deployment data
        /// </summary>
        /// <param name="logger">Logger instance</param>
        public static void LogDeploymentDataSyncFailure(this ILogger logger)
        {
            Dictionary<string, string> parameters = new Dictionary<string, string>()
            {
                { Constants.ErrorCodeKey, ErrorCode.DeploymentDataSyncFailure.ToString() }
            };

            logger.LogError(ErrorResources.DeploymentDataSyncFailure, parameters);
        }

        /// <summary>
        /// Log subscriptions could not be retrieved while syncing deployment data
        /// </summary>
        /// <param name="logger">Logger instance</param>
        /// <param name="statusCode">Status code</param>
        public static void LogInvalidSyncDeploymentSubscriptions(this ILogger logger, HttpStatusCode statusCode)
        {
            Dictionary<string, string> parameters = new Dictionary<string, string>()
            {
                { Constants.ErrorCodeKey, ErrorCode.InvalidSyncDeploymentSubscriptions.ToString() },
                { Constants.StatusCodeKey, statusCode.ToString() }
            };

            logger.LogError(ErrorResources.InvalidSyncDeploymentSubscriptions, parameters);
        }

        /// <summary>
        /// Log application could not be retrieved in a subscription while syncing deployment data
        /// </summary>
        /// <param name="logger">Logger instance</param>
        /// <param name="subscriptionId">Subscription Id</param>
        /// <param name="statusCode">Status code</param>
        public static void LogInvalidSyncDeploymentSubscription(this ILogger logger, string subscriptionId, HttpStatusCode statusCode)
        {
            Dictionary<string, string> parameters = new Dictionary<string, string>()
            {
                { Constants.ErrorCodeKey, ErrorCode.InvalidSyncDeploymentSubscription.ToString() },
                { Constants.SubscriptionIdKey, string.IsNullOrWhiteSpace(subscriptionId) ? string.Empty : subscriptionId },
                { Constants.StatusCodeKey, statusCode.ToString() }
            };

            logger.LogError(ErrorResources.InvalidSyncDeploymentSubscription, parameters);
        }

        /// <summary>
        /// Log application data could not be synced
        /// </summary>
        /// <param name="logger">Logger instance</param>
        /// <param name="managedApplicationId">Managed application Id</param>
        public static void LogInvalidSyncDeploymentApplication(this ILogger logger, string managedApplicationId)
        {
            Dictionary<string, string> parameters = new Dictionary<string, string>()
            {
                { Constants.ErrorCodeKey, ErrorCode.InvalidSyncDeploymentApplication.ToString() },
                { Constants.ManagedApplicationIdKey, string.IsNullOrWhiteSpace(managedApplicationId) ? string.Empty : managedApplicationId }
            };

            logger.LogError(ErrorResources.InvalidSyncDeploymentApplication, parameters);
        }

        /// <summary>
        /// Log invalid table fetch parameters
        /// </summary>
        /// <param name="logger">Logger instance</param>
        /// <param name="tableName">Table name</param>
        /// <param name="partitionKey">Partition key</param>
        /// <param name="rowKey">Row key</param>
        public static void LogInvalidTableFetchParameters(this ILogger logger, string tableName, string partitionKey, string rowKey)
        {
            Dictionary<string, string> parameters = new Dictionary<string, string>()
            {
                { Constants.ErrorCodeKey, ErrorCode.InvalidTableFetchParameters.ToString() },
                { Constants.TableNameKey, string.IsNullOrWhiteSpace(tableName) ? string.Empty : tableName },
                { Constants.PartitionKey, string.IsNullOrWhiteSpace(partitionKey) ? string.Empty : partitionKey },
                { Constants.RowKey, string.IsNullOrWhiteSpace(rowKey) ? string.Empty : rowKey },
            };

            logger.LogError(ErrorResources.InvalidTableFetchParameters, parameters);
        }

        /// <summary>
        /// Log health status fetch failures
        /// </summary>
        /// <param name="logger">Logger instance</param>
        /// <param name="websiteName">Website name</param>
        /// <param name="statusCode">Status code</param>
        public static void LogHealthStatusRetrievalFailure(this ILogger logger, string websiteName, HttpStatusCode statusCode)
        {
            Dictionary<string, string> parameters = new Dictionary<string, string>()
            {
                { Constants.ErrorTypeKey, ErrorResources.ErrorInHealthStatusRetrieval },
                { Constants.WebsiteNameKey,  websiteName },
                { Constants.StatusCodeKey, statusCode.ToString() }
            };

            logger.LogError(ErrorResources.ErrorInHealthStatusRetrieval, parameters);
        }

        /// <summary>
        /// Log deployment info fetch failures
        /// </summary>
        /// <param name="logger">Logger instance</param>
        /// <param name="websiteName">Website name</param>
        /// <param name="statusCode">Status code</param>
        public static void LogDeploymentInfoRetrievalFailure(this ILogger logger, string websiteName, HttpStatusCode statusCode)
        {
            Dictionary<string, string> parameters = new Dictionary<string, string>()
            {
                { Constants.ErrorTypeKey, ErrorResources.ErrorInDeploymentInfoRetrieval },
                { Constants.WebsiteNameKey,  websiteName },
                { Constants.StatusCodeKey, statusCode.ToString() }
            };

            logger.LogError(ErrorResources.ErrorInDeploymentInfoRetrieval, parameters);
        }

        /// <summary>
        /// Log invalid resource group data
        /// </summary>
        /// <param name="logger">Logger instance</param>
        /// <param name="managedResourceGroupId">Managed Resource Group Id</param>
        /// <param name="statusCode">HTTP Status code</param>
        public static void LogInvalidResourceGroupDataResponse(this ILogger logger, string managedResourceGroupId, HttpStatusCode statusCode)
        {
            Dictionary<string, string> parameters = new Dictionary<string, string>()
            {
                { Constants.ErrorCodeKey, ErrorCode.InvalidResourceGroupDataResponse.ToString() },
                { Constants.ManagedResourceGroupNameKey, managedResourceGroupId },
                { Constants.StatusCodeKey,  statusCode.ToString() }
            };

            logger.LogError(ErrorResources.InvalidResourceGroupDataResponse, parameters);
        }

        /// <summary>
        /// Log deployment info table failure
        /// </summary>
        /// <param name="logger">Logger instance</param>
        public static void LogDeploymentInfoTableFailure(this ILogger logger)
        {
            Dictionary<string, string> parameters = new Dictionary<string, string>()
            {
                { Constants.ErrorCodeKey, ErrorCode.InvalidDeploymentInfoTableConnector.ToString() }
            };

            logger.LogError(ErrorResources.InvalidDeploymentInfoTableConnector, parameters);
        }

        /// <summary>
        /// Scrubs the log by removing new line characters.
        /// </summary>
        /// <param name="log">The log string to be scrubbed.</param>
        /// <returns>The scrubbed log string.</returns>
        public static string ScrubLog(string log)
        {
            if (string.IsNullOrEmpty(log) || string.IsNullOrWhiteSpace(log))
            {
                return string.Empty;
            }

            return log.Replace(Environment.NewLine, string.Empty).Replace("\n", string.Empty).Replace("\r", string.Empty);
        }
    }
}
