using Newtonsoft.Json;
using Newtonsoft.Json.Converters;

namespace shared.Models
{
    public enum OutputType
    {
        Segments,
        ByteRange
    }

    public class MigrateAssetMessage
    {
        [JsonRequired]
        public string SubscriptionId { get; set; } = string.Empty;

        [JsonRequired]
        public string ResourceGroup { get; set; } = string.Empty;

        [JsonRequired]
        public string SourceStorageAccountName { get; set; } = string.Empty;

        [JsonRequired]
        public string TargetStorageAccountName { get; set; } = string.Empty;

        [JsonRequired]
        public string SourceContainerName { get; set; } = string.Empty;

        [JsonRequired]
        public string? TargetContainerName { get; set; } = string.Empty;
        
        [JsonRequired]
        public string BatchId { get; set; } = string.Empty;

        [JsonRequired]
        public string AssetId { get; set; } = string.Empty;

        [JsonRequired]
        public bool ProcessNextBatch { get; set; } = false;

        public OutputType? OutputType { get; set; }
    }
}
