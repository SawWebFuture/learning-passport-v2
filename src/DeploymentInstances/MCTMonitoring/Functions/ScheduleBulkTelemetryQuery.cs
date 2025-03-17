// ***********************************************************************
// <copyright file="ScheduleBulkTelemetryQuery.cs" company="Microsoft Corporation">
// Copyright (c) Microsoft Corporation. All rights reserved.
// </copyright>
// <summary></summary>
// ***********************************************************************

namespace MCTMonitoring.Functions
{
    using System;
    using System.Collections.Generic;
    using System.Linq;
    using System.Threading.Tasks;
    using MCTMonitoring.Helper;
    using MCTMonitoring.Models;
    using Microsoft.Azure.Cosmos.Table;
    using Microsoft.Azure.WebJobs;
    using Microsoft.Extensions.Logging;

    /// <summary>
    /// Class containing the ScheduleBulkTelemetryQuery function which is responsible for forming and scheduling AI cross resource queries
    /// </summary>
    public static class ScheduleBulkTelemetryQuery
    {
        /// <summary>
        /// Timestamp range for forming a query in hours
        /// </summary>
        private const int QueryTimestampRangeHours = 24;

        /// <summary>
        /// Batch size or the number of deployments to include in every cross resource query
        /// </summary>
        private const int CrossResourceQueryBatchSize = 1;

        /// <summary>
        /// Timer triggered function for scheduling cross resource queries across all customer deployments
        /// </summary>
        /// <param name="myTimer">Function schedule metadata</param>
        /// <param name="deploymentInformationTable">Deployment information table</param>
        /// <param name="bulkQueriesQueue">Target queue containing bulk queries</param>
        /// <param name="log">Logger instance</param>
        /// <returns>Task wrapper for void return type</returns>
        [FunctionName("ScheduleBulkTelemetryQuery")]
        public static async Task Run(
            [TimerTrigger("0 0 */12 * * *")] TimerInfo myTimer,
            [Table(Constants.DeploymentInformationTableName)] CloudTable deploymentInformationTable,
            [Queue(Constants.BulkTelemetryQueriesQueueName)] ICollector<string> bulkQueriesQueue,
            ILogger log)
        {
            List<ValidDeploymentsResult> validDeployments = (await DeploymentTableHelper.GetValidDeployments(deploymentInformationTable))
                                                            .OrderBy(x => x.ResourceGroupLocation)
                                                            .GroupBy(x => x.ApplicationInsightsName)
                                                            .Select(x => x.First())
                                                            .ToList();

            DateTime lastRunHour = myTimer.ScheduleStatus.Last.ToUniversalTime();
            lastRunHour = lastRunHour.AddMinutes(-lastRunHour.Minute).AddSeconds(-lastRunHour.Second);
            ScheduleHelper.ScheduleQueries(validDeployments, bulkQueriesQueue, lastRunHour, "customMetrics", KQLSnippets.MetricsTelemetryQuery, QueryTimestampRangeHours, CrossResourceQueryBatchSize);
            ScheduleHelper.ScheduleQueries(validDeployments, bulkQueriesQueue, lastRunHour, "customEvents", string.Format(KQLSnippets.ActiveUsersQuery, Constants.DailyActiveUsers), Constants.DailyActiveUsersTimeSpan, CrossResourceQueryBatchSize, true);
            ScheduleHelper.ScheduleQueries(validDeployments, bulkQueriesQueue, lastRunHour, "customEvents", string.Format(KQLSnippets.ActiveUsersQuery, Constants.WeeklyActiveUsers), Constants.WeeklyActiveUsersTimeSpan, CrossResourceQueryBatchSize, true);
            ScheduleHelper.ScheduleQueries(validDeployments, bulkQueriesQueue, lastRunHour, "customEvents", string.Format(KQLSnippets.ActiveUsersQuery, Constants.MonthlyActiveUsers), Constants.MonthlyActiveUsersTimeSpan, CrossResourceQueryBatchSize, true);
        }
    }
}