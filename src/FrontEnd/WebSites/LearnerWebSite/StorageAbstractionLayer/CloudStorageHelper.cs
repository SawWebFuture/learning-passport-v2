// ***********************************************************************
// <copyright file="CloudStorageHelper.cs" company="Microsoft Corporation">
// Copyright (c) Microsoft Corporation. All rights reserved.
// </copyright>
// <summary></summary>
// ***********************************************************************

namespace Microsoft.Learning.Mlx.StAL
{
    using System;
    using System.Collections.Concurrent;
    using System.Collections.Generic;
    using System.IO;
    using System.Linq;
    using System.Net;
    using System.Net.Mime;
    using System.Threading;
    using System.Threading.Tasks;
    using System.Web;

    using Microsoft.Azure.Storage;
    using Microsoft.Azure.Storage.Blob;
    using Microsoft.Azure.Storage.Core.Util;
    using Microsoft.Extensions.Logging;
    using Microsoft.Learning.Mlx.Commons;
    using Microsoft.Learning.Mlx.Commons.Enums;
    using Microsoft.Learning.Mlx.Commons.Exception;
    using Microsoft.Learning.Mlx.Diagnostics;
    using Microsoft.Learning.Mlx.Models;
    using static Microsoft.Learning.Mlx.Commons.Constants;
    using static Microsoft.Learning.Mlx.Diagnostics.LoggingConstants;

    /// <summary>
    /// Helper class containing composite storage functionalities over the basic cloud storage implementation
    /// </summary>
    public class CloudStorageHelper
    {
        /// <summary>
        /// Utility to return the SAS Parameters from a SAS Token
        /// </summary>
        /// <param name="sasToken">Input SAS Token</param>
        /// <returns>Return SAS Parameters if present, else empty string if SAS parameters are not present</returns>
        public static string GetSASParametersFromSASToken(string sasToken)
        {
            if (string.IsNullOrWhiteSpace(sasToken) || !sasToken.Contains("?"))
            {
                return string.Empty;
            }

            return sasToken.Substring(sasToken.IndexOf('?'));
        }

        /// <summary>
        /// Secure the url
        /// </summary>
        /// <param name="url">Input url</param>
        /// <returns>Secured url</returns>
        public static string SecureUrl(string url)
        {
            if (string.IsNullOrWhiteSpace(url) || ConfigHelper.HubDevice)
            {
                return url;
            }

            if (url.StartsWith(HttpPrefix, StringComparison.OrdinalIgnoreCase))
            {
                return string.Concat(HttpsPrefix, url.Substring(HttpPrefix.Length));
            }

            return url;
        }

        /// <summary>
        /// Signed resource scope
        /// </summary>
        private const string Blob = "b";

        /// <summary>
        /// Signed permission scope
        /// </summary>
        private const string Read = "r";

        /// <summary>
        /// Date formatter string for SAS token payload
        /// </summary>
        private const string SasExpiryDateFormatter = "yyyy-MM-ddTHH:mm:ss.fffffffZ";

        /// <summary>
        /// Signed permission scope
        /// </summary>
        private const string StorageSasUrl = "https://management.azure.com/subscriptions/{0}/resourceGroups/{1}/providers/Microsoft.Storage/storageAccounts/{2}/ListServiceSas?api-version=2019-04-01";

        /// <summary>
        /// Blob public access disabled
        /// </summary>
        private const bool PublicAccessDisabled = true;

        /// <summary>
        /// Logger.
        /// </summary>
        private readonly ILogger<CloudStorageHelper> logger;

        /*
        /// <summary>
        /// Initializes a new instance of the <see cref="CloudStorageHelper"/> class.
        /// MSI token for 
        /// </summary>
        private Tuple<string, DateTimeOffset> msiToken;
        */

        /// <summary>
        /// Initializes a new instance of the <see cref="CloudStorageHelper"/> class.
        /// </summary>
        /// <param name="logger">Logger.</param>
        /// <param name="cloudStorage"> Instance of CloudStorage.</param>
        public CloudStorageHelper(ILogger<CloudStorageHelper> logger, CloudStorage cloudStorage)
        {
            this.logger = logger;
            Storage = cloudStorage;
        }

        /// <summary>
        /// Gets the Cloud Storage instance that has basic storage implementations for Azure storage and is exposed only via this helper class
        /// </summary>
        public CloudStorage Storage { get; private set; }

