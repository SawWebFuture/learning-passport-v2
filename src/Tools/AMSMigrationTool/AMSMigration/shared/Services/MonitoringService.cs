using Azure.Identity;
using Azure.ResourceManager.Media;
using shared.Models;
using System.Xml;

namespace shared.Services
{
    public interface IMonitoringService
    {
        Task<IList<string[]>> GetMigrationStatus();
        Task<IList<string[]>> GetMigrationErrors();
        Task<IList<string[]>> GetMigrationStats(int top);
    }

    public class MonitoringService : IMonitoringService
    {
        private readonly IMigrationConfiguration _configuration;
        private readonly ICosmosService _cosmosService;
        private readonly IBatchService _batchService;
        private readonly ISqlService _sqlService;

        public MonitoringService(IMigrationConfiguration configuration,
                                 ICosmosService cosmosService,
                                 IBatchService batchService,
                                 ISqlService sqlService)
        {
            _configuration = configuration;
            _cosmosService = cosmosService;
            _batchService = batchService;
            _sqlService = sqlService;
        }

        public async Task<IList<string[]>> GetMigrationErrors()
        {
            var defaultData = new List<string[]>
            {
                new string[] { "AmsAccountName", "StorageAccountName", "TargetStorageAccountName", "SourceContainerName","TargetContainerName", "AssetId", "AssetName", "Error message"}
            };

            var errorStatus = await GetsErrorStatus();

            defaultData.AddRange(errorStatus);
            return EscapeCsvFields(defaultData);
        }

        public async Task<IList<string[]>> GetMigrationStats(int top)
        {
            var defaultData = new List<string[]>
            {
                new string[] { "AmsAccount", "SourceStorageAccountName", "SourceContainerName", "AssetName", "MigrationDurationSeconds", "FileName", "FileSizeMB", "FileDurationSeconds" }
            };

            var topDurationAssets = await _cosmosService.GetHigherTimes(top);

            foreach (var topDurationAsset in topDurationAssets)
            {
                var asset = await _cosmosService.getItem<Asset>(topDurationAsset.Id, topDurationAsset.Id);
                var metadata = await _cosmosService.getItem<AssetMetadata>(topDurationAsset.Id, "METADATA");

                foreach (var assetFile in metadata.AssetFiles)
                {
                    defaultData.Add(new string[]
                    {
                            asset.AzureMediaServicesAccountName,
                            asset.SourceStorageAccountName,
                            asset.SourceContainerName,
                            asset.AssetName,
                            topDurationAsset.MigrationDurationInSeconds.ToString(),
                            assetFile.Name,
                            ((double)assetFile.Size / 1024 / 1024).ToString("F2"),
                            XmlConvert.ToTimeSpan(assetFile.Duration).TotalSeconds.ToString()
                    });
                }
            }

            return EscapeCsvFields(defaultData);
        }

        public async Task<IList<string[]>> GetMigrationStatus()
        {
            var defaultAzureCredential = new DefaultAzureCredential();

            var defaultData = new List<string[]>
            {
                new string[] { "AmsAccountName", "StorageAccountName", "New", "Pending", "Queued", "Running", "Failed", "Completed", "Total"}
            };

            var mediaService = new AmsService(defaultAzureCredential, _configuration.SUBSCRIPTION_ID, _configuration.RESOURCE_GROUP_NAME);
            var lessons = _sqlService.GetLessonsAssetsIds();
            var assets = await mediaService.GetAssets(_configuration.AMS_ACCOUNT_NAME);

            var storageAccounts = assets.Select(asset => asset.Data.StorageAccountName)
                .Distinct()
                .ToList();

            var storageAccountStatusTasks = new List<Task<string[]>>();

            foreach (var storageAccount in storageAccounts)
            {
                storageAccountStatusTasks.Add(GetStorageAccountStatus(assets, storageAccount, lessons));
            }

            var storageAccountStatusList = await Task.WhenAll(storageAccountStatusTasks);

            foreach (var storageAccountStatus in storageAccountStatusList)
            {
                defaultData.Add(storageAccountStatus);
            }

            return EscapeCsvFields(defaultData);
        }

        private async Task<List<string[]>> GetsErrorStatus()
        {

            var results = new List<string[]>();
            var assetsInCosmos = await _cosmosService.getAssetsByStatus(MigrationStatus.Error);

            foreach (Asset asset in assetsInCosmos)
            {
                results.Add(
                    new string[]
                    {
                        asset.AzureMediaServicesAccountName, asset.SourceStorageAccountName, asset.TargetStorageAccountName, asset.SourceContainerName, asset.TargetContainerName, asset.Id, asset.AssetName, asset.Error ?? "unknown"
                    });
            }

            return EscapeCsvFields(results);
        }

        private async Task<string[]> GetStorageAccountStatus(List<MediaAssetResource> assets, string storageAccount, List<string> lessons)
        {
            var totalAssets = 0;
            var untrackedAssets = 0;
            var completedAssets = 0;
            var pendingAssets = 0;
            var runningAssets = 0;
            var failedAssets = 0;
            var queuedAssets = 0;

            var filteredAssets = assets.Where(asset => asset.Data.StorageAccountName == storageAccount && lessons.Contains(asset.Data.AssetId?.ToString()?? string.Empty));

            var assetsInAms = _batchService.GetAssetsForBatching(
                            _configuration.SUBSCRIPTION_ID,
                            _configuration.RESOURCE_GROUP_NAME,
                            _configuration.AMS_ACCOUNT_NAME,
                            filteredAssets,
                            _configuration.TARGET_STORAGE_ACCOUNT_NAME,
                            _configuration.TARGET_CONTAINER_NAME_PREFIX);


            if (assetsInAms.Count() > 0)
            {
                var ids = assetsInAms.Select(asset => asset.Id).ToList();
                var assetsInCosmos = await _cosmosService.getAssetsByIds(ids);
                totalAssets = assetsInAms.Count();
                untrackedAssets = assetsInAms.Count() - assetsInCosmos.Count();
                completedAssets = assetsInCosmos.Where(asset => asset.Status == MigrationStatus.Completed).Count();
                pendingAssets = assetsInCosmos.Where(asset => asset.Status == MigrationStatus.Pending).Count();
                runningAssets = assetsInCosmos.Where(asset => asset.Status == MigrationStatus.Running).Count();
                failedAssets = assetsInCosmos.Where(asset => asset.Status == MigrationStatus.Error).Count();
                queuedAssets = assetsInCosmos.Where(asset => asset.Status == MigrationStatus.Queued).Count();
            }

            return new string[]
            {
                _configuration.AMS_ACCOUNT_NAME,
                storageAccount,
                untrackedAssets.ToString(),
                pendingAssets.ToString(),
                queuedAssets.ToString(),
                runningAssets.ToString(),
                failedAssets.ToString(),
                completedAssets.ToString(),
                totalAssets.ToString(),
            };
        }

        private List<string[]> EscapeCsvFields(List<string[]> fields)
        {
            return fields.Select(line =>
            {
                return line.Select(field =>
                {
                    if (string.IsNullOrEmpty(field)) return string.Empty;
                    var needsQuotes = field.Contains(",") || field.Contains("\n") || field.Contains("\"");

                    if (needsQuotes)
                    {
                        field = field.Replace("\"", "\"\"");
                        return $"\"{field}\"";
                    }

                    return field;
                }).ToArray();
            }).ToList();
        }
    }
}
