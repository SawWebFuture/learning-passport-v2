// <copyright file="Alert.cs" company="Microsoft Corporation">
// Copyright (c) Microsoft Corporation. All rights reserved.
// </copyright>

namespace MCTMonitoring.Models.PullAlerts.AlertManagementRP
{
    using Newtonsoft.Json;

    /// <summary>
    /// Alerts object returned by AlertManagement resource provider api call.
    /// </summary>
    public class Alert
    {
        /// <summary>
        /// Gets or sets alert resource id.
        /// Eg: "/subscriptions/{subscriptionId}/resourcegroups/{resourceGroupName}/providers/Microsoft.AlertsManagement/{alertUniqueIdentifier}",
        /// </summary>
        [JsonProperty("id")]
        public string Id { get; set; }

        /// <summary>
        /// Gets or sets alert resource name.
        /// Eg: "sql_db_cpu_usage_alert".
        /// </summary>
        [JsonProperty("name")]
        public string Name { get; set; }

        /// <summary>
        /// Gets or sets alert resource type.
        /// "Microsoft.AlertsManagement/alerts".
        /// </summary>
        [JsonProperty("type")]
        public string Type { get; set; }

        /// <summary>
        /// Gets or sets alert resource properties.
        /// </summary>
        [JsonProperty("properties")]
        public AlertProperties Properties { get; set; }
    }
}
