// ***********************************************************************
// <copyright file="SubscriptionNotification.cs" company="Microsoft Corporation">
//     Copyright (c) . All rights reserved.
// </copyright>
// <summary></summary>
// ***********************************************************************

namespace Management.Models.Notifications
{
    using Management.Notifications;
    using Newtonsoft.Json;

    /// <summary>
    /// Class Subscription Notification
    /// </summary>
    public class SubscriptionNotification
    {
        /// <summary>
        /// Gets or sets the Application Id
        /// </summary>
        [JsonProperty(PropertyName = "applicationId", Required = Required.Always)]
        public string ApplicationId { get; set; }

        /// <summary>
        /// Gets or sets the Subscription state
        /// </summary>
        [JsonProperty(PropertyName = "state", Required = Required.Always)]
        public SubscriptionState SubscriptionState { get; set; }

        /// <summary>
        /// Gets or sets the plan
        /// </summary>
        [JsonProperty(PropertyName = "plan", Required = Required.Always)]
        public ApplicationPlan Plan { get; set; }
    }
}
