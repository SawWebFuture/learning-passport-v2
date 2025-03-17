// ***********************************************************************
// <copyright file="DeploymentHelper.cs" company="Microsoft Corporation">
//     Copyright (c) . All rights reserved.
// </copyright>
// <summary></summary>
// ***********************************************************************

namespace Management.Helpers
{
    using System.Collections.Generic;
    using System.Linq;
    using System.Threading.Tasks;
    using Management.Deployment;
    using Management.Models.Deployment;
    using Microsoft.WindowsAzure.Storage.Table;

    /// <summary>
    /// Class Deployment Helper
    /// </summary>
    public class DeploymentHelper
    {
        /// <summary>
        /// Gets the latest active deployment information based on website name, returns null if not present.
        /// </summary>
        /// <param name="websiteName">The name of website</param>
        /// <param name="deploymentInformationTable"> Deployment information table</param>
        /// <returns>Deployment</returns>
        public static async Task<Deployment> GetDeploymentBasedOnWebsiteNameAsync(string websiteName, CloudTable deploymentInformationTable)
        {
            string websiteNameFilter = TableQuery.GenerateFilterCondition(nameof(Deployment.WebsiteName), QueryComparisons.Equal, websiteName);
            string activeDeployment = TableQuery.GenerateFilterCondition(nameof(Deployment.DeploymentState), QueryComparisons.Equal, DeploymentState.Active.ToString());
            TableQuery<Deployment> deploymentInformationQuery = new TableQuery<Deployment>()
                                .Where(TableQuery.CombineFilters(websiteNameFilter, TableOperators.And, activeDeployment));

            var deployments = await deploymentInformationTable.ExecuteQuerySegmentedAsync<Deployment>(deploymentInformationQuery, null);

            if (deployments == null || deployments.Results == null || deployments.Results.Count == 0)
            {
                return null; 
            }

            return deployments.Results.OrderByDescending(deployment => deployment.Timestamp).FirstOrDefault();
        }

        /// <summary>
        /// Get filter for all deployments.
        /// </summary>
        /// <returns>Filter condition for all deployments.</returns>
        public static TableQuery<TableEntity> GetAllDeploymentsFilter()
        {
            TableQuery<TableEntity> deploymentInformationQuery = new TableQuery<TableEntity>().Take(4000)
                .Select(new List<string>()
                {
                    nameof(Deployment.PartitionKey),
                });
            return deploymentInformationQuery;
        }

        /// <summary>
        /// Gets the deployment information based on partition key, returns null if not present.
        /// </summary>
        /// <param name="partitionKey">The partition key of the deployment</param>
        /// <param name="deploymentInformationTable"> Deployment information table</param>
        /// <returns>Deployment</returns>
        public static async Task<Deployment> GetDeploymentBasedOnPartitionKeyAsync(string partitionKey, CloudTable deploymentInformationTable)
        {
            string partitionKeyFilter = TableQuery.GenerateFilterCondition(nameof(Deployment.PartitionKey), QueryComparisons.Equal, partitionKey);

            TableQuery<Deployment> deploymentInformationQuery = new TableQuery<Deployment>()
                                .Where(partitionKeyFilter);

            var deployments = await deploymentInformationTable.ExecuteQuerySegmentedAsync<Deployment>(deploymentInformationQuery, null);

            if (deployments == null || deployments.Results == null || deployments.Results.Count == 0)
            {
                return null;
            }

            return deployments.Results.OrderByDescending(deployment => deployment.Timestamp).FirstOrDefault();
        }
    }
}