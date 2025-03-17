// ***********************************************************************
// <copyright file="DeploymentUpdateMessage.cs" company="Microsoft Corporation">
//     Copyright (c) . All rights reserved.
// </copyright>
// <summary></summary>
// ***********************************************************************

namespace Management.Models.Deployment
{
    /// <summary>
    /// Class DeploymentUpdateMessage
    /// </summary>
    public class DeploymentUpdateMessage
    {
        /// <summary>
        /// Gets or sets the deployment name
        /// </summary>
        public string DeploymentName { get; set; }

        /// <summary>
        /// Gets or sets the function package url
        /// </summary>
        public string PackageUrl { get; set; }
    }
}
