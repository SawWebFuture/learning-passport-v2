// ***********************************************************************
// <copyright file="ContentExchangeHelper.cs" company="Microsoft Corporation">
// Copyright (c) Microsoft Corporation. All rights reserved.
// </copyright>
// <summary></summary>
// ***********************************************************************

namespace Microsoft.Learning.Mlx.SAL.Helpers
{
    using System;
    using System.Collections.Generic;
    using System.Diagnostics.CodeAnalysis;
    using System.Globalization;
    using System.IO;
    using System.IO.Compression;
    using System.Linq;
    using System.Net;
    using System.Threading;
    using System.Threading.Tasks;
    using System.Web;

    using Microsoft.AspNetCore.StaticFiles;

    using Microsoft.Extensions.Logging;

    using Microsoft.Learning.Mlx.Commons;
    using Microsoft.Learning.Mlx.Commons.Helpers;
    using Microsoft.Learning.Mlx.DAL;
    using Microsoft.Learning.Mlx.DAL.Helpers;
    using Microsoft.Learning.Mlx.DAL.Storage;
    using Microsoft.Learning.Mlx.Diagnostics;
    using Microsoft.Learning.Mlx.MCTMediaServices;
    using Microsoft.Learning.Mlx.Models;
    using Microsoft.Learning.Mlx.SAL.Models.BulkContent;
    using Microsoft.Learning.Mlx.StAL;

    using Newtonsoft.Json;

    using static Microsoft.Learning.Mlx.Commons.Constants;
    using static Microsoft.Learning.Mlx.Diagnostics.LoggingConstants;

    /// <summary>
    /// Utilities functions for content exchange from app service to blob and vice versa
    /// </summary>
    public class ContentExchangeHelper
    {
        /// <summary>
        /// Logger.
        /// </summary>
        private static readonly ILogger<ContentExchangeHelper> Logger = LoggerHelper.LoggerFactory.CreateLogger<ContentExchangeHelper>();

        /// <summary>
        /// Maximum course item download concurrency.
        /// </summary>
        private static readonly SemaphoreSlim Semaphore = new SemaphoreSlim(EdgeDeviceCourseItemDownloadMaxConcurrency);

        /// <summary>
        /// Private instance of the FileExtensionContentTypeProvider
        /// </summary>
        private readonly FileExtensionContentTypeProvider contentTypeProvider;

        /// <summary>
        /// Instance of BlobStore.
        /// </summary>
        private readonly BlobStore blobStore;

        /// <summary>
        /// Instance of CommonImageHelper class.
        /// </summary>
        private readonly CommonImageHelper imageHelper;

        /// <summary>
        /// Instance of ScormHelper class.
        /// </summary>
        private readonly ScormHelper scormHelper;

        /// <summary>
        /// Instance of CloudStorage class.
        /// </summary>
        private readonly CloudStorageHelper cloudStorageHelper;

        /// <summary>
        /// Initializes a new instance of the <see cref="ContentExchangeHelper"/> class.
        /// </summary>
        /// <param name="blobStore">BLob store object.</param>
        /// <param name="imageHelper">CommonImageHelper object.</param>
        /// <param name="contentTypeProvider">The injected FileExtensionContentTypeProvider instance.</param>
        /// <param name="scormHelper">The injected ScormHelper instance.</param>
        /// <param name="cloudStorageHelper">The injected CloudStorageHelper instance.</param>
        public ContentExchangeHelper(
            BlobStore blobStore,
            CommonImageHelper imageHelper,
            FileExtensionContentTypeProvider contentTypeProvider,
            ScormHelper scormHelper,
            CloudStorageHelper cloudStorageHelper)
        {
            this.blobStore = blobStore;
            this.imageHelper = imageHelper;
            this.contentTypeProvider = contentTypeProvider;
            this.scormHelper = scormHelper;
            this.cloudStorageHelper = cloudStorageHelper;
        }

        /// <summary>
        /// Validates whether the specified download Url is valid using HEAD requests
        /// </summary>
        /// <param name="url">The Url to validate</param>
        /// <returns>Boolean indicating success</returns>
        public static bool IsValidDownloadUrl(string url)
        {
            Logger.LogDebug($"Inside IsValidDownloadUrl. Params: {LoggerHelper.ScrubLog(url)}");

            if (string.IsNullOrWhiteSpace(url))
            {
                return false;
            }

            if (ConfigHelper.HubDevice)
            {
                url = url.Replace(ConfigHelper.ContentEndpoint, ConfigHelper.HubDeviceContentDownloadEndpoint);
            }

            try
            {
                ServicePointManager.CheckCertificateRevocationList = true;
                HttpWebRequest request = WebRequest.Create(url) as HttpWebRequest;  // CodeQL [SM03781] This step is required to validate the url. Safe to ignore.
                request.Method = "HEAD";
                HttpWebResponse response = request.GetResponse() as HttpWebResponse;

                if (response.StatusCode != HttpStatusCode.OK)
                {
                    response.Close();
                    return false;
                }

                response.Close();
            }
            catch
            {
                return false;
            }

            return true;
        }

        /// <summary>
        /// Downloads content as specified in the course bulk object into the specified directory
        /// </summary>
        /// <param name="categoryBulk">The course bulk instance</param>
        /// <returns>A dictionary containing mappings of files from their local archive path to their respective public URL</returns>
        public static Dictionary<string, string> GetContentAddressMap(CategoryBulk categoryBulk)
        {
            Dictionary<string, string> addressMap = new Dictionary<string, string>();
            foreach (CourseBulk courseBulk in categoryBulk.Courses)
            {
                string parentDirectory = string.Concat(courseBulk.CourseName, Path.DirectorySeparatorChar);
                if (IsValidDownloadUrl(courseBulk.ImgUrl))
                {
                    addressMap.Add(Path.Combine(parentDirectory, GetFileNameFromUrl(courseBulk.ImgUrl)), courseBulk.ImgUrl);
                }

                foreach (LessonBulk lessonBulk in courseBulk.Lessons)
                {
                    if (lessonBulk.LessonType != LessonType.ExternalLink && IsValidDownloadUrl(lessonBulk.DownloadUrl))
                    {
                        string fileNamekey = Path.Combine(parentDirectory, GetFileNameFromUrl(lessonBulk.DownloadUrl));
                        if (addressMap.ContainsKey(fileNamekey))
                        {
                            fileNamekey = Path.Combine(parentDirectory, GetHashedFileName(GetFileNameFromUrl(lessonBulk.DownloadUrl), 5));
                        }

                        addressMap.Add(fileNamekey, lessonBulk.DownloadUrl);
                    }

                    if (IsValidDownloadUrl(lessonBulk.ThumbnailUrl))
                    {
                        string fileNamekey = Path.Combine(parentDirectory, GetFileNameFromUrl(lessonBulk.ThumbnailUrl));

                        // If the thumbnail URL is same, skipping the file to address the bulk re-upload failure
                        if (!addressMap.ContainsKey(fileNamekey))
                        {
                            addressMap.Add(fileNamekey, lessonBulk.ThumbnailUrl);
                        }
                    }
                }
            }

            return addressMap;
        }

