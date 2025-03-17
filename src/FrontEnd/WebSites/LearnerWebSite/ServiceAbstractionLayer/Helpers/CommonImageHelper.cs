// ***********************************************************************
// <copyright file="CommonImageHelper.cs" company="Microsoft Corporation">
// Copyright (c) Microsoft Corporation. All rights reserved.
// </copyright>
// <summary></summary>
// ***********************************************************************

namespace Microsoft.Learning.Mlx.SAL.Helpers
{
    using System;
    using System.Collections.Generic;
    using System.Drawing;
    using System.Drawing.Imaging;
    using System.IO;
    using System.Linq;
    using System.Net;
    using System.Web;
    using ImageMagick;
    using Microsoft.AspNetCore.Http;
    using Microsoft.AspNetCore.StaticFiles;
    using Microsoft.Azure.Storage.Blob;
    using Microsoft.Extensions.Logging;
    using Microsoft.Learning.Mlx.Commons;
    using Microsoft.Learning.Mlx.DAL;
    using Microsoft.Learning.Mlx.DAL.Helpers;
    using Microsoft.Learning.Mlx.DAL.Storage;
    using Microsoft.Learning.Mlx.Diagnostics;
    using Microsoft.Learning.Mlx.Models;
    using Microsoft.Learning.Mlx.SAL.BackgroundJobs;
    using Microsoft.Learning.Mlx.StAL;
    using static Microsoft.Learning.Mlx.Commons.Constants;
    using static Microsoft.Learning.Mlx.Diagnostics.LoggingConstants;

    /// <summary>
    /// Class CommonImageHelper. This class cannot be inherited.
    /// </summary>
    public class CommonImageHelper
    {
        #region Utility fuctions

        /// <summary>
        /// Checks the validity of profile image
        /// </summary>
        /// <param name="image">Profile Image</param>
        /// <returns>True of the picture is valid else false</returns>
        public virtual bool IsValidPictureForUpload(IFormFile image)
        {
            if (image == null)
            {
                throw new SangamException(ErrorResource.ErrorProfileImageMissing, ErrorResourceCode.ErrorProfileImageMissing, HttpStatusCode.BadRequest, Severity.Ordinary);
            }

            // greater than 500 KB
            if (image.Length > 5 * 1024 * 1024)
            {
                throw new SangamException(ErrorResource.ErrorImgTooBig, ErrorResourceCode.ErrorImgTooBig, HttpStatusCode.BadRequest, Severity.Ordinary);
            }

            using (var memoryStream = new MemoryStream())
            {
                image.CopyTo(memoryStream);
                if (!ImageExtensionToImageFormatMap[Path.GetExtension(image.FileName).ToLower()].Equals(Image.FromStream(memoryStream).RawFormat))
                {
                    return false;
                }
            }

            if (!SupportedThumbnailFileExtensions.Contains(Path.GetExtension(image.FileName), StringComparer.OrdinalIgnoreCase))
            {
                return false;
            }

            // Check for masquerade files - octet-stream (Used for bin, dms, lha, lzh, exe, dll contents) zip (Used for zip content)
            if (RestrictedContentType.Contains(Path.GetExtension(image.ContentType)))
            {
                return false;
            }

            return true;
        }
        #endregion

        /// <summary>
        /// Constant  for webp extension.
        /// </summary>
        private const string WebpExtension = "." + nameof(ImageCompressionKeys.Webp);

        /// <summary>
        /// Get ImageFormat by the image extension.
        /// </summary>
        private static readonly IDictionary<string, ImageFormat> ImageExtensionToImageFormatMap = new Dictionary<string, ImageFormat>();

        /// <summary>
        /// Logger.
        /// </summary>
        private readonly ILogger<CommonImageHelper> logger;

        /// <summary>
        /// Private instance of the injected DataAccessFactory
        /// </summary>
        private readonly IDataAccessFactory dataAccessFactory;

        /// <summary>
        /// Private instance of the injected CloudStorageHelper
        /// </summary>
        private readonly CloudStorageHelper cloudStorageHelper;

        /// <summary>
        /// Private instance of the injected CloudStorageHelper
        /// </summary>
        private readonly BlobStore blobStore;

