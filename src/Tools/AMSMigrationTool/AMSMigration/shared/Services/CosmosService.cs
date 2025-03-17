using Microsoft.Azure.Cosmos;
using Microsoft.Extensions.Logging;
using shared.Models;

namespace shared.Services
{
    public class CosmosService : ICosmosService
    {
        private readonly CosmosClient _cosmosClient;
        private readonly ILogger<CosmosService> _logger;
        private const string DBName = "ams-migration";
        private readonly string _containerName;
        private const string setCompletedAssetSpId = "updateCompletedAsset";
        private const string setErrorAssetSpId = "updateErrorAsset";
        private const string updateSuccessCounterSpId = "updateSuccessCounter";
        private const string updateErrorCounterSpId = "updateErrorCounter";

        public CosmosService(CosmosClient cosmosClient, ILogger<CosmosService> logger, string containerName)
        {
            _cosmosClient = cosmosClient;
            _logger = logger;
            _containerName = containerName;
        }

        public async Task<T> saveAsset<T>(T entity) where T : AssetEntity
        {
            var container = _cosmosClient.GetDatabase(DBName).GetContainer(_containerName);
            entity.LastActivityDateTime = DateTime.UtcNow;
            var result = await container.UpsertItemAsync(entity, new PartitionKey(entity.Pk));

            return result.Resource;
        }

        public async Task<T> saveAssetMetadata<T>(T entity) where T : AssetMetadata
        {
            var container = _cosmosClient.GetDatabase(DBName).GetContainer(_containerName);
            var result = await container.UpsertItemAsync(entity, new PartitionKey(entity.Pk));

            return result.Resource;
        }

        public async Task<T> saveBatch<T>(T entity) where T : Batch
        {
            var container = _cosmosClient.GetDatabase(DBName).GetContainer(_containerName);
            var result = await container.UpsertItemAsync(entity, new PartitionKey(entity.Pk));

            return result.Resource;
        }

        public async Task<T> saveConfiguration<T>(T entity) where T : AppConfiguration
        {
            var container = _cosmosClient.GetDatabase(DBName).GetContainer(_containerName);
            var result = await container.UpsertItemAsync(entity, new PartitionKey(entity.Pk));

            return result.Resource;
        }

        public async Task<T> saveAssetResult<T>(T entity) where T : AssetResult
        {
            var container = _cosmosClient.GetDatabase(DBName).GetContainer(_containerName);
            var result = await container.UpsertItemAsync(entity, new PartitionKey(entity.Pk));

            return result.Resource;
        }

        public async Task<T> getItem<T>(string id, string pk)
        {
            var container = _cosmosClient.GetDatabase(DBName).GetContainer(_containerName);

            var item = await container.ReadItemAsync<T>(
                id: id,
                partitionKey: new PartitionKey(pk)
            );

            return item;
        }

        public async Task<AssetSuccess> saveAssetSuccess<T>(T entity) where T : AssetEntity
        {
            var container = _cosmosClient.GetDatabase(DBName).GetContainer(_containerName);
            entity.Status = MigrationStatus.Completed;
            entity.MigrationEndTime = DateTime.Now;
            entity.LastActivityDateTime = DateTime.UtcNow;

            var assetSuccess = new AssetSuccess()
            {
                Pk = entity.Id,
                Timestamp = entity.MigrationEndTime.Value,
                Url = entity.Url!
            };

            var result = await container.CreateItemAsync(assetSuccess, new PartitionKey(assetSuccess.Pk));

            var upsertResponse = await container.UpsertItemAsync(entity);

            return result.Resource;
        }

        public async Task<AssetError> saveAssetError<T>(T entity) where T : AssetEntity
        {
            var container = _cosmosClient.GetDatabase(DBName).GetContainer(_containerName);
            entity.Status = MigrationStatus.Error;
            entity.MigrationEndTime = DateTime.Now;

            var assetSuccess = new AssetError()
            {
                Pk = entity.Id,
                Timestamp = entity.MigrationEndTime.Value,
                Error = entity.Error!
            };

            var result = await container.CreateItemAsync(assetSuccess, new PartitionKey(assetSuccess.Pk));

            var upsertResponse = await container.UpsertItemAsync(entity);

            return result.Resource;
        }

