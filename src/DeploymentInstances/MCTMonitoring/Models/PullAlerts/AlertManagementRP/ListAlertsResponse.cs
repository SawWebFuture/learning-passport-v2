// <copyright file="ListAlertsResponse.cs" company="Microsoft Corporation">
// Copyright (c) Microsoft Corporation. All rights reserved.
// </copyright>

namespace MCTMonitoring.Models.PullAlerts.AlertManagementRP
{
    using System.Collections.Generic;
    using Newtonsoft.Json;

    /// <summary>
    /// Azure listing api response.
    /// </summary>
    public class ListAlertsResponse
    {
        /// <summary>
        /// Gets or sets value.
        /// Array of alert objects returned as part of listing api response.
        /// </summary>
        [JsonProperty("value")]
        public IList<Alert> Value { get; set; }

        /// <summary>
        /// Gets or sets nextLink.
        /// Link to next set of results.
        /// </summary>
        [JsonProperty("nextLink")]
        public string NextLink { get; set; }
    }
}
