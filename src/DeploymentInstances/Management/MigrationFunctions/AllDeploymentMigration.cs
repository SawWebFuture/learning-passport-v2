// ***********************************************************************
// <copyright file="AllDeploymentMigration.cs" company="Microsoft Corporation">
// Copyright (c) Microsoft Corporation. All rights reserved.
// </copyright>
// <summary></summary>
// ***********************************************************************

namespace Management.Functions
{
    using System;
    using System.Data;
    using System.Threading.Tasks;
    using Management.Deployment;
    using Management.Helpers;
    using Management.Logging;
    using Management.MessageProcessing.Contracts;
    using Management.MessageProcessing.Implementations;
    using Management.Models.Deployment;
    using Management.Models.ManagedApplication;
    using Management.Models.Telemetry;
    using Microsoft.ApplicationInsights;
    using Microsoft.ApplicationInsights.Extensibility;
    using Microsoft.Azure.WebJobs;
    using Microsoft.Extensions.Logging;
    using Microsoft.WindowsAzure.Storage.Table;

    /// <summary>
    /// Class AllDeploymentMigration
    /// </summary>
    public static class AllDeploymentMigration
    {
        /// <summary>
        /// Gets or sets the Telemetry Client
        /// </summary>
        private static readonly TelemetryClient TelemetryClient = new TelemetryClient(new TelemetryConfiguration(Environment.GetEnvironmentVariable(Constants.ApplicationInsightsSettingName)));

        /// <summary>
        /// Migrate all deployment data
        /// </summary>
        /// <param name="partitionKey">Partition Key to migrate deployments</param>
        /// <param name="deploymentInformationTable">Deployment information table</param>
        /// <param name="invalidDeploymentsToSyncQueue">Invalid deployments to sync queue name</param>
        /// <param name="logger">Logger instance</param>
        /// <returns>A <see cref="Task"/> representing the asynchronous operation.</returns>
        [FunctionName("AllDeploymentMigration")]
        public static async Task RunAsync(
            [QueueTrigger(Constants.DeploymentsToMigrateQueueName)] string partitionKey,
            [Table(Constants.DeploymentInformationTableName)] CloudTable deploymentInformationTable,
            [Queue(Constants.InvalidDeploymentsToSyncQueueName)] ICollector<string> invalidDeploymentsToSyncQueue,
            ILogger logger)
        {
            Deployment deploymentOldValue = await DeploymentHelper.GetDeploymentBasedOnPartitionKeyAsync(partitionKey, deploymentInformationTable);

            // Migrate the columns of the deployments
            deploymentOldValue = GetMigratedColumns(deploymentOldValue);
            TableOperation insertOperation = TableOperation.InsertOrReplace(deploymentOldValue);
            await deploymentInformationTable.ExecuteAsync(insertOperation);

            // Migrate columns in the secondary table
            //// [ToDo] Move to dependency injection
            IManagedApplicationsManager managedApplicationsManager = new ManagedApplicationsManager(logger, TelemetryClient, deploymentInformationTable);

            Deployment deploymentSecondary = await managedApplicationsManager.GetDeploymentData(partitionKey);

            if (deploymentSecondary != null)
            {
                deploymentSecondary = GetMigratedColumns(deploymentSecondary);
                managedApplicationsManager.CopyDeploymentDataToSecondaryTable(deploymentSecondary);
            }        
        }

        /// <summary>
        /// Migrate the columns of the data
        /// </summary>
        /// <param name="deployment">The deployment to be migrated</param>
        /// <returns>The migrated deployment data</returns>
        private static Deployment GetMigratedColumns(Deployment deployment)
        {
            deployment.DeploymentState = "Deleted";
            deployment.WebsiteName = deployment.WebsiteName.ToLower();

            return deployment;
        }
    }
}
