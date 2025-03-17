// <copyright file="PullAlerts.cs" company="Microsoft Corporation">
// Copyright (c) Microsoft Corporation. All rights reserved.
// </copyright>

namespace MCTMonitoring.Functions
{
    using System;
    using System.Collections.Generic;
    using System.Linq;
    using System.Net.Http;
    using System.Threading;
    using System.Threading.Tasks;
    using MCTMonitoring.Helper;
    using MCTMonitoring.Helper.Alert;
    using MCTMonitoring.Helper.PullAlerts;
    using MCTMonitoring.Models.PullAlerts;
    using MCTMonitoring.Models.PullAlerts.AlertManagementRP;
    using MCTMonitoring.Models.PullAlerts.Messages;
    using MCTMonitoring.Models.PullAlerts.Tables;
    using MCTMonitoring.Services;
    using Microsoft.Azure.Cosmos.Table;
    using Microsoft.Azure.WebJobs;
    using Microsoft.Extensions.Logging;
    using Newtonsoft.Json;
    using Polly;
    using Polly.Extensions.Http;
    using Polly.Retry;

    /// <summary>
    /// Pulls all alerts fired in all the deployments for a specific time frame.
    /// Fetches all the PullAlertEvents.
    /// Calls api to fetch alerts from each deployment and push the fetched alerts on the EventHub.
    /// Triggers CreateIcM flow.
    /// </summary>
    public class PullAlerts
    {
        private readonly ILogger log;
        private readonly IAlertsManagementService alertsManagementService;
        private int totalNumberOfAlerts = 0;

        private CloudTable pullAlertEventTable;

        private string runId;

        /// <summary>
        /// Initializes a new instance of the <see cref="PullAlerts"/> class.
        /// </summary>
        /// <param name="log">Logger instance.</param>
        /// <param name="alertsManagementService">IAlertsManagementService.</param>
        public PullAlerts(ILogger<PullAlerts> log, IAlertsManagementService alertsManagementService)
        {
            this.log = log;
            this.alertsManagementService = alertsManagementService;
        }

        /// <summary>
        /// Pulls all alerts fired in all the deployments for a specific time frame.
        /// Fetches all the PullAlertEvents.
        /// Calls api to fetch alerts from each deployment and push the fetched alerts on the EventHub.
        /// Triggers CreateIcM flow.
        /// </summary>
        /// <param name="pullAlertsMessageJson">Triggering message containing details required to execute this function.</param>
        /// <param name="pullAlertEventTable">PullAlertEventTable table reference.</param>
        /// <param name="extendedAlertsEventHub">ExtendedsAlertEventHub eventHub.</param>
        /// <param name="createIcmsMessagesQueue">CreateIcMTMessages queue.</param>
        /// <param name="failureMessagesQueue">Queue containing failure messages.</param>
        /// <returns>Task.</returns>
        [FunctionName("PullAlerts")]
        public async Task RunAsync(
            [QueueTrigger(Constants.PullAlertsMessagesQueueName)] string pullAlertsMessageJson,
            [Table(Constants.PullAlertEventTableName)] CloudTable pullAlertEventTable,
            [EventHub(Constants.ExtendedAlertsEventHubName, Connection = Constants.EventHubConnectionStringName)] ICollector<string> extendedAlertsEventHub,
            [Queue(Constants.CreateIcmsMessagesQueueName)] ICollector<string> createIcmsMessagesQueue,
            [Queue(Constants.FailureMessagesQueueName)] ICollector<string> failureMessagesQueue)
        {
            try
            {
                this.log.LogInformation($"{nameof(PullAlerts)} queue trigger function executed at: {DateTime.UtcNow}");
                this.log.LogInformation($"{pullAlertsMessageJson} message received.");

                var pullAlertsMessage = JsonConvert.DeserializeObject<PullAlertsMessage>(pullAlertsMessageJson);

                // init section
                this.pullAlertEventTable = pullAlertEventTable;
                this.runId = pullAlertsMessage.RunId;

                // Fetch all the pull alert event in PullAlertEventTable.
                var pullAlertEventTableHelper = new PullAlertEventTableHelper(this.log, this.runId, pullAlertEventTable);
                var pullAlertEvents = await pullAlertEventTableHelper.FetchPullAlertEventsForCurrentRunIdAsync();
                this.log.LogInformation($"{pullAlertEvents.Count()} entries found in {Constants.PullAlertEventTableName}. RunId: {this.runId}");

                // Pull Alerts from all the deployments and push them to EventHub
                this.log.LogInformation($"Pulling alerts from all the deployments. runId: {this.runId}");
                var tasks = new List<Task>();
                foreach (var alertEvent in pullAlertEvents)
                {
                    tasks.Add(this.PullAlertsAndPushToEventHubAsync(pullAlertsMessage, alertEvent, extendedAlertsEventHub));
                }

                // Wait for all the Alerts to be pulled from deployments and pushed to EventHub.
                await Task.WhenAll(tasks);
                this.log.LogInformation($"Total number of alerts pulled: {this.totalNumberOfAlerts} from all the deployments. runId: {this.runId}");

                // If no alerts were pulled in for current run. Return.
                if (this.totalNumberOfAlerts == 0)
                {
                    this.log.LogInformation($"No alerts fetched for runId: {this.runId}");
                    return;
                }

                // Create and push CreateIcmsMessage on CreateIcMTMessagesQueue.
                // Which will trigger the CreateIcm function.
                var filterDeploymentAlertsMessage = new CreateIcMsMessage(pullAlertsMessage.RunId, this.totalNumberOfAlerts);
                createIcmsMessagesQueue.Add(JsonConvert.SerializeObject(filterDeploymentAlertsMessage));
                this.log.LogInformation($"Message to trigger {nameof(CreateIcms)} pushed in {Constants.CreateIcmsMessagesQueueName}. runId: {pullAlertsMessage.RunId}");
            }
            catch (Exception e)
            {
                // Add FailureMessage message into the FailureMessagesQueue.
                var failureMessage = new FailureMessage(pullAlertsMessageJson, e.Message);
                failureMessagesQueue.Add(JsonConvert.SerializeObject(failureMessage));
                this.log.LogError(e, string.Format("Failed to execute {0}. InnerException: {1}.", nameof(PullAlerts), e.Message));
                throw e;
            }
        }