        public async Task<List<BatchAsset>> getAssetsForBatch(string batchId)
        {
            var container = _cosmosClient.GetDatabase(DBName).GetContainer(_containerName);
            var assetList = new List<BatchAsset>();

            var parameterizedQuery = new QueryDefinition(
                query: "SELECT * FROM c WHERE c.pk = @pk and c.id!=@pk"
            ).WithParameter("@pk", batchId);

            // Query multiple items from container
            using FeedIterator<BatchAsset> filteredFeed = container.GetItemQueryIterator<BatchAsset>(
                queryDefinition: parameterizedQuery
            );

            // Iterate query result pages
            while (filteredFeed.HasMoreResults)
            {
                FeedResponse<BatchAsset> response = await filteredFeed.ReadNextAsync();

                // Iterate query results
                foreach (BatchAsset item in response)
                {
                    assetList.Add(item);
                }
            }

            return assetList;
        }

        public async Task<List<Asset>> getAssetsByIds(List<string> assetIdList)
        {
            var container = _cosmosClient.GetDatabase(DBName).GetContainer(_containerName);
            var assetList = new List<Asset>();

            var chunks = assetIdList.Chunk(10);
            var query = "SELECT * FROM c WHERE c.id = c.pk AND ARRAY_CONTAINS(@ids, c.id)";

            foreach (var chunk in chunks)
            {
                var parameterizedQuery = new QueryDefinition(query: query).WithParameter("@ids", chunk);

                using FeedIterator<Asset> filteredFeed = container.GetItemQueryIterator<Asset>(
                    queryDefinition: parameterizedQuery
                );

                while (filteredFeed.HasMoreResults)
                {
                    FeedResponse<Asset> response = await filteredFeed.ReadNextAsync();
                    foreach (Asset item in response)
                    {
                        assetList.Add(item);
                    }
                }
            }

            return assetList;
        }

        public async Task<List<Asset>> getAssetsByStatus(MigrationStatus status)
        {
            var container = _cosmosClient.GetDatabase(DBName).GetContainer(_containerName);
            var assetList = new List<Asset>();

            var query = "SELECT * FROM c WHERE c.id = c.pk AND c.status = @status and c.id not like 'BATCH$%'";

            var parameterizedQuery = new QueryDefinition(query: query).WithParameter("@status", status);

            using FeedIterator<Asset> filteredFeed = container.GetItemQueryIterator<Asset>(
                queryDefinition: parameterizedQuery
            );

            while (filteredFeed.HasMoreResults)
            {
                FeedResponse<Asset> response = await filteredFeed.ReadNextAsync();
                foreach (Asset item in response)
                {
                    assetList.Add(item);
                }
            }
            
            return assetList;
        }
        public async Task<List<Asset>> getBatchAssetsByStatus(MigrationStatus status)
        {
            var container = _cosmosClient.GetDatabase(DBName).GetContainer(_containerName);
            var assetList = new List<Asset>();

            var query = "SELECT * FROM c WHERE c.id != c.pk AND c.status = @status";

            var parameterizedQuery = new QueryDefinition(query: query).WithParameter("@status", status);

            using FeedIterator<Asset> filteredFeed = container.GetItemQueryIterator<Asset>(
                queryDefinition: parameterizedQuery
            );

            while (filteredFeed.HasMoreResults)
            {
                FeedResponse<Asset> response = await filteredFeed.ReadNextAsync();
                foreach (Asset item in response)
                {
                    assetList.Add(item);
                }
            }

            return assetList;
        }

        public async Task SetAssetRunning(string assetId, string batchId)
        {
            var asset = await getItem<Asset>(assetId, assetId);
            var batchAsset = await getItem<BatchAsset>(assetId, batchId);
            var batch = await getItem<Batch>(batchId, batchId);

            asset.Status = MigrationStatus.Running;
            asset.MigrationStartTime = DateTime.UtcNow;
            asset.LastActivityDateTime = DateTime.UtcNow;

            batchAsset.Status = MigrationStatus.Running;
            batchAsset.MigrationStartTime = DateTime.UtcNow;
            batchAsset.LastActivityDateTime = DateTime.UtcNow;

            await saveAsset(asset);
            await saveAsset(batchAsset);

            if (batch.Status == MigrationStatus.Queued)
            {
                batch.Status = MigrationStatus.Running;
                batch.MigrationStartTime = DateTime.UtcNow;
                await saveBatch(batch);
            }
        }

