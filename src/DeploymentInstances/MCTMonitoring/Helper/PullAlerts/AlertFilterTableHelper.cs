// <copyright file="AlertFilterTableHelper.cs" company="Microsoft Corporation">
// Copyright (c) Microsoft Corporation. All rights reserved.
// </copyright>

namespace MCTMonitoring.Helper.PullAlerts
{
    using System.Collections.Generic;
    using System.Threading.Tasks;
    using MCTMonitoring.Models.PullAlerts;
    using Microsoft.Azure.Cosmos.Table;

    /// <summary>
    /// AlertFilterTableHelper contains AlertFilterTable helper functions.
    /// </summary>
    public class AlertFilterTableHelper
    {
        private readonly CloudTable alertFilterTable;

        /// <summary>
        /// Initializes a new instance of the <see cref="AlertFilterTableHelper"/> class.
        /// </summary>
        /// <param name="alertFilterTable">AlertFilterTable table reference.</param>
        public AlertFilterTableHelper(CloudTable alertFilterTable)
        {
            this.alertFilterTable = alertFilterTable;
        }

        /// <summary>
        /// Fetch all the active AlertFilters from AlertFilterTableModel.
        /// </summary>
        /// <returns>Return list of AlertFilterTableModel.</returns>
        public async Task<List<AlertFilterTableModel>> ActiveAlertFilterAsync()
        {
            var query = new TableQuery<AlertFilterTableModel>().Where(this.ActiveAlertsFilterQuery());
            TableContinuationToken continuationToken = null;
            var alertFilters = new List<AlertFilterTableModel>();

            do
            {
                var queryResult = await this.alertFilterTable.ExecuteQuerySegmentedAsync(query, continuationToken);
                continuationToken = queryResult.ContinuationToken;
                alertFilters.AddRange(queryResult.Results);
            }
            while (continuationToken != null);

            return alertFilters;
        }

        // Create query string to fetch all the active AlertsFilter.
        private string ActiveAlertsFilterQuery()
        {
            return TableQuery.GenerateFilterConditionForBool(nameof(AlertFilterTableModel.IsActive), QueryComparisons.Equal, true);
        }
    }
}
