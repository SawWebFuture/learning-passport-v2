// <copyright file="Constants.cs" company="Microsoft Corporation">
// Copyright (c) Microsoft Corporation. All rights reserved.
// </copyright>

namespace MCTMonitoring
{
    using System;
    using Microsoft.AspNetCore.Routing;

    /// <summary>
    /// Enum to represent different states in the life cycle of PullAlertEvent.
    /// </summary>
    public enum PullAlertEventStatus
    {
        /// <summary>
        /// Error status.
        /// </summary>
        Error,

        /// <summary>
        /// New pull alert request created.
        /// </summary>
        Created,

        /// <summary>
        /// Alerts pulled from deployment.
        /// </summary>
        Pulled,

        /// <summary>
        /// If no alerts were pulled.
        /// </summary>
        Empty,

        /// <summary>
        /// Alerts pushed in event hub.
        /// </summary>
        Pushed,

        /// <summary>
        /// Alerts ingested by kusto MCT instance.
        /// </summary>
        Ingested,
    }

    /// <summary>
    /// Enum to select correlation id generation logic.
    /// </summary>
    public enum CorrelationType
    {
        /// <summary>
        /// Deployment website name + alert name.
        /// </summary>
        Website,

        /// <summary>
        /// Deployment priority + alert name.
        /// </summary>
        Priority,
    }

    /// <summary>
    /// Class containing common constant variables.
    /// </summary>
    public class Constants
    {
        /// <summary>
        /// Name of the table containing deployments information.
        /// </summary>
        public const string DeploymentInformationTableName = "Deployments";

        /// <summary>
        /// Name of the queue containing the bulk queries.
        /// </summary>
        public const string BulkQueriesQueueName = "bulkqueries";

        /// <summary>
        /// Resource identifier template for Application Insights resources
        /// </summary>
        public const string AppInsightsResourceId = "/subscriptions/{0}/resourceGroups/{1}/providers/microsoft.insights/components/{2}";

        /// <summary>
        /// Application insights instrumentation key environment variable name
        /// </summary>
        public const string InstrumentationKey = "APPINSIGHTS_INSTRUMENTATIONKEY";

        // Pull Alerts specific constants

        /// <summary>
        /// Iso8601 DateTime formatting string.
        /// </summary>
        public const string Iso8601DateTimeFormat = "yyyy-MM-ddTHH:mm:ss.fffZ";

        /// <summary>
        /// Name of the table containing PullAlertEvent information.
        /// </summary>
        public const string PullAlertEventTableName = "PullAlertEvent";

        /// <summary>
        /// Name of the table containing AlertFilter information.
        /// </summary>
        public const string AlertFilterTableName = "AlertFilter";

        /// <summary>
        /// Name of the queue containing PullAlertsMessages.
        /// </summary>
        public const string PullAlertsMessagesQueueName = "pull-alerts-messages";

        /// <summary>
        /// Name of the queue containing UptimeMonitoring messages
        /// </summary>
        public const string UpTimeMonitoringQueue = "uptime-monitoring";

        /// <summary>
        /// Name of the queue containing CreateIcMsMessages.
        /// </summary>
        public const string CreateIcmsMessagesQueueName = "create-icms-messages";

        /// <summary>
        /// Name of the queue containing FailureMessages.
        /// </summary>
        public const string FailureMessagesQueueName = "failure-messages";

        /// <summary>
        /// Event hub connection string environment variable name.
        /// </summary>
        public const string EventHubConnectionStringName = "EventHubConnectionString";

        /// <summary>
        /// Name of the extended alert event hub.
        /// </summary>
        public const string ExtendedAlertsEventHubName = "extended-alerts";

        /// <summary>
        /// Name of the queue containing the bulk telemetry queries.
        /// </summary>
        public const string BulkTelemetryQueriesQueueName = "bulktelemetryqueries";

        /// <summary>
        /// Custom unique delimiter string for replacing redundant commas
        /// </summary>
        public const string CustomDelimiter = "--DELIM--";

