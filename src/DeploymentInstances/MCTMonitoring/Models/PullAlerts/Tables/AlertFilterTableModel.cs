// <copyright file="AlertFilterTableModel.cs" company="Microsoft Corporation">
// Copyright (c) Microsoft Corporation. All rights reserved.
// </copyright>

namespace MCTMonitoring.Models.PullAlerts
{
    using Microsoft.Azure.Cosmos.Table;
    using Newtonsoft.Json;

    /// <summary>
    /// AlertFilterTableModel contains alert filtering rules.
    /// </summary>
    public class AlertFilterTableModel : TableEntity
    {
        /// <summary>
        /// Gets or sets query.
        /// Query to be executed on Kusto.
        /// </summary>
        [JsonProperty("query")]
        public string Query { get; set; }

        /// <summary>
        /// Gets or sets icmSeverity
        /// Severity of IcMs created by this rule.
        /// </summary>
        [JsonProperty("icmSeverity")]
        public int IcmSeverity { get; set; } = 3;

        /// <summary>
        /// Gets or sets correlationType.
        /// Select IcM correalationId generation logic.
        /// </summary>
        [JsonProperty("correlationType")]
        public CorrelationType CorrelationType { get; set; }

        /// <summary>
        /// Gets or sets a value
        /// Indicating whether current rule is active or not.
        /// </summary>
        [JsonProperty("isActive")]
        public bool IsActive { get; set; }
    }
}
