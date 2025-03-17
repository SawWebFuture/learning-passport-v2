// <copyright file="Essentials.cs" company="Microsoft Corporation">
// Copyright (c) Microsoft Corporation. All rights reserved.
// </copyright>

namespace MCTMonitoring.Models.PullAlerts.AlertManagementRP
{
    using System;
    using Newtonsoft.Json;

    /// <summary>
    /// Essentials: A set of standardized fields, common across all alert types,
    /// which describe what resource the alert is on along with additional common alert metadata (for example, severity or description).
    /// </summary>
    public class Essentials
    {
        /// <summary>
        /// Gets or sets severity of the alert. Possible values: Sev0, Sev1, Sev2, Sev3, or Sev4.
        /// </summary>
        [JsonProperty("severity")]
        public string Severity { get; set; }

        /// <summary>
        /// Gets or sets SignalType.
        /// Identifies the signal on which the alert rule was defined. Possible values: Metric, Log, or Activity Log.
        /// </summary>
        [JsonProperty("signalType")]
        public string SignalType { get; set; }

        /// <summary>
        /// Gets or sets current state of alert.
        /// Eg: New.
        /// </summary>
        [JsonProperty("alertState")]
        public string AlertState { get; set; }

        /// <summary>
        /// Gets or sets MonitorCondition.
        /// When an alert fires, the alert's monitor condition is set to Fired.
        /// When the underlying condition that caused the alert to fire clears, the monitor condition is set to Resolved.
        /// </summary>
        [JsonProperty("monitorCondition")]
        public string MonitorCondition { get; set; }

        /// <summary>
        /// Gets or sets MonitorService.
        /// The monitoring service or solution that generated the alert.
        /// The fields for the alert context are dictated by the monitoring service.
        /// </summary>
        [JsonProperty("monitorService")]
        public string MonitorService { get; set; }

        /// <summary>
        /// Gets or sets alerts target resource id.
        /// </summary>
        [JsonProperty("targetResource")]
        public string TargetResource { get; set; }

        /// <summary>
        /// Gets or sets alerts target resource name.
        /// </summary>
        [JsonProperty("targetResourceName")]
        public string TargetResourceName { get; set; }

        /// <summary>
        /// Gets or sets alerts target resource group name.
        /// </summary>
        [JsonProperty("targetResourceGroup")]
        public string TargetResourceGroup { get; set; }

        /// <summary>
        /// Gets or sets alerts target resource type.
        /// </summary>
        [JsonProperty("targetResourceType")]
        public string TargetResourceType { get; set; }

        /// <summary>
        /// Gets or sets sourceCreatedId.
        /// </summary>
        [JsonProperty("sourceCreatedId")]
        public string SourceCreatedId { get; set; }

        /// <summary>
        /// Gets or sets the name of the alert rule that generated the alert instance.
        /// </summary>
        [JsonProperty("alertRule")]
        public string AlertRule { get; set; }

        /// <summary>
        /// Gets or sets smartGroupId.
        /// </summary>
        [JsonProperty("smartGroupId")]
        public string SmartGroupId { get; set; }

        /// <summary>
        /// Gets or sets smartGroupingReason.
        /// </summary>
        [JsonProperty("smartGroupingReason")]
        public string SmartGroupingReason { get; set; }

        /// <summary>
        /// Gets or sets startDateTime.
        /// </summary>
        [JsonProperty("startDateTime")]
        public DateTime StartDateTime { get; set; }

        /// <summary>
        /// Gets or sets lastModifiedDateTime.
        /// </summary>
        [JsonProperty("lastModifiedDateTime")]
        public DateTime LastModifiedDateTime { get; set; }

        /// <summary>
        /// Gets or sets monitorConditionResolvedDateTime.
        /// </summary>
        [JsonProperty("monitorConditionResolvedDateTime")]
        public DateTime MonitorConditionResolvedDateTime { get; set; }

        /// <summary>
        /// Gets or sets lastModifiedUserName.
        /// </summary>
        [JsonProperty("lastModifiedUserName")]
        public string LastModifiedUserName { get; set; }

        /// <summary>
        /// Gets or sets actionStatus.
        /// </summary>
        [JsonProperty("actionStatus")]
        public ActionStatus ActionStatus { get; set; }

        /// <summary>
        /// Gets or sets description, as defined in the alert rule.
        /// </summary>
        [JsonProperty("description")]
        public string Description { get; set; }
    }
}
