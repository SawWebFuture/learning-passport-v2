// ***********************************************************************
// <copyright file="MsDigitalContentImportService.cs" company="Microsoft Corporation">
// Copyright (c) Microsoft Corporation. All rights reserved.
// </copyright>
// <summary></summary>
// ***********************************************************************

namespace Microsoft.Learning.Mlx.SAL.Implementations
{
    using System;
    using System.Collections.Concurrent;
    using System.IO;
    using System.IO.Compression;
    using System.Net;
    using System.Threading.Tasks;
    using Microsoft.Learning.Mlx.Commons;
    using Microsoft.Learning.Mlx.Commons.Enums;
    using Microsoft.Learning.Mlx.Commons.Exception;
    using Microsoft.Learning.Mlx.Commons.Extensions;
    using Microsoft.Learning.Mlx.DAL;
    using Microsoft.Learning.Mlx.DAL.Helpers;
    using Microsoft.Learning.Mlx.Models;
    using Microsoft.Learning.Mlx.Models.Enums;
    using Microsoft.Learning.Mlx.SAL.Helpers;
    using Microsoft.Learning.Mlx.SAL.Interfaces;
    using Microsoft.Learning.Mlx.SAL.Models.BulkContent;
    using Newtonsoft.Json;

    /// <summary>
    /// Class MsDigitalContentImportService
    /// </summary>
    /// <see cref="IContentImportService" />
    public class MsDigitalContentImportService : IContentImportService
    {
        /// <summary>
        /// Instance of WebClient.
        /// </summary>
        private static WebClient webClient;

        /// <summary>
        /// Private instance of the edit course service injected in the constructor
        /// </summary>
        private readonly IEditCourseServiceInternal editCourseServiceInternal;

        /// <summary>
        /// Private instance of the injected DataAccessFactory
        /// </summary>
        private readonly IDataAccessFactory dataAccessFactory;

        /// <summary>
        /// Instance of ContentExchangeHelper.
        /// </summary>
        private readonly ContentExchangeHelper contentExchangeHelper;

        /// <summary>
        /// Initializes a new instance of the <see cref="MsDigitalContentImportService" /> class from being created.
        /// </summary>
        /// <param name="editCourseServiceInternal">Instace of the EditCourseServiceInternal</param>
        /// <param name="contentExchangeHelper">Instance of ContentExchangeHelper.</param>
        /// <param name="dataAccessFactory">Instance of Data Access Factory injected via Dependency Injection</param>
        public MsDigitalContentImportService(ContentExchangeHelper contentExchangeHelper, IEditCourseServiceInternal editCourseServiceInternal, IDataAccessFactory dataAccessFactory)
        {
            ServicePointManager.CheckCertificateRevocationList = true;
            webClient = new WebClient();
            ServicePointManager.CheckCertificateRevocationList = true;
            this.contentExchangeHelper = contentExchangeHelper;
            this.editCourseServiceInternal = editCourseServiceInternal;
            this.dataAccessFactory = dataAccessFactory;
        }

        /// <inheritdoc/>
        public Task ImportContentAsync(string content, int categoryId, int userId, string requestBaseUrl)
        {
            MsDigitalContent msDigitalContent = JsonConvert.DeserializeObject<MsDigitalContent>(content);
            CategoryBulk categoryBulk = new CategoryBulk(), categoryBulkOverride = new CategoryBulk();
            categoryBulk.ContentSource = SourceType.Zip;

            // Creating new directory with random name to ensure thread safety when multiple bulk upload calls are made
            string currentDirectory = Path.Combine(Constants.TempDirectory, CommonHelper.GenerateRandomString());

            if (!Directory.Exists(currentDirectory))
            {
                Directory.CreateDirectory(currentDirectory);
            }

            string localFilePath = Path.Combine(Constants.TempDirectory, CommonHelper.GenerateRandomString());
            string digitalContentZipURL = msDigitalContent.DitalContentZipURL;
            if (Uri.IsWellFormedUriString(digitalContentZipURL, UriKind.Absolute))
            {
                webClient.DownloadFile(new Uri(digitalContentZipURL), localFilePath);
            }
            
            // Extracting the zip file
            ZipFile.ExtractToDirectory(localFilePath, currentDirectory);

            // Deleting the zip file
            File.Delete(localFilePath);

            string overrideJsonPath = Path.Combine(currentDirectory, "content-metadata.json");

            try
            {
                if (File.Exists(overrideJsonPath))
                {
                    categoryBulkOverride = JsonConvert.DeserializeObject<CategoryBulk>(File.ReadAllText(overrideJsonPath));
                }

                categoryBulk.Courses.AddRange(this.contentExchangeHelper.BulkValidateCourseDirectories(currentDirectory, categoryBulkOverride));
            }
            catch (Exception)
            {
                Directory.Delete(currentDirectory, true);
                throw;
            }

            _ = Task.Run(async () => await this.BootstrapCoursesAsync(categoryId, userId, categoryBulk));
            return Task.CompletedTask;
        }

