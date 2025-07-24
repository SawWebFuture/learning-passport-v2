// ***********************************************************************
// <copyright file="SecureAccessHelper.cs" company="Microsoft Corporation">
// Copyright (c) Microsoft Corporation. All rights reserved.
// </copyright>
// <summary></summary>
// ***********************************************************************

namespace Microsoft.Learning.Mlx.DAL.Helpers
{
    using System;
    using System.Globalization;
    using System.Security.Cryptography;
    using System.Text;
    using System.Web;

    using Microsoft.Azure.Storage.Auth;
    using Microsoft.Azure.Storage.Blob;
    
    using Microsoft.Learning.Mlx.Commons;
    using Microsoft.Learning.Mlx.Commons.Helpers;
    using Microsoft.Learning.Mlx.DAL.Contracts.CacheContracts;
    using Microsoft.Learning.Mlx.StAL;

    /// <summary>
    /// This class will have the helpers for Secure Access to Content on the Platform
    /// </summary>
    public class SecureAccessHelper
    {
        /// <summary>
        /// Instance of ICBlobStorage
        /// </summary>
        private readonly ICBlobSAS blobSASCache;

        /// <summary>
        /// Instance of CloudStorageHelper.
        /// </summary>
        private readonly CloudStorageHelper cloudStorageHelper;

        /// <summary>
        /// Initializes a new instance of the <see cref="SecureAccessHelper"/> class.
        /// </summary>
        /// <param name="cacheBlobSAS">Instance of ICBlobSAS.</param>
        /// <param name="cloudStorageHelper">Instance of CloudstorageHelper.</param>
        public SecureAccessHelper(CloudStorageHelper cloudStorageHelper, ICBlobSAS cacheBlobSAS)
        {
            this.cloudStorageHelper = cloudStorageHelper;
            this.blobSASCache = cacheBlobSAS;
        }

        #region blob secure access helpers

        /// <summary>
        /// Return SAS URL for given file link
        /// </summary>
        /// <param name="fileUrl">File link - can be expired secure link or a raw blob link</param>
        /// <param name="forOfflineContentSync"> Flag representing whether the secureUri is for Offline content sync</param>
        /// <returns>A valid secure blob link</returns>
        public virtual string GetBlobSasUri(string fileUrl, bool forOfflineContentSync = false)
        {
            if (string.IsNullOrWhiteSpace(fileUrl) || IsExternalUrl(fileUrl))
            {
                return fileUrl;
            }

            string blobUrl = fileUrl.Split('?')[0];
            
            // Get link with blob storage endpoint for creating SAS token
            blobUrl = ContentDeliveryHelper.ReplaceContentEndpoint(blobUrl, cloudStorageHelper.Storage.BlobEndpoint);

            ////Get a reference to a blob within the container.
            CloudBlockBlob blob = new CloudBlockBlob(new Uri(blobUrl), cloudStorageHelper.Storage.GetCloudBlobClient().Credentials); // CodeQL [SM04255] This step is required to validate the url. Safe to ignore.
            string absUriCacheKey;

            if (Constants.ImagesBlobContainerSet.Contains(blob.Container.Name))
            {
                absUriCacheKey = blob.Container.Uri.AbsoluteUri;
            }
            else
            {
                absUriCacheKey = blob.Uri.AbsoluteUri;
            }

            int contentSecurityTimeout = Constants.MinimumContentSecurityTimeout;
            int expiryPeriod = Constants.SASTokenExpiryDuration;

            if (forOfflineContentSync)
            {
                contentSecurityTimeout = Constants.OfflineContentSyncMinimumContentSecurityTimeout;
                expiryPeriod = Constants.OfflineContentSyncSASTokenExpiryDuration;

                // changing the cache key for offline content sync, as expiry period is different
                absUriCacheKey = string.Concat(absUriCacheKey, Constants.OfflineSync);
            }

            string sasToken = blobSASCache.GetBlobSASToken(absUriCacheKey);

            if (IsSASTokenStale(sasToken, contentSecurityTimeout))
            {
                sasToken = GetBlobSASToken(blob, expiryPeriod);
                blobSASCache.SetBlobSASToken(absUriCacheKey, sasToken);
            }

            blobUrl = CloudStorageHelper.SecureUrl(blob.Uri.AbsoluteUri);

            // Revert blob link to external content endpoint
            blobUrl = ContentDeliveryHelper.ReplaceContentEndpoint(blobUrl, cloudStorageHelper.Storage.BlobEndpoint, ContentDeliveryHelper.ContentEndpoint);

            return string.Concat(blobUrl, sasToken);
        }

