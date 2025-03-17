// ***********************************************************************
// <copyright file="BulkUpdateDeploymentResult.cs" company="Microsoft Corporation">
//     Copyright (c) . All rights reserved.
// </copyright>
// <summary></summary>
// ***********************************************************************

namespace Management.Models.Deployment
{
    using Microsoft.WindowsAzure.Storage.Table;

    /// <summary>
    /// Class BulkUpdateDeploymentResult
    /// </summary>
    public class BulkUpdateDeploymentResult : TableEntity
    {
        /// <summary>
        /// Gets or sets the Website Name
        /// </summary>
        public string WebsiteName { get; set; }

        /// <summary>
        /// Gets or sets the resource group location
        /// </summary>
        public string ResourceGroupLocation { get; set; }
    }
}
