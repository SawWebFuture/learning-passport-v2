// <copyright file="UptimeMonitoringScheduler.cs" company="Microsoft Corporation">
// Copyright (c) Microsoft Corporation. All rights reserved.
// </copyright>

namespace MCTMonitoring.Functions
{
    using System;
    using System.Linq;
    using System.Threading.Tasks;
    using MCTMonitoring.Helper;
    using Microsoft.Azure.Cosmos.Table;
    using Microsoft.Azure.Storage.Queue;
    using Microsoft.Azure.WebJobs;
    using Microsoft.Extensions.Logging;

    /// <summary>
    /// Uptime Monitoring Scheduler Azure Function
    /// </summary>
    public class UptimeMonitoringScheduler
    {
        /// <summary>
        /// Instance of Ilogger class
        /// </summary>
        private readonly ILogger logger;

        /// <summary>
        /// Initializes a new instance of the <see cref="UptimeMonitoringScheduler"/> class.
        /// </summary>
        /// <param name="log">Logger instance.</param>
        public UptimeMonitoringScheduler(ILogger<UptimeMonitoringScheduler> log)
        {
            this.logger = log;
        }

        /// <summary>
        /// Schedules uptime monitoring for all valid deployments.
        /// </summary>
        /// <param name="timer">timer trigger</param>
        /// <param name="deploymentTable">Deployment Table</param>
        /// <param name="uptimeMonitoringQueue">Uptime Monitoring Queue</param>
        [FunctionName("UptimeMonitoringScheduler")]
        public async Task RunAsync(
            [TimerTrigger("0 */15 * * * *")] TimerInfo timer,
            [Table(Constants.DeploymentInformationTableName)] CloudTable deploymentTable,
            [Queue(Constants.UpTimeMonitoringQueue)] CloudQueue uptimeMonitoringQueue)
        {
            try
            {
                logger.LogInformation("Starting to schedule deployments for Uptime Monitoring.");

                var deployments = (await DeploymentTableHelper.GetValidDeploymentModels(deploymentTable)).ToList();
                logger.LogInformation($"Found {deployments.Count()} deployments to monitor.");

                long duration = await Utils.MeasureTimeInMillis(async () => await ScheduleHelper.ScheduleUptimeChecks(deployments, uptimeMonitoringQueue));
                logger.LogInformation($"Took {duration} ms in scheduling queue messages for uptime monitoring.");
            }
            catch (Exception e)
            {
                logger.LogError(e, $"Failed to schedule deployments for uptime monitoring. Error: {e.Message}");
                throw;
            }
        }
    }
}
