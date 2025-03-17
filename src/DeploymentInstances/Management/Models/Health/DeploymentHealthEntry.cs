//-------------------------------------------------------------------------------------
// <copyright file="DeploymentHealthEntry.cs" company="Microsoft Corporation">           
//     (c) © Microsoft Corporation. All rights reserved.  
// </copyright>                                                                
//-------------------------------------------------------------------------------------

namespace Management.Health
{
    using System;
    using Microsoft.WindowsAzure.Storage.Table;

    /// <summary>
    /// Deployment Health Entry for Storage Table
    /// </summary>
    public class DeploymentHealthEntry : TableEntity
    {
        /// <summary>
        /// Gets or sets the website name
        /// </summary>
        public string WebsiteName { get; set; }

        /// <summary>
        /// Gets or sets the overall deployment health status
        /// </summary>
        public string OverAllStatus { get; set; }
        
        /// <summary>
        /// Gets or sets the database health check parameter
        /// </summary>
        public string Database { get; set; }

        /// <summary>
        /// Gets or sets the Azure Storage health check parameter
        /// </summary>
        public string Blob { get; set; }

        /// <summary>
        /// Gets or sets the cache health
        /// </summary>
        public string Cache { get; set; }

        /// <summary>
        /// Gets or sets the local storage health
        /// </summary>
        public string LocalStorage { get; set; }

        /// <summary>
        /// Gets or sets the certificate expiry status
        /// </summary>
        public string VideoCertificate { get; set; }

        /// <summary>
        /// Gets or sets the landing page health status
        /// </summary>
        public string LandingPage { get; set; }
    }
}