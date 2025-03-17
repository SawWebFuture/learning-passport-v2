// <copyright file="AlertsManagementService.cs" company="Microsoft Corporation">
// Copyright (c) Microsoft Corporation. All rights reserved.
// </copyright>

namespace MCTMonitoring.Services
{
    using System;
    using System.Collections.Generic;
    using System.Net.Http;
    using System.Net.Http.Headers;
    using System.Threading.Tasks;
    using MCTMonitoring.Models.PullAlerts.AlertManagementRP;
    using Microsoft.Extensions.Logging;
    using Newtonsoft.Json;
    using Polly;
    using Polly.Extensions.Http;
    using Polly.Retry;

    /// <summary>
    /// AlertsManagementService declares functions
    /// which are used to interact with Azure AlertsManagement.
    /// </summary>
    public class AlertsManagementService : IAlertsManagementService
    {
        private readonly ILogger<AlertsManagementService> log;
        private readonly IHttpClientFactory httpClientFactory;

        /// <summary>
        /// Initializes a new instance of the <see cref="AlertsManagementService"/> class.
        /// </summary>
        /// <param name="log">Logger instance.</param>
        /// <param name="httpClientFactory">HttpClientFactory.</param>
        public AlertsManagementService(ILogger<AlertsManagementService> log, IHttpClientFactory httpClientFactory)
        {
            this.log = log;
            this.httpClientFactory = httpClientFactory;
        }

        /// <inheritdoc/>
        public async Task<IList<Alert>> GetAlertsAsync(
            string uri,
            string accessToken)
        {
            var alerts = new List<Alert>();
            HttpClient client = this.httpClientFactory.CreateClient();
            client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", accessToken);
            do
            {
                HttpResponseMessage message = await this.GetAsyncRetryPolicy(uri).ExecuteAsync(() =>
                {
                    return client.GetAsync(uri);
                });

                if (message.IsSuccessStatusCode)
                {
                    ListAlertsResponse response = JsonConvert.DeserializeObject<ListAlertsResponse>(message.Content.ReadAsStringAsync().Result);

                    // Setting link to fetch alerts from to 'nextLink' property of response object
                    // above api call returns paginated response, this will handle calling the current api until there are no more alerts to be fetched.
                    uri = response.NextLink;
                    alerts.AddRange(response.Value);
                }
                else
                {
                    this.log.LogError($"Call to uri {uri} failed with code {message.StatusCode}.");
                    uri = null;
                }
            }
            while (!string.IsNullOrEmpty(uri));

            return alerts;
        }

        private AsyncRetryPolicy<HttpResponseMessage> GetAsyncRetryPolicy(string uri)
        {
            return HttpPolicyExtensions.HandleTransientHttpError().WaitAndRetryAsync(
                retryCount: 3,
                sleepDurationProvider: retryAttempt => TimeSpan.FromSeconds(Math.Pow(2, retryAttempt)),
                onRetry: (response, sleepDuration, retryCount, context) =>
                {
                    this.log.LogWarning(string.Format(
                        "Call to uri {0} failed. RetryCount: {1}. SleepDuration: {2}. InnerException: {3}. Retrying.",
                        uri,
                        retryCount,
                        sleepDuration,
                        response.Exception.Message));
                });
        }
    }
}
