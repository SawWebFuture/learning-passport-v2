// <copyright file="CreateIcMsMessage.cs" company="Microsoft Corporation">
// Copyright (c) Microsoft Corporation. All rights reserved.
// </copyright>

namespace MCTMonitoring.Models.PullAlerts.Messages
{
    using Newtonsoft.Json;

    /// <summary>
    /// CreateIcMsMessage triggers CreateIcms Azure function.
    /// </summary>
    public class CreateIcMsMessage
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="CreateIcMsMessage"/> class.
        /// </summary>
        /// <param name="runId">Current runId.</param>
        /// <param name="totalNumberOfAlerts">Total number of alerts fetched from all the deployments for current run.</param>
        public CreateIcMsMessage(string runId, int totalNumberOfAlerts)
        {
            this.RunId = runId;
            this.TotalNumberOfAlerts = totalNumberOfAlerts;
        }

        /// <summary>
        /// Gets or sets runId.
        /// Current runId.
        /// </summary>
        [JsonProperty("runId")]
        public string RunId { get; set; }

        /// <summary>
        /// Gets or sets totalNumberOfAlerts.
        /// Total number of alerts fetched from all the deployments for current run.
        /// </summary>
        [JsonProperty("totalNumberOfAlerts")]
        public int TotalNumberOfAlerts { get; set; }
    }
}
