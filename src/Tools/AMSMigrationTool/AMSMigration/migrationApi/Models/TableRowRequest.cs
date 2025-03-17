using Newtonsoft.Json;

namespace migrationApi.Models
{
    public class TableRowRequest
    {
        [JsonRequired]
        [JsonProperty(PropertyName = "storageAccountName")]
        public string StorageAccountName { get; set; }

        [JsonRequired]
        [JsonProperty(PropertyName = "inputAssetName")]
        public string InputAssetName { get; set; }

        [JsonRequired]
        [JsonProperty(PropertyName = "outputAssetName")]
        public string OutputAssetName { get; set; }
    }
}
