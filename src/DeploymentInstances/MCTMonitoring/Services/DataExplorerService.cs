// <copyright file="DataExplorerService.cs" company="Microsoft Corporation">
// Copyright (c) Microsoft Corporation. All rights reserved.
// </copyright>

namespace MCTMonitoring.Services
{
    using System;
    using System.Data;
    using System.Threading.Tasks;
    using Kusto.Data;
    using Kusto.Data.Common;
    using Kusto.Data.Exceptions;
    using Kusto.Data.Net.Client;
    using Microsoft.Azure.Services.AppAuthentication;
    using Microsoft.Extensions.Logging;
    using Polly;
    using Polly.Retry;

    /// <summary>
    /// DataExplorerService declares functions
    /// which are used to interact with Azure DataExplorer.
    /// </summary>
    public class DataExplorerService : IDataExplorerService
    {
        private readonly ILogger<DataExplorerService> log;
        private readonly string clusterUri = Environment.GetEnvironmentVariable(EnvironmentVariableName.DataExplorerUri);

        // Cached client
        private ICslQueryProvider client;

        /// <summary>
        /// Initializes a new instance of the <see cref="DataExplorerService"/> class.
        /// </summary>
        /// <param name="log">Logger instance.</param>
        public DataExplorerService(ILogger<DataExplorerService> log)
        {
            this.log = log;
            this.PopulateCslQueryProvider();
        }

        /// <inheritdoc/>
        public async Task<IDataReader> ExecuteQueryAsync(string databaseName, string query, ClientRequestProperties properties)
        {
            IDataReader dataReader = null;
            while (dataReader == null)
            {
                try
                {
                    dataReader = await this.GetRetryPolicy(query).ExecuteAsync(async () =>
                   {
                       return await this.client.ExecuteQueryAsync(databaseName, query, properties);
                   });
                }
                catch (Exception e)
                {
                    this.log.LogError(e, string.Format("Encountered unknown exception while calling DataExplorer. Query: {0}. InnerException: {0}.", query, e.Message));
                    break;
                }
            }

            return dataReader;
        }

        /// <inheritdoc/>
        public async Task<IDataReader> ExecuteQueryAsyncNoRetries(string databaseName, string query, ClientRequestProperties properties)
        {
            return await this.client.ExecuteQueryAsync(databaseName, query, properties);
        }

        // Purges the query provider related with the passed in Kusto cluster name from the cache.
        private void ResetClient()
        {
            this.client.Dispose();
            this.client = null;
            this.PopulateCslQueryProvider();
        }

        // Creates Kusto client.
        private void PopulateCslQueryProvider()
        {
            if (this.client == null)
            {
                var azureServiceTokenProvider = new AzureServiceTokenProvider();
                var kcsb = new KustoConnectionStringBuilder(this.clusterUri)
                    .WithAadTokenProviderAuthentication(
                        () => azureServiceTokenProvider.GetAccessTokenAsync(this.clusterUri).GetAwaiter().GetResult());
                this.client = KustoClientFactory.CreateCslQueryProvider(kcsb);
            }
        }

        private AsyncRetryPolicy GetRetryPolicy(string query)
        {
            return Policy
            .Handle<KustoRequestThrottledException>()
            .Or<KustoRequestException>()
            .Or<KustoRequestException>()
            .Or<KustoClientTimeoutException>()
            .Or<KustoServiceException>()
            .Or<Exception>()
            .WaitAndRetryAsync(
                retryCount: 5,
                sleepDurationProvider: retryAttempt => TimeSpan.FromSeconds(Math.Pow(2, retryAttempt)),
                onRetry: (exception, sleepDuration, retryCount, context) =>
                {
                    if (exception is KustoRequestThrottledException)
                    {
                        this.log.LogWarning(string.Format(
                            "DataExplorer query execution failed due to DataExplorer throttling. Retrying. " +
                            "RetryCount: {0}. SleepDuration: {1}. InnerException: {2}.",
                            retryCount,
                            sleepDuration,
                            exception.Message));
                    }
                    else if (exception is KustoRequestException)
                    {
                        // Purge the cache and retry the query since the token may have expired. If it fails again, the exception will be raised again
                        // it's unlikely the token expired.
                        this.log.LogWarning(string.Format(
                            "DataExplorer query execution failed. Purging cached DataExplorer client. " +
                            "Retrying. RetryCount: {0}. SleepDuration: {1}. InnerException: {2}.",
                            retryCount,
                            sleepDuration,
                            exception.Message));
                        this.ResetClient();
                    }
                    else if (exception is KustoClientTimeoutException)
                    {
                        // Keep retrying on timeout exceptions.
                        this.log.LogWarning(string.Format(
                            "DataExplorer query execution failed due to time out. Retrying." +
                            "Query {0}. RetryCount: {1}. SleepDuration: {2}. InnerException: {3}.",
                            query,
                            retryCount,
                            sleepDuration,
                            exception.Message));
                    }
                    else if (exception is KustoServiceException)
                    {
                        // Keep retrying on service exceptions.
                        this.log.LogWarning(string.Format(
                            "DataExplorer query execution failed. Retrying. RetryCount: {0}. SleepDuration: {1}. InnerException: {2}.",
                            retryCount,
                            sleepDuration,
                            exception.Message));
                    }
                });
        }
    }
}
