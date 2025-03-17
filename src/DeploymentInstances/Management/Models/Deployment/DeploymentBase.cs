// ***********************************************************************
// <copyright file="DeploymentBase.cs" company="Microsoft Corporation">
//     Copyright (c) . All rights reserved.
// </copyright>
// <summary></summary>
// ***********************************************************************

namespace Management.Models.Deployment
{
    using System;
    using Microsoft.WindowsAzure.Storage.Table;

    /// <summary>
    /// Class Deployment base
    /// </summary>
    public class DeploymentBase : TableEntity
    {
        /// <summary>
        /// Gets or sets the Website Name
        /// </summary>
        public string WebsiteName { get; set; }

        /// <summary>
        /// Gets or sets the Organization name
        /// </summary>
        public string OrganizationName { get; set; }

        /// <summary>
        /// Gets or sets the 
        /// </summary>
        public string Identity { get; set; }

        /// <summary>
        /// Gets or sets the template provisioning status
        /// </summary>
        public string ProvisioningStatus { get; set; }

        /// <summary>
        /// Gets or sets the Subscription ID
        /// </summary>
        public string SubscriptionId { get; set; }

        /// <summary>
        /// Gets or sets the resource group name
        /// </summary>
        public string ResourceGroupName { get; set; }

        /// <summary>
        /// Gets or sets the Managed Application name
        /// </summary>
        public string ManagedResourceGroupName { get; set; }

        /// <summary>
        /// Gets or sets the managed application name
        /// </summary>
        public string ManagedApplicationName { get; set; }

        /// <summary>
        /// Gets or sets the resource group location
        /// </summary>
        public string ResourceGroupLocation { get; set; }

        /// <summary>
        /// Gets or sets the Managed application Id
        /// </summary>
        public string Id { get; set; }

        /// <summary>
        /// Gets or sets the created date-time
        /// </summary>
        public DateTime? CreatedDateTime { get; set; }

        /// <summary>
        /// Gets or sets the deployment type
        /// </summary>
        public string DeploymentType { get; set; }

        /// <summary>
        /// Gets or sets the deployment priority
        /// </summary>
        public string Priority { get; set; }

        /// <summary>
        /// Gets or sets the deployment state
        /// </summary>
        public string DeploymentState { get; set; }

        /// <summary>
        /// Gets or sets the version for major updates.
        /// </summary>
        public string PackageVersion { get; set; }

        /// <summary>
        /// Gets or sets the update date of the web app
        /// </summary>
        public string ServiceUpdateDate { get; set; }

        /// <summary>
        /// Gets or sets the database update date
        /// </summary>
        public string DatabaseUpdateDate { get; set; }

        /// <summary>
        /// Gets or sets the managed resource group status
        /// </summary>
        public string ManagedResourceGroupStatus { get; set; }

        /// <summary>
        /// Gets or sets the managed resources' status
        /// </summary>
        public string ManagedResourcesStatus { get; set; }

        /// <summary>
        /// Gets or sets the deployment's health status
        /// </summary>
        public string HealthStatus { get; set; }

        /// <summary>
        /// Gets or sets the build date of the web app
        /// </summary>
        public string ServiceBuildDate { get; set; }

        /// <summary>
        /// Gets or sets the database build date
        /// </summary>
        public string DatabaseBuildDate { get; set; }

        /// <summary>
        /// Gets or sets the Custom Domain
        /// </summary>
        public string CustomDomain { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether this instance is teams deployment.
        /// </summary>
        public bool? IsTeamsDeployment { get; set; }
    }
}
