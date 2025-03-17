// ***********************************************************************
// <copyright file="ScheduleAllDeploymentMigration.cs" company="Microsoft Corporation">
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
    /// Class ScheduleSyncDeploymentData
    /// </summary>
    public static class ScheduleAllDeploymentMigration
    {
        /// <summary>
        /// Gets or sets the Telemetry Client
        /// </summary>
        private static readonly TelemetryClient TelemetryClient = new TelemetryClient(new TelemetryConfiguration(Environment.GetEnvironmentVariable(Constants.ApplicationInsightsSettingName)));

        /// <summary>
        /// Schedule all deployment migration
        /// </summary>
        /// <param name="schedule">Function schedule</param>
        /// <param name="deploymentInformationTable">Deployment information table</param>
        /// <param name="deploymentsToMigrateQueue">Deployments to migrate queue name</param>
        /// <param name="logger">Logger instance</param>
        /// <returns>A <see cref="Task"/> representing the asynchronous operation.</returns>
        [FunctionName("ScheduleAllDeploymentMigration")]
        public static async Task RunAsync(
            [TimerTrigger("0 0 12 * * *")] TimerInfo schedule,
            [Table(Constants.DeploymentInformationTableName)] CloudTable deploymentInformationTable,
            [Queue(Constants.DeploymentsToMigrateQueueName)] ICollector<string> deploymentsToMigrateQueue,
            ILogger logger)
        {
            TableContinuationToken tableContinuationToken = null;

            List<TableEntity> allDeployments = new List<TableEntity>();

            do
            {
                TableQuerySegment<TableEntity> allDeploymentsQuery = await deploymentInformationTable.ExecuteQuerySegmentedAsync(DeploymentHelper.GetAllDeploymentsFilter(), tableContinuationToken);

                allDeployments.AddRange(allDeploymentsQuery
                                        .GroupBy(x => x.PartitionKey)
                                        .Select(x => x.First())
                                        .ToList());

                tableContinuationToken = allDeploymentsQuery.ContinuationToken;
            }
            while (tableContinuationToken != null);

            foreach (TableEntity deployment in allDeployments)
            {
                deploymentsToMigrateQueue.Add(deployment.PartitionKey);
            }
        }
    }
}