        /// <summary>
        /// Return SAS URL for given file link in the media storage account
        /// </summary>
        /// <param name="fileUrl">File link - can be expired secure link or a raw blob link</param>
        /// <param name="forOfflineContentSync"> Flag representing whether the secureUri is for Offline content sync</param>
        /// <returns>A valid secure media blob link</returns>
        public virtual string GetMediaBlobSasUri(string fileUrl, bool forOfflineContentSync = false)
        {
            if (string.IsNullOrWhiteSpace(fileUrl))
            {
                return fileUrl;
            }

            var blobUrl = fileUrl.Split('?')[0];

            var credentials = this.cloudStorageHelper.Storage.GetCloudBlobClient().Credentials;
            var blobEndpoint = this.cloudStorageHelper.Storage.BlobEndpoint;

            // Get link with blob storage endpoint for creating SAS token
            blobUrl = ContentDeliveryHelper.ReplaceContentEndpoint(blobUrl, blobEndpoint);
            
            var blob = new CloudBlockBlob(new Uri(blobUrl), credentials);   // CodeQL [SM03781] This step is required to validate the url. Safe to ignore.
            var uriCacheKey = blob.Container.Name;

            int contentSecurityTimeout = Constants.MediaContentSecurityTimeout;
            int expiryPeriod = ConfigHelper.MediaSASTokenExpiryDuration;

            if (forOfflineContentSync)
            {
                contentSecurityTimeout = Constants.OfflineContentSyncMinimumContentSecurityTimeout;
                expiryPeriod = Constants.OfflineContentSyncSASTokenExpiryDuration;

                // changing the cache key for offline content sync, as expiry period is different
                uriCacheKey = string.Concat(uriCacheKey, Constants.OfflineSync);
            }

            var sasToken = blobSASCache.GetBlobSASToken(uriCacheKey);
            if (IsSASTokenStale(sasToken, contentSecurityTimeout))
            {
                sasToken = SignSasTokenWithHeaders(blob, credentials, expiryPeriod);
                blobSASCache.SetBlobSASToken(uriCacheKey, sasToken);
            }

            blobUrl = CloudStorageHelper.SecureUrl(blobUrl);
            blobUrl = ContentDeliveryHelper.ReplaceContentEndpoint(blobUrl, blobEndpoint, ContentDeliveryHelper.ContentEndpoint);

            return string.Concat(blobUrl, sasToken);
        }

        /// <summary>
        /// Tests whether the SAS token is valid and requires rotation
        /// </summary>
        /// <param name="sasToken">The provided SAS token</param>
        /// <param name="contentSecurityTimeout">Content security timeout</param>
        /// <returns>Flag indicating if token rotation is required</returns>
        private static bool IsSASTokenStale(string sasToken, int contentSecurityTimeout)
        {
            if (string.IsNullOrWhiteSpace(sasToken))
            {
                return true;
            }

            DateTime signedExpiryTime = DateTime.Parse(HttpUtility.ParseQueryString(sasToken)["se"]).ToUniversalTime();
            if ((signedExpiryTime - DateTime.UtcNow).TotalSeconds <= contentSecurityTimeout)
            {
                return true;
            }

            return false;
        }

