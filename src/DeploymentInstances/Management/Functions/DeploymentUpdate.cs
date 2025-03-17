// ***********************************************************************
// <copyright file="DeploymentUpdate.cs" company="Microsoft Corporation">
//     Copyright (c) . All rights reserved.
// </copyright>
// <summary></summary>
// ***********************************************************************

namespace Management.Functions
{
    using System;
    using System.Threading.Tasks;
    using Management.Logging;
    using Management.MessageProcessing.Contracts;
    using Management.MessageProcessing.Implementations;
    using Microsoft.ApplicationInsights;
    using Microsoft.ApplicationInsights.Extensibility;
    using Microsoft.Azure.WebJobs;
    using Microsoft.Extensions.Logging;
    using Microsoft.WindowsAzure.Storage.Table;

    /// <summary>
    /// Class DeploymentUpdate
    /// </summary>
    public static class DeploymentUpdate
    {
        /// <summary>
        /// Gets or sets the Telemetry Client
        /// </summary>
        private static readonly TelemetryClient TelemetryClient = new TelemetryClient(new TelemetryConfiguration(Environment.GetEnvironmentVariable(Constants.ApplicationInsightsSettingName)));

        /// <summary>
        /// Update deployments
        /// </summary>
        /// <param name="deploymentUpdateQueueMessage">List of deployments</param>
        /// <param name="invalidDeploymentsToUpdateQueue">Queue name for storing deployments which could not be updated</param>
        /// <param name="deploymentInformationTable">Cloud table containing deployment information table</param>
        /// <param name="logger">Logger instance</param>
        /// <returns>A <see cref="Task"/> representing the asynchronous operation.</returns>
        [FunctionName("DeploymentUpdate")]
        public static async Task Run(
            [QueueTrigger(Constants.DeploymentsToUpdateQueueName)] string deploymentUpdateQueueMessage,
            [Queue(Constants.InvalidDeploymentsToUpdateQueueName)] ICollector<string> invalidDeploymentsToUpdateQueue,
            [Table(Constants.DeploymentInformationTableName)] CloudTable deploymentInformationTable,
            ILogger logger)
        {
            if (string.IsNullOrWhiteSpace(deploymentUpdateQueueMessage))
            {
                invalidDeploymentsToUpdateQueue.Add(deploymentUpdateQueueMessage);
                logger.LogInvalidDeploymentDataForUpdate(deploymentUpdateQueueMessage);
                return;
            }

            //// [ToDo] Move to dependency injection
            IDeploymentManager deploymentManager = new DeploymentManager(logger, TelemetryClient, deploymentInformationTable, null);
            bool deploymentStartedStatus = await deploymentManager.UpdateDeployment(deploymentUpdateQueueMessage);

            if (!deploymentStartedStatus)
            {
                logger.LogInvalidDeploymentDataForUpdate(deploymentUpdateQueueMessage);
                invalidDeploymentsToUpdateQueue.Add(deploymentUpdateQueueMessage);
                return;
            }
        }
    }
}