        /// <summary>
        /// Bootstraps the entire list of courses including all of their content
        /// </summary>
        /// <param name="categoryId">The category id</param>
        /// <param name="userId">The user id</param>
        /// <param name="categoryBulk">The root object</param>
        private async Task BootstrapCoursesAsync(int categoryId, int userId, CategoryBulk categoryBulk)
        {
            // For parallely collecting exceptions in all threads
            ConcurrentQueue<Exception> exceptions = new ConcurrentQueue<Exception>();

            await categoryBulk.Courses.ForEachAsync(Commons.Constants.BulkUploadMaxDegreeOfParallelism, async courseBulk =>
            {
                try
                {
                    // Parallely creating all courses inside this category, and adding relevant lessons into it
                    courseBulk.ImgUrl = (await this.contentExchangeHelper.UploadGenericFileToBlobAsync(courseBulk.ImgUrl, string.Empty, "image", "Course", categoryBulk.ContentSource)).Url;
                    courseBulk.ContentSource = categoryBulk.ContentSource;
                    int courseId = this.AddCourse(categoryId, userId, courseBulk);
                    await this.editCourseServiceInternal.AddUpdateLessonsAsync(courseId, userId, courseBulk);
                    await this.editCourseServiceInternal.AddUpdateKCsAsync(courseId, userId, courseBulk);
                }
                catch (Exception ex)
                {
                    exceptions.Enqueue(ex);
                }
            });

            if (exceptions.Count > 0)
            {
                // Throwing corresponding aggregate exception if any
                throw new AggregateException(exceptions);
            }
        }

        /// <summary>
        /// Adds a new course in the specified category
        /// </summary>
        /// <param name="categoryId">The category id</param>
        /// <param name="userId">The user Id.</param>
        /// <param name="courseMetadata">The course data</param>
        /// <returns>The course Id</returns>
        private int AddCourse(int categoryId, int userId, CourseMetadata courseMetadata)
        {
            Enum.TryParse(courseMetadata.ContentLanguage.Replace("-", "_").ToUpper(), out ContentLanguage contentLanguage);
            if (contentLanguage == 0)
            {
                throw new HttpException(
                    httpStatus: HttpStatusCode.BadRequest,
                    code: ErrorCode.InvalidRequest.ToString(),
                    message: string.Format(ErrorResource.ErrorInvalidParameterValue, nameof(contentLanguage)));
            }

            ICourse courseDao = this.dataAccessFactory.GetCourseInstance();
            int parentCourseId = courseMetadata.ParentCourseId;

            // in case of adding a child course, parent course id should be present.
            if (parentCourseId != 0)
            {
                CourseDTO parentCourse = courseDao.Get(courseMetadata.ParentCourseId);

                // Parent course id must be valid.
                if (parentCourse == null || parentCourse.CourseRegistrationFlow == (int)CourseRegistrationFlow.OpenToAll)
                {
                    throw new HttpException(
                        httpStatus: HttpStatusCode.BadRequest,
                        code: ErrorCode.InvalidRequest.ToString(),
                        message: string.Format(ErrorResource.ErrorInvalidParameterValue, nameof(courseMetadata.ParentCourseId)));
                }

                // There should be no parent course to the parent course, parent course id of the parent course should be -1.
                if (parentCourseId == parentCourse.ParentCourseId)
                {
                    // [TODO] move to common method
                    // Copy non editable data from the parent course.
                    courseMetadata.LearningFlowType = (LearningFlowType)parentCourse.LearningFlowType;
                    courseMetadata.RegCode = parentCourse.RegCode;
                    courseMetadata.CourseRegistrationFlow = (CourseRegistrationFlow)parentCourse.CourseRegistrationFlow;
                    courseMetadata.OrganizationId = parentCourse.OrgId;
                    courseMetadata.FeedbackFormUrl = parentCourse.FeedbackFormURL;
                }
                else
                {
                    throw new HttpException(
                        httpStatus: HttpStatusCode.BadRequest,
                        code: ErrorCode.InvalidRequest.ToString(),
                        message: string.Format(ErrorResource.ErrorInvalidParameterValue, nameof(parentCourseId)));
                }
            }

            // Add import content type to the course meta data for the content type Microsoft digital content
            courseMetadata.ImportContentType = ImportContentType.MsDigitalContent;

            return courseDao.AddCourse(categoryId, userId, courseMetadata);
        }
    }
}