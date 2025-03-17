// ***********************************************************************
// <copyright file="BlobStore.cs" company="Microsoft Corporation">
// Copyright (c) Microsoft Corporation. All rights reserved.
// </copyright>
// <summary>For blob Tasks</summary>
// ***********************************************************************

namespace Microsoft.Learning.Mlx.DAL.Storage
{
    using System.IO;
    using System.Threading.Tasks;
    using Microsoft.Learning.Mlx.Commons.Helpers;
    using Microsoft.Learning.Mlx.DAL.Helpers;
    using Microsoft.Learning.Mlx.StAL;

    /// <summary>
    /// This class will have the all the functionality related to Blob Storage.
    /// </summary>
    public class BlobStore
    {
        /// <summary>
        /// Instance of CloudStorageHelper
        /// </summary>
        private readonly CloudStorageHelper cloudStorageHelper;

        /// <summary>
        /// Initializes a new instance of the <see cref="BlobStore"/> class.
        /// </summary>
        /// <param name="cloudStorageHelper">Instance of cloudStorageHelper.</param>
        public BlobStore(CloudStorageHelper cloudStorageHelper)
        {
            this.cloudStorageHelper = cloudStorageHelper;
        }

        /// <summary>
        /// Upload data to a blob
        /// </summary>
        /// <param name="blobName">Blob name</param>
        /// <param name="contentType">Content type of file</param>
        /// <param name="inputStream">Stream having file data</param>
        /// <param name="containerName">container name</param>
        /// <param name="allowPublicAccess">Permission for container( public or private)</param>
        /// <param name="folderPath">Folder path inside container</param>
        /// <param name="fileExtension">File extension</param>
        /// <param name="fileNameConverted">File name converted</param>
        /// <param name="cipherLength">Cipher length</param>
        /// <returns>Url of blob for the given file</returns>
        public async Task<string> UploadBlobAsync(string blobName, string contentType, Stream inputStream, string containerName, bool allowPublicAccess, string folderPath, string fileExtension, bool fileNameConverted = false, int cipherLength = 5)
        {
            if (string.IsNullOrWhiteSpace(blobName) || string.IsNullOrWhiteSpace(contentType) ||
                string.IsNullOrWhiteSpace(containerName) || inputStream == null || inputStream.Length == 0 || folderPath == null)
            {
                return string.Empty;
            }

            if (!fileNameConverted)
            {
                blobName = folderPath + CommonHelper.ConvertToValidFileName(blobName + fileExtension, cipherLength);
            }
            else
            {
                blobName = folderPath + blobName + fileExtension;
            }

            string actualContentUrl = await cloudStorageHelper.UploadBlobAsync(blobName, contentType, inputStream, containerName, allowPublicAccess);
            return ContentDeliveryHelper.GetRelativeContentUrl(actualContentUrl, cloudStorageHelper.Storage.BlobEndpoint);
        }

        /// <summary>
        /// Upload data to a blob
        /// </summary>
        /// <param name="blobName">Blob name</param>
        /// <param name="contentType">Content type of file</param>
        /// <param name="inputStream">Stream having file data</param>
        /// <param name="containerName">container name</param>
        /// <param name="allowPublicAccess">Permission for container( public or private)</param>
        /// <param name="folderPath">Folder path inside container</param>
        /// <param name="fileExtension">File extension</param>
        /// <param name="fileNameConverted">File name converted</param>
        /// <param name="cipherLength">Cipher length</param>
        /// <returns>Url of blob for the given file</returns>
        public string UploadBlob(string blobName, string contentType, Stream inputStream, string containerName, bool allowPublicAccess, string folderPath, string fileExtension, bool fileNameConverted = false, int cipherLength = 5)
        {
            if (string.IsNullOrWhiteSpace(blobName) || string.IsNullOrWhiteSpace(contentType) ||
                string.IsNullOrWhiteSpace(containerName) || inputStream == null || folderPath == null)
            {
                return string.Empty;
            }

            if (!fileNameConverted)
            {
                blobName = folderPath + CommonHelper.ConvertToValidFileName(blobName + fileExtension, cipherLength);
            }
            else
            {
                blobName = folderPath + blobName + fileExtension;
            }

            string actualContentUrl = cloudStorageHelper.UploadBlob(blobName, contentType, inputStream, containerName, allowPublicAccess);
            return ContentDeliveryHelper.GetRelativeContentUrl(actualContentUrl, cloudStorageHelper.Storage.BlobEndpoint);
        }
    }
}