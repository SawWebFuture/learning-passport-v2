// <copyright file="DeploymentBaseTableModel.cs" company="Microsoft Corporation">
// Copyright (c) Microsoft Corporation. All rights reserved.
// </copyright>

namespace MCTMonitoring.Models.PullAlerts.Tables
{
    using Microsoft.Azure.Cosmos.Table;
    using Newtonsoft.Json;

    /// <summary>
    /// DeploymentBaseTableModel contains common deployment table properties used in PullAlert module.
    /// </summary>
    public class DeploymentBaseTableModel : TableEntity, IDeployment
    {
        /// <inheritdoc/>
        [JsonProperty("subscriptionId")]
        public string SubscriptionId { get; set; }

        /// <inheritdoc/>
        [JsonProperty("resourceGroupName")]
        public string ResourceGroupName { get; set; }

        /// <inheritdoc/>
        [JsonProperty("managedResourceGroupName")]
        public string ManagedResourceGroupName { get; set; }

        /// <inheritdoc/>
        [JsonProperty("resourceGroupLocation")]
        public string ResourceGroupLocation { get; set; }

        /// <inheritdoc/>
        [JsonProperty("priority")]
        public string Priority { get; set; }

        /// <inheritdoc/>
        [JsonProperty("websiteName")]
        public string WebsiteName { get; set; }

        /// <inheritdoc/>
        [JsonProperty("packageVersion")]
        public string PackageVersion { get; set; }

        /// <inheritdoc/>
        [JsonProperty("healthStatus")]
        public string HealthStatus { get; set; }

        /// <inheritdoc/>
        [JsonProperty("managedResourcesStatus")]
        public string ManagedResourcesStatus { get; set; }
    }
}
