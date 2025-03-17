// ***********************************************************************
// <copyright file="DeploymentLogs.cs" company="Microsoft Corporation">
//     Copyright (c) . All rights reserved.
// </copyright>
// <summary></summary>
// ***********************************************************************

namespace Management.Models.Deployment
{
    /// <summary>
    /// Class DeploymentLogs
    /// </summary>
    public class DeploymentLogs
    {
        /// <summary>
        /// Gets or sets the Id
        /// </summary>
        public string Id { get; set; }

        /// <summary>
        /// Gets or sets the logs
        /// </summary>
        public Log[] Logs { get; set; }
    }
}
