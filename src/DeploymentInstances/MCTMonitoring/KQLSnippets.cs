// ***********************************************************************
// <copyright file="KQLSnippets.cs" company="Microsoft Corporation">
//     Copyright (c) . All rights reserved.
// </copyright>
// <summary></summary>
// ***********************************************************************

namespace MCTMonitoring
{
    /// <summary>
    /// Class containing common query snippets in KQL
    /// </summary>
    public class KQLSnippets
    {
        /// <summary>
        /// KQL snippet for filtering by a given timestamp range
        /// </summary>
        public const string TimestampFilterQuery = "| where timestamp >= datetime({0}) and timestamp < datetime({1})";

        /// <summary>
        /// KQL snippet for summarizing requests telemetry data
        /// </summary>
        public const string RequestsTelemetryQuery = "| summarize Count=sum(itemCount), AvgResponseTime=sum(itemCount*duration)/sum(itemCount) by bin(timestamp, 15m), WebsiteName=app, RequestPath=name, ClientCountry=client_CountryOrRegion, Success=success, ResponseCode=resultCode";

        /// <summary>
        /// KQL snippet for combining results of a cross resource query
        /// </summary>
        public const string CrossResourceQuery = "union with_source=app {0}";

        /// <summary>
        /// KQL snippet for summarizing metrics telemetry data
        /// </summary>
        public const string MetricsTelemetryQuery = "| where customDimensions [\"PublishedTelemetry\"] has \"True\" | project timestamp, metricName = name, value, metricValue = customDimensions[name], WebsiteName=app | summarize arg_max(timestamp, *) by metricName";

        /// <summary>
        /// KQL snippet for summarizing learner events telemetry data
        /// </summary>
        public const string LearnerEventsTelemetryQuery = "| where isempty(customDimensions.page_name) and customDimensions [\"publishedTelemetry\"] has \"true\"" +
            "| distinct timestamp, name, tostring(customDimensions), client_Type, client_OS, client_Browser, itemCount, app" +
            "| extend learnerCustomDimensions = todynamic(customDimensions)" +
            "| evaluate bag_unpack(learnerCustomDimensions, \"cd_\")" +
            "| summarize eventCount = sum(itemCount), userCount = dcount(cd_userIdHash), clientCount = dcount(client_Type), osCount = dcount(client_OS), browserCount = dcount(client_Browser) by eventName = name, bin(timestamp, 5m), WebsiteName = app";

        /// <summary>
        /// KQL snippet for admin events telemetry data
        /// </summary>
        public const string AdminEventsTelemetryQuery = "| where isnotempty(customDimensions.page_name) and customDimensions [\"publishedTelemetry\"] has \"true\"" +
            "| distinct timestamp, name, tostring(customDimensions), client_Type, client_OS, client_Browser, itemCount, app" +
            "| extend adminMetadata = replace_regex(customDimensions, @'\"userIdHash\":\"\\w*\",', @'')" +
            "| project timestamp, eventName = name, eventCount = itemCount, metadata = adminMetadata, clientType =  client_Type, clientOS= client_OS, clientBrowser = client_Browser, WebsiteName = app";

        /// <summary>
        /// KQL snippet for summarizing page views data
        /// </summary>
        public const string PageViewsTelemetryQuery = "| summarize viewCount = sum(itemCount), avgDuration = avg(duration) by pageName = name, bin(timestamp, 5m), pageUrl = url, WebsiteName = app";

        /// <summary>
        /// KQL snippet for summarizing active users query
        /// </summary>
        public const string ActiveUsersQuery = "| where isempty(customDimensions.page_name) and customDimensions [\"publishedTelemetry\"] has \"true\" and name contains \"sign\"" +
            "| summarize value = dcount(tostring(customDimensions[\"userIdHash\"])) by timestamp = now(), metricName = \"{0}ActiveUsers\", metricValue = \"\", WebsiteName =  app" +
            "| project metricName, timestamp, value, metricValue, WebsiteName";
    }
}
