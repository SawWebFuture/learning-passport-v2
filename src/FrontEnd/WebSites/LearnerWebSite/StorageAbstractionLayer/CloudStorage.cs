// ***********************************************************************
// <copyright file="CloudStorage.cs" company="Microsoft Corporation">
// Copyright (c) Microsoft Corporation. All rights reserved.
// </copyright>
// <summary></summary>
// ***********************************************************************

namespace Microsoft.Learning.Mlx.StAL
{
    using System.IO;
    using System.Threading.Tasks;

    using Microsoft.Azure.Storage;
    using Microsoft.Azure.Storage.Blob;
    using Microsoft.Azure.Storage.Queue;

    /// <summary>
    /// Cloud based implementation of basic storage as well as other functionalities offered by Azure Storage
    /// </summary>
    public class CloudStorage
    {
        /// <summary>
        /// The blob storage endpoint
        /// </summary>
        public string BlobEndpoint { get; private set; }

        /// <summary>
        /// The blob storage client of an Azure storage account
        /// </summary>
        private readonly CloudBlobClient cloudBlobClient;

        /// <summary>
        /// The queue client for interacting with Azure storage queues.
        /// </summary>
        private readonly CloudQueueClient cloudQueueClient;

        /// <summary>
        /// Initializes a new instance of the <see cref="CloudStorage"/> class.
        /// </summary>
        /// <param name="cloudStorageAccount">Instance of CloudStorageAccount.</param>
        public CloudStorage(CloudStorageAccount cloudStorageAccount)
        {
            this.BlobEndpoint = cloudStorageAccount.BlobEndpoint.ToString().TrimEnd('/');
            this.cloudBlobClient = cloudStorageAccount.CreateCloudBlobClient();
            this.cloudQueueClient = cloudStorageAccount.CreateCloudQueueClient();
        }

        /// <summary>
        /// Create a first level container for holding more blobs inside the storage
        /// </summary>
        /// <param name="containerName">The name of the container</param>
        /// <param name="allowPublicAccess">Flag for specifying default access on the container and its contents</param>
        public void CreateContainer(string containerName, bool allowPublicAccess = false)
        {
            CloudBlobContainer container = this.cloudBlobClient.GetContainerReference(containerName);
            if (!container.Exists())
            {
                container.CreateIfNotExists(allowPublicAccess ? BlobContainerPublicAccessType.Blob : BlobContainerPublicAccessType.Off);
            }
        }

        /// <summary>
        /// Create a first level container for holding more blobs inside the storage
        /// </summary>
        /// <param name="containerName">The name of the container</param>
        /// <param name="allowPublicAccess">Flag for specifying default access on the container and its contents</param>
        public async Task CreateContainerAsync(string containerName, bool allowPublicAccess = false)
        {
            CloudBlobContainer container = this.cloudBlobClient.GetContainerReference(containerName);
            await container.CreateIfNotExistsAsync(
                allowPublicAccess ? BlobContainerPublicAccessType.Blob : BlobContainerPublicAccessType.Off,
                new BlobRequestOptions(),
                new OperationContext());
        }

        /// <summary>
        /// Deletes a blob from storage
        /// </summary>
        /// <param name="blobName">The name of the blob</param>
        /// <param name="containerName">The name of the container hosting this blob</param>
        public async Task DeleteBlobAsync(string blobName, string containerName)
        {
            await this.cloudBlobClient.GetContainerReference(containerName).GetBlockBlobReference(blobName).DeleteIfExistsAsync();
        }

        /// <summary>
        /// Deletes a first level container from storage
        /// </summary>
        /// <param name="containerName">The name of the container</param>
        public async Task DeleteContainerAsync(string containerName)
        {
            await this.cloudBlobClient.GetContainerReference(containerName).DeleteIfExistsAsync();
        }

