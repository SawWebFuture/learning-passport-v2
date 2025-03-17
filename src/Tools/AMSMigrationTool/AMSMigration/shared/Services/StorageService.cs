using Azure;
using Azure.Identity;
using Azure.Storage.Blobs;
using Azure.Storage.Blobs.Models;
using Newtonsoft.Json;
using shared.Models;

namespace shared.Services
{
    public class StorageService
    {
        public StorageService() { }

        public async Task<List<AssetFile>> GetAssetMetadata(string storageAccount, string containerName)
        {
            var assetFiles = new List<AssetFile>();

            try
            {
                var blobServiceClient = new BlobServiceClient(
                new Uri($"https://{storageAccount}.blob.core.windows.net"),
                new DefaultAzureCredential());

                var containerClient = blobServiceClient.GetBlobContainerClient(containerName);
                var blobResources = containerClient.GetBlobsAsync();

                var blobList = new List<BlobItem>();

                await foreach (Page<BlobItem> page in blobResources.AsPages())
                {
                    blobList.AddRange(page.Values);
                }

                var metadataBlob = blobList.Where(blob => blob.Name.EndsWith("manifest.json")).FirstOrDefault() ??
                    blobList.Where(blob => blob.Name.EndsWith("metadata.json")).FirstOrDefault();

                if (metadataBlob != null)
                {
                    var blobClient = containerClient.GetBlobClient(metadataBlob.Name);
                    var blobDownloadInfo = await blobClient.DownloadAsync();

                    using (var streamReader = new StreamReader(blobDownloadInfo.Value.Content))
                    {
                        string jsonContent = await streamReader.ReadToEndAsync();

                        assetFiles = JsonConvert.DeserializeObject<JsonMetadata>(jsonContent).AssetFiles;
                    }
                }

                Console.WriteLine("DONE: " + assetFiles.Count() + " | " + containerName + " " + storageAccount);
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.Message);
            }

            return assetFiles;
        }
    }
}
