// ***********************************************************************
// <copyright file="ContentMarketplaceTableClientFactory.cs" company="Microsoft Corporation">
// Copyright (c) Microsoft Corporation. All rights reserved.
// </copyright>
// <summary></summary>
// ***********************************************************************

using Microsoft.Azure.Cosmos.Table;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using Microsoft.Learning.Mlx.Commons;

namespace ContentMarketplaceDataSyncWebJob
{
    /// <summary>
    /// Factory class responsible for creating CloudTableClient instances.
    /// </summary>
    public static class ContentMarketplaceTableClientFactory
    {
        /// <summary>
        /// Instance of CloudTableClient.
        /// </summary>
        private static CloudTableClient? tableClient;

        /// <summary>
        /// Creates and configures a singleton instance of CloudTableClient.
        /// </summary>
        /// <param name="serviceProvider">The IServiceProvider instance for retrieving dependencies.</param>
        /// <returns>A configured singleton instance of CloudTableClient.</returns>
        public static CloudTableClient CreateCloudTableClient(IServiceProvider serviceProvider)
        {
            if (tableClient == null)
            {
                var logger = serviceProvider.GetRequiredService<ILogger<ContentMarketplaceDataSyncJob>>();

                try
                {
                    var connectionString = Secrets.GetStorageConnectionString();
                    ArgumentNullException.ThrowIfNullOrWhiteSpace(connectionString);

                    CloudStorageAccount storageAccount = CloudStorageAccount.Parse(connectionString);
                    tableClient = storageAccount.CreateCloudTableClient(new TableClientConfiguration());
                }
                catch (ArgumentNullException ex)
                {
                    logger?.LogError("Storage account connection string retrieval failed: Value is missing or empty.");
                    throw new ArgumentException("Azure Storage connection string is missing.", ex);
                }
                catch (Exception ex)
                {
                    logger?.LogError(ex, "Failed to initialize CloudTableClient for ExternalContentMarketPlace.");
                    throw;
                }
            }

            return tableClient;
        }
    }
}
