// ***********************************************************************
// <copyright file="DeploymentLogsQueueMessage.cs" company="Microsoft Corporation">
//     Copyright (c) . All rights reserved.
// </copyright>
// <summary></summary>
// ***********************************************************************

namespace Management.Models.Deployment
{
    /// <summary>
    /// Class DeploymentLogsQueueMessage
    /// </summary>
    public class DeploymentLogsQueueMessage
    {
        /// <summary>
        /// Gets or sets the website name
        /// </summary>
        public string WebsiteName { get; set; }

        /// <summary>
        /// Gets or sets the deployment logs
        /// </summary>
        public DeploymentLogs DeploymentLogs { get; set; }
    }
}
