// ***********************************************************************
// <copyright file="BulkUpdateDeployments.cs" company="Microsoft Corporation">
//     Copyright (c) . All rights reserved.
// </copyright>
// <summary></summary>
// ***********************************************************************

namespace Management.Functions
{
    using System;
    using System.Threading.Tasks;
    using Management.Deployment;
    using Management.Logging;
    using Management.MessageProcessing.Contracts;
    using Management.MessageProcessing.Implementations;
    using Management.Models.Deployment;
    using Microsoft.ApplicationInsights;
    using Microsoft.ApplicationInsights.Extensibility;
    using Microsoft.Azure.WebJobs;
    using Microsoft.Extensions.Logging;
    using Microsoft.WindowsAzure.Storage.Queue;
    using Microsoft.WindowsAzure.Storage.Table;

    /// <summary>
    /// Class BulkUpdateDeployments
    /// </summary>
    public static class BulkUpdateDeployments
    {
        /// <summary>
        /// Gets or sets the Telemetry Client
        /// </summary>
        private static TelemetryClient telemetryClient;

        /// <summary>
        /// Bulk update deployments
        /// </summary>
        /// <param name="bulkDeploymentUpdateQueueMessage">Bulk deployment update queue message</param>
        /// <param name="invalidBulkDeploymentsToUpdateQueue">Invalid bulk deployments to update queue name</param>
        /// <param name="deploymentsToUpdateQueue">Deployments to update queue</param>
        /// <param name="deploymentInformationTable">Deployment information table</param>
        /// <param name="logger">Logger instance</param>
        /// <returns>A <see cref="Task"/> representing the asynchronous operation.</returns>
        [FunctionName("BulkUpdateDeployments")]
        public static async Task RunAsync(
            [QueueTrigger(Constants.BulkDeploymentsToUpdateQueueName)] string bulkDeploymentUpdateQueueMessage,
            [Queue(Constants.InvalidBulkUpdateDeploymentsQueueName)] ICollector<string> invalidBulkDeploymentsToUpdateQueue,
            [Queue(Constants.DeploymentsToUpdateQueueName)] CloudQueue deploymentsToUpdateQueue,
            [Table(Constants.DeploymentInformationTableName)] CloudTable deploymentInformationTable,
            ILogger logger)
        {
            telemetryClient = new TelemetryClient(new TelemetryConfiguration(Environment.GetEnvironmentVariable(Constants.ApplicationInsightsSettingName)));

            if (string.IsNullOrWhiteSpace(bulkDeploymentUpdateQueueMessage))
            {
                invalidBulkDeploymentsToUpdateQueue.Add(bulkDeploymentUpdateQueueMessage);
                logger.LogInvalidBulkUpdateDeploymentData(bulkDeploymentUpdateQueueMessage);
                return;
            }

            //// [ToDo] Move to dependency injection
            IDeploymentManager deploymentManager = new DeploymentManager(logger, telemetryClient, deploymentInformationTable, deploymentsToUpdateQueue);
            BulkUpdateStatus bulkUpdateDeploymentsStartedStatus = await deploymentManager.BulkUpdateDeployments(bulkDeploymentUpdateQueueMessage);

            if (bulkUpdateDeploymentsStartedStatus.Status.Equals(Status.Failure))
            {
                logger.LogInvalidBulkUpdateDeploymentData(bulkDeploymentUpdateQueueMessage);

                if (string.IsNullOrWhiteSpace(bulkUpdateDeploymentsStartedStatus.CustomMessage))
                {
                    invalidBulkDeploymentsToUpdateQueue.Add(bulkDeploymentUpdateQueueMessage);
                }
                else
                {
                    invalidBulkDeploymentsToUpdateQueue.Add(bulkUpdateDeploymentsStartedStatus.CustomMessage);
                }

                return;
            }
        }
    }
}