        /// <summary>
        /// Validates course icon and lesson download URLs
        /// </summary>
        /// <param name="courses">List of courses</param>
        public virtual void BulkValidateCourseUrls(List<CourseBulk> courses)
        {
            // Validating responsiveness of all URLs in the provided list of courses
            foreach (CourseBulk courseBulk in courses)
            {
                if (!(string.IsNullOrWhiteSpace(courseBulk.ImgUrl) || IsValidDownloadUrl(courseBulk.ImgUrl)))
                {
                    throw new SangamException(string.Format(ErrorResource.ErrorInvalidParameterValue, nameof(courseBulk.ImgUrl)), ErrorResourceCode.ErrorInvalidParameterValue, HttpStatusCode.PreconditionFailed, Severity.Minor);
                }

                BulkValidateLessonUrls(courseBulk.Lessons);
            }
        }

        /// <summary>
        /// Validates that the download URLs provided are responsive
        /// </summary>
        /// <param name="lessons">List of lessons</param>
        public virtual void BulkValidateLessonUrls(List<LessonBulk> lessons)
        {
            // Validating responsiveness of all lesson URLs in the provided list of lessons
            foreach (Lesson lesson in lessons)
            {
                if (lesson.LessonType != LessonType.ExternalLink)
                {
                    if (!(string.IsNullOrWhiteSpace(lesson.DownloadUrl) || IsValidDownloadUrl(lesson.DownloadUrl)))
                    {
                        throw new SangamException(string.Format(ErrorResource.ErrorInvalidParameterValue, nameof(lesson.DownloadUrl)), ErrorResourceCode.ErrorInvalidParameterValue, HttpStatusCode.PreconditionFailed, Severity.Minor);
                    }
                }
            }
        }

        /// <summary>
        /// Validates course directory structure and relevant lesson files inside them
        /// </summary>
        /// <param name="currentDirectory">The parent directory</param>
        /// <param name="categoryBulkOverride">The category model that overrides default metadata</param>
        /// <returns>List of courses</returns>
        public virtual List<CourseBulk> BulkValidateCourseDirectories(string currentDirectory, CategoryBulk categoryBulkOverride)
        {
            List<CourseBulk> courses = new List<CourseBulk>();

            // construct course objects from directory
            foreach (string courseDirectory in Directory.GetDirectories(currentDirectory))
            {
                CourseBulk courseBulk = new CourseBulk()
                {
                    CourseName = Path.GetFileName(courseDirectory),
                    Lessons = new List<LessonBulk>(),
                    Quizzes = new List<KCBulk>(),
                    ContentLanguage = Constants.DefaultLanguage.Replace("_", "-"),
                    ParentCourseId = 0, // this denotes that the course is a parent course.
                },
                courseBulkOverride = categoryBulkOverride.Courses.FirstOrDefault(x => x.CourseName.Equals(courseBulk.CourseName));
                if (courseBulkOverride != null && !ConfigHelper.HubDevice)
                {
                    courseBulkOverride.Uuid = null;
                    courseBulkOverride.Lessons.ForEach(lesson => lesson.Uuid = null);
                    courseBulkOverride.Quizzes.ForEach(quiz =>
                    {
                        quiz.Uuid = null;
                        quiz.Questions.ForEach(questions => questions.Uuid = null);
                    });
                }

                if (courseBulkOverride != default(CourseBulk))
                {
                    courseBulk = courseBulkOverride;
                    string courseImageUrlPath = Path.Combine(courseDirectory, GetFileNameFromUrl(courseBulkOverride.ImgUrl));
                    if (File.Exists(courseImageUrlPath))
                    {
                        courseBulk.ImgUrl = courseImageUrlPath;
                    }
                }

                courseBulk.Lessons = BulkValidateLessonFiles(courseDirectory, courseBulkOverride ?? new CourseBulk());
                courses.Add(courseBulk);
            }

            // add remaining courses which have not been constructed from directory.
            courses.AddRange(categoryBulkOverride.Courses.Where(c => !courses.Any(x => x.CourseName == c.CourseName)));

            return courses;
        }

