using Newtonsoft.Json;

namespace shared.Models
{
    public class AssetMetadata
    {
        [JsonProperty(PropertyName = "id")]
        public string Id { get; set; }

        [JsonProperty(PropertyName = "pk")]
        public string Pk => "METADATA";

        [JsonProperty(PropertyName = "assetFiles")]
        public List<AssetFile> AssetFiles { get; set; }
    }

    public class JsonMetadata
    {
        [JsonProperty(PropertyName = "AssetFile")]
        public List<AssetFile> AssetFiles { get; set; }
    }

    public class AssetFile
    {
        [JsonProperty(PropertyName = "name")]
        public string Name { get; set; }

        [JsonProperty(PropertyName = "size")]
        public long Size { get; set; }

        [JsonProperty(PropertyName = "duration")]
        public string Duration { get; set; }
    }
}
