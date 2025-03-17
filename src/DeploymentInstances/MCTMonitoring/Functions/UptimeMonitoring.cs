// <copyright file="UptimeMonitoring.cs" company="Microsoft Corporation">
// Copyright (c) Microsoft Corporation. All rights reserved.
// </copyright>

namespace MCTMonitoring.Functions
{
    using System;
    using System.Threading.Tasks;
    using MCTMonitoring.Helper;
    using MCTMonitoring.Helper.Alert;
    using MCTMonitoring.Models.PullAlerts.Tables;
    using MCTMonitoring.Models.UptimeMonitoring;
    using MCTMonitoring.Services;
    using Microsoft.Azure.WebJobs;
    using Microsoft.Extensions.Logging;
    using Newtonsoft.Json;

    /// <summary>
    /// Uptime Monitoring Executor Azure Function
    /// </summary>
    public class UptimeMonitoring
    {
        /// <summary>
        /// Instance of Ilogger class
        /// </summary>
        private readonly ILogger logger;

        /// <summary>
        /// Instance of UptimeMonitoringService
        /// </summary>
        private IUptimeMonitoringService uptimeMonitoringService;

        /// <summary>
        /// Initializes a new instance of the <see cref="UptimeMonitoring"/> class.
        /// </summary>
        /// <param name="uptimeMonitoringService">Uptime Monitoring Service Instance</param>
        /// <param name="log">Logger instance.</param>
        public UptimeMonitoring(IUptimeMonitoringService uptimeMonitoringService, ILogger<UptimeMonitoring> log)
        {
            this.logger = log;
            this.uptimeMonitoringService = uptimeMonitoringService;
        }

        /// <summary>
        /// Finds Uptime status of a given deployment
        /// </summary>
        /// <param name="queueMessage">Uptime Monitoring Queue Messages</param>
        /// <param name="eventHub">Uptime Monitoring output event Hub</param>
        [FunctionName("UptimeMonitoring")]
        public async Task RunAsync(
            [QueueTrigger(Constants.UpTimeMonitoringQueue)] string queueMessage,
            [EventHub(Constants.UptimeMonitoringEventHubName, Connection = Constants.EventHubConnectionStringName)] IAsyncCollector<UptimeResult> eventHub)
        {
            var deployment = JsonConvert.DeserializeObject<DeploymentTableModel>(queueMessage);
            try
            {
                logger.LogInformation($"Starting to process Uptime monitoring for deployment: {deployment.WebsiteName}");

                long duration = await Utils.MeasureTimeInMillis(async () => { await monitorDeployment(deployment, eventHub); });
                logger.LogInformation($"Took {duration} ms to process message for Uptime Monitoring for deployment: {deployment.WebsiteName}");
            }
            catch (Exception e)
            {
                logger.LogError(e, $"Failed to perform uptime monitoring for deployment: {deployment.WebsiteName}. Error: {e.Message}");
                throw;
            }
        }

        /// <summary>
        /// Monitors Deployment website uptime and underlying azure resource health parallely
        /// </summary>
        private async Task monitorDeployment(DeploymentTableModel deployment, IAsyncCollector<UptimeResult> eventHub)
        {
            string accessToken = await AuthHelper.GetManagementAzureTokenAsync();

            var websiteMonitoringTask = uptimeMonitoringService.CheckDeploymentUptime(deployment, eventHub);
            var azureMonitoringTask = uptimeMonitoringService.CheckAzureResourcesUptime(deployment, accessToken, eventHub);

            await Task.WhenAll(websiteMonitoringTask, azureMonitoringTask);
        }
    }
}