        /// <summary>
        /// Insert a blob from an input stream into the storage
        /// </summary>
        /// <param name="blobName">The name of the blob</param>
        /// <param name="containerName">The name of the container hosting this blob</param>
        /// <param name="contentType">The MIME type of the given blob file</param>
        /// <param name="cacheControl">The Cache-Control header value for the blob file</param>
        /// <param name="inputStream">The input stream holding the blob data</param>
        /// <returns>Returns a string containing a reference or an address to the blob inserted inside the storage</returns>
        public async Task<string> InsertBlobAsync(string blobName, string containerName, string contentType, string cacheControl, Stream inputStream)
        {
            CloudBlockBlob cloudBlockBlob = this.cloudBlobClient.GetContainerReference(containerName).GetBlockBlobReference(blobName);
            cloudBlockBlob.Properties.ContentType = contentType;
            cloudBlockBlob.Properties.CacheControl = cacheControl;
            await cloudBlockBlob.UploadFromStreamAsync(inputStream);
            return CloudStorageHelper.SecureUrl(cloudBlockBlob.Uri.AbsoluteUri);
        }

        /// <summary>
        /// Insert a blob from an input stream into the storage
        /// </summary>
        /// <param name="blobName">The name of the blob</param>
        /// <param name="containerName">The name of the container hosting this blob</param>
        /// <param name="contentType">The MIME type of the given blob file</param>
        /// <param name="cacheControl">The Cache-Control header value for the blob file</param>
        /// <param name="inputStream">The input stream holding the blob data</param>
        /// <returns>Returns a string containing a reference or an address to the blob inserted inside the storage</returns>
        public string InsertBlob(string blobName, string containerName, string contentType, string cacheControl, Stream inputStream)
        {
            CloudBlockBlob cloudBlockBlob = this.cloudBlobClient.GetContainerReference(containerName).GetBlockBlobReference(blobName);
            cloudBlockBlob.Properties.ContentType = contentType;
            cloudBlockBlob.Properties.CacheControl = cacheControl;
            cloudBlockBlob.UploadFromStream(inputStream);
            return CloudStorageHelper.SecureUrl(cloudBlockBlob.Uri.AbsoluteUri);
        }

        /// <summary>
        /// Utility to return the container for the given container name
        /// </summary>
        /// <param name="containerName">Name of the container</param>
        /// <returns>Returns a reference to the container for the given container name</returns>
        /// <param name="allowPublicAccess">Flag for specifying default access on the container if its required to be created first</param>
        public CloudBlobContainer GetContainerReference(string containerName, bool allowPublicAccess = false)
        {
            CloudBlobContainer container = this.cloudBlobClient.GetContainerReference(containerName);
            container.CreateIfNotExists(allowPublicAccess ? BlobContainerPublicAccessType.Blob : BlobContainerPublicAccessType.Off);
            return container;
        }

        /// <summary>
        /// Sets the access level permissions for the specified container
        /// </summary>
        /// <param name="containerName">The name of the container</param>
        /// <param name="allowPublicAccess">Flag for specifying default access on the container</param>
        public void SetContainerPermission(string containerName, bool allowPublicAccess = false)
        {
            this.GetContainerReference(containerName).SetPermissions(new BlobContainerPermissions { PublicAccess = allowPublicAccess ? BlobContainerPublicAccessType.Blob : BlobContainerPublicAccessType.Off });
        }

        /// <summary>
        /// Gets a Queue client for interacting with the Azure storage queue
        /// </summary>
        /// <returns>Returns a cloud queue client instance for interacting with the Azure storage queue</returns>
        public CloudQueueClient GetCloudQueueClient()
        {
            return this.cloudQueueClient;
        }

        /// <summary>
        /// Gets a blob client for interacting with the Azure blob storage
        /// </summary>
        /// <returns>Returns a cloud blob client instance for interacting with the Azure blob storage</returns>
        public CloudBlobClient GetCloudBlobClient()
        {
            return this.cloudBlobClient;
        }

        /// <summary>
        /// Checks if the mentioned blob exists in the storage
        /// </summary>
        /// <param name="blobName">Name of the blob file</param>
        /// <param name="containerName">Name of the container</param>
        /// <returns>True or False</returns>
        public async Task<bool> CheckIfBlobExistsAsync(string blobName, string containerName)
        {
            return await this.cloudBlobClient.GetContainerReference(containerName).GetBlockBlobReference(blobName).ExistsAsync();
        }
    }
}
