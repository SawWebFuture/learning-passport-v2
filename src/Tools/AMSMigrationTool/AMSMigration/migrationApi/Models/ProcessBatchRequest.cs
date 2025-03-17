using Newtonsoft.Json;

namespace migrationApi.Models
{
    public class ProcessBatchRequest
    {
        [JsonRequired]
        [JsonProperty(PropertyName = "batchId")]
        public string BatchId { get; set; }

        [JsonProperty(PropertyName = "processNextBatch")]
        public bool ProcessNextBatch { get; set; } = false;
    }
}
