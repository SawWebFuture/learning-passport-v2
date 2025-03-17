// ***********************************************************************
// <copyright file="DeploymentHealth.cs" company="Microsoft Corporation">
//     (c) © 2012 Microsoft. All rights reserved.
// </copyright>
// <summary></summary>
// ***********************************************************************

namespace DeploymentHealthCheckJob.Models
{
    using System;
    using System.Collections.Generic;
    using System.Linq;
    using System.Web;

    /// <summary>
    /// DeploymentHealth.cs class
    /// </summary>
    public class DeploymentHealth
    {
        /// <summary>
        /// Gets or sets DeploymentName
        /// </summary>
        public string DeploymentName { get; set; }

        /// <summary>
        /// Gets or sets DeploymentURL
        /// </summary>
        public string DeploymentURL { get; set; }

        /// <summary>
        /// Gets or sets DatabaseHealth
        /// </summary>
        public string DatabaseHealth { get; set; }

        /// <summary>
        /// Gets or sets AzureStorageHealth
        /// </summary>
        public string AzureStorageHealth { get; set; }

        /// <summary>
        /// Gets or sets HomePageHealth
        /// </summary>
        public string HomePageHealth { get; set; }

        /// <summary>
        /// Gets or sets ConsolidatedError
        /// </summary>
        public string ConsolidatedError { get; set; }

        /// <summary>
        /// Gets or sets Deployment State
        /// </summary>
        public string DeploymentState { get; set; }

        /// <summary>
        /// Gets or sets the major deployment version
        /// </summary>
        public string Version { get; set; }

        /// <summary>
        /// Gets or sets the minor app version
        /// </summary>
        public string AppVersion { get; set; }

        /// <summary>
        /// Gets or sets the minor database version
        /// </summary>
        public string DatabaseVersion { get; set; }

        /// <summary>
        /// Gets or sets HomePageHealth
        /// </summary>
        public string AppStoreListing { get; set; }
    }
}