        /// <summary>
        /// Validates files inside the given directory
        /// </summary>
        /// <param name="currentDirectory">The parent directory</param>
        /// <param name="courseBulkOverride">The course model that overrides default metadata</param>
        /// <returns>List of lessons obtained after all validations and parameter overrides are done</returns>
        public virtual List<LessonBulk> BulkValidateLessonFiles(string currentDirectory, CourseBulk courseBulkOverride)
        {
            List<LessonBulk> lessons = new List<LessonBulk>();
            if (Directory.GetDirectories(currentDirectory).Count() > 0)
            {
                throw new SangamException(ErrorResource.IncorrectFolderStructureForBulkUpload, ErrorResourceCode.IncorrectFolderStructureForBulkUpload, HttpStatusCode.BadRequest, Severity.Minor);
            }

            if (!string.IsNullOrWhiteSpace(courseBulkOverride.ImgUrl))
            {
                string localImagePath = Path.Combine(currentDirectory, GetFileNameFromUrl(courseBulkOverride.ImgUrl));
                if (!File.Exists(localImagePath))
                {
                    throw new SangamException(ErrorResource.ErrorItemDoesNotExist, ErrorResourceCode.ErrorItemDoesNotExist, HttpStatusCode.BadRequest);
                }

                courseBulkOverride.ImgUrl = localImagePath;
            }

            List<LessonBulk> externalLessons = courseBulkOverride.Lessons
                                                                 .Where(x => x.LessonType == LessonType.ExternalLink)
                                                                 .ToList();

            lessons.AddRange(externalLessons);
            List<int> externalLessonPositions = externalLessons.Select(x => x.DisplayOrder).ToList();

            List<string> unsupportedFiles = new List<string>();
            int displayOrder = 1;

            foreach (string lessonFile in Directory.GetFiles(currentDirectory))
            {
                string fileExtension = Path.GetExtension(lessonFile);
                fileExtension ??= fileExtension.ToLower();

                while (externalLessonPositions.Contains(displayOrder))
                {
                    displayOrder++;
                }

                if (SupportedUploadContentOfficeDocPptFileExtensions.Contains(fileExtension) || SupportedUploadContentOfficeExcelFileExtensions.Contains(fileExtension))
                {
                    if (IsInvalidSizeForOfficeFileUpload(fileExtension, GetFileSize(lessonFile), ErrorResource.ErrorFileSizeNotSupportedBulk))
                    {
                        throw new SangamException(ErrorResource.ErrorFileSizeNotSupportedSingle, ErrorResourceCode.ErrorFileSizeNotSupported, HttpStatusCode.UnsupportedMediaType);
                    }
                }

                if (ExtensionToLessonTypeMap.ContainsKey(fileExtension))
                {
                    LessonBulk lessonBulk = new LessonBulk
                    {
                        // Getting lesson names from file names
                        // Replacing underscores with spaces to automate more work for content admins
                        Title = Path.GetFileNameWithoutExtension(lessonFile).Replace('_', ' '),
                        DisplayOrder = displayOrder++
                    };

                    LessonBulk lessonBulkOverride = courseBulkOverride.Lessons.FirstOrDefault(x => GetFileNameFromUrl(x.DownloadUrl).Equals(Path.GetFileName(lessonFile)));
                    if (lessonBulkOverride != default(LessonBulk))
                    {
                        lessonBulk = lessonBulkOverride;
                        string localThumbnailPath = Path.Combine(currentDirectory, GetFileNameFromUrl(lessonBulk.ThumbnailUrl));
                        if (File.Exists(localThumbnailPath))
                        {
                            lessonBulk.ThumbnailUrl = localThumbnailPath;
                        }
                    }

                    lessonBulk.DownloadUrl = lessonFile;

                    // There are 2 types of bulk-upload:
                    // 1. Bulk course upload
                    //    - Here the metadata file will be present so proper lesson type will be populated for scorm and html
                    //    - only in case of very old version, the lesson type will be populated as Unknown. But, in those versions, SCORM wasn't supported.
                    //    - For default cases, it will consider as HTML 
                    // 2. Bulk lesson upload
                    //    - Here the admin can simply zip the files without a metadata file. Here, we won't be able to support SCORM as of now. PM team has given us a goa ahead.
                    //    - Here, the zip files are considered as html lesson only.
                    lessonBulk.LessonType = (fileExtension.Equals(Constants.ZipExtension) && lessonBulkOverride?.LessonType != null) ? lessonBulkOverride.LessonType : ExtensionToLessonTypeMap[fileExtension];
                    lessonBulk.FileExtension = fileExtension;
                    lessons.Add(lessonBulk);
                }
                else
                {
                    unsupportedFiles.Add(lessonFile);
                }
            }

            unsupportedFiles = unsupportedFiles.Where(x => !(lessons.Any(y => y.ThumbnailUrl == x) || courseBulkOverride.ImgUrl == x)).ToList();
            if (unsupportedFiles.Any())
            {
                throw new SangamException(
                    string.Format(
                        unsupportedFiles.Count > 1 ? ErrorResource.ErrorMultipleFileTypeNotSupportedInZip : ErrorResource.ErrorSingleFileTypeNotSupportedInZip,
                        string.Join(", ", unsupportedFiles.Select(x => Path.GetExtension(x)))),
                    ErrorResourceCode.ErrorInvalidBulkUploadFileType,
                    HttpStatusCode.UnsupportedMediaType);
            }

            return lessons;
        }

