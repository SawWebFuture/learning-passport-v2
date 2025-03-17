// ***********************************************************************
// <copyright file="Deployment.cs" company="Microsoft Corporation">
//     Copyright (c) . All rights reserved.
// </copyright>
// <summary></summary>
// ***********************************************************************

namespace Management.Models.Deployment
{
    /// <summary>
    /// Class Deployment
    /// </summary>
    public class Deployment : DeploymentBase
    {
        /// <summary>
        /// Gets or sets the Contact addresses
        /// </summary>
        public string Contact { get; set; }

        /// <summary>
        /// Gets or sets the function app's name
        /// </summary>
        public string FunctionAppName { get; set; }

        /// <summary>
        /// Gets or sets the Tenant ID
        /// </summary>
        public string TenantId { get; set; }

        /// <summary>
        /// Gets or sets the Object ID
        /// </summary>
        public string ObjectId { get; set; }

        /// <summary>
        /// Gets or sets the SQL Server name
        /// </summary>
        public string SQLServerName { get; set; }

        /// <summary>
        /// Gets or sets the production database name
        /// </summary>
        public string ProductionDatabaseName { get; set; }

        /// <summary>
        /// Gets or sets the staging database name
        /// </summary>
        public string StagingDatabaseName { get; set; }

        /// <summary>
        /// Gets or sets the Key Vault name
        /// </summary>
        public string KeyVaultName { get; set; }

        /// <summary>
        /// Gets or sets the application insights name
        /// </summary>
        public string ApplicationInsightsName { get; set; }

        /// <summary>
        /// Gets or sets the CDN profile name
        /// </summary>
        public string CDNProfileName { get; set; }

        /// <summary>
        /// Gets or sets the Media Services account name
        /// </summary>
        public string MediaServicesName { get; set; }

        /// <summary>
        /// Gets or sets the Storage account name
        /// </summary>
        public string StorageAccountName { get; set; }
    }
}
