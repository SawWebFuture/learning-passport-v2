// ***********************************************************************
// <copyright file="ManagedResourcesStatus.cs" company="Microsoft Corporation">
//     Copyright (c) . All rights reserved.
// </copyright>
// <summary></summary>
// ***********************************************************************

namespace Management.Models.ManagedApplication
{
    using Management.ManagedApplication;

    /// <summary>
    /// Class ManagedResourcesStatus
    /// </summary>
    public class ManagedResourcesStatus
    {
        /// <summary>
        /// Gets or sets the App Service status
        /// </summary>
        public string AppService { get; set; }

        /// <summary>
        /// Gets or sets the App Service staging slot status
        /// </summary>
        public string AppServiceStagingSlot { get; set; }

        /// <summary>
        /// Gets or sets the function app status
        /// </summary>
        public string FunctionApp { get; set; }

        /// <summary>
        /// Gets or sets the SQL server status
        /// </summary>
        public string SQLServer { get; set; }

        /// <summary>
        /// Gets or sets the production database status
        /// </summary>
        public string ProductionDatabase { get; set; }

        /// <summary>
        /// Gets or sets the staging database status
        /// </summary>
        public string StagingDatabase { get; set; }

        /// <summary>
        /// Gets or sets the key vault status
        /// </summary>
        public string KeyVault { get; set; }

        /// <summary>
        /// Gets or sets the application insights status
        /// </summary>
        public string ApplicationInsights { get; set; }

        /// <summary>
        /// Gets or sets the CDN profile status
        /// </summary>
        public string CDNProfile { get; set; }

        /// <summary>
        /// Gets or sets the CDN endpoint status
        /// </summary>
        public string CDNEndpoint { get; set; }

        /// <summary>
        /// Gets or sets the Media service status
        /// </summary>
        public string MediaServices { get; set; }

        /// <summary>
        /// Gets or sets the streaming endpoint status
        /// </summary>
        public string StreamingEndpoint { get; set; }

        /// <summary>
        /// Gets or sets the storage account status
        /// </summary>
        public string StorageAccount { get; set; }

        /// <summary>
        /// Gets or sets the front door status
        /// </summary>
        public string FrontDoor { get; set; }
    }
}