        public async Task<Batch> SetAssetCompleted(string assetId, string batchId, string outputUrl, string assetType, string manifestName, List<AssetFile> assetFiles)
        {
            var migrationEndTime = DateTime.UtcNow;

            var asset = await getItem<Asset>(assetId, assetId);
            asset.Status = MigrationStatus.Completed;
            asset.MigrationEndTime = migrationEndTime;
            asset.Url = outputUrl;
            asset.AssetType = assetType;
            asset.ManifestName = manifestName;
            asset.LastActivityDateTime = DateTime.UtcNow;

            await saveAsset(asset);

            var assetSuccess = new AssetSuccess()
            {
                Pk = assetId,
                Url = outputUrl,
                Timestamp = migrationEndTime
            };

            await saveAssetResult(assetSuccess);

            var executionSuccess = new ExecutionSuccess(asset, batchId);

            await saveAsset(executionSuccess);

            var assetMetadata = new AssetMetadata()
            {
                Id = assetId,
                AssetFiles = assetFiles
            };

            await saveAssetMetadata(assetMetadata);

            var parameters = new dynamic[] { assetId, batchId, outputUrl, assetType, manifestName };
            var resultBatch = await ExecuteStoredProcedureAsync<Batch>(setCompletedAssetSpId, batchId, parameters);
            var resultUpdateSuccessConter = await ExecuteStoredProcedureAsync<dynamic>(updateSuccessCounterSpId, "COUNTER");

            return resultBatch;
        }

        public async Task SetAssetError(string assetId, string batchId, string error)
        {
            var asset = await getItem<Asset>(assetId, assetId);
            asset.Status = MigrationStatus.Error;
            asset.Error = error;
            asset.LastActivityDateTime = DateTime.UtcNow;

            await saveAsset(asset);

            var assetError = new AssetError()
            {
                Pk = assetId,
                Attempt = asset.Attempt,
                Error = error
            };

            await saveAssetResult(assetError);

            var executionError = new ExecutionError(asset, batchId);

            await saveAsset(executionError);

            var parameters = new dynamic[] { assetId, batchId, error };
            var resultErrorAsset = await ExecuteStoredProcedureAsync<dynamic>(setErrorAssetSpId, batchId, parameters);
            var resultUpdateErrorCounter = await ExecuteStoredProcedureAsync<dynamic>(updateErrorCounterSpId, "COUNTER");
        }

        public async Task<List<Batch>> listBatchesByStatus(MigrationStatus status, int count = 1)
        {
            QueryDefinition parameterizedQuery;
            if (count == -1)
            {
                parameterizedQuery = new QueryDefinition(
                                query: "SELECT * FROM c WHERE STARTSWITH(c.pk, 'BATCH$') AND STARTSWITH(c.id, 'BATCH$') AND c.status=@status"
                            ).WithParameter("@status", status);
            }
            else if (count >= 1)
            {
                parameterizedQuery = new QueryDefinition(
                                query: "SELECT TOP @count * FROM c WHERE STARTSWITH(c.pk, 'BATCH$') AND STARTSWITH(c.id, 'BATCH$') AND c.status=@status"
                            ).WithParameter("@count", count)
                            .WithParameter("@status", status);
            }
            else // count == 0 or count < -1
            {
                throw new ArgumentOutOfRangeException("count");
            }

            var container = _cosmosClient.GetDatabase(DBName).GetContainer(_containerName);
            var batchList = new List<Batch>();

            // Query multiple items from container
            using FeedIterator<Batch> filteredFeed = container.GetItemQueryIterator<Batch>(
                queryDefinition: parameterizedQuery
            );

            // Iterate query result pages
            while (filteredFeed.HasMoreResults)
            {
                FeedResponse<Batch> response = await filteredFeed.ReadNextAsync();

                // Iterate query results
                foreach (Batch item in response)
                {
                    batchList.Add(item);
                }
            }

            return batchList;
        }

        public async Task<AppConfiguration> LoadAppConfiguration()
        {
            try
            {
                return await getItem<AppConfiguration>(Constants.ConfigurationName, Constants.ConfigurationName);
            }
            catch (Exception ex)
            {
                _logger.LogWarning(ex, $"There was an issue retrieving the configuration entity. ConfigurationName: {Constants.ConfigurationName} ErrorMessage: {ex.Message}");
                return null;
            }
        }

        public async Task<List<HigherMigrationTimesResult>> GetHigherTimes(int top)
        {
            var container = _cosmosClient.GetDatabase(DBName).GetContainer(_containerName);

            var result = new List<HigherMigrationTimesResult>();

            var parameterizedQuery = new QueryDefinition(
                query: "SELECT c.id, DateTimeDiff('second', c.migrationStartTime, c.migrationEndTime) AS migrationDurationInSeconds " +
                "FROM c WHERE startswith(c.id, 'ASSET') AND startswith(c.pk, 'ASSET') AND c.status = 3 AND IS_DEFINED(c.migrationEndTime) AND IS_DEFINED(c.migrationStartTime)"
            );

            using FeedIterator<HigherMigrationTimesResult> filteredFeed = container.GetItemQueryIterator<HigherMigrationTimesResult>(
                queryDefinition: parameterizedQuery
            );

            // Iterate query result pages
            while (filteredFeed.HasMoreResults)
            {
                FeedResponse<HigherMigrationTimesResult> response = await filteredFeed.ReadNextAsync();

                // Iterate query results
                foreach (HigherMigrationTimesResult item in response)
                {
                    result.Add(item);
                }
            }

            result = result.OrderBy(item => item.MigrationDurationInSeconds).TakeLast(top).Reverse().ToList();

            return result;
        }