        /// <summary>
        /// Return SAS URL for given storage container/blob with cache control header.
        /// As SDK does not expose a method to sign a SAS token with cache-control headers for containers, we are
        /// signing the SAS token manually
        /// </summary>
        /// <param name="blob">CloutBlockBlob object</param>
        /// <param name="credentials">StorageCredentials</param>
        /// <param name="expiryPeriod">Expiry period in seconds</param>
        /// <returns>A valid secure blob link</returns>
        private static string SignSasTokenWithHeaders(CloudBlockBlob blob, StorageCredentials credentials, int expiryPeriod)
        {
            // Set the parameters to sign the SAS token, see documentation for fields description
            // https://learn.microsoft.com/en-us/rest/api/storageservices/create-service-sas
            string accountName = credentials.AccountName;
            string accountKey = credentials.ExportBase64EncodedKey();
            string containerName = blob.Container.Name;
            string permissions = "r";
            DateTimeOffset startTime = DateTimeOffset.UtcNow;
            DateTimeOffset expiryTime = startTime.AddSeconds(expiryPeriod);
            string signedVersion = "2020-12-06";
            string cacheControlHeader = $"max-age={expiryPeriod}";
            string signedProtocol = "https";

            string resource = "c";
            string canonicalizedResource = $"/blob/{accountName}/{containerName}";

            // String used to sign the SAS token
            string stringToSign = string.Join(
                "\n",
                permissions,
                startTime.UtcDateTime.ToString("yyyy-MM-ddTHH:mm:ssZ", CultureInfo.InvariantCulture),
                expiryTime.UtcDateTime.ToString("yyyy-MM-ddTHH:mm:ssZ", CultureInfo.InvariantCulture),
                canonicalizedResource,
                string.Empty, // signedIdentified (empty)
                string.Empty, // Signed IP (empty)
                signedProtocol, // Signed Protocol
                signedVersion, // Signed Version 
                resource, // Signed Resource 
                string.Empty, // Signed SnapshotTime (empty)
                string.Empty, // Signed EncryptionScope (empty)
                cacheControlHeader, // rscc 
                string.Empty, // rscd (empty)
                string.Empty, // rsce (empty)
                string.Empty, // rscl (empty)
                string.Empty); // rsct (empty)

            // Creating the signature using the storage account key
            string signature;
            using (var hmac = new HMACSHA256(Convert.FromBase64String(accountKey)))
            {
                signature = Convert.ToBase64String(hmac.ComputeHash(Encoding.UTF8.GetBytes(stringToSign)));
            }

            // Building the SAS token query string
            var sasToken = new StringBuilder();
            sasToken.Append($"?sv={signedVersion}");
            sasToken.Append($"&sr={resource}");
            sasToken.Append($"&sig={Uri.EscapeDataString(signature)}");
            sasToken.Append($"&se={Uri.EscapeDataString(expiryTime.ToString("yyyy-MM-ddTHH:mm:ssZ", CultureInfo.InvariantCulture))}");
            sasToken.Append($"&sp={permissions}");
            sasToken.Append($"&spr={signedProtocol}");
            sasToken.Append($"&rscc={Uri.EscapeDataString(cacheControlHeader)}");

            if (startTime != DateTimeOffset.MinValue)
            {
                sasToken.Append($"&st={Uri.EscapeDataString(startTime.ToString("yyyy-MM-ddTHH:mm:ssZ", CultureInfo.InvariantCulture))}");
            }

            return sasToken.ToString();
        }

        /// <summary>
        /// To check whether URL belongs outside of azure storage account
        /// </summary>
        /// <param name="url">File URL</param>
        /// <returns>Is external URL</returns>
        private bool IsExternalUrl(string url)
        {
            if (!string.IsNullOrEmpty(ContentDeliveryHelper.ContentEndpoint))
            {
                return !url.Contains(ContentDeliveryHelper.ContentEndpoint);
            }

            if (!string.IsNullOrEmpty(cloudStorageHelper.Storage.BlobEndpoint))
            {
                return !url.Contains(cloudStorageHelper.Storage.BlobEndpoint);
            }

            return !url.Contains(Constants.ContentEndpointPlaceholder);
        }

        /// <summary>
        /// To create new SAS token
        /// </summary>
        /// <param name="blob">CloutBlockBlob object</param>
        /// <param name="expiryPeriod">Expiry period in seconds</param>
        /// <returns>SAS token for accessing the blob</returns>
        private string GetBlobSASToken(CloudBlockBlob blob, int expiryPeriod)
        {
            ////Create a new access policy and define its constraints.
            ////Note that the SharedAccessBlobPolicy class is used both to define the parameters of an ad-hoc SAS, and
            ////to construct a shared access policy that is saved to the container's shared access policies.
            SharedAccessBlobPolicy adhocSasTokenPolicy = new SharedAccessBlobPolicy()
            {
                ////When the start time for the SAS is omitted, the start time is assumed to be the time when the storage service receives the request.
                ////Omitting the start time for a SAS that is effective immediately helps to avoid clock skew.
                SharedAccessExpiryTime = DateTime.UtcNow.AddSeconds(expiryPeriod),
                Permissions = SharedAccessBlobPermissions.Read
            };

            if (Constants.ImagesBlobContainerSet.Contains(blob.Container.Name))
            {
                return blob.Container.GetSharedAccessSignature(adhocSasTokenPolicy);
            }

            ////Generate the shared access signature on the blob, setting the constraints directly on the signature.
            return blob.GetSharedAccessSignature(adhocSasTokenPolicy);
        }

        #endregion
    }
}