        /// <summary>
        /// Utility to copy Source Blob to Destination Blob
        /// </summary>
        /// <param name="sourceBlobName">Source Blob</param>
        /// <param name="destBlobName">Destination Blob</param>
        /// <param name="containerName">The name of the container</param>
        /// <param name="folderPath">Folder path inside container</param>
        /// <param name="fileExtension">File extension</param>
        /// <returns>Returns true if copied successfully</returns>
        public bool CopyBlob(string sourceBlobName, string destBlobName, string containerName, string folderPath, string fileExtension)
        {
            try
            {
                if (folderPath != null && !string.IsNullOrWhiteSpace(destBlobName) && !string.IsNullOrWhiteSpace(sourceBlobName) && !string.IsNullOrWhiteSpace(fileExtension) && !string.IsNullOrWhiteSpace(containerName))
                {
                    destBlobName = folderPath + destBlobName + fileExtension;
                    sourceBlobName = folderPath + sourceBlobName + fileExtension;
                    CloudBlobContainer container = Storage.GetContainerReference(containerName);

                    CloudBlockBlob blobDest = container.GetBlockBlobReference(destBlobName);
                    if (!blobDest.Exists())
                    {
                        CloudBlockBlob blobSource = container.GetBlockBlobReference(sourceBlobName);
                        if (blobSource.Exists())
                        {
                            blobDest.StartCopy(blobSource);
                            return true;
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                throw new SangamException(ErrorResource.ErrorCopyBlobException, ErrorResourceCode.ErrorInvalidParameterName, HttpStatusCode.InternalServerError, Severity.Significant, ex);
            }

            return false;
        }

        /// <summary>
        /// Copies the blob from source to destination
        /// </summary>
        /// <param name="sourceContainerName">Source container name.</param>
        /// <param name="sourceBlobName">Source blob name.</param>
        /// <param name="destinationContainerName">Destination container name.</param>
        /// <param name="destinationBlobName">Destination blob name.</param>
        /// <param name="contentType">Content type.</param>
        /// <returns>Task.</returns>
        public async Task<string> CopyBlobAsync(
            string sourceContainerName,
            string sourceBlobName,
            string destinationContainerName,
            string destinationBlobName,
            string contentType)
        {
            var cloudBlobClient = this.Storage.GetCloudBlobClient();

            var sourceContainer = cloudBlobClient.GetContainerReference(sourceContainerName);
            var destinationContainer = cloudBlobClient.GetContainerReference(destinationContainerName);

            await destinationContainer.CreateIfNotExistsAsync();

            var sourceBlob = sourceContainer.GetDirectoryReference(sourceContainerName).GetBlockBlobReference(sourceBlobName);
            var destinationBlob = destinationContainer.GetBlockBlobReference(destinationBlobName);

            destinationBlob.Properties.ContentType = contentType;

            await destinationBlob.StartCopyAsync(sourceBlob.Uri);
            return destinationBlob.Uri.AbsoluteUri;
        }

        /// <summary>
        /// Get SAS URL with upload permission for specified container
        /// </summary>
        /// <param name="containerName">Container name, SAS token will be attached to the container's URL.</param>
        /// <returns>SAS URL with upload permission</returns>
        public string GetWriteSASUrlForContainer(string containerName)
        {
            return GetSASUrlForContainer(containerName, SharedAccessBlobPermissions.Write, DateTime.UtcNow.AddHours(4));
        }

        /// <summary>
        /// Get SAS URL with upload permission for specified container
        /// </summary>
        /// <param name="containerName">Container name, SAS token will be attached to the container's URL.</param>
        /// <param name="permission">Permission required on the container.</param>
        /// <param name="expiryTime">Datetime for container SAS expiry</param>
        /// <returns>SAS URL with upload permission</returns>
        public virtual string GetSASUrlForContainer(string containerName, SharedAccessBlobPermissions permission, DateTime expiryTime)
        {
            CloudBlobContainer container = Storage.GetContainerReference(containerName);
            string sasContainerToken;

            SharedAccessBlobPolicy sasPolicyWithPermissions = new SharedAccessBlobPolicy()
            {
                SharedAccessExpiryTime = expiryTime,
                Permissions = permission
            };

            // Generate the shared access signature on the container, setting the constraints directly on the signature.
            sasContainerToken = container.GetSharedAccessSignature(sasPolicyWithPermissions);

            // Return the URI string for the container, including the SAS token.
            return string.Concat(container.Uri, sasContainerToken);
        }

        /// <summary>
        /// Download File from Container to byte array.
        /// </summary>
        /// <param name="containerName">Container name</param>
        /// <param name="fileName">File name</param>
        /// <returns>Local path of downloaded file.</returns>
        public virtual async Task<byte[]> DownloadFileAsync(string containerName, string fileName)
        {
            CloudBlobContainer container = Storage.GetContainerReference(containerName);
            CloudBlockBlob cloudBlockBlob = container.GetBlockBlobReference(fileName);

            using var ms = new MemoryStream();
            await cloudBlockBlob.DownloadToStreamAsync(ms);

            return ms.ToArray();
        }

        /// <summary>
        /// Download File from Container to local directory.
        /// </summary>
        /// <param name="containerName">Container name</param>
        /// <param name="fileName">File name</param>
        /// <param name="localDirectory">Local directory</param>
        /// <returns>Local path of downloaded file.</returns>
        public virtual string DownloadFileFromContainerToLocalDir(string containerName, string fileName, string localDirectory)
        {
            CloudBlobContainer container = Storage.GetContainerReference(containerName);
            CloudBlockBlob cloudBlockBlob = container.GetDirectoryReference(containerName).GetBlockBlobReference(fileName);
            if (!Directory.Exists(localDirectory))
            {
                Directory.CreateDirectory(localDirectory);
            }

            using (Stream fileStream = File.OpenWrite(Path.Combine(localDirectory, fileName)))
            {
                cloudBlockBlob.DownloadToStream(fileStream);
            }

            return Path.Combine(localDirectory, fileName);
        }

        /// <summary>
        /// Download File from Container to local directory with progress.
        /// </summary>
        /// <param name="containerName">Container name</param>
        /// <param name="fileName">File name</param>
        /// <param name="localDirectory">Local directory</param>
        /// <param name="progress">IProgress to report the status of the download</param>
        /// <param name="cancellationToken">Cancellation token</param>
        /// <returns>Local path of downloaded file.</returns>
        public virtual async Task<string> DownloadFileFromContainerToLocalDirAsync(string containerName, string fileName, string localDirectory, IProgress<double> progress = null, CancellationToken cancellationToken = default)
        {
            CloudBlobContainer container = Storage.GetContainerReference(containerName);
            CloudBlockBlob cloudBlockBlob = container.GetBlockBlobReference(fileName);

            if (!Directory.Exists(localDirectory))
            {
                Directory.CreateDirectory(localDirectory);
            }

            string localFilePath = Path.Combine(localDirectory, fileName);

            // Create a file stream to write to the local file
            using (Stream fileStream = File.OpenWrite(localFilePath))
            {
                // Create a progress handler to report the progress
                var progressHandler = new Progress<StorageProgress>(storageProgress =>
                {
                    // Calculate the percentage and report it
                    double percentComplete = Math.Round((double)storageProgress.BytesTransferred / (double)cloudBlockBlob.Properties.Length * 100, 2);
                    progress?.Report(percentComplete);
                });

                // Download the blob to the file stream with progress reporting
                await cloudBlockBlob.DownloadRangeToStreamAsync(fileStream, null, null, null, null, null, progressHandler, cancellationToken);
            }

            return localFilePath;
        }

        /// <summary>
        /// Returns list of blob items present in the specified cloud blob container
        /// </summary>
        /// <param name="containerUri">The container uri</param>
        /// <returns>List of blob items present in the container</returns>
        public virtual IEnumerable<IListBlobItem> ListContainerBlobs(Uri containerUri)
        {
            string containerName = this.GetContainerNamefromUrl(containerUri);
            CloudBlobContainer cloudBlobContainer = this.Storage.GetContainerReference(containerName);
            return cloudBlobContainer.ListBlobs();
        }

        /// <summary>
        /// Returns list of blob items present in the specified cloud blob container
        /// </summary>
        /// <param name="containerName">The container name</param>
        /// <returns>List of blob items present in the container</returns>
        public virtual IEnumerable<IListBlobItem> ListContainerBlobs(string containerName)
        {
            CloudBlobContainer cloudBlobContainer = this.Storage.GetContainerReference(containerName);
            return cloudBlobContainer.ListBlobs();
        }

        /// <summary>
        /// Lists all blobs in the specified container asynchronously. This method handles pagination internally and returns a complete collection of all blobs.
        /// </summary>
        /// <param name="containerName">The name of the container to list blobs from</param>
        /// <returns>A task that returns an enumerable collection of IListBlobItem representing all blobs in the container</returns>
        public virtual async Task<IEnumerable<IListBlobItem>> ListContainerBlobsAsync(string containerName)
        {
            CloudBlobContainer container = this.Storage.GetContainerReference(containerName);

            var blobs = new List<IListBlobItem>();
            BlobContinuationToken blobContinuationToken = null;

            do
            {
                var blobSegment = await container.ListBlobsSegmentedAsync(
                        null, // No prefix for blobs
                        true, // useFlatBlobListing - list all blobs recursively
                        BlobListingDetails.None, // No details needed
                        null, // maxResults - null means default
                        blobContinuationToken,
                        null,
                        null)
                    .ConfigureAwait(false);

                blobs.AddRange(blobSegment.Results);
                blobContinuationToken = blobSegment.ContinuationToken;
            }
            while (blobContinuationToken != null);

            return blobs;
        }

        /// <summary>
        /// Deletes the given blob
        /// </summary>
        /// <param name="blobName">Uri of the blob to be deleted</param>
        /// <param name="containerName">Name of the container where blob is present</param>
        /// <param name="dirName">Directory name in which blob is present</param>
        /// <returns>Whether delete is successful or not</returns>
        public virtual async Task<bool> DeleteBlobAsync(string blobName, string containerName, string dirName)
        {
            if (string.IsNullOrWhiteSpace(blobName) || string.IsNullOrWhiteSpace(containerName))
            {
                return false;
            }

            try
            {
                if (!string.IsNullOrWhiteSpace(dirName))
                {
                    blobName = Path.Combine(dirName, blobName);
                }

                await Storage.DeleteBlobAsync(blobName, containerName);
            }
            catch (Exception ex)
            {
                logger.LogError(ex, LoggerHelper.PrepareLogMessage(ex, null, ScenarioTags.BlobOperation));
                return false;
            }

            return true;
        }

        /// <summary>
        /// Deletes a Container.
        /// </summary>
        /// <param name="containerName">The container name.</param>
        /// <returns>Whether delete is successful or not</returns>
        public virtual async Task<bool> DeleteContainerAsync(string containerName)
        {
            if (string.IsNullOrWhiteSpace(containerName))
            {
                return false;
            }

            try
            {
                await Storage.DeleteContainerAsync(containerName);
            }
            catch (Exception ex)
            {
                logger.LogError(ex, LoggerHelper.PrepareLogMessage(ex, null, ScenarioTags.MediaAssetDeletion));
                return false;
            }

            return true;
        }

        /// <summary>
        /// Upload data to a blob
        /// </summary>
        /// <param name="blobName">Blob name</param>
        /// <param name="contentType">Content type of file</param>
        /// <param name="inputStream">Stream having file data</param>
        /// <param name="containerName">container name</param>
        /// <param name="allowPublicAccess">Permission for container( public or private)</param>
        /// <returns>Url of blob for the given file</returns>
        public virtual async Task<string> UploadBlobAsync(string blobName, string contentType, Stream inputStream, string containerName, bool allowPublicAccess = false)
        {
            string contentUrl = string.Empty;

            // Addinng this check to ensure we are not allowing public access by mistake
            allowPublicAccess = PublicAccessDisabled ? false : allowPublicAccess;

            try
            {
                await Storage.CreateContainerAsync(containerName, allowPublicAccess);
                string cacheControlHeaderValue = GetCacheControlHeader(allowPublicAccess);

                // Deleting existing blob, because in case of edgeDevice blob file are getting appended instead of replace.
                if (ConfigHelper.HubDevice)
                {
                    await DeleteBlobAsync(blobName, containerName, string.Empty);
                }

                contentUrl = await Storage.InsertBlobAsync(blobName, containerName, contentType, cacheControlHeaderValue, inputStream);
            }
            catch (Exception ex)
            {
                logger.LogError(ex, LoggerHelper.PrepareLogMessage(ex, null, ScenarioTags.BlobOperation));

                if (ConfigHelper.HubDevice)
                {
                    throw;
                }
            }

            return contentUrl;
        }

        /// <summary>
        /// Upload data to a blob
        /// </summary>
        /// <param name="blobName">Blob name</param>
        /// <param name="contentType">Content type of file</param>
        /// <param name="inputStream">Stream having file data</param>
        /// <param name="containerName">container name</param>
        /// <param name="allowPublicAccess">Permission for container( public or private)</param>
        /// <returns>Url of blob for the given file</returns>
        public virtual string UploadBlob(string blobName, string contentType, Stream inputStream, string containerName, bool allowPublicAccess = false)
        {
            string contentUrl = string.Empty;

            // Addinng this check to ensure we are not allowing public access by mistake
            allowPublicAccess = PublicAccessDisabled ? false : allowPublicAccess;

            try
            {
                Storage.CreateContainer(containerName, allowPublicAccess);
                string cacheControlHeaderValue = GetCacheControlHeader(allowPublicAccess);
                contentUrl = Storage.InsertBlob(blobName, containerName, contentType, cacheControlHeaderValue, inputStream);
            }
            catch (Exception ex)
            {
                logger.LogError(ex, LoggerHelper.PrepareLogMessage(ex, null, ScenarioTags.BlobOperation));
            }

            return contentUrl;
        }

        /// <summary>
        /// Container name of the blob.
        /// </summary>
        /// <param name="uri">Full blob url</param>
        /// <returns>Container name of the blob</returns>
        public string GetContainerNamefromUrl(Uri uri)
        {
            string[] paths = uri.LocalPath.Split('/');
            //// As uri will be /videos/12/Instructions.docx like this. So the second element will be container.
            if (paths != null && paths.Length > 1)
            {
                return paths[1];
            }

            return string.Empty;
        }

        /// <summary>
        /// Updates Cache Control value for the provided blob URL and permission level
        /// </summary>
        /// <param name="blobUrl">The blob URL</param>
        /// <param name="publicAccessAllowed">Whether public access is allowed or not</param>
        public virtual void UpdateBlobCacheControl(string blobUrl, bool publicAccessAllowed = false)
        {
            string cacheControlHeaderValue = GetCacheControlHeader(publicAccessAllowed);
            UpdateBlobCacheControl(blobUrl, cacheControlHeaderValue);
        }

        /// <summary>
        /// Concurrently updates Cache Control values for all public blobs
        /// </summary>
        public void UpdatePublicBlobsCacheControl()
        {
            List<string> publicContainerNames = new List<string> { "images", "htmllessoncontent", "userimages" };
            List<string> publicBlobUrls = new List<string>();
            foreach (string containerName in publicContainerNames)
            {
                CloudBlobContainer cloudBlobContainer = Storage.GetContainerReference(containerName, false);
                publicBlobUrls.AddRange(cloudBlobContainer.ListBlobs(useFlatBlobListing: true).Select(x => x.Uri.ToString()));
            }

            UpdateBlobsCacheControl(publicBlobUrls, true);
        }

        /// <summary>
        /// Concurrently updates Cache Control value for the provided list of blob URLs and permission level
        /// </summary>
        /// <param name="blobUrls">List of blob URLs</param>
        /// <param name="publicAccessAllowed">Whether public access is allowed or not</param>
        /// <param name="retryCount">The retry iteration for failed blobs</param>
        public void UpdateBlobsCacheControl(IEnumerable<string> blobUrls, bool publicAccessAllowed = false, int retryCount = CacheControlContainerMaxRetryCount)
        {
            string cacheControlHeaderValue = GetCacheControlHeader(publicAccessAllowed);
            ConcurrentQueue<string> failedBlobs = new ConcurrentQueue<string>();
            ConcurrentQueue<Exception> exceptions = new ConcurrentQueue<Exception>();
            Parallel.ForEach(
                blobUrls,
                blobUrl =>
                {
                    try
                    {
                        UpdateBlobCacheControl(blobUrl, cacheControlHeaderValue);
                    }
                    catch (Exception ex)
                    {
                        exceptions.Enqueue(ex);
                        failedBlobs.Enqueue(blobUrl);
                    }
                });

            if (exceptions.Count > 0)
            {
                // Logging corresponding aggregate exception if any
                logger.LogError(
                    new SangamException(
                    string.Format(ErrorResource.ErrorUpdateBlobsCacheControl, exceptions.Count, CacheControlContainerMaxRetryCount - retryCount),
                    ErrorResourceCode.ErrorUpdateBlobsCacheControl,
                    HttpStatusCode.InternalServerError,
                    retryCount == 0 ? Severity.Significant : Severity.Ordinary,
                    new AggregateException(exceptions)),
                    null);

                if (retryCount > 0)
                {
                    UpdateBlobsCacheControl(failedBlobs.ToList(), publicAccessAllowed, retryCount - 1);
                }
            }
        }

        /// <summary>
        /// Tests whether the SAS token is valid and requires rotation
        /// </summary>
        /// <param name="blobSASToken">The provided SAS token</param>
        /// <param name="bufferDuration"> Duration in seconds before the actual expiry of SAS when we consider it stale.</param>
        /// <returns>Flag indicating if token rotation is required</returns>
        public virtual bool IsSASTokenStale(string blobSASToken, int bufferDuration)
        {
            if (string.IsNullOrWhiteSpace(blobSASToken))
            {
                return true;
            }

            DateTime signedExpiryTime = DateTime.Parse(HttpUtility.ParseQueryString(blobSASToken)["se"]).ToUniversalTime();
            if ((signedExpiryTime - DateTime.UtcNow).TotalSeconds < bufferDuration)
            {
                return true;
            }

            return false;
        }

        /// <summary>
        /// Creates container 
        /// </summary>
        /// <param name="containerName"> Container Name</param>
        public virtual async Task CreateContainerAsync(string containerName)
        {
            await Storage.CreateContainerAsync(containerName);
        }

        /// <summary>
        /// Gets the container reference
        /// </summary>
        /// <param name="containerName">Container Name</param>
        /// <returns>Blob storage container reference</returns>
        public virtual CloudBlobContainer GetContainerReference(string containerName)
        {
            return Storage.GetContainerReference(containerName);
        }

        /// <summary>
        /// Checks if the mentioned blob exists in the storage
        /// </summary>
        /// <param name="blobName">Name of the blob file</param>
        /// <param name="containerName">Name of the container</param>
        /// <returns>True or False</returns>
        public virtual async Task<bool> CheckIfBlobExistsAsync(string blobName, string containerName)
        {
            return await this.Storage.CheckIfBlobExistsAsync(blobName, containerName);
        }

        /// <summary>
        /// Stores the given Summary Response object to the summaries container
        /// </summary>
        /// <param name="blobName">Name of the blob file</param>
        /// <param name="summaryResponse">Summary Respose object that should be stored in blob storage</param>
        public async Task<string> StoreSummaryBlobAsync(string blobName, SummaryResponse summaryResponse)
        {
            try
            {
                await this.Storage.CreateContainerAsync(SummariesContainerName);
                byte[] serializedObject = System.Text.Json.JsonSerializer.SerializeToUtf8Bytes(summaryResponse);
                using (var memoryStream = new MemoryStream(serializedObject))
                {
                    await this.DeleteBlobAsync(blobName, SummariesContainerName, string.Empty);
                    var url = await this.UploadBlobAsync(blobName, MediaTypeNames.Application.Json, memoryStream, SummariesContainerName);
                    return url;
                }
            }
            catch (Exception ex)
            {
                logger.LogError(ex, LoggerHelper.PrepareLogMessage(ex, null, ScenarioTags.BlobOperation));
                throw new HttpException(
                            httpStatus: HttpStatusCode.InternalServerError,
                            code: ErrorCode.InternalServerError.ToString(),
                            message: ErrorResource.InternalServerError);
            }
        }

        /// <summary>
        /// Updates Cache Control value for the provided blob URL
        /// </summary>
        /// <param name="blobUrl">The blob URL</param>
        /// <param name="cacheControlHeaderValue">The cache control header value</param>
        private void UpdateBlobCacheControl(string blobUrl, string cacheControlHeaderValue)
        {
            try
            {
                // Get a reference to a blob within the container.
                CloudBlockBlob blob = new CloudBlockBlob(new Uri(blobUrl), Storage.GetCloudBlobClient());
                blob.FetchAttributes();

                // Set cache-control header if necessary
                if (blob.Properties.CacheControl != cacheControlHeaderValue)
                {
                    blob.Properties.CacheControl = cacheControlHeaderValue;
                    blob.SetProperties();
                }
            }
            catch (StorageException ex)
            {
                if (ex.RequestInformation.HttpStatusCode == (int)HttpStatusCode.NotFound)
                {
                    logger.LogError(ex, LoggerHelper.PrepareLogMessage(ex, null, ScenarioTags.UpdateCacheControl));
                }
                else
                {
                    throw;
                }
            }
        }

        /// <summary>
        /// Gets proper Cache Control header value based on provided permission level
        /// </summary>
        /// <param name="publicAccessAllowed">Whether public access is allowed or not</param>
        /// <returns>Cache Control header value</returns>
        private string GetCacheControlHeader(bool publicAccessAllowed = false)
        {
            return string.Format(DefaultCacheControlTemplate, publicAccessAllowed ? DefaultCacheControlDuration : SASTokenExpiryDuration);
        }
    }
}
