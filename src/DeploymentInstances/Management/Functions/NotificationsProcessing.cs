// ***********************************************************************
// <copyright file="NotificationsProcessing.cs" company="Microsoft Corporation">
//     Copyright (c) . All rights reserved.
// </copyright>
// <summary></summary>
// ***********************************************************************

namespace Management.Functions
{
    using System;
    using System.Threading.Tasks;
    using Management.Logging;
    using Management.MessageProcessing.Contracts;
    using Management.MessageProcessing.Implementations;
    using Microsoft.ApplicationInsights;
    using Microsoft.ApplicationInsights.Extensibility;
    using Microsoft.Azure.WebJobs;
    using Microsoft.Extensions.Logging;
    using Microsoft.WindowsAzure.Storage.Table;

    /// <summary>
    /// Class NotificationsRequestProcessing
    /// </summary>
    public static class NotificationsProcessing
    {
        /// <summary>
        /// Gets or sets the Telemetry Client
        /// </summary>
        private static readonly TelemetryClient TelemetryClient = new TelemetryClient(new TelemetryConfiguration(Environment.GetEnvironmentVariable(Constants.ApplicationInsightsSettingName)));

        /// <summary>
        /// Process notifications
        /// </summary>
        /// <param name="notificationsQueueMessage">Queue item</param>
        /// <param name="invalidNotificationsQueue">Invalid notifications queue</param>
        /// <param name="deploymentInformationTable">Deployment information table</param>
        /// <param name="logger">Logger instance</param>
        /// <returns>A <see cref="Task"/> representing the asynchronous operation.</returns>
        [FunctionName("NotificationsProcessing")]
        public static async Task Run(
            [QueueTrigger(Constants.NotificationsQueueName)] string notificationsQueueMessage,
            [Queue(Constants.InvalidNotificationsQueueName)] ICollector<string> invalidNotificationsQueue,
            [Table(Constants.DeploymentInformationTableName)] CloudTable deploymentInformationTable,
            ILogger logger)
        {
            try
            {
                //// [ToDo] Move to dependency injection
                INotificationProcessor notificationProcessor = new NotificationProcessor(logger, TelemetryClient);
                bool messageProcessed = await notificationProcessor.ProcessManagedApplicationNotification(notificationsQueueMessage, deploymentInformationTable);

                if (!messageProcessed)
                {
                    invalidNotificationsQueue.Add(notificationsQueueMessage);
                }
            }
            catch (Exception ex)
            {
                invalidNotificationsQueue.Add(notificationsQueueMessage);
                TelemetryClient.TrackInvalidQueueMessageException(Constants.NotificationsQueueName, notificationsQueueMessage, ex);
            }
        }
    }
}