        /// <summary>
        /// Generic method to upload a file from its input stream to a location on blob storage
        /// </summary>
        /// <param name="fileStream">The file stream</param>
        /// <param name="originalFileName">The original file name</param>
        /// <param name="dirName">The dirName for which the file is being uploaded</param>
        /// <param name="uploadType">A more wider set of upload types including lesson, $securelesson$ and image</param>
        /// <param name="entityType">The entity type that this file/content belongs to</param>
        /// <param name="contentType">The MIME content type</param>
        /// <param name="contentSync">Content sync flag</param>
        /// <returns>An array of strings containing url, download url and thumbnail url</returns>
        public virtual async Task<ContentUrls> UploadGenericFileToBlobAsync(Stream fileStream, string originalFileName, string dirName, string uploadType, string entityType, string contentType, bool contentSync = false)
        {
            Logger.LogDebug($"Inside UploadGenericFileToBlob Params: {fileStream} {LoggerHelper.ScrubLog(originalFileName)} {LoggerHelper.ScrubLog(dirName)} {LoggerHelper.ScrubLog(uploadType)} {LoggerHelper.ScrubLog(entityType)} {contentType} {contentSync}");

            ContentUrls contentUrls;
            string fileExtension = Path.GetExtension(originalFileName).ToLower(CultureInfo.InvariantCulture);

            if (!ConfigHelper.HubDevice && IsValidLessonAndMediaFormat(uploadType, fileExtension))
            {
                string blobUrl = await blobStore.UploadBlobAsync(originalFileName, contentType, fileStream, ClientContentUploadContainer, false, ClientContentUploadContainer + "/", fileExtension, contentSync);
                var newFileName = blobUrl.Split("/").Last();
                
                return await this.HandleMediaFileUploadAsync(newFileName, contentType);
            }

            if (uploadType.Equals(SAL.Constants.LessonUploadType, StringComparison.OrdinalIgnoreCase) || uploadType.Equals(SAL.Constants.ScormLessonUploadType, StringComparison.OrdinalIgnoreCase))
            {
                // Though we have a client side file extension check, the "accept" client-side attribute doesn't work on 
                // all the browsers and it is recommended to use a server side validation
                if (string.IsNullOrWhiteSpace(fileExtension) ||
                    (!SupportedUploadContentVideoFileExtensions.Contains(fileExtension, StringComparer.OrdinalIgnoreCase) &&
                    !SupportedUploadContentAudioFileExtensions.Contains(fileExtension, StringComparer.OrdinalIgnoreCase) && 
                    !SupportedUploadContentDocumentFileExtensions.Contains(fileExtension, StringComparer.OrdinalIgnoreCase) &&
                    !SupportedHTMLLessonPackageExtensions.Contains(fileExtension, StringComparer.OrdinalIgnoreCase) &&
                    !ZipExtension.Equals(fileExtension, StringComparison.OrdinalIgnoreCase)))
                {
                    throw new SangamException(ErrorResource.ErrorFileExtensionNotSupported, ErrorResourceCode.ErrorFileExtensionNotSupported, HttpStatusCode.PreconditionFailed, Severity.Minor);
                }
            }

            if (SupportedUploadContentOfficeDocPptFileExtensions.Contains(fileExtension, StringComparer.OrdinalIgnoreCase) ||
                SupportedUploadContentOfficeExcelFileExtensions.Contains(fileExtension, StringComparer.OrdinalIgnoreCase))
            {
                if (IsInvalidSizeForOfficeFileUpload(fileExtension, fileStream.Length, ErrorResource.ErrorFileSizeNotSupportedSingle))
                {
                    throw new SangamException(ErrorResource.ErrorFileSizeNotSupportedSingle, ErrorResourceCode.ErrorFileSizeNotSupported, HttpStatusCode.UnsupportedMediaType);
                }
            }

            string containerName = GetContainerByUploadTypeAndFileExtension(uploadType, fileExtension);

            if ((uploadType == SAL.Constants.LessonUploadType || uploadType == SAL.Constants.SecureLessonUploadType) &&
                (SupportedHTMLLessonPackageExtensions.Contains(fileExtension, StringComparer.OrdinalIgnoreCase) ||
                ZipExtension.Equals(fileExtension, StringComparison.OrdinalIgnoreCase)))
            {
                contentUrls = UploadHTMLContent(fileStream, originalFileName, fileExtension, containerName, string.Concat(dirName, "/"));
            }
            else if (uploadType == SAL.Constants.ScormLessonUploadType && ZipExtension.Equals(fileExtension, StringComparison.OrdinalIgnoreCase))
            {
                contentUrls = UploadSCORMContent(fileStream, originalFileName, fileExtension, containerName, string.Concat(dirName, "/"));
            }
            else if (string.Equals(uploadType, SAL.Constants.CertificateUploadType) || string.Equals(uploadType, SAL.Constants.CustomProfileFieldUploadType))
            {
                string blobName = Path.GetFileNameWithoutExtension(originalFileName);
                string blobUrl = await blobStore.UploadBlobAsync(blobName, contentType, fileStream, containerName, false, string.Empty, fileExtension);
                contentUrls = new ContentUrls { Url = blobUrl, DownloadUrl = blobUrl, ThumbnailUrl = string.Empty };
            }
            else
            {
                if (string.IsNullOrEmpty(dirName))
                {
                    dirName = GetDefaultDirNameByEntity(entityType);
                }

                string blobUrl;
                if (uploadType == SAL.Constants.UploadTypeImage)
                {
                    blobUrl = imageHelper.CompressImageAndUpload(fileStream, contentType, originalFileName, containerName, dirName + "/", entityType, false, 5);
                }
                else
                {
                    // Removing extension from the file name since we are adding it again in the BlobStore.UploadBlob
                    string blobName = Path.GetFileNameWithoutExtension(originalFileName);

                    // Setting param fileNameConverted = contentSync, as during content syncing we already have converted fileName
                    // And, we want to keep blobName same across online and offline instance
                    blobUrl = await blobStore.UploadBlobAsync(blobName, contentType, fileStream, containerName, false, string.Empty, fileExtension, contentSync);
                }

                contentUrls = new ContentUrls { Url = blobUrl, DownloadUrl = blobUrl, ThumbnailUrl = string.Empty };
            }

            return contentUrls;
        }

        /// <summary>
        /// Generic method to upload a file from its input stream to a location on blob storage
        /// </summary>
        /// <param name="originalFileName">The original file name</param>
        /// <param name="dirName">The dirName for which the file is being uploaded</param>
        /// <param name="uploadType">A more wider set of upload types including lesson, $securelesson$ and image</param>
        /// <param name="entityType">The entity type that this file/content belongs to</param>
        /// <param name="contentSync">Content sync flag</param>
        /// <returns>An array of strings containing url, download url and thumbnail url</returns>
        public virtual async Task<ContentUrls> UploadFileToBlobAsync(
            string originalFileName,
            string dirName,
            string uploadType,
            string entityType,
            bool contentSync = false)
        {
            var fileExtension = Path.GetExtension(originalFileName).ToLower(CultureInfo.InvariantCulture);
            this.contentTypeProvider.TryGetContentType(originalFileName, out string contentType);

            /* NOTE: To avoid the timeout issue while uploading large media files, we validate
                if the file is a video or audio file. If it is, we trigger an async upload process (copy blob to blob).
                If not, we download the file to the local directory, and then upload it to the blob storage as before.
             */
            if (!ConfigHelper.HubDevice && IsValidLessonAndMediaFormat(uploadType, fileExtension))
            {
                return await this.HandleMediaFileUploadAsync(originalFileName, contentType);
            }

            // If it is not a video or audio file, we download the file as before
            var localFilePath = string.Empty;
            try
            {
                localFilePath = this.cloudStorageHelper.DownloadFileFromContainerToLocalDir(ClientContentUploadContainer, originalFileName, TempDirectory);

                using Stream filestream = new FileStream(localFilePath, FileMode.Open, FileAccess.Read);
                return await UploadGenericFileToBlobAsync(filestream, originalFileName, dirName, uploadType, entityType, contentType, contentSync);
            }
            finally
            {
                await this.cloudStorageHelper.DeleteBlobAsync(originalFileName, ClientContentUploadContainer, ClientContentUploadContainer);

                if (!string.IsNullOrWhiteSpace(localFilePath) && File.Exists(localFilePath))
                {
                    File.Delete(localFilePath);
                }
            }
        }

