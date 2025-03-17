// ***********************************************************************
// <copyright file="BulkQueryTelemetry.cs" company="Microsoft Corporation">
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
    /// Class containing the BulkQueryAppInsights function which is responsible for cross resource querying AI resources
    /// </summary>
    public static class BulkQueryTelemetry
    {
        /// <summary>
        /// Event Hub batch size
        /// </summary>
        private const int EventHubBatchSize = 1024;

        /// <summary>
        /// Name of the target event hub for metrics
        /// </summary>
        private const string MetricEventHubName = "telemetryqueryresults";

        /// <summary>
        /// Name of the target event hub for learner events
        /// </summary>
        private const string LearnerEventsEventHubName = "learnereventsqueryresults";

        /// <summary>
        /// Name of the target event hub for admin events
        /// </summary>
        private const string AdminEventsEventHubName = "admineventsqueryresults";

        /// <summary>
        /// Name of the target event hub for pages
        /// </summary>
        private const string PageEventHubName = "pagequeryresults";

        /// <summary>
        /// Queue triggered Function for querying application insights and posting results to a target event hub
        /// </summary>
        /// <param name="bulkQuery">Query string coming from queue</param>
        /// <param name="deploymentInformationTable">Deployment information table</param>
        /// <param name="metricOutputEvents">Output event collection for target event hub for metrics</param>
        /// <param name="learnerEventOutputEvents">Output event collection for target event hub for events</param>
        /// <param name="adminEventOutputEvents">Output event collection for target event hub for page views</param>
        /// <param name="pageOutputEvents">Output event collection for target event hub for page views</param>
        /// <param name="log">Logger instance</param>
        /// <returns>Task wrapper for void return type</returns>
        [FunctionName("BulkQueryTelemetry")]
        public static async Task Run(
            [QueueTrigger(Constants.BulkTelemetryQueriesQueueName)] string bulkQuery,
            [Table(Constants.DeploymentInformationTableName)] CloudTable deploymentInformationTable,
            [EventHub(MetricEventHubName, Connection = Constants.EventHubConnectionStringName)] ICollector<string> metricOutputEvents,
            [EventHub(LearnerEventsEventHubName, Connection = Constants.EventHubConnectionStringName)] ICollector<string> learnerEventOutputEvents,
            [EventHub(AdminEventsEventHubName, Connection = Constants.EventHubConnectionStringName)] ICollector<string> adminEventOutputEvents,
            [EventHub(PageEventHubName, Connection = Constants.EventHubConnectionStringName)] ICollector<string> pageOutputEvents,
            ILogger log)
        {
            try
            {
                Dictionary<string, ValidDeploymentsResult> validDeployments = (await DeploymentTableHelper.GetValidDeployments(deploymentInformationTable))
                                                                               .GroupBy(x => x.ApplicationInsightsName)
                                                                               .Select(x => x.First())
                                                                                .ToDictionary(
                                                                                    x => string.Format(
                                                                                        Constants.AppInsightsResourceId,
                                                                                        x.SubscriptionId,
                                                                                        x.ManagedResourceGroupName,
                                                                                        x.ApplicationInsightsName),
                                                                                    y => y);

                if (bulkQuery.Contains(Constants.MetricsIdentifierString) || bulkQuery.Contains(Constants.ActiveUsersIdentifierString))
                {
                    await AIQueryAndEventsHelper.QueryAIAndSendEvents(bulkQuery, validDeployments, metricOutputEvents, EventHubBatchSize, log);
                }
                else if (bulkQuery.Contains(Constants.LearnerEventsIdentifierString))
                {
                    await AIQueryAndEventsHelper.QueryAIAndSendEvents(bulkQuery, validDeployments, learnerEventOutputEvents, EventHubBatchSize, log, false);
                }
                else if (bulkQuery.Contains(Constants.AdminEventsIdentifierString))
                {
                    await AIQueryAndEventsHelper.QueryAIAndSendEvents(bulkQuery, validDeployments, adminEventOutputEvents, EventHubBatchSize, log, false);
                }
                else if (bulkQuery.Contains(Constants.PageViewsIdentifierString))
                {
                    await AIQueryAndEventsHelper.QueryAIAndSendEvents(bulkQuery, validDeployments, pageOutputEvents, EventHubBatchSize, log, false);
                }
            }
            catch (Exception ex)
            {
                log.LogError(ex, ErrorResources.ErrorBulkQueryTelemetry);
            }
        }
    }
}