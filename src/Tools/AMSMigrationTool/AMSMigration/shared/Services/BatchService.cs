using Azure.ResourceManager.Media;
using Microsoft.Extensions.Logging;
using Newtonsoft.Json;
using shared.Models;
using System.Collections.Generic;

namespace shared.Services
{
    public class BatchService : IBatchService
    {
        private readonly ICosmosService _cosmosService;
        private readonly IServiceBusService _serviceBusService;
        private readonly ISqlService _sqlService;
        private readonly ILogger _logger;

        public BatchService(ICosmosService cosmosService, IServiceBusService serviceBusService, ISqlService sqlService, ILogger<ICosmosService> logger)
        {
            _cosmosService = cosmosService;
            _serviceBusService = serviceBusService;
            _sqlService = sqlService;
            _logger = logger;
        }

        public async Task<List<BatchAsset>?> QueueBatch(Batch batch, bool processNextBatch = false)
        {
            if (batch.Status != MigrationStatus.Pending)
            {
                return null;
            }

            var batchAssets = await _cosmosService.getAssetsForBatch(batch.Id);

            foreach (var batchAsset in batchAssets)
            {
                var asset = await _cosmosService.getItem<Asset>(batchAsset.Id, batchAsset.Id);

                if(asset.Status == MigrationStatus.Completed)
                {
                    await _cosmosService.SetAssetCompleted(asset.Id, batch.Id, asset.Url, asset.AssetType, asset.ManifestName, new List<AssetFile> { });
                    batchAsset.Status = MigrationStatus.Completed;
                    await _cosmosService.saveAsset(batchAsset);
                    continue;
                }

                var message = new MigrateAssetMessage()
                {
                    SubscriptionId = batchAsset.SubscriptionId,
                    ResourceGroup = batchAsset.ResourceGroup,
                    SourceStorageAccountName = batchAsset.SourceStorageAccountName,
                    TargetStorageAccountName = batchAsset.TargetStorageAccountName,
                    SourceContainerName = batchAsset.SourceContainerName,
                    TargetContainerName = batchAsset.TargetContainerName,
                    BatchId = batch.Id,
                    AssetId = batchAsset.Id,
                    ProcessNextBatch = processNextBatch,
                    OutputType = batchAsset.OutputType,
                };

                await _serviceBusService.QueueMessage(JsonConvert.SerializeObject(message));

                asset.Status = MigrationStatus.Queued;
                await _cosmosService.saveAsset(asset);

                batchAsset.Status = MigrationStatus.Queued;
                await _cosmosService.saveAsset(batchAsset);
            }

            batch.Status = MigrationStatus.Queued;
            await _cosmosService.saveBatch(batch);

            return batchAssets;
        }

        public async Task QueueNextBatch(bool enableAutoProcessNextBatch = false)
        {
            var batchList = await _cosmosService.listBatchesByStatus(MigrationStatus.Pending);

            if (batchList.Count > 0)
            {
                await QueueBatch(batchList.First(), enableAutoProcessNextBatch);
            }
        }

        public List<Asset> GetAssetsForBatching(
            string subscriptionId,
            string resourceGroupName,
            string azureMediaServicesAccountName,
            IEnumerable<MediaAssetResource> filteredAssets,
            string targetStorageAccountName = "",
            string targetContainerNamePrefix = "",
            string outputType = "")
        {
            var assetsForBatching = new List<Asset>();

            foreach (var filteredAsset in filteredAssets)
            {
                var targetStorageAccount = string.IsNullOrEmpty(targetStorageAccountName) ? filteredAsset.Data.StorageAccountName : targetStorageAccountName;
                var usingSameStorageAccount = filteredAsset.Data.StorageAccountName == targetStorageAccount;
                var assetNamePrefix = usingSameStorageAccount ? targetContainerNamePrefix : string.Empty;

                var asset = new Asset()
                {
                    AssetName = filteredAsset.Data.Name,
                    SourceStorageAccountName = filteredAsset.Data.StorageAccountName,
                    TargetStorageAccountName = targetStorageAccount,
                    SubscriptionId = subscriptionId,
                    ResourceGroup = resourceGroupName,
                    AzureMediaServicesAccountName = azureMediaServicesAccountName,
                    SourceContainerName = filteredAsset.Data.Container,
                    TargetContainerName = assetNamePrefix + filteredAsset.Data.Container,
                    Status = MigrationStatus.Pending,
                    OutputType = outputType == OutputType.ByteRange.ToString() ? OutputType.ByteRange : OutputType.Segments,
                };

                assetsForBatching.Add(asset);
            }

            return assetsForBatching;
        }