        /// <summary>
        /// Uploads a generic file from it's public url to blob storage
        /// </summary>
        /// <param name="source">The source in the content exchange flow, which can affect the exchange process</param>
        /// <param name="courseId">The course Id for which the file is being uploaded</param>
        /// <param name="uploadType">A more wider set of upload types including lesson, $securelesson$ and image</param>
        /// <param name="entityType">The entity type that this file/content belongs to</param>
        /// <param name="sourceType">The content source depending on which the exchange process may vary</param>
        /// <param name="contentSync">Content Sync flag</param>
        /// <returns>All required content $urls$</returns>
        public virtual async Task<ContentUrls> UploadGenericFileToBlobAsync(string source, string courseId, string uploadType, string entityType, SourceType sourceType, bool contentSync = false)
        {
            if (sourceType == SourceType.Zip)
            {
                return await this.UploadLocalFileToBlobAsync(source, courseId, uploadType, entityType);
            }

            return await this.UploadPublicFileToBlobAsync(source, courseId, uploadType, entityType, contentSync);
        }

        /// <summary>
        /// Upload HTMl Lesson Content.
        /// </summary>
        /// <param name="fileStream">File Stream.</param>
        /// <param name="originalFileName">Original File Name.</param>
        /// <param name="fileExtension">File Extension.</param>
        /// <param name="containerName">Container Name, where files should be uploaded.</param>
        /// <param name="dirName">Directory Name, where files should reside, inside the container.</param>
        /// <returns>Blob url for html content.</returns>
        public ContentUrls UploadHTMLContent(Stream fileStream, string originalFileName, string fileExtension, string containerName, string dirName)
        {
            string zipPath = string.Empty, tempDirectory = string.Empty, blobUrl = string.Empty, downloadUrl = string.Empty;
            try
            {
                // Removing extension from the file name since we are adding it again in the BlobStore.UploadBlob
                string blobName = Path.GetFileNameWithoutExtension(originalFileName);
                downloadUrl = blobStore.UploadBlob(blobName, Constants.ContentTypeTextHTML, fileStream, containerName, false, dirName, fileExtension);
                if (!fileExtension.Equals(Constants.ZipExtension))
                {
                    blobUrl = downloadUrl;
                }
                else
                {
                    string randomDirectoryString = CommonHelper.GenerateRandomString();

                    // Creating new directory with random name to ensure thread safety when multiple bulk upload calls are made
                    tempDirectory = Path.Combine(Constants.TempDirectory, randomDirectoryString);

                    if (!Directory.Exists(tempDirectory))
                    {
                        Directory.CreateDirectory(tempDirectory);
                    }
                    else
                    {
                        Array.ForEach(new DirectoryInfo(tempDirectory).GetFiles(), file => { file.Delete(); });
                    }

                    // Saving the zip file
                    zipPath = Path.Combine(tempDirectory, originalFileName);
                    fileStream.Seek(0, SeekOrigin.Begin);
                    using (FileStream zipFileOutputStream = File.Open(zipPath, FileMode.OpenOrCreate, FileAccess.Write))
                    {
                        fileStream.CopyTo(zipFileOutputStream);
                        zipFileOutputStream.Flush();
                    }

                    string zipExtractionPath = Path.Combine(tempDirectory, SAL.Constants.ZipFileExtractionDirectory);

                    // Extracting the zip file
                    ZipFile.ExtractToDirectory(zipPath, zipExtractionPath);

                    string[] htmlContentFiles = Directory.GetFiles(zipExtractionPath, "*.*", SearchOption.AllDirectories);
                    List<string> relativePathFiles = new List<string>();
                    Array.ForEach(
                        htmlContentFiles,
                        htmlAssetfile =>
                        {
                            relativePathFiles.Add(Path.GetRelativePath(zipExtractionPath, htmlAssetfile));
                        });

                    if (ValidateHTMLContent(relativePathFiles))
                    {
                        Array.ForEach(
                            htmlContentFiles,
                            htmlContentFile =>
                            {
                                string relativePathFile = Path.GetRelativePath(zipExtractionPath, htmlContentFile);
                                string blobUrlTemp = string.Empty;
                                using (FileStream relativeFileStream = File.OpenRead(htmlContentFile))
                                {
                                    this.contentTypeProvider.TryGetContentType(htmlContentFile, out string contentType);
                                    blobUrlTemp = blobStore.UploadBlob(relativePathFile, contentType, relativeFileStream, containerName, false, dirName + randomDirectoryString + "/", string.Empty, true);
                                }

                                if (Constants.SupportedDefaultHTMLFiles.Contains(relativePathFile.ToLower()))
                                {
                                    blobUrl = blobUrlTemp;
                                }
                            });
                    }
                    else
                    {
                        throw new SangamException(ErrorResource.ErrorNoDefaultHTMLFileFoundInZip, ErrorResourceCode.ErrorNoDefaultHTMLFileFoundInZip, HttpStatusCode.UnsupportedMediaType);
                    }
                }
            }
            finally
            {
                if (!string.IsNullOrEmpty(tempDirectory))
                {
                    // Delete Extracted Files
                    Directory.Delete(tempDirectory, true);
                }
            }

            return new ContentUrls { Url = blobUrl, DownloadUrl = downloadUrl, ThumbnailUrl = string.Empty };
        }

