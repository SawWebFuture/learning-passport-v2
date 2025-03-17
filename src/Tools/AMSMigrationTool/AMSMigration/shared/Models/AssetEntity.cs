using Newtonsoft.Json;

namespace shared.Models
{
    public abstract class AssetEntity
    {
        [JsonProperty(PropertyName = "id")]
        public abstract string Id { get; }

        [JsonProperty(PropertyName = "pk")]
        public abstract string Pk { get; set; }

        [JsonProperty(PropertyName = "assetName")]
        public string AssetName { get; set; }

        [JsonProperty(PropertyName = "assetType")]
        public string AssetType { get; set; }

        [JsonProperty(PropertyName = "subscriptionId")]
        public string SubscriptionId { get; set; }

        [JsonProperty(PropertyName = "resourceGroup")]
        public string ResourceGroup { get; set; }

        [JsonProperty(PropertyName = "azureMediaServicesAccountName")]
        public string AzureMediaServicesAccountName { get; set; }

        [JsonProperty(PropertyName = "sourceStorageAccountName")]
        public string SourceStorageAccountName { get; set; }

        [JsonProperty(PropertyName = "targetStorageAccountName")]
        public string TargetStorageAccountName { get; set; }

        [JsonProperty(PropertyName = "sourceContainerName")]
        public string SourceContainerName { get; set; }

        [JsonProperty(PropertyName = "targetContainerName")]
        public string TargetContainerName { get; set; }

        [JsonProperty(PropertyName = "manifestName")]
        public string ManifestName { get; set; }

        [JsonProperty(PropertyName = "url")]
        public string? Url { get; set; }

        [JsonProperty(PropertyName = "status")]
        public MigrationStatus Status { get; set; }

        [JsonProperty(PropertyName = "lastActivityDateTime")]
        public DateTime? LastActivityDateTime { get; set; } = null;

        [JsonProperty(PropertyName = "migrationStartTime")]
        public DateTime? MigrationStartTime { get; set; } = null;

        [JsonProperty(PropertyName = "migrationEndTime")]
        public DateTime? MigrationEndTime { get; set; } = null;

        [JsonProperty(PropertyName = "attempt")]
        public int Attempt { get; set; } = 1;

        [JsonProperty(PropertyName = "error")]
        public string? Error { get; set; }

        public OutputType OutputType { get; set; }
    }
}
