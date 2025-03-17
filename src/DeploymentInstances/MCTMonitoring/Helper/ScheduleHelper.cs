// <copyright file="ScheduleHelper.cs" company="Microsoft Corporation">
// Copyright (c) Microsoft Corporation. All rights reserved.
// </copyright>

namespace MCTMonitoring.Helper
{
    using System;
    using System.Collections.Generic;
    using System.Threading.Tasks;
    using MCTMonitoring.Models;
    using MCTMonitoring.Models.PullAlerts.Tables;
    using Microsoft.Azure.Storage.Queue;
    using Microsoft.Azure.WebJobs;
    using Newtonsoft.Json;

    /// <summary>
    /// ScheduleHelper contains functions for helping schedule queries
    /// </summary>
    public class ScheduleHelper
    {
        /// <summary>
        /// Function for scheduling queries
        /// </summary>
        /// <param name="validDeployments">List of valid deployments to query</param>
        /// <param name="bulkQueriesQueue">Target queue containing bulk queries</param>
        /// <param name="lastRunHour">The last run hour of the function app</param>
        /// <param name="tableName">Name of the table to be queried</param>
        /// <param name="querySnippet">The query string</param>
        /// <param name="queryTimestampRangeHours">The range of hours to be queried</param>
        /// <param name="crossResourceQueryBatchSize">The size of the resources to be queried at once</param>
        /// <param name="useStartTime">Flag to use the start time specified</param>
        public static void ScheduleQueries(List<ValidDeploymentsResult> validDeployments, ICollector<string> bulkQueriesQueue, DateTime lastRunHour, string tableName, string querySnippet, int queryTimestampRangeHours, int crossResourceQueryBatchSize, bool useStartTime = false)
        {
            DateTime endTime = DateTime.UtcNow, startTime;
            endTime = endTime.AddMinutes(-endTime.Minute).AddSeconds(-endTime.Second);
            startTime = endTime.AddHours(-queryTimestampRangeHours);
            if (!useStartTime && startTime < lastRunHour)
            {
                startTime = lastRunHour;
            }

            string dateTimeFilterQuery = string.Format(KQLSnippets.TimestampFilterQuery, startTime.ToString("u"), endTime.ToString("u"));
            string query = string.Format("{0} {1} {2}", KQLSnippets.CrossResourceQuery, dateTimeFilterQuery, querySnippet);
            List<string> appInsightsResourceIds = new List<string>();
            for (int i = 0; i < validDeployments.Count; ++i)
            {
                appInsightsResourceIds.Add(
                    string.Format(
                        Constants.AppInsightsResourceId,
                        validDeployments[i].SubscriptionId,
                        validDeployments[i].ManagedResourceGroupName,
                        validDeployments[i].ApplicationInsightsName));

                if (appInsightsResourceIds.Count == crossResourceQueryBatchSize || (i == validDeployments.Count - 1 && appInsightsResourceIds.Count > 0))
                {
                    bulkQueriesQueue.Add(string.Format(query, GetCrossResourceQueryComponent(appInsightsResourceIds, tableName)));
                    appInsightsResourceIds.Clear();
                }
            }
        }

        /// <summary>
        /// Schedules queue messages for uptime monitoring
        /// </summary>
        /// <param name="deployments">List of deployments to monitor</param>
        /// <param name="uptimeMonitoringQueue">Uptime Monitoring queue</param>
        public static async Task ScheduleUptimeChecks(List<DeploymentTableModel> deployments, CloudQueue uptimeMonitoringQueue)
        {
            ParallelOptions parallelOptions = new ()
            {
                MaxDegreeOfParallelism = Constants.ParallelismInUptimeMonitoringScheduler
            };

            await Parallel.ForEachAsync(deployments, parallelOptions, async (deployment, cancellationToken) =>
            {
                var queuMessage = new CloudQueueMessage(JsonConvert.SerializeObject(deployment));
                await uptimeMonitoringQueue.AddMessageAsync(queuMessage);
            });
        }

        /// <summary>
        /// Gets the cross query component of a query from the provided list of application insights resource ids and table name.
        /// </summary>
        /// <param name="appInsightsResourceIds">The list of application insights resource ids</param>
        /// <param name="tableName">The name of the table</param>
        /// <returns>The query component</returns>
        private static string GetCrossResourceQueryComponent(List<string> appInsightsResourceIds, string tableName)
        {
            string crossQueryComponent = string.Empty;
            string appFunctionQuery = string.Concat("app(\"{0}\").", tableName, ",");
            foreach (string resourceId in appInsightsResourceIds)
            {
                crossQueryComponent = string.Concat(crossQueryComponent, string.Format(appFunctionQuery, resourceId));
            }

            return crossQueryComponent.TrimEnd(',');
        }
    }
}
