namespace migrationApi.Models
{
    public class CreateBatchesFromListRequest : CreateBatchesFromAmsRequest
    {
        public string[] AssetNames { get; set; }
    }
}