        public async Task<List<Asset>> GetCompletedAssets()
        {
            var completedAssetsQuery = "SELECT * FROM c WHERE startswith(c.id, 'ASSET') AND startswith(c.pk, 'ASSET') AND c.status = 3 AND IS_DEFINED(c.migrationEndTime) AND IS_DEFINED(c.migrationStartTime)";
            var result = await GetAssetsByQuery(completedAssetsQuery);

            return result;
        }

        public async Task<List<Asset>> GetRunningAssets()
        {
            var completedAssetsQuery = "SELECT * FROM c WHERE startswith(c.id, 'ASSET') AND startswith(c.pk, 'ASSET') AND c.status = 2";
            var result = await GetAssetsByQuery(completedAssetsQuery);

            return result;
        }

        public async Task<List<Asset>> GetQueuedAssets()
        {
            var completedAssetsQuery = "SELECT * FROM c WHERE startswith(c.id, 'ASSET') AND startswith(c.pk, 'ASSET') AND c.status = 1";
            var result = await GetAssetsByQuery(completedAssetsQuery);

            return result;
        }

        public async Task<List<Asset>> GetPendingAssets()
        {
            var completedAssetsQuery = "SELECT * FROM c WHERE startswith(c.id, 'ASSET') AND startswith(c.pk, 'ASSET') AND c.status = 0";
            var result = await GetAssetsByQuery(completedAssetsQuery);

            return result;
        }

        private async Task<List<Asset>> GetAssetsByQuery(string query)
        {
            var result = new List<Asset>();
            var container = _cosmosClient.GetDatabase(DBName).GetContainer(_containerName);

            var parameterizedQuery = new QueryDefinition(
                query: query
            );

            using FeedIterator<Asset> filteredFeed = container.GetItemQueryIterator<Asset>(
                queryDefinition: parameterizedQuery
            );

            // Iterate query result pages
            while (filteredFeed.HasMoreResults)
            {
                FeedResponse<Asset> response = await filteredFeed.ReadNextAsync();

                // Iterate query results
                foreach (Asset item in response)
                {
                    result.Add(item);
                }
            }

            return result;
        }

        private async Task<T> ExecuteStoredProcedureAsync<T>(string storedProcedureId, string partitionKeyValue, params dynamic[] parameters)
        {
            try
            {
                var partitionKey = new PartitionKey(partitionKeyValue);
                var container = _cosmosClient.GetDatabase(DBName).GetContainer(_containerName);
                var response = await container.Scripts.ExecuteStoredProcedureAsync<T>(
                    storedProcedureId,
                    partitionKey,
                    parameters
                );

                return response.Resource;
            }
            catch (CosmosException ex)
            {
                Console.WriteLine($"Cosmos DB exception occurred: {ex.Message}");
                throw;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"An error occurred: {ex.Message}");
                throw;
            }
        }

        public async Task<AppConfiguration> UpdateAppConfiguration(string subscriptionId, string resourceGroupName, string amsAccountName, string targetStorageAccountName, string targetContainerNamePrefix, string outputType)
        {
            var existingConfiguration = await LoadAppConfiguration();

            if (existingConfiguration == null)
            {
                existingConfiguration = new AppConfiguration();
            }

            var monitoredEnvironment = existingConfiguration.MonitoredEnvironments
                .Where(environment => environment.SubscriptionId == subscriptionId && environment.ResourceGroupName == resourceGroupName)
                .FirstOrDefault();

            var amsConfiguration = new AmsConfiguration()
            {
                TargetStorageAccountName = targetStorageAccountName,
                TargetContainerNamePrefix = targetContainerNamePrefix,
                AmsAccountName = amsAccountName,
                OutputType = outputType
            };

            if (monitoredEnvironment == null)
            {
                existingConfiguration.MonitoredEnvironments.Add(
                    new MonitoredEnvironment()
                    {
                        SubscriptionId = subscriptionId,
                        ResourceGroupName = resourceGroupName,
                        AmsConfigurations = new List<AmsConfiguration> { amsConfiguration }
                    });
            }
            else if (!monitoredEnvironment.AmsConfigurations.Where(amsConfiguration => amsConfiguration.AmsAccountName == amsAccountName).Any())
            {
                monitoredEnvironment.AmsConfigurations.Add(amsConfiguration);
            }

            await saveConfiguration(existingConfiguration);

            return existingConfiguration;
        }

    }
}
