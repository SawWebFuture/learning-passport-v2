// <copyright file="DeploymentTableHelper.cs" company="Microsoft Corporation">
// Copyright (c) Microsoft Corporation. All rights reserved.
// </copyright>

namespace MCTMonitoring.Helper
{
    using System.Collections.Generic;
    using System.Threading.Tasks;
    using Management.Deployment;
    using Management.Notifications;
    using MCTMonitoring.Models;
    using MCTMonitoring.Models.PullAlerts.Tables;
    using Microsoft.Azure.Cosmos.Table;
    using Deployment = Management.Models.Deployment.Deployment;

    /// <summary>
    /// Common helper class for obtaining deployments related information.
    /// </summary>
    public class DeploymentTableHelper
    {
        /// <summary>
        /// Get list of valid deployments
        /// </summary>
        /// <param name="deploymentInformationTable">Deployment Table</param>
        /// <returns>List of valid deployments</returns>
        public static async Task<List<ValidDeploymentsResult>> GetValidDeployments(CloudTable deploymentInformationTable)
        {
            var query = GetValidDeploymentsFilter();
            TableContinuationToken continuationToken = null;
            var validDeployments = new List<ValidDeploymentsResult>();

            do
            {
                var queryResult = await deploymentInformationTable.ExecuteQuerySegmentedAsync(query, continuationToken);
                continuationToken = queryResult.ContinuationToken;
                validDeployments.AddRange(queryResult.Results);
            }
            while (continuationToken != null);

            return validDeployments;
        }

        /// <summary>
        /// Get list of valid deployment models
        /// </summary>
        /// <param name="deploymentInformationTable">Deployment Table</param>
        /// <returns>List of valid deployment models</returns>
        public static async Task<List<DeploymentTableModel>> GetValidDeploymentModels(CloudTable deploymentInformationTable)
        {
            var query = ValidDeploymentsSelectedFieldsQuery();
            TableContinuationToken continuationToken = null;
            var validDeploymentModels = new List<DeploymentTableModel>();

            do
            {
                var queryResult = await deploymentInformationTable.ExecuteQuerySegmentedAsync(query, continuationToken);
                continuationToken = queryResult.ContinuationToken;
                validDeploymentModels.AddRange(queryResult.Results);
            }
            while (continuationToken != null);

            return validDeploymentModels;
        }

        /// <summary>
        /// Get filter for valid deployments.
        /// </summary>
        /// <returns>Filter condition for valid deployments.</returns>
        private static TableQuery<ValidDeploymentsResult> GetValidDeploymentsFilter()
        {
            var validDeploymentsQuery = ValidDeploymentsFilter();

            TableQuery<ValidDeploymentsResult> deploymentInformationQuery = new TableQuery<ValidDeploymentsResult>()
                .Where(validDeploymentsQuery)
                .Select(new List<string>()
                {
                    nameof(Deployment.ApplicationInsightsName),
                    nameof(Deployment.ManagedResourceGroupName),
                    nameof(Deployment.Priority),
                    nameof(Deployment.ResourceGroupLocation),
                    nameof(Deployment.SubscriptionId),
                    nameof(Deployment.WebsiteName),
                });

            return deploymentInformationQuery;
        }

        /// <summary>
        /// Return TableQuery filtering out only valid deployments i.e
        /// ProvisioningStatus==Succeeded or DeploymentType==Custom
        /// and
        /// ManagedResourceGroupStatus==OK
        /// and
        /// DeploymentState==Active
        /// And selecting SubscriptionId, ResourceGroupName, ManagedResourceGroupName, ResourceGroupLocation
        /// Priority, WebsiteName, PackageVersion, HealthStatus, ManagedResourcesStatus.
        /// </summary>
        /// <returns>Returns valid deployments filter query.</returns>
        private static TableQuery<DeploymentTableModel> ValidDeploymentsSelectedFieldsQuery()
        {
            var validDeploymentsQuery = ValidDeploymentsFilter();

            return new TableQuery<DeploymentTableModel>()
                .Where(validDeploymentsQuery)
                .Select(new List<string>()
                {
                    nameof(DeploymentTableModel.SubscriptionId),
                    nameof(DeploymentTableModel.ResourceGroupName),
                    nameof(DeploymentTableModel.ManagedResourceGroupName),
                    nameof(DeploymentTableModel.ResourceGroupLocation),
                    nameof(DeploymentTableModel.Priority),
                    nameof(DeploymentTableModel.WebsiteName),
                    nameof(DeploymentTableModel.PackageVersion),
                    nameof(DeploymentTableModel.HealthStatus),
                    nameof(DeploymentTableModel.ManagedResourcesStatus),
                });
        }

        private static string ValidDeploymentsFilter()
        {
            string successfulDeployments = TableQuery.GenerateFilterCondition(nameof(Deployment.ProvisioningStatus), QueryComparisons.Equal, TemplateProvisioningState.Succeeded.ToString());
            string customDeployments = TableQuery.GenerateFilterCondition(nameof(Deployment.DeploymentType), QueryComparisons.Equal, DeploymentType.Custom.ToString());
            string activeDeployment = TableQuery.GenerateFilterCondition(nameof(Deployment.DeploymentState), QueryComparisons.Equal, DeploymentState.Active.ToString());

            string successfulOrCustomDeployments = TableQuery.CombineFilters(successfulDeployments, TableOperators.Or, customDeployments);

            return TableQuery.CombineFilters(activeDeployment, TableOperators.And, successfulOrCustomDeployments);
        }
    }
}
