namespace migrationApi.Models
{
    public class DeleteMigrationRequest
    {
        public string SubscriptionId { get; set; }

        public string ResourceGroup { get; set; }

        public string AzureMediaServicesAccountName { get; set; }

        public string? StorageAccountName { get; set; }
    }
}
