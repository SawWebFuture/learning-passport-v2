// <copyright file="AzureStorageHelper.cs" company="Microsoft Corporation">
// Copyright (c) Microsoft Corporation. All rights reserved.
// </copyright>

using Azure;
using Azure.Storage.Blobs;
using Azure.Storage.Blobs.Models;
using Azure.Storage.Files.Shares;
using Azure.Storage.Sas;
using FFMpegEncoder.Job.Models;

namespace FFMpegEncoder.Job.Helpers
{
    /// <summary>
    /// AzureStorageHelper class. Used to interact with Azure Storage.
    /// </summary>
    public class AzureStorageHelper
    {
        private readonly BlobServiceClient blobServiceClient;
        private readonly ShareServiceClient shareServiceClient;
        private readonly ILogger<AzureStorageHelper> logger;
        private readonly string fileShareName;

        /// <summary>
        /// The name of the storage account.
        /// </summary>
        public string AccountName { get; private set; }

        /// <summary>
        /// AzureStorageHelper constructor.
        /// </summary>
        /// <param name="appSettings"> app settings instance. </param>
        /// <param name="logger"> logger instance. </param>
        public AzureStorageHelper(AppSettings appSettings, ILogger<AzureStorageHelper> logger)
        {
            blobServiceClient = new BlobServiceClient(appSettings.AzureStorageSettings.ConnectionString);
            shareServiceClient = new ShareServiceClient(appSettings.AzureStorageSettings.ConnectionString);
            fileShareName = appSettings.AzureStorageSettings.FileShareName;
            this.logger = logger;

            AccountName = blobServiceClient.AccountName;
        }

        /// <summary>
        /// Downloads a blob file to a local directory.
        /// </summary>
        /// <param name="containerName"> name of the container where the blob is located. </param>
        /// <param name="blobName"> name of the blob file. </param>
        /// <param name="downloadPath"> path where the blob will be downloaded. </param>
        /// <param name="progress"> handler for progress tracking. </param>
        /// <param name="cancellationToken"> cancellation token. </param>
        /// <returns> None </returns>
        public async Task DownloadBlobFileToLocalDirAsync(string containerName, string blobName, string downloadPath, IProgress<double> progress = null, CancellationToken cancellationToken = default)
        {
            if (!Directory.Exists(downloadPath))
            {
                Directory.CreateDirectory(downloadPath);
            }

            // Get the container client
            BlobContainerClient containerClient = await GetBlobContainerClientAsync(containerName);

            // Get the blob client
            BlobClient blobClient = containerClient.GetBlobClient(blobName);

            // Get the blob properties to determine the size
            var properties = await blobClient.GetPropertiesAsync(cancellationToken: cancellationToken);
            long totalBytes = properties.Value.ContentLength;

            // Create a progress handler
            var progressHandler = new Progress<long>(bytesTransferred =>
            {
                // Calculate the progress percentage
                double percentComplete = (double)bytesTransferred / totalBytes * 100;
                progress?.Report(percentComplete);
            });

            // Download the blob to the file stream with progress tracking
            var downloadStreamingResult = await blobClient.DownloadStreamingAsync(
                new HttpRange(0, totalBytes),
                new BlobRequestConditions(),
                false,
                progressHandler,
                cancellationToken);

            // Open a file stream to write the blob content
            using var fileStream = File.OpenWrite(Path.Combine(downloadPath, blobName));
            await downloadStreamingResult.Value.Content.CopyToAsync(fileStream, cancellationToken);
        }

        /// <summary>
        /// Generates a SAS token for a blob container.
        /// </summary>
        /// <param name="containerName"> the name of the container. </param>
        /// <param name="requireWrite"> flag that indicates if write permissions are required. </param>
        /// <returns> SAS token </returns>
        public async Task<string> GenerateBlobSasTokenAsync(string containerName, bool requireWrite = false)
        {
            var expiresOn = DateTime.UtcNow.AddHours(4);
            
            // Get the container client
            BlobContainerClient containerClient = await GetBlobContainerClientAsync(containerName);
            await containerClient.CreateIfNotExistsAsync();

            var permissions = BlobContainerSasPermissions.Read | BlobContainerSasPermissions.List;
            if (requireWrite)
            {
                permissions |= BlobContainerSasPermissions.Write;
            }

            var sasUri = containerClient.GenerateSasUri(permissions, expiresOn);

            return sasUri.Query;
        }

        /// <summary>
        /// Gets the SAS token for the file share.
        /// </summary>
        /// <returns> SAS token </returns>
        public string GenerateFileShareSasToken()
        {
            // Get the share client
            var shareClient = shareServiceClient.GetShareClient(fileShareName);

            // Define SAS token parameters
            ShareSasPermissions permissions = ShareSasPermissions.Read | ShareSasPermissions.Write | ShareSasPermissions.List;
            DateTimeOffset expiresOn = DateTimeOffset.UtcNow.AddHours(4);

            // Generate the SAS URI
            var sasUri = shareClient.GenerateSasUri(permissions, expiresOn);

            return sasUri.Query;
        }

        /// <summary>
        /// Get blob properties.
        /// </summary>
        /// <param name="containerName">Blob container name.</param>
        /// <param name="blobName">Blob name.</param>
        /// <returns>Task. Result of the task contains the blob properties.</returns>
        public async Task<BlobProperties> GetBlobPropertiesAsync(string containerName, string blobName)
        {
            var containerClient = this.blobServiceClient.GetBlobContainerClient(containerName);
            var blobClient = containerClient.GetBlobClient(blobName);

            return await blobClient.GetPropertiesAsync();
        }

        /// <summary>
        /// Deletes a blob.
        /// </summary>
        /// <param name="containerName">Blob container name.</param>
        /// /// <param name="directoryName">Directory name.</param>
        /// <param name="blobName">Blob name.</param>
        /// <returns>Task. The result of the task contains value indicating whether the operation was completed.</returns>
        public async Task<bool> DeleteBlobAsync(string containerName, string? directoryName, string blobName)
        {
            var containerClient = this.blobServiceClient.GetBlobContainerClient(containerName);
            if (!string.IsNullOrWhiteSpace(directoryName))
            {
                blobName = Path.Combine(directoryName, blobName);
            }

            var blobClient = containerClient.GetBlobClient(blobName);
            return await blobClient.DeleteIfExistsAsync();
        }

        /// <summary>
        /// Gets the blob container client.
        /// </summary>
        /// <param name="containerName"> name of the container. </param>
        /// <returns> BlobContainerClient </returns>
        private async Task<BlobContainerClient> GetBlobContainerClientAsync(string containerName)
        {
            BlobContainerClient containerClient = blobServiceClient.GetBlobContainerClient(containerName);
            await containerClient.CreateIfNotExistsAsync();
            return containerClient;
        }
    }
}