        /// <summary>
        /// Uploads the subtitles.
        /// </summary>
        /// <param name="subtitlesFileStream">The subtitles file stream.</param>
        /// <param name="fileContentType">Type of the file content.</param>
        /// <param name="updatedFileName">Name of the updated file.</param>
        /// <param name="assetName">The asset name identifier.</param>
        /// <returns>Relative Blob url for the subtitles file.</returns>
        public async Task<string> UploadSubtitlesAsync(Stream subtitlesFileStream, string fileContentType, string updatedFileName, string assetName)
        {
            // Use Storage API to upload the subtitle file into the asset container in storage.
            string subtitleFileUrl = await cloudStorageHelper.UploadBlobAsync(updatedFileName, fileContentType, subtitlesFileStream, containerName: assetName);
            return ContentDeliveryHelper.GetRelativeContentUrl(subtitleFileUrl, cloudStorageHelper.Storage.BlobEndpoint);
        }

        /// <summary>
        /// helps in deciding on container by upload type
        /// </summary>
        /// <param name="uploadType">upload type video/image/org data </param>
        /// <param name="fileExtension">File Extension to fine the container name.</param>
        /// <returns>return default Directory Name by upload type and file extension.</returns>
        private static string GetContainerByUploadTypeAndFileExtension(string uploadType, string fileExtension)
        {
            string container = "auxcontent";
            switch (uploadType)
            {
                case SAL.Constants.UploadTypeVideo:
                case SAL.Constants.ScormLessonUploadType:
                    if (Constants.SupportedHTMLLessonPackageExtensions.Contains(fileExtension, StringComparer.OrdinalIgnoreCase) ||
                        ZipExtension.Equals(fileExtension, StringComparison.OrdinalIgnoreCase))
                    {
                        container = "htmllessoncontent";
                    }
                    else
                    {
                        container = "videos";
                    }

                    break;
                case SAL.Constants.UploadTypeImage:
                    container = "images";
                    break;
                case SAL.Constants.CertificateUploadType:
                    container = "certificatetemplates";
                    break;
                case SAL.Constants.CustomProfileFieldUploadType:
                    container = "customprofilefields";
                    break;
            }

            return container;
        }

        /// <summary>
        /// Check if it is a valid HTML zip structure or not.
        /// </summary>
        /// <param name="relativePathFiles">Relative Path of the Files to be checked.</param>
        /// <returns>True if it is a valid, False otherwise.</returns>
        [ExcludeFromCodeCoverage]
        private static bool ValidateHTMLContent(List<string> relativePathFiles)
        {
            return relativePathFiles.Exists(relativePathFile => Constants.SupportedDefaultHTMLFiles.Contains(relativePathFile.ToLower()));
        }

        /// <summary>
        /// To get Default Directory Name by Entity Type.
        /// </summary>
        /// <param name="entityType">type of entity being uploaded to the azure storage/blog</param>
        /// <returns>return default Directory Name by entity type</returns>
        private static string GetDefaultDirNameByEntity(string entityType)
        {
            switch (entityType)
            {
                case SAL.Constants.EntityTypeCourse:
                    return "coursesBlob";
                case SAL.Constants.EntityTypeCollege:
                    return "collegesBlob";
                case SAL.Constants.EntityTypeLearningPath:
                    return "learningPathBlob";
                case SAL.Constants.CustomProfileFieldsOptionsPath:
                    return "options";
            }

            return string.Empty;
        }

        /// <summary>
        /// Checks if the specified video file format is supported.
        /// </summary>
        /// <param name="fileExtension">The file extension.</param>
        /// <returns><c>true</c> if supported, <c>false</c> otherwise.</returns>
        [ExcludeFromCodeCoverage]
        private static bool VideoFileFormatSupported(string fileExtension)
        {
            return SupportedUploadContentVideoFileExtensions.Contains(fileExtension, StringComparer.OrdinalIgnoreCase);
        }

        /// <summary>
        /// Checks if the specified audio file format is supported.
        /// </summary>
        /// <param name="fileExtension">The file extension.</param>
        /// <returns><c>true</c> if supported, <c>false</c> otherwise.</returns>
        [ExcludeFromCodeCoverage]
        private static bool AudioFileFormatSupported(string fileExtension)
        {
            return SupportedUploadContentAudioFileExtensions.Contains(fileExtension, StringComparer.OrdinalIgnoreCase);
        }

        /// <summary>
        /// Extracts the file name from the given url
        /// </summary>
        /// <param name="url">The url</param>
        /// <returns>The file name</returns>
        private static string GetFileNameFromUrl(string url)
        {
            string fileName = string.Empty;
            if (Uri.TryCreate(url, UriKind.Absolute, out Uri uri))
            {
                fileName = Path.GetFileName(uri.LocalPath);
            }

            return fileName;
        }

        /// <summary>
        /// Extracts the file name and add a random hash before the file extension
        /// </summary>
        /// <param name="originalFileName">The original file name</param>
        /// <param name="cipherLength">Cipher length</param>
        /// <returns>The file name with hash appeneded before the extension</returns>
        private static string GetHashedFileName(string originalFileName, int cipherLength)
        {
            int index = originalFileName.LastIndexOf(".");
            string fileNameWithoutExtension = originalFileName.Substring(0, index).Replace(".", string.Empty);
            string extensionWithPeriod = originalFileName[index..];
            return string.Concat(fileNameWithoutExtension, "_", CommonHelper.GenerateRandomString(cipherLength), extensionWithPeriod);
        }

        /// <summary>
        /// Gets the file size from the given path.
        /// </summary>
        /// <param name="filePath">The file path.</param>
        /// <returns>The file size in long.</returns>
        private static long GetFileSize(string filePath)
        {
            if (File.Exists(filePath))
            {
                FileInfo file = new FileInfo(filePath);
                long len = file.Length;
                return len;
            }

            return 0;
        }

        /// <summary>
        /// Validates uploaded office file based on extension and size.
        /// </summary>
        /// <param name="fileExtension">The file extension.</param>
        /// <param name="fileSize">The file size.</param>
        /// <param name="exceptionMessage">The exception message.</param>
        /// <returns>return Error code if validation fails, else -1.</returns>
        private static bool IsInvalidSizeForOfficeFileUpload(string fileExtension, long fileSize, string exceptionMessage)
        {
            if ((SupportedUploadContentOfficeDocPptFileExtensions.Contains(fileExtension, StringComparer.OrdinalIgnoreCase) && fileSize >= MaxSupportedOfficeDocPptFileSize)
                || (SupportedUploadContentOfficeExcelFileExtensions.Contains(fileExtension, StringComparer.OrdinalIgnoreCase) && fileSize >= MaxSupportedOfficeExcelFileSize))
            {
                return true;
            }

            return false;
        }

