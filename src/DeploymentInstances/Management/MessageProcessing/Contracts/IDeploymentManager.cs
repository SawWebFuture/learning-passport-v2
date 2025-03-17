// ***********************************************************************
// <copyright file="IDeploymentManager.cs" company="Microsoft Corporation">
//     Copyright (c) . All rights reserved.
// </copyright>
// <summary></summary>
// ***********************************************************************

namespace Management.MessageProcessing.Contracts
{
    using System.Collections.Generic;
    using System.Threading.Tasks;
    using Management.Deployment;
    using Management.Models.Deployment;
    using Microsoft.ApplicationInsights;
    using Microsoft.Azure.WebJobs;

    /// <summary>
    /// Interface IDeploymentManager
    /// </summary>
    public interface IDeploymentManager
    {
        /// <summary>
        /// Update deployment
        /// </summary>
        /// <param name="deploymentUpdateMessage">Deployment update message</param>
        /// <returns>Boolean value defining whether the deployment update was successfully started</returns>
        Task<bool> UpdateDeployment(string deploymentUpdateMessage);

        /// <summary>
        /// Bulk Update deployment
        /// </summary>
        /// <param name="bulkDeploymentUpdateMessage">Bulk update deployments message</param>
        /// <returns>Boolean value defining whether the bulk deployment update was successfully triggered</returns>
        Task<BulkUpdateStatus> BulkUpdateDeployments(string bulkDeploymentUpdateMessage);

        /// <summary>
        /// Sync deployment data
        /// </summary>
        /// <param name="subscriptionId">The subscription Id for the deplyoments to be synced</param>
        /// <param name="telemetryClient">The Telemetry Client</param>
        /// <returns>Sync status</returns>
        Task<SyncDeploymentStatus> SyncDeploymentData(string subscriptionId, TelemetryClient telemetryClient);

        /// <summary>
        /// Get all deployments
        /// </summary>
        /// <returns>List of deployments</returns>
        Task<List<BulkUpdateDeploymentResult>> GetAllDeploymentsAsync();

        /// <summary>
        /// Sync current deployments with storage table deployments
        /// </summary>
        /// <param name="telemetryClient">The Telemetry Client</param>
        /// <param name="deploymentsToSyncQueue">Queue for syncing deployments</param>
        /// <returns>Sync status</returns>
        Task<SyncDeploymentStatus> SyncDeployments(TelemetryClient telemetryClient, ICollector<string> deploymentsToSyncQueue);
    }
}
