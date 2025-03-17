using Newtonsoft.Json;

namespace shared.Models
{
    public class ExecutionSuccess : AssetEntity
    {
        private string _pk;

        public ExecutionSuccess() 
        {
            _pk = "SUCCESS";
        }

        public ExecutionSuccess(AssetEntity asset, string batchId)
        {
            _pk = "SUCCESS";
            AssetName = asset.AssetName;
            AssetType = asset.AssetType;
            BatchId = batchId;
            SubscriptionId = asset.SubscriptionId;
            ResourceGroup = asset.ResourceGroup;
            AzureMediaServicesAccountName = asset.AzureMediaServicesAccountName;
            SourceStorageAccountName = asset.SourceStorageAccountName;
            TargetStorageAccountName = asset.TargetStorageAccountName;
            SourceContainerName = asset.SourceContainerName;
            TargetContainerName = asset.TargetContainerName;
            ManifestName = asset.ManifestName;
            Url = asset.Url;
            Status = asset.Status;
            MigrationStartTime = asset.MigrationStartTime;
            MigrationEndTime = asset.MigrationEndTime;
            Attempt = asset.Attempt;
            Error = asset.Error;
            OutputType = asset.OutputType;
        }

        public override string Id => $"ASSET${this.SourceStorageAccountName}${this.SourceContainerName}";

        public override string Pk
        {
            get
            {
                if (_pk == null)
                {
                    _pk = "SUCCESS";
                }

                return _pk;
            }
            set
            {
                _pk = value ?? "SUCCESS";
            }
        }

        [JsonProperty(PropertyName = "batchId")]
        public string BatchId { get; set; }
    }
}
