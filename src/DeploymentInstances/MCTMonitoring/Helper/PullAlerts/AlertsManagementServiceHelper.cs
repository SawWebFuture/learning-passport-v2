// <copyright file="AlertsManagementServiceHelper.cs" company="Microsoft Corporation">
// Copyright (c) Microsoft Corporation. All rights reserved.
// </copyright>

namespace MCTMonitoring.Helper.PullAlerts
{
    using MCTMonitoring.Models.PullAlerts.Messages;
    using MCTMonitoring.Models.PullAlerts.Tables;

    /// <summary>
    /// AlertsManagementServiceHelper contains utility functions for Microsoft.AlertsManagement resource provider.
    /// </summary>
    public class AlertsManagementServiceHelper
    {
        // AlertsManagement uri template.
        private const string AlertsManagementUriFormat = "https://management.azure.com/subscriptions/{0}/resourceGroups/{1}/providers/Microsoft.AlertsManagement/alerts?{2}";

        // Instructs API to return context as part of response.
        private const string IncludeContextQueryParam = "includeContext=true";

        // Hard coded AlertsManagement resource provider api version.
        // Return ApiVersion query parameter.
        private const string ApiVersionQueryParam = "api-version=2019-03-01";

        /// <summary>
        /// Form fully qualified alerts management uri.
        /// </summary>
        /// <param name="pullAlertsMessage">PullAlertsMessage contains start and end time.</param>
        /// <param name="alertEvent">PullAlertEventTableModel contains deployment details.</param>
        /// <returns>Uri string.</returns>
        public static string GetUri(PullAlertsMessage pullAlertsMessage, PullAlertEventTableModel alertEvent)
        {
            string queryParameters = GetQueryParameters(pullAlertsMessage);
            if (alertEvent.SubscriptionId != null && alertEvent.ResourceGroupName != null && queryParameters != null)
            {
                return string.Format(AlertsManagementUriFormat, alertEvent.SubscriptionId, alertEvent.ManagedResourceGroupName, queryParameters);
            }

            return null;
        }

        // Create query parameter string with api version and customTimeRange containing start and end time
        // For now only using customTimeRange to fetch alerts
        // Checkout other options at https://docs.microsoft.com/en-us/rest/api/monitor/alertsmanagement/alerts/get-all.
        private static string GetQueryParameters(PullAlertsMessage pullAlertsMessage)
        {
            return string.Format(
                "{0}&{1}&{2}", IncludeContextQueryParam, GetCustomTimeRangeQueryParam(pullAlertsMessage), ApiVersionQueryParam);
        }

        // Return customTimeRange query parameter.
        private static string GetCustomTimeRangeQueryParam(PullAlertsMessage pullAlertsMessage)
        {
            // customTimeRange format at https://docs.microsoft.com/en-us/powershell/module/az.alertsmanagement/get-azalert?view=azps-6.0.0
            // Supported format - <start-time>/<end-time> where time is in ISO-8601 format
            // Eg:- customTimeRange=2021-05-15T00:00:00.000Z/2021-06-09T00: 00:00.000Z
            return string.Format("customTimeRange={0}/{1}", pullAlertsMessage.StartTime.ToString(Constants.Iso8601DateTimeFormat), pullAlertsMessage.EndTime.ToString(Constants.Iso8601DateTimeFormat));
        }
    }
}
