using shared.Models;

namespace shared.Services
{
    public interface ICosmosService
    {
        Task<T> saveAsset<T>(T entity) where T : AssetEntity;

        Task<T> saveAssetMetadata<T>(T entity) where T : AssetMetadata;

        Task<T> saveBatch<T>(T entity) where T : Batch;

        Task<T> saveAssetResult<T>(T entity) where T : AssetResult;

        Task<AssetSuccess> saveAssetSuccess<T>(T entity) where T : AssetEntity;

        Task<AssetError> saveAssetError<T>(T entity) where T : AssetEntity;

        Task<List<BatchAsset>> getAssetsForBatch(string batchId);

        Task<List<Asset>> getAssetsByIds(List<string> assetIdList);

        Task<List<Asset>> getAssetsByStatus(MigrationStatus status);

        Task<List<Asset>> getBatchAssetsByStatus(MigrationStatus status);

        Task<T> getItem<T>(string id, string pk);

        Task SetAssetRunning(string assetId, string batchId);

        Task<Batch> SetAssetCompleted(string assetId, string batchId, string outputUrl, string assetType, string manifestName, List<AssetFile> assetFiles);

        Task SetAssetError(string assetId, string batchId, string error);

        Task<List<Batch>> listBatchesByStatus(MigrationStatus status, int count = 1);

        Task<AppConfiguration> LoadAppConfiguration();

        Task<T> saveConfiguration<T>(T entity) where T : AppConfiguration;

        Task<AppConfiguration> UpdateAppConfiguration(string subscriptionId, string resourceGroupName, string amsAccountName, string targetStorageAccountName, string targetContainerNamePrefix, string outputType);
        
        Task<List<HigherMigrationTimesResult>> GetHigherTimes(int top);

        Task<List<Asset>> GetCompletedAssets();

        Task<List<Asset>> GetRunningAssets();

        Task<List<Asset>> GetQueuedAssets();

        Task<List<Asset>> GetPendingAssets();
    }
}
