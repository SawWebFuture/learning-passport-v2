using Newtonsoft.Json;

namespace shared.Models
{
    public class HigherMigrationTimesResult
    {
        [JsonProperty(PropertyName = "id")]
        public string Id { get; set; }

        [JsonProperty(PropertyName = "migrationDurationInSeconds")]
        public int MigrationDurationInSeconds { get; set; }
    }
}
