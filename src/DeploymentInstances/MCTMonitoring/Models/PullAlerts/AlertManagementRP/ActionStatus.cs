// <copyright file="ActionStatus.cs" company="Microsoft Corporation">
// Copyright (c) Microsoft Corporation. All rights reserved.
// </copyright>

namespace MCTMonitoring.Models.PullAlerts.AlertManagementRP
{
    using Newtonsoft.Json;

    /// <summary>
    /// ActionStatus.
    /// </summary>
    public class ActionStatus
    {
        /// <summary>
        /// Boolean flag indicating whether alert action is suppressed.
        /// </summary>
        [JsonProperty("isSuppressed")]
        public bool IsSuppressed { get; set; }
    }
}