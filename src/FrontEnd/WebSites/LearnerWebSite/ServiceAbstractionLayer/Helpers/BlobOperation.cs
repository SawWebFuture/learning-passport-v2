// ***********************************************************************
// <copyright file="BlobOperation.cs" company="Microsoft Corporation">
// Copyright (c) Microsoft Corporation. All rights reserved.
// </copyright>
// <summary>For blob Tasks</summary>
// ***********************************************************************

namespace Microsoft.Learning.Mlx.SAL.Helpers
{
    using System;
    using System.Globalization;
    using System.IO;
    using System.Text.RegularExpressions;
    using System.Threading.Tasks;
    using Microsoft.Extensions.Logging;
    using Microsoft.Learning.Mlx.Commons;
    using Microsoft.Learning.Mlx.Commons.Helpers;
    using Microsoft.Learning.Mlx.Diagnostics;
    using Microsoft.Learning.Mlx.Models;
    using Microsoft.Learning.Mlx.StAL;

    using Newtonsoft.Json;

    using static Microsoft.Learning.Mlx.Commons.Constants;
    using static Microsoft.Learning.Mlx.Diagnostics.LoggingConstants;

    /// <summary>
    /// This class will have all the pre processing required to do blob operations( i.e delete, upload).
    /// </summary>
    public class BlobOperation
    {
        private readonly ILogger<BlobOperation> logger;
        private readonly CloudStorageHelper cloudStorageHelper;

        /// <summary>
        /// Initializes a new instance of the <see cref="BlobOperation"/> class.
        /// </summary>
        /// <param name="logger">Logger.</param>
        /// <param name="cloudStorageHelper">Instance of cloudStorageHelper.</param>
        public BlobOperation(
            ILogger<BlobOperation> logger,
            CloudStorageHelper cloudStorageHelper)
        {
            this.logger = logger;
            this.cloudStorageHelper = cloudStorageHelper;
        }

        /// <summary>
        /// Deletes the given blob or assets
        /// </summary>
        /// <param name="lessonObj">Lesson Object</param>
        /// <returns>Type of content deleted</returns>
        public virtual async Task<BlobContentType> RemoveBlobDataAsync(DataAccess.Entities.Lesson lessonObj)
        {
            if (lessonObj != null)
            {
                // This operation will delete blob data if exists, it is created as chain of operations (Media->Document->Image) and chain
                // will break based on content type
                string blobEndpoint = this.cloudStorageHelper.Storage.BlobEndpoint;
                lessonObj.DownloadUrl = ContentDeliveryHelper.GetAbsoluteContentUrl(lessonObj.DownloadUrl, blobEndpoint);
                lessonObj.Url = ContentDeliveryHelper.GetAbsoluteContentUrl(lessonObj.Url, blobEndpoint);
                lessonObj.ThumbnailUrl = ContentDeliveryHelper.GetAbsoluteContentUrl(lessonObj.ThumbnailUrl, blobEndpoint);
                return await this.RemoveMediaDataAsync(lessonObj, this.GetBlobContentType(lessonObj.DownloadUrl));
            }

            return BlobContentType.None;
        }

        /// <summary>
        /// Deletes the given blob
        /// </summary>
        /// <param name="uri">Url of the blob to be deleted</param>
        /// <returns>true if deleted else false</returns>
        public async Task<bool> RemoveBlobDataAsync(string uri)
        {
            if (uri != null)
            {
                // This operation will delete blob data if exists, it is created as chain of operations (Video->Document->Image) and chain
                // will break based on content type
                return await this.RemoveBlobAsync(ContentDeliveryHelper.GetAbsoluteContentUrl(uri, cloudStorageHelper.Storage.BlobEndpoint));
            }

            return false;
        }

        /// <summary>
        /// if type is media, Deletes the media content else calls next operation in chain(RemoveDocumentData).
        /// </summary>
        /// <param name="lessonObj">Lesson Object</param>
        /// <param name="contentType">Type of content</param>
        /// <returns>Type of content deleted</returns>
        private async Task<BlobContentType> RemoveMediaDataAsync(DataAccess.Entities.Lesson lessonObj, BlobContentType contentType)
        {
            if (contentType == BlobContentType.Media)
            {
                MediaAsset mediaAsset = JsonConvert.DeserializeObject<MediaAsset>(lessonObj.VideoAsset);
                if (mediaAsset != null)
                {
                    if (!string.IsNullOrWhiteSpace(mediaAsset.ThumbnailAssetName) && !mediaAsset.OutputMediaAssetName.Equals(mediaAsset.ThumbnailAssetName))
                    {
                        // Delete thumbnail asset for old video only jobs
                        await cloudStorageHelper.DeleteContainerAsync(mediaAsset.ThumbnailAssetName);
                    }

                    // Delete Multi bitrate media asset files including thumbnail
                    await cloudStorageHelper.DeleteContainerAsync(mediaAsset.OutputMediaAssetName);

                    // Delete the original media asset file
                    await cloudStorageHelper.DeleteContainerAsync(mediaAsset.InputMediaAssetName);
                }

                return BlobContentType.Media;
            }

            return await this.RemoveDocumentDataAsync(lessonObj, contentType);
        }

