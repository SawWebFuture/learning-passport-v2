// <copyright file="IDeploymentHelper.cs" company="Microsoft Corporation">
// Copyright (c) Microsoft Corporation. All rights reserved.
// </copyright>

namespace MCTMonitoring.Models.PullAlerts
{
    /// <summary>
    /// IDeploymentHelper contains IDeployment helper methods.
    /// </summary>
    public static class IDeploymentHelper
    {
        /// <summary>
        /// Checks if a deployment has all the required properties populated or not.
        /// </summary>
        /// <param name="deployment">deployment object to be validated.</param>
        /// <returns>Return a string message containing all the validation errors.</returns>
        public static string Validate(this IDeployment deployment)
        {
            string message = string.Empty;
            if (string.IsNullOrEmpty(deployment.SubscriptionId))
            {
                message = "SubscriptionId is missing.";
            }

            if (string.IsNullOrEmpty(deployment.ResourceGroupName))
            {
                message += "ResourceGroupName is missing.";
            }

            if (string.IsNullOrEmpty(deployment.ManagedResourceGroupName))
            {
                message += "ManagedResourceGroupName is missing.";
            }

            if (string.IsNullOrEmpty(deployment.ResourceGroupLocation))
            {
                message += "ResourceGroupLocation is missing.";
            }

            if (string.IsNullOrEmpty(deployment.Priority))
            {
                message += "Priority is missing.";
            }

            if (string.IsNullOrEmpty(deployment.WebsiteName))
            {
                message += "WebsiteName is missing.";
            }

            return message;
        }
    }
}