        /// <summary>
        /// Checks if the lesson and media format is valid.
        /// </summary>
        /// <param name="uploadType">A more wider set of upload types including lesson, $securelesson$ and image</param>
        /// <param name="fileExtension">Extension of the file uploaded</param>
        /// <returns>True or False</returns>
        [ExcludeFromCodeCoverage]
        private static bool IsValidLessonAndMediaFormat(string uploadType, string fileExtension)
        {
            return (uploadType == SAL.Constants.LessonUploadType || uploadType == SAL.Constants.SecureLessonUploadType) &&
               (VideoFileFormatSupported(fileExtension) || AudioFileFormatSupported(fileExtension));
        }

        /// <summary>
        /// Uploads a generic file from it's public url to blob storage
        /// </summary>
        /// <param name="url">The url</param>
        /// <param name="courseId">The course Id for which the file is being uploaded</param>
        /// <param name="uploadType">A more wider set of upload types including lesson, $securelesson$ and image</param>
        /// <param name="entityType">The entity type that this file/content belongs to</param>
        /// <param name="contentSync">Content sync flag</param>
        /// <returns>An array of strings containing url, download url and thumbnail url</returns>
        private async Task<ContentUrls> UploadPublicFileToBlobAsync(string url, string courseId, string uploadType, string entityType, bool contentSync = false)
        {
            string originalFileName = GetFileNameFromUrl(url), randomFileName = Path.GetRandomFileName();

            string fileExtension = Path.GetExtension(originalFileName).ToLower(CultureInfo.InvariantCulture);

            if (ConfigHelper.HubDevice)
            {
                bool isSupportedMediaExtension = SupportedUploadContentVideoFileExtensions.Contains(fileExtension) ||
                                 SupportedUploadContentAudioFileExtensions.Contains(fileExtension);
                if (isSupportedMediaExtension)
                {
                    string outputContainerName = Uri.TryCreate(url, UriKind.Absolute, out Uri uri) ?
                                            uri.AbsolutePath.Split('/').FirstOrDefault(segment => segment.StartsWith(Constants.OfflineMediaFileNamePrefix, StringComparison.OrdinalIgnoreCase)) :
                                            string.Empty;
                    if (!string.IsNullOrEmpty(outputContainerName))
                    {
                        originalFileName = outputContainerName + "-" + originalFileName;
                    }
                    else
                    {
                        Logger.LogDebug($"Output container not available for media lesson. CourseId: {courseId}, Url: {url}");
                    }
                }
            }

            ContentUrls contentUrls = new ContentUrls { Url = string.Empty, DownloadUrl = string.Empty, ThumbnailUrl = string.Empty };
            Logger.LogDebug($"Inside UploadPublicFileToBlob. Params: {url} {courseId} {uploadType} {entityType} {contentSync}");

            if (IsValidDownloadUrl(url))
            {
                string containerName = GetContainerByUploadTypeAndFileExtension(uploadType, fileExtension);
                var blob = cloudStorageHelper.Storage.GetContainerReference(containerName).GetBlockBlobReference(originalFileName);

                try
                {
                    if (ConfigHelper.HubDevice)
                    {
                        await Semaphore.WaitAsync();
                        try
                        {
                            await FileSystem.DownloadFileAsync(url, randomFileName, HomeDirectory);
                        }
                        finally
                        {
                            Semaphore.Release();
                        }
                    }
                    else
                    {
                        await FileSystem.DownloadFileAsync(url, randomFileName, HomeDirectory);
                    }

                    this.contentTypeProvider.TryGetContentType(originalFileName, out string contentType);

                    using (Stream fileStream = FileSystem.GetFileStream(randomFileName, HomeDirectory))
                    {
                        contentUrls = await this.UploadGenericFileToBlobAsync(fileStream, originalFileName, courseId, uploadType, entityType, contentType, contentSync);
                    }
                }
                catch (Exception ex)
                {
                    FileSystem.DeleteFile(randomFileName, HomeDirectory);
                    Logger.LogError(ex, null);

                    if (ConfigHelper.HubDevice)
                    {
                        throw;
                    }
                }

                FileSystem.DeleteFile(randomFileName, HomeDirectory);
            }
            else
            {
                if (contentSync && ConfigHelper.HubDevice && !string.IsNullOrWhiteSpace(url))
                {
                    throw new Exception(string.Format("Download Content url : {0} is not valid", url));
                }
            }

            return contentUrls;
        }

        /// <summary>
        /// Handles the media file upload.
        /// </summary>
        /// <param name="originalFileName">Original name of the file</param>
        /// <param name="contentType">Type of the content</param>
        /// <returns>ContentUrls object containing Url and OriginalMediaBlobUrl</returns>
        private async Task<ContentUrls> HandleMediaFileUploadAsync(string originalFileName, string contentType)
        {
            if (string.IsNullOrWhiteSpace(originalFileName))
            {
                throw new ArgumentException("Original file name cannot be null or empty", nameof(originalFileName));
            }

            var assetId = Guid.NewGuid().ToString();
            var inputAssetContainerName = $"{MediaConstants.InputAssetNamePrefix}-{assetId}";
            var uniqueFileName = CommonHelper.ConvertToValidFileName(originalFileName, cipherLength: 8);

            var inputAssetUrl = await this.cloudStorageHelper.CopyBlobAsync(
                sourceContainerName: ClientContentUploadContainer,
                sourceBlobName: originalFileName,
                destinationContainerName: inputAssetContainerName,
                destinationBlobName: uniqueFileName,
                contentType: contentType);
                
            return new ContentUrls
            {
                Url = $"{AppConstants.AssetIDPrefix}{inputAssetContainerName}",
                DownloadUrl = string.Empty,
                ThumbnailUrl = string.Empty,
                OriginalMediaBlobUrl = inputAssetUrl
            };
        }