        /// <summary>
        /// Application Insights audience resource value for retrieving corresponding MSI token
        /// </summary>
        public const string AIAudienceResource = "https://api.applicationinsights.io";

        /// <summary>
        /// Azure Management Endpoint
        /// </summary>
        public const string AzureManagementEndpoint = "https://management.azure.com/";

        /// <summary>
        /// Uptime Monitoring Event Hub Name
        /// </summary>
        public const string UptimeMonitoringEventHubName = "uptime-monitoring";

        /// <summary>
        /// Deployment Website URL template
        /// </summary>
        public const string WebsiteURLTemplate = "https://{0}.azurefd.net";

        /// <summary>
        /// Azure Resource Health Endpoint template
        /// </summary>
        public const string AzureResourceHealthEndpointTemplate = "https://management.azure.com/subscriptions/{0}/resourceGroups/{1}/providers/Microsoft.ResourceHealth/availabilityStatuses?api-version=2022-10-01";

        /// <summary>
        /// Endpoint for querying application insights resources
        /// </summary>
        public static readonly string AIQueryEndpoint = "https://api.applicationinsights.io/v1/apps/{0}/query";

        /// <summary>
        /// Timeout for querying application insights resources
        /// </summary>
        public static readonly TimeSpan AIQueryTimeout = TimeSpan.FromMinutes(30);

        /// <summary>
        /// Application id for the target application insights resource
        /// </summary>
        public static readonly string ApplicationInsightsId = Environment.GetEnvironmentVariable("ApplicationInsightsId");

        /// <summary>
        /// Identifier for the table containing metrics
        /// </summary>
        public static readonly string MetricsIdentifierString = "customMetrics";

        /// <summary>
        /// Identifier for the table containing learner events
        /// </summary>
        public static readonly string LearnerEventsIdentifierString = "learner";

        /// <summary>
        /// Identifier for the table containing admin events
        /// </summary>
        public static readonly string AdminEventsIdentifierString = "admin";

        /// <summary>
        /// Identifier for the table containing page views
        /// </summary>
        public static readonly string PageViewsIdentifierString = "pageViews";

        /// <summary>
        /// Identifier for the query containing active users
        /// </summary>
        public static readonly string ActiveUsersIdentifierString = "ActiveUsers";

        /// <summary>
        /// Identifier for the query containing daily active users
        /// </summary>
        public static readonly string DailyActiveUsers = "Daily";

        /// <summary>
        /// Identifier for the query containing weekly active users
        /// </summary>
        public static readonly string WeeklyActiveUsers = "Weekly";

        /// <summary>
        /// Identifier for the query containing monthly active users
        /// </summary>
        public static readonly string MonthlyActiveUsers = "Monthly";

        /// <summary>
        /// Time span in hours for daily active users
        /// </summary>
        public static readonly int DailyActiveUsersTimeSpan = 24;

        /// <summary>
        /// Time span in hours for weekly active users
        /// </summary>
        public static readonly int WeeklyActiveUsersTimeSpan = 24 * 7;

        /// <summary>
        /// Time span in hours for monthly active users
        /// </summary>
        public static readonly int MonthlyActiveUsersTimeSpan = 24 * 30;

        /// <summary>
        /// Website Ping Timeout In Seconds
        /// </summary>
        public static readonly int WebsitePingTimeout = int.Parse(Environment.GetEnvironmentVariable("WebsitePingTimeout") ?? "30");

        /// <summary>
        /// Azure Health Ping Timeout In Seconds
        /// </summary>
        public static readonly int AzureHealthPingTimeout = int.Parse(Environment.GetEnvironmentVariable("AzureHealthPingTimeout") ?? "30");

        /// <summary>
        /// Parallelism in Uptime Monitoring Scheduler.
        /// </summary>
        public static readonly int ParallelismInUptimeMonitoringScheduler = int.Parse(Environment.GetEnvironmentVariable("ParallelismInUptimeMonitoringScheduler") ?? "8");
    }
}
