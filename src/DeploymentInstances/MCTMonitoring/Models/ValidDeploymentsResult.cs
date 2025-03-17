// ***********************************************************************
// <copyright file="ValidDeploymentsResult.cs" company="Microsoft Corporation">
//     Copyright (c) . All rights reserved.
// </copyright>
// <summary></summary>
// ***********************************************************************

namespace MCTMonitoring.Models
{
    using Microsoft.Azure.Cosmos.Table;

    /// <summary>
    /// Class ValidDeploymentsResult
    /// </summary>
    public class ValidDeploymentsResult : TableEntity
    {
        /// <summary>
        /// Gets or sets the application insights name
        /// </summary>
        public string ApplicationInsightsName { get; set; }

        /// <summary>
        /// Gets or sets the Managed Application name
        /// </summary>
        public string ManagedResourceGroupName { get; set; }

        /// <summary>
        /// Gets or sets the deployment priority
        /// </summary>
        public string Priority { get; set; }

        /// <summary>
        /// Gets or sets the resource group location
        /// </summary>
        public string ResourceGroupLocation { get; set; }

        /// <summary>
        /// Gets or sets the Subscription ID
        /// </summary>
        public string SubscriptionId { get; set; }

        /// <summary>
        /// Gets or sets the Website Name
        /// </summary>
        public string WebsiteName { get; set; }
    }
}
