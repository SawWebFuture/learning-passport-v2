// ***********************************************************************
// <copyright file="NotificationProcessor.cs" company="Microsoft Corporation">
//     Copyright (c) . All rights reserved.
// </copyright>
// <summary></summary>
// ***********************************************************************

namespace Management.MessageProcessing.Implementations
{
    using System;
    using System.Threading.Tasks;
    using Management.Helpers;
    using Management.Logging;
    using Management.MessageProcessing.Contracts;
    using Management.Models.Deployment;
    using Management.Models.Notifications;
    using Management.Models.Telemetry;
    using Management.Notifications;
    using Management.RequestValidation.NotificationsRequestValidation;
    using Management.Storage.Contracts;
    using Management.Storage.Implementations;
    using Microsoft.ApplicationInsights;
    using Microsoft.Extensions.Logging;
    using Microsoft.WindowsAzure.Storage.Table;
    using Newtonsoft.Json;

    /// <summary>
    /// class NotificationProcessor
    /// </summary>
    public class NotificationProcessor : INotificationProcessor
    {
        /// <summary>
        /// Gets or sets the logger
        /// </summary>
        private ILogger logger;

        /// <summary>
        /// Gets or sets the telemetry client
        /// </summary>
        private TelemetryClient telemetryClient;

        /// <summary>
        /// Initializes a new instance of the <see cref="NotificationProcessor" /> class
        /// </summary>
        /// <param name="loggerInstance">Logger instance</param>
        /// <param name="telemetryClientInstance">Telemetry client instance</param>
        public NotificationProcessor(ILogger loggerInstance, TelemetryClient telemetryClientInstance)
        {
            this.logger = loggerInstance;
            this.telemetryClient = telemetryClientInstance;
        }

        /// <summary>
        /// Process managed application notification message
        /// </summary>
        /// <param name="notificationMessage">Notification message</param>
        /// <param name="deploymentInformationTable">Table containing deployment information</param>
        /// <returns>Boolean value defining whether the notification was successfully processed</returns>
        public async Task<bool> ProcessManagedApplicationNotification(string notificationMessage, CloudTable deploymentInformationTable)
        {
            try
            {
                Notification notification = JsonConvert.DeserializeObject<Notification>(notificationMessage);

                //// [ToDo] Move to dependency injection
                INotificationsRequestValidator notificationsRequestValidator = new NotificationsRequestValidator();

                if (notification.Type.Equals(NotificationType.Resource))
                {
                    ResourceNotification resourceNotification = JsonConvert.DeserializeObject<ResourceNotification>(notification.Body);
                    if (!notificationsRequestValidator.IsApplicationPlanValid(resourceNotification.Plan))
                    {
                       this.logger.LogInvalidApplicationPlan(notificationMessage);
                       return false;
                    }

                    string applicationId = resourceNotification.ApplicationId;
                    if (string.IsNullOrWhiteSpace(applicationId))
                    {
                        this.logger.LogInvalidManagedApplicationId(notificationMessage);
                        return false;
                    }

                    this.telemetryClient.TrackDeploymentNotificationEvent(resourceNotification.ApplicationId, resourceNotification.ProvisioningState, resourceNotification.Error);

                    // [ToDo] Move to dependency injection
                    IManagedApplicationsManager managedApplicationsManager = new ManagedApplicationsManager(this.logger, this.telemetryClient, deploymentInformationTable);
                    if (resourceNotification.ProvisioningState.Equals(TemplateProvisioningState.Succeeded)
                        || resourceNotification.ProvisioningState.Equals(TemplateProvisioningState.Failed))
                    {
                        return await managedApplicationsManager.UpsertDeploymentDataToStorageTables(
                            applicationId,
                            true,
                            resourceNotification.Error != null ? JsonConvert.SerializeObject(resourceNotification.Error) : null);
                    }
                    else if (resourceNotification.ProvisioningState.Equals(TemplateProvisioningState.Deleted))
                    {
                        // Soft Delete from Deployment table.
                        return await managedApplicationsManager.SoftDeleteDeploymentAsync(applicationId);
                    }
                }
                else if (notification.Type.Equals(NotificationType.Subscription))
                {
                    SubscriptionNotification subscriptionNotification = JsonConvert.DeserializeObject<SubscriptionNotification>(notification.Body);
                    if (!notificationsRequestValidator.IsApplicationPlanValid(subscriptionNotification.Plan))
                    {
                        this.logger.LogInvalidApplicationPlan(notificationMessage);
                        return false;
                    }

                    //// [ToDo] Can handle any custom logic for subscription notifications
                }

                return true;
            }
            catch (Exception ex)
            {
                this.telemetryClient.TrackInvalidQueueMessageException(Constants.NotificationsQueueName, notificationMessage, ex);
                return false;
            }
        }
    }
}