        /// <summary>
        /// if type is document, Deletes the data else calls next operation in chain(RemoveImageData).
        /// </summary>
        /// <param name="lessonObj">Lesson Object</param>
        /// <param name="contentType">Type of content</param>
        /// <returns>Type of content deleted</returns>
        private async Task<BlobContentType> RemoveDocumentDataAsync(DataAccess.Entities.Lesson lessonObj, BlobContentType contentType)
        {
            if (contentType == BlobContentType.Document)
            {
                await this.RemoveBlobAsync(lessonObj.DownloadUrl);
                await this.RemoveBlobAsync(lessonObj.ThumbnailUrl);
                return BlobContentType.Document;
            }

            return await this.RemoveImageDataAsync(lessonObj, contentType);
        }

        /// <summary>
        /// if type is image, Deletes the data and chain ends here.
        /// </summary>
        /// <param name="lessonObj">Lesson Object</param>
        /// <param name="contentType">Type of content</param>
        /// <returns>Type of content deleted</returns>
        private async Task<BlobContentType> RemoveImageDataAsync(DataAccess.Entities.Lesson lessonObj, BlobContentType contentType)
        {
            if (contentType == BlobContentType.Image)
            {
                await this.RemoveBlobAsync(lessonObj.DownloadUrl);
                await this.RemoveBlobAsync(lessonObj.ThumbnailUrl);
                return BlobContentType.Image;
            }

            return BlobContentType.None;
        }

        /// <summary>
        /// Deletes the blob.
        /// </summary>
        /// <param name="blobName">Name of the blob to be deleted</param>
        /// <returns>Blob is deleted or not</returns>
        private async Task<bool> RemoveBlobAsync(string blobName)
        {
            if (!StringHelper.IsStringNull(blobName))
            {
                try
                {
                    Uri uri = new Uri(blobName);
                    return await this.cloudStorageHelper.DeleteBlobAsync(this.GetBlobName(uri), this.cloudStorageHelper.GetContainerNamefromUrl(uri), this.GetDirectoryNamefromUrl(uri));
                }
                catch (UriFormatException ex)
                {
                    logger.LogError(ex, LoggerHelper.PrepareLogMessage(ex, null, ScenarioTags.BlobOperation));
                }
                catch (Exception ex)
                {
                    logger.LogError(ex, LoggerHelper.PrepareLogMessage(ex, null, ScenarioTags.BlobOperation));
                }
            }

            return false;
        }

        /// <summary>
        /// Get the content type of blob based on blob url.
        /// </summary>
        /// <param name="url">Full blob url</param>
        /// <returns>Content type of the blob</returns>
        private BlobContentType GetBlobContentType(string url)
        {
            if (StringHelper.IsStringNull(url))
            {
                return BlobContentType.None;
            }

            try
            {
                Uri uri = new Uri(url);
                string fileExtension = Path.GetExtension(uri.LocalPath).ToLower(CultureInfo.InvariantCulture);

                if (SupportedUploadContentVideoFileExtensions.Contains(fileExtension) || SupportedUploadContentAudioFileExtensions.Contains(fileExtension))
                {
                    return BlobContentType.Media;
                }
                else if (SupportedUploadContentDocumentFileExtensions.Contains(fileExtension))
                {
                    return BlobContentType.Document;
                }
                else if (SupportedThumbnailFileExtensions.Contains(fileExtension))
                {
                    return BlobContentType.Image;
                }
            }
            catch (UriFormatException ex)
            {
                logger.LogError(ex, LoggerHelper.PrepareLogMessage(ex, null, ScenarioTags.BlobOperation));
            }

            return BlobContentType.None;
        }

        /// <summary>
        /// Directory name of the blob.
        /// </summary>
        /// <param name="uri">Full blob url</param>
        /// <returns>Directory name of the blob</returns>
        private string GetDirectoryNamefromUrl(Uri uri)
        {
            string data = uri.LocalPath;
            if (data.StartsWith("/"))
            {
                data = data.Substring(1);
            }

            if (data.EndsWith("/"))
            {
                data = data.Remove(data.Length - 1);
            }

            ////Match match = Regex.Match(data, "/([\\w\\d\\D\\W\\s\\S]*)/");
            Match match = Regex.Match(data, "/(.*)/");
            if (match.Success)
            {
                return match.Groups[1].Value;
            }

            return null;
        }

        /// <summary>
        /// Name of the blob.
        /// </summary>
        /// <param name="uri">Full blob url</param>
        /// <returns>Name of the blob</returns>
        private string GetBlobName(Uri uri)
        {
            return Path.GetFileName(uri.LocalPath);
        }
    }
}