// <copyright file="UptimeMonitoringService.cs" company="Microsoft Corporation">
// Copyright (c) Microsoft Corporation. All rights reserved.
// </copyright>

namespace MCTMonitoring.Services
{
    using System;
    using System.Net.Http;
    using System.Net.Http.Headers;
    using System.Threading.Tasks;
    using MCTMonitoring.Models.PullAlerts.Tables;
    using MCTMonitoring.Models.UptimeMonitoring;
    using Microsoft.Azure.WebJobs;
    using Microsoft.Extensions.Logging;
    using Newtonsoft.Json;

    /// <summary>
    /// Uptime Monitoring Service
    /// </summary>
    public class UptimeMonitoringService : IUptimeMonitoringService
    {
        /// <summary>
        /// Instance of Ilogger class
        /// </summary>
        private readonly ILogger logger;

        /// <summary>
        /// Initializes a new instance of the <see cref="UptimeMonitoringService"/> class.
        /// </summary>
        /// <param name="log">Logger instance.</param>
        public UptimeMonitoringService(ILogger<UptimeMonitoringService> log)
        {
            this.logger = log;
        }

        /// <inheritdoc/>
        public async Task CheckDeploymentUptime(DeploymentTableModel deployment, IAsyncCollector<UptimeResult> outputEventHub)
        {
            bool responseSuccess;
            string failureDetails = null;

            using (HttpClient client = new HttpClient())
            {
                string websiteEndpoint = string.Format(Constants.WebsiteURLTemplate, deployment.WebsiteName);
                client.Timeout = TimeSpan.FromSeconds(Constants.WebsitePingTimeout);

                HttpResponseMessage response;
                try
                {
                    response = await client.GetAsync(websiteEndpoint);
                    responseSuccess = response.IsSuccessStatusCode;

                    // If not success, then fetch the failure details
                    if (responseSuccess.Equals(false))
                    {
                        failureDetails = await response.Content.ReadAsStringAsync();
                    }
                }
                catch (HttpRequestException ex)
                {
                    logger.LogError($"Failed to perform website health check for deployment {deployment.WebsiteName} with exception: {ex.Message}");
                    return;
                }
            }

            DateTime currentUtcTime = DateTime.UtcNow;

            UptimeResult uptimeResult = new UptimeResult()
            {
                DeploymentName = deployment.WebsiteName,
                Target = "website",
                IsUp = responseSuccess,
                Timestamp = currentUtcTime,
                FailureDetails = failureDetails
            };

            await outputEventHub.AddAsync(uptimeResult);
        }

        /// <inheritdoc/>
        public async Task CheckAzureResourcesUptime(DeploymentTableModel deployment, string accessToken, IAsyncCollector<UptimeResult> outputEventHub)
        {
            bool responseSuccess;
            string failureDetails = null;

            using (HttpClient client = new HttpClient())
            {
                string azureHealthEndpoint = string.Format(Constants.AzureResourceHealthEndpointTemplate, deployment.SubscriptionId, deployment.ManagedResourceGroupName);
                client.Timeout = TimeSpan.FromSeconds(Constants.AzureHealthPingTimeout);

                // Attaching access token to ping the Azure management endpoint
                client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", accessToken);

                HttpResponseMessage response;
                try
                {
                    response = await client.GetAsync(azureHealthEndpoint);
                    responseSuccess = response.IsSuccessStatusCode;

                    // If not success, then fetch the failure details
                    if (responseSuccess.Equals(false))
                    {
                        failureDetails = await response.Content.ReadAsStringAsync();
                    }
                }
                catch (HttpRequestException ex)
                {
                    logger.LogError($"Failed to perform azure health check for deployment {deployment.WebsiteName} with exception: {ex.Message}");
                    return;
                }
            }

            DateTime currentUtcTime = DateTime.UtcNow;

            UptimeResult uptimeResult = new UptimeResult()
            {
                DeploymentName = deployment.WebsiteName,
                Target = "azure",
                IsUp = responseSuccess,
                Timestamp = currentUtcTime,
                FailureDetails = failureDetails
            };

            await outputEventHub.AddAsync(uptimeResult);
        }
    }
}