        /// <summary>
        /// Uploads a generic file from local disk storage
        /// </summary>
        /// <param name="path">The file path</param>
        /// <param name="courseId">The course Id for which the file is being uploaded</param>
        /// <param name="uploadType">A more wider set of upload types including lesson, $securelesson$ and image</param>
        /// <param name="entityType">The entity type that this file/content belongs to</param>
        /// <returns>An array of strings containing url, download url and thumbnail url</returns>
        private async Task<ContentUrls> UploadLocalFileToBlobAsync(string path, string courseId, string uploadType, string entityType)
        {
            ContentUrls contentUrls = new ContentUrls { Url = string.Empty, DownloadUrl = string.Empty, ThumbnailUrl = string.Empty };
            if (string.IsNullOrWhiteSpace(path))
            {
                return contentUrls;
            }

            string fileName = Path.GetFileName(path), directory = Path.GetDirectoryName(path);
            this.contentTypeProvider.TryGetContentType(fileName, out string contentType);

            using (Stream fileStream = FileSystem.GetFileStream(fileName, directory))
            {
                contentUrls = await this.UploadGenericFileToBlobAsync(fileStream, fileName, courseId, uploadType, entityType, contentType);
            }

            FileSystem.DeleteFile(fileName, directory);

            return contentUrls;
        }

        /// <summary>
        /// Upload SCORM Lesson Content.
        /// </summary>
        /// <param name="fileStream">File Stream.</param>
        /// <param name="originalFileName">Original File Name.</param>
        /// <param name="fileExtension">File Extension.</param>
        /// <param name="containerName">Container Name, where files should be uploaded.</param>
        /// <param name="dirName">Directory Name, where files should reside, inside the container.</param>
        /// <returns>Blob url for html content.</returns>
        private ContentUrls UploadSCORMContent(Stream fileStream, string originalFileName, string fileExtension, string containerName, string dirName)
        {
            string zipPath = string.Empty, tempDirectory = string.Empty, blobUrl = string.Empty;
            List<HierarchicalLessonItem> ScormLessons = null;
            try
            {
                // Removing extension from the file name since we are adding it again in the BlobStore.UploadBlob
                string blobName = Path.GetFileNameWithoutExtension(originalFileName);
                blobUrl = blobStore.UploadBlob(blobName, Constants.ContentTypeTextHTML, fileStream, containerName, false, dirName, fileExtension);
                string randomDirectoryString = CommonHelper.GenerateRandomString();

                // Creating new directory with random name to ensure thread safety when multiple bulk upload calls are made
                tempDirectory = Path.Combine(Constants.TempDirectory, randomDirectoryString);
                if (!Directory.Exists(tempDirectory))
                {
                    Directory.CreateDirectory(tempDirectory);
                }
                else
                {
                    Array.ForEach(new DirectoryInfo(tempDirectory).GetFiles(), file => { file.Delete(); });
                }

                // Saving the zip file
                zipPath = Path.Combine(tempDirectory, originalFileName);
                fileStream.Seek(0, SeekOrigin.Begin);
                using (FileStream zipFileOutputStream = File.Open(zipPath, FileMode.OpenOrCreate, FileAccess.Write))
                {
                    fileStream.CopyTo(zipFileOutputStream);
                    zipFileOutputStream.Flush();
                }

                string zipExtractionPath = Path.Combine(tempDirectory, SAL.Constants.ZipFileExtractionDirectory);

                // Extracting the zip file
                ZipFile.ExtractToDirectory(zipPath, zipExtractionPath);
                string[] filePaths = Directory.GetFiles(zipExtractionPath, "*.*", SearchOption.AllDirectories);
                (List<Models.SCORM.Resource> resources, List<Models.SCORM.Item> scormItems) = scormHelper.ParseSCORMContent(filePaths, zipExtractionPath);

                // Collect the File locations corresponding to the Identifiers for all resouces,
                // so that it can be mapped to actual blob URLs later 
                Dictionary<string, Models.SCORM.Resource> resourcesById = new Dictionary<string, Models.SCORM.Resource>();
                foreach (Models.SCORM.Resource resource in resources)
                {
                    resourcesById[resource.Identifier] = resource;
                }

                // Dictionary to store the mapping from absolute local path to actual blob URL for all scorm resource files
                Dictionary<string, string> localPathToBlobUrlMap = new Dictionary<string, string>();

                Array.ForEach(
                    filePaths,
                    file =>
                    {
                        string relativePathFile = Path.GetRelativePath(zipExtractionPath, file);
                        string blobUrlTemp = string.Empty;
                        using FileStream relativeFileStream = File.OpenRead(file);
                        string contentType = MimeMapping.MimeUtility.GetMimeMapping(file);
                        blobUrlTemp = blobStore.UploadBlob(relativePathFile, contentType, relativeFileStream, containerName, false, dirName + randomDirectoryString + "/", string.Empty, true);

                        // Update the URLs to handle back-slashes. With forward slashes placed in proper position the proper assets
                        // (js, css, images) can be access properly from client side
                        blobUrlTemp = HttpUtility.UrlDecode(blobUrlTemp);
                        blobUrlTemp = string.IsNullOrWhiteSpace(blobUrlTemp) ? blobUrlTemp : blobUrlTemp.Replace("\\", "/");

                        string absoluteLocalPath = Path.GetFullPath(relativePathFile, zipExtractionPath);
                        localPathToBlobUrlMap[absoluteLocalPath] = blobUrlTemp;
                    });

                ScormLessons = scormHelper.GetLessonMetadata(scormItems, zipExtractionPath, resourcesById, localPathToBlobUrlMap);
            }
            finally
            {
                if (!string.IsNullOrEmpty(tempDirectory))
                {
                    // Delete Extracted Files
                    Directory.Delete(tempDirectory, true);
                }
            }

            return new ContentUrls { Url = blobUrl, DownloadUrl = blobUrl, ThumbnailUrl = string.Empty, AdditionalInfo = JsonConvert.SerializeObject(ScormLessons) };
        }
    }
}
