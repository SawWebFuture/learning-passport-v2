// ***********************************************************************
// <copyright file="SyncDeploymentStatus.cs" company="Microsoft Corporation">
//     Copyright (c) . All rights reserved.
// </copyright>
// <summary></summary>
// ***********************************************************************

namespace Management.Models.Deployment
{
    using System.Collections.Generic;
    using Management.Deployment;

    /// <summary>
    /// Class SyncDeploymentStatus
    /// </summary>
    public class SyncDeploymentStatus
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="SyncDeploymentStatus" /> class
        /// </summary>
        /// <param name="status">Bulk update status</param>
        /// <param name="invalidDeployments">List of deployments which could not be synced</param>
        public SyncDeploymentStatus(Status status, List<string> invalidDeployments = null)
        {
            this.Status = status;
            this.InvalidDeployments = invalidDeployments;
        }

        /// <summary>
        /// Gets or sets a value indicating whether the sync was successfully
        /// </summary>
        public Status Status { get; set; }

        /// <summary>
        /// Gets or sets the list of deployments which could not be synced
        /// </summary>
        public List<string> InvalidDeployments { get; set; }
    }
}
