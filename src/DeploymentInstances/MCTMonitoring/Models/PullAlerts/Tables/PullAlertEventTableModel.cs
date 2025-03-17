// <copyright file="PullAlertEventTableModel.cs" company="Microsoft Corporation">
// Copyright (c) Microsoft Corporation. All rights reserved.
// </copyright>

namespace MCTMonitoring.Models.PullAlerts.Tables
{
    using System;
    using Newtonsoft.Json;

    /// <summary>
    /// AlertEventTable class contains properties for managing single execution of pull alerts.
    /// </summary>
    public class PullAlertEventTableModel : DeploymentBaseTableModel
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="PullAlertEventTableModel"/> class.
        /// </summary>
        public PullAlertEventTableModel()
        {
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="PullAlertEventTableModel"/> class.
        /// </summary>
        /// <param name="runId">Current runId.</param>
        /// <param name="deployment">deployment details.</param>
        public PullAlertEventTableModel(string runId, DeploymentTableModel deployment)
        {
            var now = DateTime.UtcNow;
            this.RunId = runId;
            this.DeploymentRunId = Guid.NewGuid().ToString();

            this.PartitionKey = this.RunId;
            this.RowKey = this.DeploymentRunId;

            // Note: Enums are not supported as of now by table store
            // As a result they are not stored as part of object in table store.
            this.Status = PullAlertEventStatus.Created.ToString();
            this.UpdatedTime = now;
            this.PopulateDeploymentFields(deployment);
        }

        /// <summary>
        /// Gets or sets runId. It is used to correlate all the activities for a single execution of pull alerts.
        /// </summary>
        [JsonProperty("runId")]
        public string RunId { get; set; }

        /// <summary>
        /// Gets or sets deploymentRunId. It is used to correlate all the activities pull alert activities done for a single deployment.
        /// </summary>
        [JsonProperty("deploymentRunId")]
        public string DeploymentRunId { get; set; }

        /// <summary>
        /// Gets or sets status.
        /// Checkout <see cref="PullAlertEventStatus"/> enum for possible values.
        /// </summary>
        [JsonProperty("status")]
        public string Status { get; set; }

        /// <summary>
        /// Gets or sets pull deployment alerts api call start time.
        /// </summary>
        [JsonProperty("pullDeploymentAlertsApiCallStartTime")]
        public DateTime? PullDeploymentAlertsApiCallStartTime { get; set; }

        /// <summary>
        /// Gets or sets pull deployment alerts api call end time.
        /// </summary>
        [JsonProperty("pullDeploymentAlertsApiCallEndTime")]
        public DateTime? PullDeploymentAlertsApiCallEndTime { get; set; }

        /// <summary>
        /// Gets or sets number of alerts pull by the current run.
        /// </summary>
        [JsonProperty("numberOfAlertsPulled")]
        public int NumberOfAlertsPulled { get; set; }

        /// <summary>
        /// Gets or sets row update time.
        /// </summary>
        [JsonProperty("updatedTime")]
        public DateTime UpdatedTime { get; set; }

        /// <summary>
        /// PopulateDeploymentFields populates deployment specific properties.
        /// </summary>
        /// <param name="deployment">Common deployment object containing deployment specific properties.</param>
        private void PopulateDeploymentFields(DeploymentTableModel deployment)
        {
            this.SubscriptionId = deployment.SubscriptionId;

            this.ResourceGroupName = deployment.ResourceGroupName;

            this.ManagedResourceGroupName = deployment.ManagedResourceGroupName;

            this.ResourceGroupLocation = deployment.ResourceGroupLocation;

            this.Priority = deployment.Priority;

            this.WebsiteName = deployment.WebsiteName;

            this.PackageVersion = deployment.PackageVersion;

            this.HealthStatus = deployment.HealthStatus;

            this.ManagedResourcesStatus = deployment.ManagedResourcesStatus;
        }
    }
}
