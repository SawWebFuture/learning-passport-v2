// ***********************************************************************
// <copyright file="ResourceNotification.cs" company="Microsoft Corporation">
//     Copyright (c) . All rights reserved.
// </copyright>
// <summary></summary>
// ***********************************************************************

namespace Management.Models.Notifications
{
    using System;
    using Management.Notifications;
    using Newtonsoft.Json;

    /// <summary>
    /// Class ResourceNotification
    /// </summary>
    public class ResourceNotification
    {
        /// <summary>
        /// Gets or sets the Application Id
        /// </summary>
        [JsonProperty(PropertyName = "applicationId", Required = Required.Always)]
        public string ApplicationId { get; set; }

        /// <summary>
        /// Gets or sets the Event type
        /// </summary>
        [JsonProperty(PropertyName = "eventType", Required = Required.Always)]
        public NotificationEventType EventType { get; set; }

        /// <summary>
        /// Gets or sets the event time
        /// </summary>
        [JsonProperty(PropertyName = "eventTime", Required = Required.Always)]
        public DateTime EventTime { get; set; }

        /// <summary>
        /// Gets or sets the plan
        /// </summary>
        [JsonProperty(PropertyName = "plan", Required = Required.Always)]
        public ApplicationPlan Plan { get; set; }

        /// <summary>
        /// Gets or sets the provisioning state
        /// </summary>
        [JsonProperty(PropertyName = "provisioningState", Required = Required.Always)]
        public TemplateProvisioningState ProvisioningState { get; set; }

        /// <summary>
        /// Gets or sets the error
        /// </summary>
        [JsonProperty(PropertyName = "error")]
        public NotificationError Error { get; set; }
    }
}
