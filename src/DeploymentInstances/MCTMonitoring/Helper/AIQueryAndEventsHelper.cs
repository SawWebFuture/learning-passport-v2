// <copyright file="AIQueryAndEventsHelper.cs" company="Microsoft Corporation">
// Copyright (c) Microsoft Corporation. All rights reserved.
// </copyright>

namespace MCTMonitoring.Helper
{
    using System;
    using System.Collections.Generic;
    using System.Dynamic;
    using System.Net.Http;
    using System.Net.Http.Headers;
    using System.Text;
    using System.Threading.Tasks;
    using MCTMonitoring.Models;
    using Microsoft.Azure.Services.AppAuthentication;
    using Microsoft.Azure.WebJobs;
    using Microsoft.Extensions.Logging;
    using Newtonsoft.Json;

    /// <summary>
    /// AIHelper contains Application Insights and Event Hub helper functions.
    /// </summary>
    public class AIQueryAndEventsHelper
    {
        /// <summary>
        /// Query Application Insights of customer deployments and send events to the Event Hub
        /// </summary>
        /// <param name="bulkQuery">Query string coming from queue</param>
        /// <param name="validDeployments">List of deployments for which Application Insights has to be queried</param>
        /// <param name="outputEvents">Output event collection for target event hub</param>
        /// <param name="eventHubBatchSize">Size of Event Hub messgaes to be sent at a time</param>
        /// <param name="log">Logger instance</param>
        /// <param name="sendCSVEvents">Flag to indicate whether the events must be sent as a CSV</param>
        public static async Task QueryAIAndSendEvents(string bulkQuery, Dictionary<string, ValidDeploymentsResult> validDeployments, ICollector<string> outputEvents, int eventHubBatchSize, ILogger log, bool sendCSVEvents = true)
        {
            AzureServiceTokenProvider azureServiceTokenProvider = new AzureServiceTokenProvider();
            string accessToken = await azureServiceTokenProvider.GetAccessTokenAsync(Constants.AIAudienceResource);

            AIQueryRequest queryRequest = new AIQueryRequest(bulkQuery);
            string result = string.Empty;

            using (HttpClient client = new HttpClient())
            {
                client.Timeout = Constants.AIQueryTimeout;
                string requestEndpoint = string.Format(Constants.AIQueryEndpoint, Constants.ApplicationInsightsId);
                client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", accessToken);

                StringContent content = new StringContent(JsonConvert.SerializeObject(queryRequest), Encoding.UTF8, "application/json");
                HttpResponseMessage message = await client.PostAsync(requestEndpoint, content);
                result = await message.Content.ReadAsStringAsync();
            }

            AIQueryResponse queryResponse = JsonConvert.DeserializeObject<AIQueryResponse>(result);
            if (queryResponse == null || queryResponse.Tables == null || queryResponse.Tables.Count == 0)
            {
                log.LogInformation(string.Format("No result returned from {0}", Constants.AIQueryEndpoint));
                return;
            }

            List<List<object>> queryResults = queryResponse.Tables[0].Rows;
            int websiteNameColumnIndex = queryResponse.Tables[0].Columns.FindIndex(x => x.Name.Equals("WebsiteName", StringComparison.InvariantCultureIgnoreCase));
            int timestampColumnIndex = queryResponse.Tables[0].Columns.FindIndex(x => x.Name.Equals("timestamp", StringComparison.InvariantCultureIgnoreCase));

            if (sendCSVEvents)
            {
                List<string> events = new List<string>();
                for (int i = 0; i < queryResults.Count; ++i)
                {
                    string key = queryResults[i][websiteNameColumnIndex].ToString().Split("\'")[1];
                    queryResults[i][websiteNameColumnIndex] = validDeployments[key].WebsiteName;
                    queryResults[i][timestampColumnIndex] = ((DateTime)queryResults[i][timestampColumnIndex]).ToString("u");
                    queryResults[i].Add(validDeployments[key].Priority);

                    // Replacing redundant commas for proper CSV parsing
                    string eventRow = string.Join(Constants.CustomDelimiter, queryResults[i]).Replace(',', ';').Replace(Constants.CustomDelimiter, ",");
                    events.Add(eventRow);
                    if (events.Count == eventHubBatchSize || (i == queryResults.Count - 1 && events.Count > 0))
                    {
                        outputEvents.Add(string.Join(Environment.NewLine, events));
                        events.Clear();
                    }
                }
            }
            else
            {
                List<object> events = new List<object>();
                for (int i = 0; i < queryResults.Count; ++i)
                {
                    string key = queryResults[i][websiteNameColumnIndex].ToString().Split("\'")[1];
                    queryResults[i][websiteNameColumnIndex] = validDeployments[key].WebsiteName;
                    queryResults[i][timestampColumnIndex] = ((DateTime)queryResults[i][timestampColumnIndex]).ToString("u");

                    var eventRow = new ExpandoObject() as IDictionary<string, object>;

                    for (int j = 0; j < queryResponse.Tables[0].Columns.Count; ++j)
                    {
                        eventRow.Add(queryResponse.Tables[0].Columns[j].Name, queryResults[i][j]);
                    }

                    eventRow.Add("Priority", validDeployments[key].Priority);

                    events.Add(eventRow);
                    if (events.Count == eventHubBatchSize || (i == queryResults.Count - 1 && events.Count > 0))
                    {
                        EventRecord eventRecord = new EventRecord();
                        eventRecord.Records = new List<object>();
                        eventRecord.Records.AddRange(events);

                        outputEvents.Add(JsonConvert.SerializeObject(eventRecord));
                        events.Clear();
                    }
                }
            }
        }
    }
}
