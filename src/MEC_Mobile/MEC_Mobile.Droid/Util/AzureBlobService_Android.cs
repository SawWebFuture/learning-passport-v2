using Xamarin.Forms;
using System.IO;
using System.Threading.Tasks;
using Microsoft.WindowsAzure.Storage;
using Microsoft.WindowsAzure.Storage.Blob;
using System;

[assembly: Dependency(typeof(MEC_Mobile.Droid.Util.AzureBlobService_Android))]
namespace MEC_Mobile.Droid.Util
{
    class AzureBlobService_Android : Manager.ServiceManager.IAzureBlobService
    {
        public async Task<string> ReadBlobData(string accountName, string accountKey)
        {
            string storageConnectionString =
                  "DefaultEndpointsProtocol=http;" +
                          "AccountName=" + accountName + ";AccountKey=" + accountKey;
            string linkedInJobsJsonData = string.Empty;
            try
            {
                // Retrieve storage account from connection-string.
                CloudStorageAccount storageAccount = CloudStorageAccount.Parse(storageConnectionString);

                // Create the blob client.
                CloudBlobClient blobClient = storageAccount.CreateCloudBlobClient();

                // Retrieve reference to a previously created container.
                CloudBlobContainer container = blobClient.GetContainerReference("config");

                // Retrieve reference to a blob named "LinkedInJobs.txt"
                CloudBlockBlob blockJobBlob = container.GetBlockBlobReference("LinkedInJobs.txt");
                
                using (var memoryStream = new MemoryStream())
                {
                    await blockJobBlob.DownloadToStreamAsync(memoryStream);
                    linkedInJobsJsonData = System.Text.Encoding.UTF8.GetString(memoryStream.ToArray());
                }
            } catch (Exception ex)
            {
                // ignoring exception handling
                //string exception = ex.Message;
                throw ex;
            }

            return linkedInJobsJsonData;
        }
        
    }
}