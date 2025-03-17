// <copyright file="ContentProviderWrapper.cs" company="Microsoft Corporation">
// Copyright (c) Microsoft Corporation. All rights reserved.
// </copyright>using Microsoft.Azure.Cosmos.Table;
// <summary></summary>
// ***********************************************************************

namespace ContentMarketplaceDataSyncWebJob
{
    using Microsoft.Azure.Cosmos.Table;
    using Microsoft.Extensions.Logging;
    using Polly.Retry;
    using Polly;
    using System.Net;

    /// <summary>
    /// Defines an interface for populating Azure Table Storage with entities.
    /// </summary>
    public interface IPopulateStorageAccountHelper
    {
        /// <summary>
        /// Populates an Azure Table Storage with entities, ensuring table existence and retrying on transient errors.
        /// </summary>
        Task PopulateTableAsync<T>(string? tableName, List<T> entities) where T : TableEntity;
    }

    /// <summary>
    /// Helper class to populate Azure Table Storage with retry mechanism for transient errors.
    /// </summary>
    public class PopulateStorageAccountHelper : IPopulateStorageAccountHelper
    {
        /// <summary>
        /// Instance of CloudTableClient.
        /// </summary>
        private readonly CloudTableClient tableClient;

        /// <summary>
        /// Instance of logger
        /// </summary>
        private readonly ILogger<PopulateStorageAccountHelper> logger;

        /// <summary>
        /// Instance of AsyncRetryPolicy.
        /// </summary>
        private readonly AsyncRetryPolicy retryPolicy;

        /// <summary>
        /// Constant for retry count used to connect with storage account.
        /// </summary>
        private readonly int retryCount = 3;

        /// <summary>
        /// Initializes a new instance of the <see cref="PopulateStorageAccountHelper"/> class.
        /// </summary>
        /// <param name="tableClient">Azure Table Storage client.</param>
        /// <param name="logger">Logger instance for logging messages.</param>
        public PopulateStorageAccountHelper(CloudTableClient tableClient, ILogger<PopulateStorageAccountHelper> logger)
        {
            this.tableClient = tableClient;
            this.logger = logger;

            // Define a retry policy for handling transient errors
            this.retryPolicy = Policy
                .Handle<StorageException>(ex => IsTransientError(ex))
                .WaitAndRetryAsync(retryCount, retryAttempt => TimeSpan.FromSeconds(Math.Pow(2, retryAttempt)),
                    (exception, timeSpan, retryCount, context) =>
                    {
                        this.logger.LogWarning($"Retry {retryCount} for {context.OperationKey}: {exception.Message}");
                    });
        }

        /// <summary>
        /// Populates an Azure Table Storage with entities, ensuring table existence and retrying on transient errors.
        /// </summary>
        /// <typeparam name="T">Type of the entity, must inherit from TableEntity.</typeparam>
        /// <param name="tableName">The name of the Azure Table.</param>
        /// <param name="entities">List of entities to insert or merge.</param>
        public async Task PopulateTableAsync<T>(string? tableName, List<T> entities) where T : TableEntity
        {
            if (string.IsNullOrWhiteSpace(tableName))
            {
                logger.LogError("Configuration error: tableName is missing.");
                return;
            }
            var table = tableClient.GetTableReference(tableName);
            await table.CreateIfNotExistsAsync();

            foreach (var entity in entities)
            {
                await retryPolicy.ExecuteAsync(async context =>
                {
                    try
                    {
                        await table.ExecuteAsync(TableOperation.InsertOrMerge(entity));
                        logger.LogInformation($"Inserted/Updated entity in {tableName} with RowKey: {entity.RowKey}");
                    }
                    catch (StorageException ex)
                    {
                        logger.LogError(ex, $"Error inserting entity in {tableName}");
                        throw;
                    }
                }, new Context(entity.RowKey));
            }
        }

        /// <summary>
        /// Determines if the given StorageException is a transient error that should be retried.
        /// </summary>
        /// <param name="ex">The StorageException to evaluate.</param>
        /// <returns>True if the error is transient; otherwise, false.</returns>
        private bool IsTransientError(StorageException ex)
        {
            return ex.RequestInformation.HttpStatusCode == (int)HttpStatusCode.RequestTimeout || 
                   ex.RequestInformation.HttpStatusCode == (int)HttpStatusCode.TooManyRequests || 
                   ex.RequestInformation.HttpStatusCode >= (int)HttpStatusCode.InternalServerError;
        }
    }
}