using shared;

namespace migrationApi.Models
{
    public class CreateBatchesFromAmsRequest
    {
        public string SubscriptionId { get; set; }

        public string ResourceGroup { get; set; }

        public string TargetStorageAccountName { get; set; } = string.Empty;

        public string TargetContainerNamePrefix { get; set; } = Constants.DefaultTargetContainerNamePrefix;

        public string AzureMediaServicesAccountName { get; set; }

        public int BatchSize { get; set; } = 2;

        public string OutputType { get; set; } = "Segments";

        public int MaxBatchCount { get; set; } = -1;
    }
}