        public async Task<List<Batch>> BuildBatchesAndAssets(int batchSize, int maxBatchCount, List<Asset> assetsForBatching)
        {
            var chunks = assetsForBatching.Chunk(batchSize);

            if (maxBatchCount > 0)
            {
                chunks = chunks.Take(maxBatchCount);
            }

            var batchTasks = new List<Task<Batch>>();

            foreach (var chunk in chunks)
            {
                batchTasks.Add(CreateBatchEntities(chunk));
            }

            var batches = await Task.WhenAll(batchTasks);

            return batches.ToList();
        }

        public async Task<List<Asset>> FilterExistingNonErrorAssets(int maxAllowedAttemptsPerAsset, int serviceBusTimeToLive, List<Asset> joinedAssets)
        {
            var existingAssets = await _cosmosService.getAssetsByIds(joinedAssets.Select(a => a.Id).ToList());

            var assetsForBatching = joinedAssets.Except(existingAssets).ToList();

            foreach (var _asset in existingAssets)
            {
                if ((_asset.Status == MigrationStatus.Error && _asset.Attempt < maxAllowedAttemptsPerAsset) ||
                   (_asset.Status != MigrationStatus.Completed && _asset.Status != MigrationStatus.Error && _asset.LastActivityDateTime.HasValue && _asset.LastActivityDateTime.Value.AddHours(serviceBusTimeToLive) < DateTime.UtcNow))
                {
                    var updatedAsset = joinedAssets.Where(asset => asset.Id == _asset.Id).FirstOrDefault();

                    if (updatedAsset != null)
                    {
                        if (_asset.Status == MigrationStatus.Error)
                        {
                            updatedAsset.Attempt = _asset.Attempt + 1;
                        }
                        assetsForBatching.Add(updatedAsset);
                    }
                }
            }

            return assetsForBatching;
        }

        public List<Asset> PrepareAssetsFromAms(string subscriptionId, string resourceGroupName, string AmsAccountName, string targetStorageAccountName, string targetContainerNamePrefix, string outputType, List<MediaAssetResource> amsAssets, bool filterAlreadyMigratedAssets = true)
        {
            var lesson = _sqlService.GetLessonsAssetsIds();
            var filteredAmsAssets = amsAssets.Where(amsAsset => lesson.Contains(amsAsset.Data.AssetId.ToString())).ToList();

            var entityAssets = GetAssetsForBatching(
                            subscriptionId,
                            resourceGroupName,
                            AmsAccountName,
                            filteredAmsAssets,
                            targetStorageAccountName,
                            targetContainerNamePrefix,
                            outputType);

            return entityAssets;
        }

        private async Task<Batch> CreateBatchEntities(Asset[] chunk)
        {
            try
            {
                var batch = new Batch()
                {
                    Status = MigrationStatus.Pending,
                    AssetNumber = chunk.Count()
                };
                batch.setId(Guid.NewGuid());

                await _cosmosService.saveBatch(batch);

                foreach (var asset in chunk)
                {
                    await _cosmosService.saveAsset(asset);

                    var batchAsset = new BatchAsset(asset, batch.Pk);

                    await _cosmosService.saveAsset(batchAsset);
                }

                return batch;
            }
            catch(Exception ex)
            {
                _logger.LogError(ex, "There was an issue processing the batch. Delete all pending batches and try again.");
                throw;
            }
        }
    }
}
