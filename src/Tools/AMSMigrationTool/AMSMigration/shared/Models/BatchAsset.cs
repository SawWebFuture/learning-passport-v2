using Newtonsoft.Json;

namespace shared.Models
{
    public class BatchAsset : AssetEntity
    {
        public BatchAsset() { }

        public BatchAsset(Asset asset, string batchId)
        {
            AssetName = asset.AssetName;
            SourceStorageAccountName = asset.SourceStorageAccountName;
            TargetStorageAccountName = asset.TargetStorageAccountName;
            SubscriptionId = asset.SubscriptionId;
            ResourceGroup = asset.ResourceGroup;
            AzureMediaServicesAccountName = asset.AzureMediaServicesAccountName;
            SourceContainerName = asset.SourceContainerName;
            TargetContainerName = asset.TargetContainerName;
            Status = MigrationStatus.Pending;
            Pk = batchId;
            OutputType = asset.OutputType;
        }

        [JsonProperty(PropertyName = "id")]
        public override string Id => $"ASSET${SourceStorageAccountName}${SourceContainerName}";

        [JsonProperty(PropertyName = "pk")]
        public override string Pk { get; set; }
    }
}
