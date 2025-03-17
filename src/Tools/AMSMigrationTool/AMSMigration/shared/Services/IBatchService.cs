using Azure.ResourceManager.Media;
using shared.Models;

namespace shared.Services
{
    public interface IBatchService
    {
        Task<List<BatchAsset>?> QueueBatch(Batch batch, bool processNextBatch = false);

        Task QueueNextBatch(bool enableAutoProcessNextBatch = false);

        List<Asset> GetAssetsForBatching(
            string subscriptionId,
            string resourceGroupName,
            string azureMediaServicesAccountName,
            IEnumerable<MediaAssetResource> filteredAssets,
            string targetStorageAccountName = "",
            string targetContainerNamePrefix = "",
            string outputType = "");

        Task<List<Batch>> BuildBatchesAndAssets(int batchSize, int maxBatchCount, List<Asset> assetsForBatching);

        List<Asset> PrepareAssetsFromAms(string subscriptionId, string resourceGroupName, string AmsAccountName, string targetStorageAccountName, string targetContainerNamePrefix, string outputType, List<MediaAssetResource> amsAssets, bool filterAlreadyMigratedAssets = true);

        Task<List<Asset>> FilterExistingNonErrorAssets(int maxAllowedAttemptsPerAsset, int serviceBusTimeToLive, List<Asset> joinedAssets);
    }
}
