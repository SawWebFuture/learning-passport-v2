// <copyright file="CreateIcMs.cs" company="Microsoft Corporation">
// Copyright (c) Microsoft Corporation. All rights reserved.
// </copyright>

namespace MCTMonitoring.Functions
{
    using System;
    using System.Collections.Generic;
    using System.Linq;
    using System.Threading.Tasks;
    using Kusto.Data.Common;
    using MCTMonitoring.Helper;
    using MCTMonitoring.Helper.PullAlerts;
    using MCTMonitoring.Models.PullAlerts;
    using MCTMonitoring.Models.PullAlerts.Messages;
    using MCTMonitoring.Services;
    using Microsoft.Azure.Cosmos.Table;
    using Microsoft.Azure.WebJobs;
    using Microsoft.AzureAd.Icm.Types;
    using Microsoft.Extensions.Logging;
    using Newtonsoft.Json;
    using Polly;
    using Polly.Retry;

    /// <summary>
    /// Waits for the Kusto cluster to read all the pushed ExtendedAlerts.
    /// Fetches all the active AlertFilers.
    /// Execute the AlertFilers.Queries over ExtendedAlerts to pull in all the relevant alerts.
    /// Call IcM connector to create IcMs for the ExtendedAlerts.
    /// </summary>
    public class CreateIcms
    {
        private readonly string dataExplorerUri = Environment.GetEnvironmentVariable(EnvironmentVariableName.DataExplorerUri);
        private readonly string dataExplorerMctDatabaseName = Environment.GetEnvironmentVariable(EnvironmentVariableName.DataExplorerDatabaseName);
        private readonly string dataExplorerExtendedAlertsTableName = Environment.GetEnvironmentVariable(EnvironmentVariableName.DataExplorerExtendedAlertTableName);

        private readonly string icmUri = Environment.GetEnvironmentVariable(EnvironmentVariableName.IcMUri);
        private readonly Guid icmConnectorId = new Guid(Environment.GetEnvironmentVariable(EnvironmentVariableName.IcMConnectorId));
        private readonly string icmConnectorName = Environment.GetEnvironmentVariable(EnvironmentVariableName.IcMConnectorName);
        private readonly string icmConnectorCertificateName = Environment.GetEnvironmentVariable(EnvironmentVariableName.IcMConnectorCertificateName);

        private readonly ILogger<CreateIcms> log;
        private readonly IKeyVaultService keyVaultService;
        private readonly IDataExplorerService dataExplorer;

        /// <summary>
        /// Initializes a new instance of the <see cref="Functions.CreateIcms"/> class.
        /// </summary>
        /// <param name="log">Logger instance.</param>
        /// <param name="dataExplorer">IDataExplorerService.</param>
        /// <param name="keyVaultService">IKeyVaultService.</param>
        public CreateIcms(
            ILogger<CreateIcms> log,
            IDataExplorerService dataExplorer,
            IKeyVaultService keyVaultService)
        {
            this.log = log;
            this.dataExplorer = dataExplorer;
            this.keyVaultService = keyVaultService;
        }

        /// <summary>
        /// Waits for the Kusto cluster to read all the pushed ExtendedAlerts.
        /// Fetches all the active AlertFilers.
        /// Execute the AlertFilers.Queries over ExtendedAlerts to pull in all the relevant alerts.
        /// Call IcM connector to create IcMs for the ExtendedAlerts.
        /// </summary>
        /// <param name="createIcMsMessageJson">Triggering message containing details required to execute this function.</param>
        /// <param name="deploymentAlertsFilter">DeploymentAlertsFilter table reference.</param>
        /// <param name="failureMessagesQueue">Queue containing failure messages.</param>
        /// <returns>Task.</returns>
        [FunctionName("CreateIcm")]
        [Timeout("01:00:00")]
        public async Task RunAsync(
            [QueueTrigger(Constants.CreateIcmsMessagesQueueName)] string createIcMsMessageJson,
            [Table(Constants.AlertFilterTableName)] CloudTable deploymentAlertsFilter,
            [Queue(Constants.FailureMessagesQueueName)] ICollector<string> failureMessagesQueue)
        {
            this.log.LogInformation($"{createIcMsMessageJson} message received.");
            this.log.LogInformation($"{nameof(CreateIcms)} queue trigger function executed at: {DateTime.UtcNow}");

            try
            {
                var createIcMsMessage = JsonConvert.DeserializeObject<CreateIcMsMessage>(createIcMsMessageJson);

                // Wait till kusto has ingested all the ExtendedAlert pushed into the EventHub.
                // If ExtendedAlert were ingested successfully.
                // Else we have exceeded the wait time or some exception occurred.
                await this.WaitForExtendedAlertsIngestionAsync(createIcMsMessage);

                // Get AlertFilter from table store.
                var alertFilterTableHelper = new AlertFilterTableHelper(deploymentAlertsFilter);
                var alertFilters = await alertFilterTableHelper.ActiveAlertFilterAsync();

                // Fetch IcM connector certificate from keyVault.
                var pfxX509Cert = await this.keyVaultService.GetPfxX509CertificateAsync(this.icmConnectorCertificateName);
                var icmHelper = new IcmHelper(this.log, this.icmUri, this.icmConnectorId, this.icmConnectorName, pfxX509Cert);

                foreach (var filter in alertFilters)
                {
                    var extendedAlerts = await this.ExecuteAlertFilters(createIcMsMessage, filter);
                    this.log.LogInformation($"{extendedAlerts.Count()} ExtendedAlerts found for SelectionCriteria {filter.Query}. RunId: {createIcMsMessage.RunId}");

                    foreach (var extendedAlert in extendedAlerts)
                    {
                        this.CreateIcm(extendedAlert, filter, icmHelper);
                    }
                }
            }
            catch (Exception e)
            {
                // Add FailureMessage message into the FailureMessagesQueue.
                var failureMessage = new FailureMessage(createIcMsMessageJson, e.Message);
                failureMessagesQueue.Add(JsonConvert.SerializeObject(failureMessage));
                this.log.LogError(e, string.Format("Failed to execute {0}. InnerException: {1}.", nameof(CreateIcms), e.Message));
                throw e;
            }
        }

