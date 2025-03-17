// ***********************************************************************
// <copyright file="BulkQueryAppInsights.cs" company="Microsoft Corporation">
// Copyright (c) Microsoft Corporation. All rights reserved.
// </copyright>
// <summary></summary>
// ***********************************************************************

namespace MCTMonitoring.Functions
{
    using System;
    using System.Collections.Generic;
    using System.Linq;
    using System.Net.Http;
    using System.Net.Http.Headers;
    using System.Text;
    using System.Threading.Tasks;
    using MCTMonitoring.Helper;
    using MCTMonitoring.Models;
    using Microsoft.Azure.Cosmos.Table;
    using Microsoft.Azure.Services.AppAuthentication;
    using Microsoft.Azure.WebJobs;
    using Microsoft.Extensions.Logging;
    using Newtonsoft.Json;

    /// <summary>
    /// Class containing the BulkQueryAppInsights function which is responsible for cross resource querying AI resources
    /// </summary>
    public static class BulkQueryAppInsights
    {
        /// <summary>
        /// Event Hub batch size
        /// </summary>
        private const int EventHubBatchSize = 1024;

        /// <summary>
        /// Name of the target event hub
        /// </summary>
        private const string EventHubName = "AIQueryResults";

        /// <summary>
        /// Queue triggered Function for querying application insights and posting results to a target event hub
        /// </summary>
        /// <param name="bulkQuery">Query string coming from queue</param>
        /// <param name="deploymentInformationTable">Deployment information table</param>
        /// <param name="outputEvents">Output event collection for target event hub</param>
        /// <param name="log">Logger instance</param>
        /// <returns>Task wrapper for void return type</returns>
        [FunctionName("BulkQueryAppInsights")]
        public static async Task Run(
            [QueueTrigger(Constants.BulkQueriesQueueName)] string bulkQuery,
            [Table(Constants.DeploymentInformationTableName)] CloudTable deploymentInformationTable,
            [EventHub(EventHubName, Connection = Constants.EventHubConnectionStringName)] ICollector<string> outputEvents,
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

                await AIQueryAndEventsHelper.QueryAIAndSendEvents(bulkQuery, validDeployments, outputEvents, EventHubBatchSize, log);
            }
            catch (Exception ex)
            {
                log.LogError(ex, ErrorResources.ErrorBulkQueryAppInsights);
            }
        }
    }
}