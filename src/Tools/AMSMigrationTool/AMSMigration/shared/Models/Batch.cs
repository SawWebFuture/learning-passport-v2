using Newtonsoft.Json;

namespace shared.Models
{
    public class Batch
    {
        [JsonProperty(PropertyName = "id")]
        public string Id { get; private set; }

        [JsonProperty(PropertyName = "pk")]
        public string Pk => Id;

        [JsonProperty(PropertyName = "status")]
        public MigrationStatus Status { get; set; }

        [JsonProperty(PropertyName = "migrationStartTime")]
        public DateTime? MigrationStartTime { get; set; } = null;

        [JsonProperty(PropertyName = "migrationEndTime")]
        public DateTime? MigrationEndTime { get; set; } = null;

        [JsonProperty(PropertyName = "assetNumber")]
        public int AssetNumber { get; set; }

        public void setId(Guid guid)
        {
            Id = $"BATCH${guid.ToString()}";
        }
    }
}
