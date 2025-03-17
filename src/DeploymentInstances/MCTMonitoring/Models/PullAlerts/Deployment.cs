// <copyright file="Deployment.cs" company="Microsoft Corporation">
// Copyright (c) Microsoft Corporation. All rights reserved.
// </copyright>

namespace MCTMonitoring.Models.PullAlerts
{
    using Newtonsoft.Json;

    /// <summary>
    /// Deployment contains common deployment properties used through out PullAlert module.
    /// </summary>
    public class Deployment : IDeployment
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
