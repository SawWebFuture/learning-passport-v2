// ***********************************************************************
// <copyright file="IHealthManager.cs" company="Microsoft Corporation">
//     Copyright (c) . All rights reserved.
// </copyright>
// <summary></summary>
// ***********************************************************************

namespace Management.MessageProcessing.Contracts
{
    using System.Threading.Tasks;
    using Management.Health;

    /// <summary>
    /// Interface IHealthManager
    /// </summary>
    public interface IHealthManager
    {
        /// <summary>
        /// Insert health record
        /// </summary>
        /// <param name="healthStatus">health status</param>
        /// <param name="websiteName">Website name</param>
        /// <returns>Task for recording health information</returns>
        Task InsertHealthRecord(DeploymentHealth healthStatus, string websiteName);

        /// <summary>
        /// Get health status of a website
        /// </summary>
        /// <param name="websiteName">Website name</param>
        /// <returns>Health Information</returns>
        DeploymentHealth GetHealthStatus(string websiteName);
    }
}
