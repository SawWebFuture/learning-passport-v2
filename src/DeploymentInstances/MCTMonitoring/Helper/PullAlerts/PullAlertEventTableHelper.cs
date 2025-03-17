// <copyright file="PullAlertEventTableHelper.cs" company="Microsoft Corporation">
// Copyright (c) Microsoft Corporation. All rights reserved.
// </copyright>

namespace MCTMonitoring.Helper.PullAlerts
{
    using System;
    using System.Collections.Generic;
    using System.Linq;
    using System.Threading.Tasks;
    using MCTMonitoring.Models.PullAlerts;
    using MCTMonitoring.Models.PullAlerts.Tables;
    using Microsoft.Azure.Cosmos.Table;
    using Microsoft.Extensions.Logging;
    using Newtonsoft.Json;

    /// <summary>
    /// PullAlertEventTableHelper contains PullAlertEventTable helper functions.
    /// </summary>
    public class PullAlertEventTableHelper
    {
        private readonly ILogger log;
        private readonly string runId;
        private readonly CloudTable pullAlertEventTable;

        /// <summary>
        /// Initializes a new instance of the <see cref="PullAlertEventTableHelper"/> class.
        /// </summary>
        /// <param name="log">Logger object.</param>
        /// <param name="runId">Current runId.</param>
        /// <param name="pullAlertEventTable">pullAlertEventTable table reference.</param>
        public PullAlertEventTableHelper(ILogger log, string runId, CloudTable pullAlertEventTable)
        {
            this.log = log;
            this.runId = runId;
            this.pullAlertEventTable = pullAlertEventTable;
        }

        /// <summary>
        /// InsertAsync converts DeploymentTableModel object to PullAlertEvent object
        /// and tries to insert them in PullAlertEventTable.
        /// </summary>
        /// <param name="deployments">List of valid deployments.</param>
        /// <returns>Task.</returns>
        public async Task InsertAsync(List<DeploymentTableModel> deployments)
        {
            try
            {
                for (int i = 0; i < deployments.Count; i += 100)
                {
                    // Taking 100 deployments at a time to overcome the limitation of ExecuteBatchAsync of executing 100 entries at a time.
                    var deploymentsBatch = deployments.Skip(i).Take(100);
                    var tableOperationBatch = new TableBatchOperation();
                    foreach (var deployment in deploymentsBatch)
                    {
                        var valid = deployment.Validate();
                        if (!string.IsNullOrEmpty(valid))
                        {
                            this.log.LogError($"Invalid deployment object encountered skipping insert into {nameof(PullAlertEventTableModel)}. " +
                                $"Message: {valid}. " +
                                $"DeploymentTableModel: {JsonConvert.SerializeObject(deployment)}. " +
                                $"runId: {this.runId}");
                            continue;
                        }

                        var pullAlertEvent = new PullAlertEventTableModel(this.runId, deployment);
                        tableOperationBatch.InsertOrReplace(pullAlertEvent);
                    }

                    // Note: Batch runs inside a transaction. Even if one object is faulty entire transaction is reverted.
                    var result = await this.pullAlertEventTable.ExecuteBatchAsync(tableOperationBatch);
                    this.log.LogInformation($"Created entry in for each valid deployment in {Constants.PullAlertEventTableName}. runId: {this.runId}");
                }
            }
            catch (Exception e)
            {
                throw new Exception($"Batch operation for inserting PullAlertEvent into {nameof(PullAlertEventTableModel)} Failed. runId: {this.runId}", e);
            }
        }

        /// <summary>
        /// Fetch all the PullAlertEvent for a given runId.
        /// </summary>
        /// <returns>Return list of PullAlertEventTableModel.</returns>
        public async Task<List<PullAlertEventTableModel>> FetchPullAlertEventsForCurrentRunIdAsync()
        {
            var query = new TableQuery<PullAlertEventTableModel>().Where(this.PullAlertEventsForCurrentRunIdQuery());
            TableContinuationToken continuationToken = null;
            var pullAlertEvents = new List<PullAlertEventTableModel>();

            do
            {
                var queryResult = await this.pullAlertEventTable.ExecuteQuerySegmentedAsync(query, continuationToken);
                continuationToken = queryResult.ContinuationToken;
                pullAlertEvents.AddRange(queryResult.Results);
            }
            while (continuationToken != null);

            return pullAlertEvents;
        }

        /// <summary>
        /// Updates pullAlertEvent.
        /// </summary>
        /// <param name="pullAlertEvent">pullAlertEvent to be updated.</param>
        /// <returns>Task.</returns>
        public async Task UpdatePullAlertEventsAsync(PullAlertEventTableModel pullAlertEvent)
        {
            await this.pullAlertEventTable.ExecuteAsync(TableOperation.InsertOrMerge(pullAlertEvent));
        }

        private string PullAlertEventsForCurrentRunIdQuery()
        {
            string partitionFilter = TableQuery.GenerateFilterCondition(nameof(PullAlertEventTableModel.PartitionKey), QueryComparisons.Equal, this.runId);
            string runIdFilter = TableQuery.GenerateFilterCondition(nameof(PullAlertEventTableModel.RunId), QueryComparisons.Equal, this.runId);

            return TableQuery.CombineFilters(partitionFilter, TableOperators.And, runIdFilter);
        }
    }
}
