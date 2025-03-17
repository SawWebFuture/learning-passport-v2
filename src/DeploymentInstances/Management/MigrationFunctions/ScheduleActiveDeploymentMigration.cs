// ***********************************************************************
// <copyright file="ScheduleActiveDeploymentMigration.cs" company="Microsoft Corporation">
// Copyright (c) Microsoft Corporation. All rights reserved.
// </copyright>
// <summary></summary>
// ***********************************************************************

namespace Management.MigrationFunctions
{
    using System;
    using System.Collections.Generic;
    using System.Linq;
    using System.Threading.Tasks;
    using Management.Deployment;
    using Management.Helpers;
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
    /// Class ScheduleActiveDeploymentMigration
    /// </summary>
    public static class ScheduleActiveDeploymentMigration
    {
        /// <summary>
        /// Gets or sets the Telemetry Client
        /// </summary>
        private static readonly TelemetryClient TelemetryClient = new TelemetryClient(new TelemetryConfiguration(Environment.GetEnvironmentVariable(Constants.ApplicationInsightsSettingName)));

        /// <summary>
        /// Schedule active deployment migration
        /// </summary>
        /// <param name="schedule">Function schedule</param>
        /// <param name="deploymentInformationTable">Deployment information table</param>
        /// <param name="deploymentsToMigrateQueue">Deployments to sync queue name</param>
        /// <param name="logger">Logger instance</param>
        /// <returns>A <see cref="Task"/> representing the asynchronous operation.</returns>
        [FunctionName("ScheduleActiveDeploymentMigration")]
        public static async Task RunAsync(
            [TimerTrigger("0 0 12 * * *")] TimerInfo schedule,
            [Table(Constants.DeploymentInformationTableName)] CloudTable deploymentInformationTable,
            [Queue(Constants.DeploymentsToMigrateQueueName)] ICollector<string> deploymentsToMigrateQueue,
            ILogger logger)
        {
            IDeploymentManager deploymentManager = new DeploymentManager(logger, TelemetryClient, deploymentInformationTable, null);
            SyncDeploymentStatus deploymentDataSyncStatus = await deploymentManager.SyncDeployments(TelemetryClient, deploymentsToMigrateQueue);

            if (deploymentDataSyncStatus.Status.Equals(Status.Failure))
            {
                logger.LogDeploymentDataSyncFailure();

                return;
            }
        }
    }
}
