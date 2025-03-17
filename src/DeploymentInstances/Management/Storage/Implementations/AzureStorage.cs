// ***********************************************************************
// <copyright file="AzureStorage.cs" company="Microsoft Corporation">
//     Copyright (c) . All rights reserved.
// </copyright>
// <summary></summary>
// ***********************************************************************

namespace Management.Storage.Implementations
{
    using System;
    using System.Threading.Tasks;
    using Management.Deployment;
    using Management.Logging;
    using Management.Models.Deployment;
    using Management.Storage.Contracts;
    using Microsoft.ApplicationInsights;
    using Microsoft.Extensions.Logging;
    using Microsoft.WindowsAzure.Storage;
    using Microsoft.WindowsAzure.Storage.Table;

    /// <summary>
    /// Class AzureStorage
    /// </summary>
    public class AzureStorage : ISecondaryStorage
    {
        /// <summary>
        /// Gets or sets the logger
        /// </summary>
        private ILogger logger;

        /// <summary>
        /// Gets or sets the telemetry client
        /// </summary>
        private TelemetryClient telemetryClient;

        /// <summary>
        /// Gets or sets the storage instance
        /// </summary>
        private CloudStorageAccount storageInstance;

        /// <summary>
        /// Gets or sets the table client instance
        /// </summary>
        private CloudTableClient tableClient;

        #region Public methods

        /// <summary>
        /// Initializes a new instance of the <see cref="AzureStorage" /> class
        /// </summary>
        /// <param name="loggerInstance">Logger instance</param>
        /// <param name="telemetryClientInstance">Telemetry client instance</param>
        public AzureStorage(ILogger loggerInstance, TelemetryClient telemetryClientInstance)
        {
            this.logger = loggerInstance;
            this.telemetryClient = telemetryClientInstance;
        }

        /// <summary>
        /// Delete entity from the table, and move to archive table.
        /// </summary>
        /// <param name="tableName">Table name</param>
        /// <param name="deployment">Deployment Object.</param>
        /// <param name="archiveTableName">Archive table name.</param>
        /// <returns>Boolean value defining whether the value was successfully Deleted</returns>
        public async Task<bool> SoftDeleteDeploymentEntity(string tableName, Deployment deployment, string archiveTableName)
        {
            if (deployment == null)
            {
                this.logger.LogInvalidTableEntryParameters(tableName, deployment);
                return false;
            }

            try
            {
                CloudTable archiveTable = await this.GetCloudTable(archiveTableName);
                if (archiveTable == null)
                {
                    this.logger.LogInvalidTableEntryParameters(archiveTableName, deployment);
                    return false;
                }

                CloudTable cloudTable = await this.GetCloudTable(tableName);
                if (cloudTable == null)
                {
                    this.logger.LogInvalidTableEntryParameters(tableName, deployment);
                    return false;
                }

                TableOperation insertOrUpdateOperation = TableOperation.InsertOrReplace(deployment);
                TableOperation deleteOperation = TableOperation.Delete(deployment);

                // Adding the entity into archive table
                await archiveTable.ExecuteAsync(insertOrUpdateOperation);

                // Removing the entity from the deployment table
                await cloudTable.ExecuteAsync(insertOrUpdateOperation);
                await cloudTable.ExecuteAsync(deleteOperation);

                return true;
            }
            catch (StorageException ex)
            {
                this.telemetryClient.TrackDeleteTableEntryException(tableName, deployment, ex);
                return false;
            }
            catch (Exception ex)
            {
                this.telemetryClient.TrackDeleteTableEntryException(tableName, deployment, ex);
                return false;
            }
        }

