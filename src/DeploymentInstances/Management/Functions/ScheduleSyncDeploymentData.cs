// ***********************************************************************
// <copyright file="ScheduleSyncDeploymentData.cs" company="Microsoft Corporation">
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
    using Microsoft.WindowsAzure.Storage.Table;

    /// <summary>
    /// Class ScheduleSyncDeploymentData
    /// </summary>
    public static class ScheduleSyncDeploymentData
    {
        /// <summary>
        /// Gets or sets the Telemetry Client
        /// </summary>
        private static readonly TelemetryClient TelemetryClient = new TelemetryClient(new TelemetryConfiguration(Environment.GetEnvironmentVariable(Constants.ApplicationInsightsSettingName)));

        /// <summary>
        /// Schedule Sync deployment data
        /// </summary>
        /// <param name="schedule">Function schedule</param>
        /// <param name="deploymentInformationTable">Deployment information table</param>
        /// <param name="deploymentsToSyncQueue">Deployments to sync queue name</param>
        /// <param name="logger">Logger instance</param>
        /// <returns>A <see cref="Task"/> representing the asynchronous operation.</returns>
        [FunctionName("ScheduleSyncDeploymentData")]
        public static async Task RunAsync(
            [TimerTrigger("0 0 */8 * * *")] TimerInfo schedule,
            [Table(Constants.DeploymentInformationTableName)] CloudTable deploymentInformationTable,
            [Queue(Constants.DeploymentsToSyncQueueName)] ICollector<string> deploymentsToSyncQueue,
            ILogger logger)
        {
            //// [ToDo] Move to dependency injection
            IDeploymentManager deploymentManager = new DeploymentManager(logger, TelemetryClient, deploymentInformationTable, null);
            SyncDeploymentStatus deploymentDataSyncStatus = await deploymentManager.SyncDeployments(TelemetryClient, deploymentsToSyncQueue);

            if (deploymentDataSyncStatus.Status.Equals(Status.Failure))
            {
                logger.LogDeploymentDataSyncFailure();

                return;
            }
        }
    }
}
