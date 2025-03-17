using Azure;
using Azure.Core;
using Azure.ResourceManager.Media;
using Microsoft.Azure.Cosmos;

namespace shared.Services
{
    public class AmsService
    {
        private readonly AzureResourceProvider _resourceProvider;

        public AmsService(TokenCredential credential, string subscriptionId, string resourceGroup)
        {
            _resourceProvider = new AzureResourceProvider(credential, subscriptionId, resourceGroup);
        }

        public async Task<List<MediaAssetResource>> GetAssets(string mediaServicesAccountName)
        {
            var amsAccount = await _resourceProvider.GetMediaAccountAsync(mediaServicesAccountName);
            var assetClient = amsAccount.GetMediaAssets();
            var mediaAssetResourceList = new List<MediaAssetResource>();

            AsyncPageable<MediaAssetResource> mediaAssetResources = assetClient.GetAllAsync();

            await foreach (Page<MediaAssetResource> page in mediaAssetResources.AsPages())
            {
                mediaAssetResourceList.AddRange(page.Values);
            }

            return mediaAssetResourceList;
        }
    }
}
