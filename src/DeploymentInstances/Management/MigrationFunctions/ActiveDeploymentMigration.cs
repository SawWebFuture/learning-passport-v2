// ***********************************************************************
// <copyright file="ActiveDeploymentMigration.cs" company="Microsoft Corporation">
// Copyright (c) Microsoft Corporation. All rights reserved.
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
    using Microsoft.WindowsAzure.Storage.Table;

    /// <summary>
    /// Class ActiveDeploymentMigration
    /// </summary>
    public static class ActiveDeploymentMigration
    {
        /// <summary>
        /// Gets or sets the Telemetry Client
        /// </summary>
        private static readonly TelemetryClient TelemetryClient = new TelemetryClient(new TelemetryConfiguration(Environment.GetEnvironmentVariable(Constants.ApplicationInsightsSettingName)));

        /// <summary>
        /// Migrate active deployment data
        /// </summary>
        /// <param name="subscriptionId">SubscriptionId to sync deployments</param>
        /// <param name="deploymentInformationTable">Deployment information table</param>
        /// <param name="invalidDeploymentsToSyncQueue">Invalid deployments to sync queue name</param>
        /// <param name="logger">Logger instance</param>
        /// <returns>A <see cref="Task"/> representing the asynchronous operation.</returns>
        [FunctionName("ActiveDeploymentMigration")]
        public static async Task RunAsync(
            [QueueTrigger(Constants.DeploymentsToMigrateQueueName)] string subscriptionId,
            [Table(Constants.DeploymentInformationTableName)] CloudTable deploymentInformationTable,
            [Queue(Constants.InvalidDeploymentsToSyncQueueName)] ICollector<string> invalidDeploymentsToSyncQueue,
            ILogger logger)
        {
            //// [ToDo] Move to dependency injection
            IDeploymentManager deploymentManager = new DeploymentManager(logger, TelemetryClient, deploymentInformationTable, null);
            SyncDeploymentStatus deploymentDataSyncStatus = await deploymentManager.SyncDeploymentData(subscriptionId, TelemetryClient);

            if (deploymentDataSyncStatus.Status.Equals(Status.Failure))
            {
                logger.LogDeploymentDataSyncFailure();

                if (deploymentDataSyncStatus.InvalidDeployments != null && deploymentDataSyncStatus.InvalidDeployments.Count > 0)
                {
                    foreach (string deploymentIdentifier in deploymentDataSyncStatus.InvalidDeployments)
                    {
                        invalidDeploymentsToSyncQueue.Add(deploymentIdentifier);
                    }
                }

                return;
            }
        }
    }
}
