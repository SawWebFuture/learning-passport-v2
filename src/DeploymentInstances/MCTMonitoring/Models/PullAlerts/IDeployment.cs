// <copyright file="IDeployment.cs" company="Microsoft Corporation">
// Copyright (c) Microsoft Corporation. All rights reserved.
// </copyright>

namespace MCTMonitoring.Models
{
    /// <summary>
    /// IDeployment contains common deployment properties used through out PullAlert module.
    /// </summary>
    public interface IDeployment
    {
        /// <summary>
        /// Gets or sets deployment subscription id.
        /// </summary>
        string SubscriptionId { get; set; }

        /// <summary>
        /// Gets or sets name of the resource group.
        /// </summary>
        string ResourceGroupName { get; set; }

        /// <summary>
        /// Gets or sets name of the managed resource group.
        /// </summary>
        string ManagedResourceGroupName { get; set; }

        /// <summary>
        /// Gets or sets location of resource group.
        /// Eg: centralus.
        /// </summary>
        string ResourceGroupLocation { get; set; }

        /// <summary>
        /// Gets or sets current deployment priority.
        /// </summary>
        string Priority { get; set; }

        /// <summary>
        /// Gets or sets website name.
        /// Eg: devsangam.
        /// </summary>
        string WebsiteName { get; set; }

        /// <summary>
        /// Gets or sets current MCT package version Eg: 1.7.4.
        /// </summary>
        string PackageVersion { get; set; }

        /// <summary>
        /// Gets or sets overall health status.
        /// Eg: {
        ///         "OverAllStatus":"Green",
        ///         "DatabaseStatus":"Green",
        ///         "BlobStatus":"Green",
        ///         "CacheStatus":"Green",
        ///         "LocalStorageStatus":"Green",
        ///         "CertificateExpiryDate":"4/15/2022 5:20:06 AM",
        ///         "LandingPageStatus":"Green"
        /// }.
        /// </summary>
        string HealthStatus { get; set; }

        /// <summary>
        /// Gets or sets managed resources health status.
        /// Eg: {
        ///         "AppService":"OK",
        ///         "AppServiceStagingSlot":"OK",
        ///         "FunctionApp":"OK",
        ///         "SQLServer":"OK",
        ///         "ProductionDatabase":"OK",
        ///         "StagingDatabase":"OK",
        ///         "KeyVault":"OK",
        ///         "ApplicationInsights":"OK",
        ///         "CDNProfile":"OK",
        ///         "CDNEndpoint":"OK",
        ///         "MediaServices":"OK",
        ///         "StreamingEndpoint":"OK",
        ///         "StorageAccount":"OK",
        ///         "FrontDoor":"OK"
        /// }.
        /// </summary>
        string ManagedResourcesStatus { get; set; }
    }
}
