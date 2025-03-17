using shared.Models;

namespace migrationApi.Models
{
    public class MigrationRequest
    {
        public string SubscriptionId { get; set; }

        public string ResourceGroup { get; set; }

        public string SourceStorageAccountName { get; set; }

        public string TargetStorageAccountName { get; set; }

        public string AzureMediaServicesAccountName { get; set; }

        public string AssetName { get; set; }

        public string OutputType { get; set; } = "Segments";
    }
}
