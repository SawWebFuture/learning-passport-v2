// ***********************************************************************
// <copyright file="BulkUpdateDeploymentsMessage.cs" company="Microsoft Corporation">
//     Copyright (c) . All rights reserved.
// </copyright>
// <summary></summary>
// ***********************************************************************

namespace Management.Models.Deployment
{
    using System;
    using System.Collections.Generic;
    using Management.Deployment;

    /// <summary>
    /// Class Bulk Update Deployments Message
    /// </summary>
    public class BulkUpdateDeploymentsMessage
    {
        /// <summary>
        /// Gets or sets the selector type
        /// </summary>
        public BulkUpdateSelectorType? SelectorType { get; set; }

        /// <summary>
        /// Gets or sets the selector priority
        /// </summary>
        public Priority? Priority { get; set; }

        /// <summary>
        /// Gets or sets the selector identity
        /// </summary>
        public IdentityType? Identity { get; set; }

        /// <summary>
        /// Gets or sets the selector start time type
        /// </summary>
        public BulkUpdateStartTime? StartTimeType { get; set; }

        /// <summary>
        /// Gets or sets the selector region
        /// </summary>
        public string Region { get; set; }

        /// <summary>
        /// Gets or sets the list of deployments to update, by their name
        /// </summary>
        public List<string> DeploymentNames { get; set; }

        /// <summary>
        /// Gets or sets the Package URL
        /// </summary>
        public string PackageUrl { get; set; }

        /// <summary>
        /// Gets or sets the Start time
        /// </summary>
        public DateTime? StartTime { get; set; }
    }
}
