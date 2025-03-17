// ***********************************************************************
// <copyright file="IManagedApplicationsManager.cs" company="Microsoft Corporation">
//     Copyright (c) . All rights reserved.
// </copyright>
// <summary></summary>
// ***********************************************************************

namespace Management.MessageProcessing.Contracts
{
    using System;
    using System.Collections.Generic;
    using System.Threading.Tasks;
    using Management.Health;
    using Management.Models.Deployment;
    using Management.Models.ManagedApplication;

    /// <summary>
    /// Interface IManagedApplicationsManager
    /// </summary>
    public interface IManagedApplicationsManager
    {
        /// <summary>
        /// Insert or update deployment data to storage tables
        /// </summary>
        /// <param name="managedApplicationId">Managed application Id</param>
        /// <param name="newDeployment">Boolean value defining whether the deployment is a new deployment</param>
        /// <param name="error">Error occurred</param>
        /// <returns>Boolean value defining whether the deployment data was successfully inserted or updated</returns>
        Task<bool> UpsertDeploymentDataToStorageTables(string managedApplicationId, bool newDeployment, string error);

        /// <summary>
        /// Insert or update deployment data to storage tables
        /// </summary>
        /// <param name="managedApplication">Managed application instance</param>
        /// <param name="newDeployment">Boolean value defining whether the deployment is a new deployment</param>
        /// <param name="error">Error occurred</param>
        /// <returns>Boolean value defining whether the deployment data was successfully inserted or updated</returns>
        Task<bool> UpsertDeploymentDataToStorageTables(ManagedApplication managedApplication, bool newDeployment, string error);

        /// <summary>
        /// Get All Deployment information
        /// </summary>
        /// <param name="functionStartTime">SyncDeployment Function Start Time.</param>
        /// <returns>Return All the rows/entities of the deploymentInformationTable With timestamp Filter.</returns>
        Task<IList<Deployment>> GetDeploymentInformationByTimeAndType(DateTime functionStartTime);

        /// <summary>
        /// Delete specified Deployment entity.
        /// </summary>
        /// <param name="applicationResourceId">Managed application Id</param>
        /// <returns>Boolean value defining if deletion of the deployment was successful or not</returns>
        Task<bool> SoftDeleteDeploymentAsync(string applicationResourceId);

        /// <summary>
        /// Get managed application parameters
        /// </summary>
        /// <param name="applicationResourceId">Managed application Id</param>
        /// <param name="newDeployment">Boolean value defining whether the deployment is a new deployment</param>
        /// <returns>Application parameters</returns>
        Task<ManagedApplication> GetManagedApplication(string applicationResourceId, bool newDeployment);

        /// <summary>
        /// Update deployment healthStatus for a website
        /// </summary>
        /// <param name="websiteName">Website name</param>
        /// <param name="healthSummary">Health status summary</param>
        /// <returns>Deployment data</returns>
        Task UpdateDeploymentHealthStatus(string websiteName, DeploymentHealthSummary healthSummary);

        /// <summary>
        /// Copy data to a secondary table
        /// </summary>
        /// <param name="deploymentInstance">Deployment instance</param>
        void CopyDeploymentDataToSecondaryTable(Deployment deploymentInstance);

        /// <summary>
        /// Get deployment data from a secondary table
        /// </summary>
        /// <param name="partitionKey">The partition key of the instance</param>
        /// <returns>The deployment data</returns>
        Task<Deployment> GetDeploymentData(string partitionKey);
    }
}
