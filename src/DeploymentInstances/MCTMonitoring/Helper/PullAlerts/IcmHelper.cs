// <copyright file="IcmHelper.cs" company="Microsoft Corporation">
// Copyright (c) Microsoft Corporation. All rights reserved.
// </copyright>

namespace MCTMonitoring.Helper.PullAlerts
{
    using System;
    using System.Globalization;
    using System.Net;
    using System.Security.Cryptography.X509Certificates;
    using System.ServiceModel;
    using Microsoft.AzureAd.Icm.Types;
    using Microsoft.AzureAd.Icm.WebService.Client;
    using Microsoft.Extensions.Logging;
    using Polly;
    using Polly.Retry;

    /// <summary>
    /// IcmHelper contains helper functions used to create.
    /// </summary>
    public class IcmHelper
    {
        private readonly ILogger log;

        private readonly string icmUri;

        private readonly Guid icmConnectorId;

        private readonly string icmConnectorName;

        private readonly X509Certificate2 pfxX509Cert;

        private ITaskBasedConnector icmClient;

        /// <summary>
        /// Initializes a new instance of the <see cref="IcmHelper"/> class.
        /// </summary>
        /// <param name="log">Logger instance.</param>
        /// <param name="icmUri">IcM service uri.</param>
        /// <param name="icmConnectorId">MCT connector id.</param>
        /// <param name="icmConnectorName">MCT connector name.</param>
        /// <param name="pfxX509Cert">MCT connector certificate.</param>
        public IcmHelper(
            ILogger log,
            string icmUri,
            Guid icmConnectorId,
            string icmConnectorName,
            X509Certificate2 pfxX509Cert)
        {
            this.log = log;
            this.icmUri = icmUri;
            this.icmConnectorId = icmConnectorId;
            this.icmConnectorName = icmConnectorName;
            this.pfxX509Cert = pfxX509Cert;
            this.PopulateIcmConnectorClient();
        }

        /// <summary>
        /// Creates IcM.
        /// </summary>
        /// <param name="incident">AlertSourceIncident.</param>
        public void AddOrUpdateIncident2Async(AlertSourceIncident incident)
        {
            var result = this.GetRetryPolicy().Execute(() =>
            {
                try
                {
                    return this.icmClient.AddOrUpdateIncident2(this.icmConnectorId, incident, RoutingOptions.SkipTransferOnUpdate);
                }
                catch (Exception e)
                {
                    if (IsTransientException(e))
                    {
                        throw new IcmTransientException(string.Format("Failed to submit incident to IcM. InnerException: {0}", e.Message), e);
                    }

                    throw e;
                }
            });

            if (result.Status == IncidentAddUpdateStatus.Invalid || !result.IncidentId.HasValue)
            {
                throw new Exception(string.Format("Failed to submit incident to IcM. IncidentAddUpdateResult.Status: {0}", result.Status.ToString()));
            }

            incident.SupportTicketId = result.IncidentId.Value.ToString();
            this.log.LogInformation("IcM with id {0} created/updated", incident.SupportTicketId);

            this.ProcessResult(result, incident);
        }

        // Determines if the specified exception thrown from an ICM server call is transient or not
        // icmException exception to check
        // Returns true if the exception is transient, false otherwise.
        // Note: This is not a comprehensive set of exceptions that can be retrieved, but does address common issues.
        private static bool IsTransientException(Exception icmException)
        {
            const string CodeTooManyRequestsSoCallThrottled = "429";
            const string CodeNetworkProblem = "NETWORK";
            const string CodeTimeoutIssue = "TIMEOUT";

            const string MsgSqlTimeout = "SqlException:​ Timeout expired";
            const string MsgSqlDeadlock = "deadlock";

            FaultException<IcmFault> faultException;
            CompareInfo comparer = CultureInfo.InvariantCulture.CompareInfo;
            string code;

            if (icmException is WebException || icmException is TimeoutException)
            {
                return true;
            }

            faultException = icmException as FaultException<IcmFault>;
            code = faultException != null && faultException.Detail != null ? faultException.Detail.Code : null;

            if (string.IsNullOrWhiteSpace(code) == false &&
                (string.Equals(code, CodeNetworkProblem, StringComparison.OrdinalIgnoreCase) ||
                 string.Equals(code, CodeTimeoutIssue, StringComparison.OrdinalIgnoreCase) || string.Equals(
                     code,
                     CodeTooManyRequestsSoCallThrottled,
                     StringComparison.OrdinalIgnoreCase)))
            {
                return true;
            }

            if (comparer.IndexOf(icmException.Message, MsgSqlTimeout, CompareOptions.IgnoreCase) > 0 || comparer.IndexOf(
                    icmException.Message,
                    MsgSqlDeadlock,
                    CompareOptions.IgnoreCase) > 0)
            {
                return true;
            }

            return false;
        }

        private void PopulateIcmConnectorClient()
        {
            // TODO: Check if default timeouts of 100 secs needs to be overridden
            if (this.icmClient == null)
            {
                this.icmClient = ConnectorClientFactory.CreateAsyncClient(this.icmUri, this.pfxX509Cert);
            }
        }

        // Processes the result.
        // IncidentAddUpdateResult incident submit result.
        // AlertSourceIncident submitted incident.
        private void ProcessResult(IncidentAddUpdateResult result, AlertSourceIncident incident)
        {
            string fmt;

            switch (result.Status)
            {
                case IncidentAddUpdateStatus.AddedNew:
                    fmt = ((result.SubStatus & IncidentAddUpdateSubStatus.Suppressed) == 0)
                              ? "Added new incident {0} (source id: [{1}]) to IcM"
                              : "Added new suppressed incident {0} (source id: [{1}]) to IcM";
                    break;

                case IncidentAddUpdateStatus.Discarded:
                    fmt = ((result.SubStatus & IncidentAddUpdateSubStatus.Suppressed) == 0)
                              ? "Discarded new incident and updated hit count of existing incident {0} (source id: [{1}]) in IcM."
                              : "Discarded incident as suppressed (source id: [{1}]) in IcM";
                    break;

                default:
                    fmt = "Unknown status for attempting to add / update incident {0} (source id: [{1}])";
                    break;
            }

            this.log.LogInformation(string.Format(fmt, result.IncidentId, incident.Source.IncidentId));
        }

        private RetryPolicy GetRetryPolicy()
        {
            return Policy
            .Handle<IcmTransientException>()
            .WaitAndRetry(
                retryCount: 3,
                sleepDurationProvider: retryAttempt => TimeSpan.FromSeconds(Math.Pow(2, retryAttempt)),
                onRetry: (exception, sleepDuration, retryCount, context) =>
                {
                    this.log.LogWarning(string.Format(
                        "Create IcM request failed. Retrying. " +
                        "RetryCount: {0}. SleepDuration: {1}. InnerException: {2}.",
                        retryCount,
                        sleepDuration,
                        exception.Message));
                });
        }
    }
}