        /// <summary>
        /// Insert table entity into table
        /// </summary>
        /// <param name="tableName">Table name</param>
        /// <param name="tableEntity">Table entity</param>
        /// <returns>Boolean value defining whether the value was successfully added</returns>
        public async Task<bool> InsertOrUpdateTableEntity(string tableName, TableEntity tableEntity)
        {
            if (string.IsNullOrWhiteSpace(tableName) || tableEntity == null)
            {
                this.logger.LogInvalidTableEntryParameters(tableName, tableEntity);
                return false;
            }

            try
            {
                CloudTable cloudTable = await this.GetCloudTable(tableName);

                if (cloudTable == null)
                {
                    this.logger.LogInvalidTableEntryParameters(tableName, tableEntity);
                    return false;
                }

                TableOperation insertOperation = TableOperation.InsertOrReplace(tableEntity);
                await cloudTable.ExecuteAsync(insertOperation);
                return true;
            }
            catch (StorageException ex)
            {
                string errorCode = ex.RequestInformation?.ExtendedErrorInformation?.ErrorCode;
                if (!string.IsNullOrWhiteSpace(errorCode) && errorCode.Equals(ErrorResources.StorageEntityAlreadyExists, StringComparison.InvariantCultureIgnoreCase))
                {
                    return true;
                }

                this.telemetryClient.TrackInsertTableEntryException(tableName, tableEntity, ex);
                return false;
            }
            catch (Exception ex)
            {
                this.telemetryClient.TrackInsertTableEntryException(tableName, tableEntity, ex);
                return false;
            }
        }

        /// <summary>
        /// Get table entity
        /// </summary>
        /// <param name="tableName">Table name</param>
        /// <param name="partitionKey">Partition key</param>
        /// <param name="rowKey">Row key</param>
        /// <returns>Table entity with specified filters</returns>
        public async Task<Deployment> GetDeploymentEntity(string tableName, string partitionKey, string rowKey)
        {
            if (string.IsNullOrWhiteSpace(tableName)
                || string.IsNullOrWhiteSpace(partitionKey)
                || string.IsNullOrWhiteSpace(rowKey))
            {
                return null;
            }

            string partitionKeyFilter = TableQuery.GenerateFilterCondition(nameof(TableEntity.PartitionKey), QueryComparisons.Equal, partitionKey);
            string rowKeyFilter = TableQuery.GenerateFilterCondition(nameof(TableEntity.RowKey), QueryComparisons.Equal, rowKey);

            try
            {
                CloudTable cloudTable = await this.GetCloudTable(tableName);

                if (cloudTable == null)
                {
                    this.logger.LogInvalidTableFetchParameters(tableName, partitionKey, rowKey);
                    return null;
                }

                TableQuery<Deployment> tableEntityQuery = new TableQuery<Deployment>()
                    .Where(TableQuery.CombineFilters(partitionKeyFilter, TableOperators.And, rowKeyFilter));

                var deployments = await cloudTable.ExecuteQuerySegmentedAsync(tableEntityQuery, null);

                if (deployments == null || deployments.Results == null || deployments.Results.Count < 1)
                {
                    return null;
                }
                else
                {
                    return deployments.Results[0];
                }
            }
            catch (Exception ex)
            {
                this.telemetryClient.TrackInvalidTableFetchParameters(tableName, partitionKey, rowKey, ex);
                return null;
            }
        }

        #endregion

        #region Private methods

        /// <summary>
        /// Gets the cloud storage account.
        /// </summary>
        /// <returns>Cloud Storage Account.</returns>
        private CloudStorageAccount GetStorageAccount()
        {
            if (this.storageInstance != null)
            {
                return this.storageInstance;
            }

            try
            {
                this.storageInstance = CloudStorageAccount.Parse(Environment.GetEnvironmentVariable(Constants.SecondaryStorageConnectionString));
                return this.storageInstance;
            }
            catch (Exception ex)
            {
                this.telemetryClient.TrackInvalidStorageConnectionStringException(ex);
                return null;
            }
        }

        /// <summary>
        /// Get cloud table
        /// </summary>
        /// <param name="tableName">Table name</param>
        /// <returns>Cloud table instance</returns>
        private async Task<CloudTable> GetCloudTable(string tableName)
        {
            try
            {
                if (this.tableClient == null)
                {
                    this.tableClient = this.GetStorageAccount().CreateCloudTableClient();
                }

                CloudTable cloudTable = this.tableClient.GetTableReference(tableName);
                await cloudTable.CreateIfNotExistsAsync();

                return cloudTable;
            }
            catch (Exception ex)
            {
                this.telemetryClient.TrackInvalidStorageConnectionStringException(ex);
                return null;
            }
        }

        #endregion
    }
}