        // Calls api to fetch alerts from each deployment and push the fetched alerts on the EventHub.
        private async Task PullAlertsAndPushToEventHubAsync(
            PullAlertsMessage pullAlertsMessage,
            PullAlertEventTableModel pullAlertEvent,
            ICollector<string> extendedAlertsEventHub)
        {
            var accessToken = await AuthHelper.GetManagementAzureTokenAsync();

            // link to fetch alerts from
            string uri = AlertsManagementServiceHelper.GetUri(pullAlertsMessage, pullAlertEvent);
            pullAlertEvent.PullDeploymentAlertsApiCallStartTime = DateTime.UtcNow;

            IList<Alert> alerts = null;
            try
            {
                alerts = await this.alertsManagementService.GetAlertsAsync(uri, accessToken);
            }
            catch (Exception e)
            {
                this.log.LogError(e, string.Format("Call to uri {0} failed. InnerException: {1}", uri, e.Message));
                pullAlertEvent.Status = PullAlertEventStatus.Error.ToString();
            }

            if (alerts == null || alerts.Count == 0)
            {
                this.log.LogInformation($"No alerts found in {pullAlertEvent.WebsiteName} between " +
                    $"startTime: {Utils.Iso8601FormattedDateTime(pullAlertsMessage.StartTime)} and endTime:{Utils.Iso8601FormattedDateTime(pullAlertsMessage.EndTime)}.");
            }
            else
            {
                pullAlertEvent.NumberOfAlertsPulled = alerts.Count;
                Interlocked.Add(ref this.totalNumberOfAlerts, alerts.Count);
                this.PushAlertsInEventHub(pullAlertEvent, alerts, extendedAlertsEventHub);
            }

            pullAlertEvent.PullDeploymentAlertsApiCallEndTime = DateTime.UtcNow;
            pullAlertEvent.Status = PullAlertEventStatus.Pushed.ToString();
            await this.UpdateStatusAsync(pullAlertEvent);
        }

        private async Task UpdateStatusAsync(PullAlertEventTableModel pullAlertEvent)
        {
            try
            {
                var pullAlertEventTableHelper = new PullAlertEventTableHelper(this.log, this.runId, this.pullAlertEventTable);
                await pullAlertEventTableHelper.UpdatePullAlertEventsAsync(pullAlertEvent);
            }
            catch (Exception e)
            {
                this.log.LogError(e, string.Format("Failed to update PullAlertEvent: {0}.", Utils.FormatLoggedObjects(pullAlertEvent)));
            }
        }

        private AsyncRetryPolicy<HttpResponseMessage> GetPolicy()
        {
            return HttpPolicyExtensions.HandleTransientHttpError().WaitAndRetryAsync(3, retryAttempt => TimeSpan.FromSeconds(Math.Pow(2, retryAttempt)));
        }

        // Push all the Alerts in EventHub.
        private void PushAlertsInEventHub(PullAlertEventTableModel pullAlertEvent, IList<Alert> alerts, ICollector<string> extendedAlertsEventHub)
        {
            foreach (var alert in alerts)
            {
                // Create ExtendedAlert object using PullAlertEvent and Alert.
                // ExtendedAlert contains Alert and Deployment details.
                var extendedAlert = new ExtendedAlert(pullAlertEvent, alert);
                extendedAlertsEventHub.Add(JsonConvert.SerializeObject(extendedAlert));
            }
        }
    }
}
