// ***********************************************************************
// <copyright file="DeploymentLogsProcessing.cs" company="Microsoft Corporation">
//     Copyright (c) . All rights reserved.
// </copyright>
// <summary></summary>
// ***********************************************************************

namespace Management.Functions
{
    using System;
    using System.Globalization;
    using Management.Deployment;
    using Management.Helpers;
    using Management.Logging;
    using Management.Models.Deployment;
    using Management.Models.Logs;
    using Management.Storage.Contracts;
    using Microsoft.ApplicationInsights;
    using Microsoft.ApplicationInsights.Extensibility;
    using Microsoft.Azure.WebJobs;
    using Microsoft.Extensions.Logging;
    using Microsoft.WindowsAzure.Storage.Table;
    using Newtonsoft.Json;

    /// <summary>
    /// Class LogsProcessing
    /// </summary>
    public static class DeploymentLogsProcessing
    {
        /// <summary>
        /// Gets or sets the Telemetry Client
        /// </summary>
        private static readonly TelemetryClient TelemetryClient = new TelemetryClient(new TelemetryConfiguration(Environment.GetEnvironmentVariable(Constants.ApplicationInsightsSettingName)));

        /// <summary>
        /// Log messages from the queue and add them to the Application Insights
        /// </summary>
        /// <param name="logsQueueMessage">Storage queue item</param>
        /// <param name="deploymentLogsTable">Deployment logs table</param>
        /// <param name="logger">Logger instance</param>
        [FunctionName("DeploymentLogsProcessing")]
        public static void Run(
            [QueueTrigger(Constants.LogsQueueName)] string logsQueueMessage,
            [Table(Constants.DeploymentLogsTable)] CloudTable deploymentLogsTable,
            ILogger logger)
        {
            DeploymentLogsQueueMessage logsMessage = null;

            try
            {
                logsMessage = JsonConvert.DeserializeObject<DeploymentLogsQueueMessage>(logsQueueMessage);
                foreach (Log log in logsMessage.DeploymentLogs.Logs)
                {
                    if (log.Status == DeploymentLogsStatus.Failed)
                    {
                        TelemetryClient.TrackDeploymentEvent(logsMessage.WebsiteName, false, logsMessage.DeploymentLogs.Id, log.Entity.ToString(), log.Error);

                        // [ToDo] State maintenance. If continuous failures, send a mail. Discuss.
                    }
                    else
                    {
                        TelemetryClient.TrackDeploymentEvent(logsMessage.WebsiteName, true, logsMessage.DeploymentLogs.Id, log.Entity.ToString());

                        // [ToDo] State maintenance. If all states of the deployment succeeded, send a mail. Discuss.
                    }

                    // insert logs to deployment table
                    InsertLogsToDeploymentLogsTable(logsMessage, log, deploymentLogsTable);
                }
            }
            catch (Exception ex)
            {
                TelemetryClient.TrackInvalidQueueMessageException(Constants.LogsQueueName, logsQueueMessage, ex);
                return;
            }
        }

        /// <summary>
        /// Insert logs to deployment table
        /// </summary>
        /// <param name="logsMessages">The list of log messages received in the logs queue </param>
        /// <param name="log">The log message to be inserted in the table</param>
        /// <param name="deploymentLogsTable">Deployment logs table</param>
        public static void InsertLogsToDeploymentLogsTable(DeploymentLogsQueueMessage logsMessages, Log log, CloudTable deploymentLogsTable)
        {
            Logs logs = new Logs(logsMessages.WebsiteName, DateTime.UtcNow.Ticks.ToString(CultureInfo.InvariantCulture))
            {
                Id = logsMessages.DeploymentLogs.Id,
                Entity = log.Entity.ToString(),
                Status = log.Status.ToString(),
                Error = log.Error
            };

            TableOperation insertOperation = TableOperation.Insert(logs);
            //// Execute the insert operation.
            deploymentLogsTable.ExecuteAsync(insertOperation);
        }
    }
}
