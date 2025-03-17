// <copyright file="AlertProperties.cs" company="Microsoft Corporation">
// Copyright (c) Microsoft Corporation. All rights reserved.
// </copyright>

namespace MCTMonitoring.Models.PullAlerts.AlertManagementRP
{
    using Newtonsoft.Json;

    /// <summary>
    /// Azure resource alert properties wrapper.
    /// </summary>
    public class AlertProperties
    {
        /// <summary>
        /// Gets or sets Essentials.
        /// A set of standardized fields, common across all alert types,
        /// which describe what resource the alert is on along with additional common alert metadata (for example, severity or description).
        /// </summary>
        [JsonProperty("essentials")]
        public Essentials Essentials { get; set; }

        /// <summary>
        /// Gets or sets Context.
        /// A set of fields which describe the cause of the alert, with fields that vary based on the alert type.
        /// For example, a metric alert would have fields like the metric name and metric value in the alert context,
        /// whereas an activity log alert would have information about the event that generated the alert.
        /// </summary>
        [JsonProperty("context")]
        public dynamic Context { get; set; }
    }
}
