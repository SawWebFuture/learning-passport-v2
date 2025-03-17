// <copyright file="PullAlertsMessage.cs" company="Microsoft Corporation">
// Copyright (c) Microsoft Corporation. All rights reserved.
// </copyright>

namespace MCTMonitoring.Models.PullAlerts.Messages
{
    using System;
    using Newtonsoft.Json;

    /// <summary>
    /// PullAlertsMessage used to trigger PullAlerts.
    /// </summary>
    public class PullAlertsMessage
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="PullAlertsMessage"/> class.
        /// </summary>
        /// <param name="runId">Current runId.</param>
        /// <param name="startTime">Fetch alerts between start time.</param>
        /// <param name="endTime">Fetch alerts between end time.</param>
        public PullAlertsMessage(string runId, DateTime startTime, DateTime endTime)
        {
            this.RunId = runId;
            this.StartTime = startTime;
            this.EndTime = endTime;
        }

        /// <summary>
        /// Gets or sets current runId.
        /// </summary>
        [JsonProperty("runId")]
        public string RunId { get; set; }

        /// <summary>
        /// Gets or sets StartTime.
        /// Fetch alerts between start time.
        /// </summary>
        [JsonProperty("startTime")]
        public DateTime StartTime { get; set; }

        /// <summary>
        /// Gets or sets EndTime.
        /// Fetch alerts between end time.
        /// </summary>
        [JsonProperty("endTime")]
        public DateTime EndTime { get; set; }
    }
}