        /// <summary>
        /// Initializes static members of the <see cref="CommonImageHelper"/> class.
        /// </summary>
        static CommonImageHelper()
        {
            ImageExtensionToImageFormatMap.Add(".jpeg", ImageFormat.Jpeg);
            ImageExtensionToImageFormatMap.Add(".jpg", ImageFormat.Jpeg);
            ImageExtensionToImageFormatMap.Add(".jpe", ImageFormat.Jpeg);
            ImageExtensionToImageFormatMap.Add(".png", ImageFormat.Png);
            ImageExtensionToImageFormatMap.Add(".ico", ImageFormat.Icon);
            ImageExtensionToImageFormatMap.Add(".bmp", ImageFormat.Bmp);
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="CommonImageHelper"/> class.
        /// </summary>
        /// <param name="logger">Instance of logger injected via Dependency Injection</param>
        /// <param name="dataAccessFactory">Instance of Data Access Factory injected via Dependency Injection</param>
        /// <param name="cloudStorageHelper">Instance of cloud storage helper injected via Dependency Injection</param>
        /// <param name="blobStore">Instance of BlobStore.</param>
        public CommonImageHelper(ILogger<CommonImageHelper> logger, IDataAccessFactory dataAccessFactory, CloudStorageHelper cloudStorageHelper, BlobStore blobStore)
        {
            this.logger = logger;
            this.dataAccessFactory = dataAccessFactory;
            this.cloudStorageHelper = cloudStorageHelper;
            this.blobStore = blobStore;
        }

    /// <summary>
    /// Compress the image.
    /// </summary>
    /// <param name="inputFileStream">The Input File Stream</param>
    /// <param name="width">The width dimension to compress.</param>
    /// <param name="compressionKey">The key for kind of compression required.</param>
    /// <returns>Memory stream.</returns>
        public Stream CompressImage(Stream inputFileStream, int width, string compressionKey)
        {
            inputFileStream.Position = 0;
            using (MagickImage image = new MagickImage(inputFileStream))
            {
                if (compressionKey == nameof(ImageCompressionKeys.Webp))
                {
                    image.Format = MagickFormat.WebP;
                }

                if (image.Width > width)
                {
                    if (width != 0)
                    {
                        image.Resize(width, 0);
                    }
                }

                byte[] data = image.ToByteArray();
                return new MemoryStream(data);
            }
        }

        /// <summary>
        /// Compress and upload Image BLOB.
        /// </summary>
        /// <param name="fileStream">The file stream</param>
        /// <param name="fileContentType">The MIME type of this file</param>
        /// <param name="blobName">The cloud blobName .</param>
        /// <param name="containerName">The cloud blob container .</param>
        /// <param name="folderPath">Folder path</param>
        /// <param name="entityType">Entity type to decide on size of compressed image.</param>
        /// <param name="allowPublicAccess">Permission for container( public or private)</param>
        /// <param name="cipherLength">Cipher length</param>
        /// <returns>Blob url for default image</returns>
        public virtual string CompressImageAndUpload(Stream fileStream, string fileContentType, string blobName, string containerName, string folderPath, string entityType, bool allowPublicAccess, int cipherLength)
        {
            string blobUrl = string.Empty;
            string blobDefaultName = CommonHelper.ConvertToValidFileName(blobName, cipherLength);
            Dictionary<string, int> dimensionsDictionaryForEntityType = SAL.Constants.EntityDimensionsDictionary[entityType];
            foreach (string key in dimensionsDictionaryForEntityType.Keys)
            {
                if (!ConfigHelper.HubDevice)
                {
                    // For hub device, image compression doesn't work as copy blob API is not supported in container
                    string blobImageName = string.Concat(Path.GetFileNameWithoutExtension(blobDefaultName), "_", key, Path.GetExtension(blobDefaultName));
                    int outImageWidth = dimensionsDictionaryForEntityType[key];
                    Stream imageStream = CompressImage(fileStream, outImageWidth, key);

                    if (key == nameof(ImageCompressionKeys.Default).ToLowerInvariant())
                    {
                        blobUrl = blobStore.UploadBlob(Path.GetFileNameWithoutExtension(blobDefaultName), fileContentType, imageStream, containerName, allowPublicAccess, folderPath, Path.GetExtension(blobDefaultName), true, cipherLength);
                    }
                    else if (key == nameof(ImageCompressionKeys.Webp).ToLowerInvariant())
                    {
                        string blobNameWithWebpExtension = string.Concat(Path.GetFileNameWithoutExtension(blobImageName), WebpExtension.ToLowerInvariant());
                        new FileExtensionContentTypeProvider().TryGetContentType(blobNameWithWebpExtension, out string contentType);
                        blobStore.UploadBlob(Path.GetFileNameWithoutExtension(blobImageName), contentType, imageStream, containerName, allowPublicAccess, folderPath, WebpExtension.ToLowerInvariant(), true, cipherLength);
                    }
                    else
                    {
                        blobStore.UploadBlob(Path.GetFileNameWithoutExtension(blobImageName), fileContentType, imageStream, containerName, allowPublicAccess, folderPath, Path.GetExtension(blobDefaultName), true, cipherLength);
                    }
                }
                else if (key == nameof(ImageCompressionKeys.Default).ToLowerInvariant())
                {
                    blobUrl = blobStore.UploadBlob(Path.GetFileNameWithoutExtension(blobDefaultName), fileContentType, fileStream, containerName, allowPublicAccess, folderPath, Path.GetExtension(blobDefaultName), true, cipherLength);
                }   
            }

            return blobUrl;
        }

        /// <summary>
        /// Compresses all course icon images.
        /// </summary>
        public void CompressAllCourseIconImages()
        {
            ICourse courseDAO = dataAccessFactory.GetCourseInstance();

            List<string> courseIconURLs = courseDAO.GetAllCourseIconURLs();

            // Get the container reference for "images" container
            CloudBlobContainer container = cloudStorageHelper.Storage.GetContainerReference(Constants.ImageBlobUploadContainerName);

            foreach (string courseIconURL in courseIconURLs)
            {
                string iconURL = HttpUtility.UrlDecode(courseIconURL);
                new FileExtensionContentTypeProvider().TryGetContentType(courseIconURL, out string mimeType);
                string[] imageInfoArr = iconURL.Split('/');
                int arrLen = imageInfoArr.Length;

                // After splitting the URL with '/' the array must have container name, folder name and image name thus check for length
                // and compare container name to the container name we use for images i.e. Constants.ImageBlobUploadContainerName
                if (arrLen >= 3 && imageInfoArr[arrLen - 3].Equals(Constants.ImageBlobUploadContainerName))
                {
                    CompressCourseIconIfRequired(container, imageInfoArr[arrLen - 1], imageInfoArr[arrLen - 2] + "/", mimeType);
                }
                else if (arrLen >= 2 && imageInfoArr[arrLen - 2].Equals(Constants.ImageBlobUploadContainerName))
                {
                    CompressCourseIconIfRequired(container, imageInfoArr[arrLen - 1], string.Empty, mimeType);
                }
            }
        }

        /// <summary>
        /// Compresses the course icon if required.
        /// </summary>
        /// <param name="container">The container.</param>
        /// <param name="blobName">Name of the BLOB.</param>
        /// <param name="folderPath">The folder path.</param>
        /// <param name="mimeType">The MIME type for the file</param>
        private void CompressCourseIconIfRequired(CloudBlobContainer container, string blobName, string folderPath, string mimeType)
        {
            try
            {
                CloudBlockBlob blob = container.GetBlockBlobReference(folderPath + blobName);
                if (blob.Exists())
                {
                    Stream stream = new MemoryStream();
                    bool isImageDownloaded = false;
                    bool isCopied = false;

                    foreach (string key in CourseImageSizes.Keys)
                    {
                        if (key != nameof(ImageCompressionKeys.Default))
                        {
                            string blobImageName = string.Empty;
                            if (key == nameof(ImageCompressionKeys.Webp))
                            {
                                blobImageName = string.Concat(Path.GetFileNameWithoutExtension(blobName), "_", key, WebpExtension);
                            }
                            else
                            {
                                blobImageName = string.Concat(Path.GetFileNameWithoutExtension(blobName), "_", key, Path.GetExtension(blobName));
                            }

                            CloudBlockBlob blobImage = container.GetBlockBlobReference(folderPath + blobImageName);

                            // If compressed image does not already exists then compress and upload to blob
                            if (!blobImage.Exists())
                            {
                                if (!isImageDownloaded)
                                {
                                    blob.DownloadToStream(stream);
                                    isImageDownloaded = true;
                                }

                                Stream imageStream = CompressImage(stream, CourseImageSizes[key], key);
                                if (imageStream.Length > stream.Length)
                                {
                                    isCopied = cloudStorageHelper.CopyBlob(Path.GetFileNameWithoutExtension(blobName), Path.GetFileNameWithoutExtension(blobImageName), Constants.ImageBlobUploadContainerName, folderPath, Path.GetExtension(blobImageName));
                                    if (!isCopied)
                                    {
                                        throw new SangamException(ErrorResource.ErrorCopyBlobException, ErrorResourceCode.ErrorInvalidParameterName, HttpStatusCode.InternalServerError);
                                    }
                                }
                                else
                                {
                                    if (key == nameof(ImageCompressionKeys.Webp))
                                    {
                                        new FileExtensionContentTypeProvider().TryGetContentType(blobName, out string contentType);
                                        blobStore.UploadBlob(Path.GetFileNameWithoutExtension(blobImageName), contentType, imageStream, Constants.ImageBlobUploadContainerName, false, folderPath, WebpExtension, true);
                                    }
                                    else
                                    {
                                        blobStore.UploadBlob(Path.GetFileNameWithoutExtension(blobImageName), mimeType, imageStream, Constants.ImageBlobUploadContainerName, false, folderPath, Path.GetExtension(blobImageName), true);
                                    }
                                }
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                logger.LogError(ex, LoggerHelper.PrepareLogMessage(ex, new Dictionary<string, string>() { { "BlobName", blobName } }, ScenarioTags.ImageCompression));
            }
        }
    }
}