        // Queries Kusto to check if all the ExtendedAlerts pushed in the event hub are ingested into Kusto
        // and waits for some time (approx 50 mins) till kusto finishes reading all unread ExtendedAlerts from the EventHub.
        private async Task WaitForExtendedAlertsIngestionAsync(CreateIcMsMessage createIcMsMessage)
        {
            var numberOfExtendedAlertsRead = default(long);
            var query = string.Format("{0} | where RunId=='{1}' | count;", this.dataExplorerExtendedAlertsTableName, createIcMsMessage.RunId);

            try
            {
                // Maximum waiting for around 50 mins
                await this.GetRetryPolicy().ExecuteAsync(async () =>
                  {
                      var dataReader = await this.dataExplorer.ExecuteQueryAsync(
                          this.dataExplorerMctDatabaseName,
                          query,
                          new ClientRequestProperties());

                      if (dataReader.Read())
                      {
                          numberOfExtendedAlertsRead = dataReader.GetInt64(0);
                      }

                      if (numberOfExtendedAlertsRead < createIcMsMessage.TotalNumberOfAlerts)
                      {
                          throw new DataExplorerTransientException(string.Format(
                              "Number of messages read by DataExplorer: {0}. Total messages: {1}. RunId: {2}",
                              numberOfExtendedAlertsRead,
                              createIcMsMessage.TotalNumberOfAlerts,
                              createIcMsMessage.RunId));
                      }
                  });
            }
            catch (Exception e)
            {
                throw new Exception(string.Format(
                    "Kusto failed to ingest all ExtendedAlerts in runId: {0}. " +
                    "Number of ExtendedAlerts ingested: {1}. " +
                    "Total number of ExtendedAlerts: {2}. " +
                    "InnerException: {3}. ",
                    createIcMsMessage.RunId,
                    numberOfExtendedAlertsRead,
                    createIcMsMessage.TotalNumberOfAlerts,
                    e.Message));
            }
        }

        // Executes the AlertFilter.Query on the ExtenededAlerts stored in Kusto.
        // Retrieve the relevant onces.
        private async Task<IList<ExtendedAlert>> ExecuteAlertFilters(CreateIcMsMessage createIcMsMessage, AlertFilterTableModel filter)
        {
            var alertEvents = new List<ExtendedAlert>();

            try
            {
                filter.Query = string.Format(filter.Query, createIcMsMessage.RunId);

                var dataReader = await this.dataExplorer.ExecuteQueryAsync(this.dataExplorerMctDatabaseName, filter.Query, new ClientRequestProperties());

                while (dataReader.Read())
                {
                    var alertEvent = new ExtendedAlert(dataReader);
                    alertEvents.Add(alertEvent);
                }
            }
            catch (Exception e)
            {
                this.log.LogError(e, string.Format(
                    "Failed fetch ExtendedEvents from Kusto. Skipping current query. " +
                    "Query: {0}. " +
                    "RunId: {1}. " +
                    "InnerException: {2}.",
                    filter.Query,
                    createIcMsMessage.RunId,
                    e.Message));
            }

            return alertEvents;
        }

        // Create IcMs
        private void CreateIcm(ExtendedAlert extendedAlert, AlertFilterTableModel filter, IcmHelper icmHelper)
        {
            AlertSourceIncident incident = null;
            try
            {
                // Create and populate AlertSourceIncident using ExtendedAlert and AlertFilterTableModel.
                incident = AlertSourceIncidentHelper.CreateAlertSourceIncident(extendedAlert, filter, this.icmConnectorName);
            }
            catch (Exception e)
            {
                this.log.LogError(e, string.Format(
                    "Failed to create AlertSourceIncident. " +
                    "ExtendedAlert: {0}, " +
                    "AlertSourceIncident: {1}. " +
                    "InnerException: {2}.",
                    Utils.FormatLoggedObjects(extendedAlert),
                    Utils.FormatLoggedObjects(incident),
                    e.Message));
                return;
            }

            try
            {
                icmHelper.AddOrUpdateIncident2Async(incident);
            }
            catch (Exception e)
            {
                this.log.LogError(e, string.Format("Failed to create IcM. AlertSourceIncident: {0}. InnerException: {1}.", incident, e.Message));
            }
        }

        private AsyncRetryPolicy GetRetryPolicy()
        {
            return Policy
            .Handle<DataExplorerTransientException>()
            .WaitAndRetryAsync(
                retryCount: 7,
                sleepDurationProvider: retryAttempt => TimeSpan.FromSeconds(Math.Pow(3, retryAttempt)),
                onRetry: (exception, sleepDuration, retryCount, context) =>
                {
                    this.log.LogWarning(string.Format(
                        "Waiting for DataExplorer to ingest EventHub messages. Retrying. " +
                        "RetryCount: {0}. SleepDuration: {1}. InnerException: {2}.",
                        retryCount,
                        sleepDuration,
                        exception.Message));
                });
        }
    }
}
