using Newtonsoft.Json;

namespace shared.Models
{
    public class AppConfiguration
    {
        [JsonProperty(PropertyName = "id")]
        public string Id { get; set; } = Constants.ConfigurationName;

        [JsonProperty(PropertyName = "pk")]
        public string Pk { get; set; } = Constants.ConfigurationName;

        [JsonProperty(PropertyName = "enableProcessNextBatch")]
        public bool EnableProcessNextBatch { get; set; } = false;

        [JsonProperty(PropertyName = "enableScheduledMigration")]
        public bool EnableScheduledMigration { get; set; } = false;

        [JsonProperty(PropertyName = "scheduledMigrationForAssetsCreatedInTheLastHours")]
        public long ScheduledMigrationForAssetsCreatedInTheLastHours { get; set; } = 168; // One week is the default

        [JsonProperty(PropertyName = "batchSize")]
        public int BatchSize { get; set; } = 10;

        [JsonProperty(PropertyName = "monitoredEnvironments")]
        public List<MonitoredEnvironment> MonitoredEnvironments { get; set; } = new List<MonitoredEnvironment>();

        [JsonProperty(PropertyName = "maxAllowedAttemptsPerAsset")]
        public int MaxAllowedAttemptsPerAsset { get; set; } = 3;
    }

    public class MonitoredEnvironment
    {
        [JsonProperty(PropertyName = "subscriptionId")]
        public string SubscriptionId { get; set; } = string.Empty;

        [JsonProperty(PropertyName = "resourceGroupName")]
        public string ResourceGroupName { get; set; } = string.Empty;

        [JsonProperty(PropertyName = "amsConfigurations")]
        public List<AmsConfiguration> AmsConfigurations { get; set; } = new List<AmsConfiguration>();
    }

    public class AmsConfiguration
    {
        [JsonProperty(PropertyName = "amsAccountName")]
        public string AmsAccountName { get; set; } = string.Empty;

        [JsonProperty(PropertyName = "targetStorageAccountName")]
        public string TargetStorageAccountName { get; set; } = string.Empty;

        [JsonProperty(PropertyName = "targetContainerNamePrefix")]
        public string TargetContainerNamePrefix { get; set; } = Constants.DefaultTargetContainerNamePrefix;

        [JsonProperty(PropertyName = "outputType")]
        public string OutputType { get; set; } = "Segments";
    }
}
