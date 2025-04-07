// ***********************************************************************
// <copyright file="CategoryServiceInternal.cs" company="Microsoft Corporation">
// Copyright (c) Microsoft Corporation. All rights reserved.
// </copyright>
// <summary></summary>
// ***********************************************************************

namespace Microsoft.Learning.Mlx.SAL.Implementations
{
    using System;
    using System.Collections.Concurrent;
    using System.Collections.Generic;
    using System.IO;
    using System.IO.Compression;
    using System.Linq;
    using System.Net;
    using System.Threading.Tasks;
    using Microsoft.Extensions.Logging;
    using Microsoft.Learning.Mlx.Commons;
    using Microsoft.Learning.Mlx.Commons.Enums;
    using Microsoft.Learning.Mlx.Commons.Exception;
    using Microsoft.Learning.Mlx.Commons.Extensions;
    using Microsoft.Learning.Mlx.Commons.Helpers;
    using Microsoft.Learning.Mlx.DAL;
    using Microsoft.Learning.Mlx.DAL.Contracts;
    using Microsoft.Learning.Mlx.DAL.Helpers;
    using Microsoft.Learning.Mlx.Diagnostics;
    using Microsoft.Learning.Mlx.Models;
    using Microsoft.Learning.Mlx.Models.Enums;
    using Microsoft.Learning.Mlx.Models.QueueContract;
    using Microsoft.Learning.Mlx.SAL.Async;
    using Microsoft.Learning.Mlx.SAL.Async.Operations;
    using Microsoft.Learning.Mlx.SAL.Helpers;
    using Microsoft.Learning.Mlx.SAL.Interfaces;
    using Microsoft.Learning.Mlx.SAL.Models.BulkContent;
    using Microsoft.Learning.Mlx.SAL.Models.DataHolder;
    using Microsoft.Learning.Mlx.StAL;

    using Newtonsoft.Json;

    /// <summary>
    /// Class Category Service Internal
    /// </summary>
    public sealed class CategoryServiceInternal : ICategoryServiceInternal
    {
        /// <summary>
        /// Logger.
        /// </summary>
        private readonly ILogger<CategoryServiceInternal> logger;

        /// <summary>
        /// Private instance of the edit course service injected in the constructor
        /// </summary>
        private readonly IEditCourseServiceInternal editCourseServiceInternal;

        /// <summary>
        /// Private instance of the injected DataAccessFactory
        /// </summary>
        private readonly IDataAccessFactory dataAccessFactory;

        /// <summary>
        /// Private instance of the injected CloudStorageHelper
        /// </summary>
        private readonly CloudStorageHelper cloudStorageHelper;

        /// <summary>
        /// Instance of ContentExchangeHelper.
        /// </summary>
        private readonly ContentExchangeHelper contentExchangeHelper;

        /// <summary>
        /// Instance of MaskingHelper
        /// </summary>
        private readonly MaskingHelper maskingHelper;

        /// <summary>
        /// Instance of content import service for mslearn.
        /// </summary>
        private readonly MsLearnContentImportService msLearnContentImportService;

        /// <summary>
        /// Instance of content import service for mslearn.
        /// </summary>
        private readonly MsDigitalContentImportService msDigitalContentImportService;

        /// <summary>
        /// Private instance of the injected AsyncOperationOrchestrator
        /// </summary>
        private readonly AsyncOperationOrchestrator asyncOrchestrator;

        /// <summary>
        /// Private instance of the injected UpdateCategoryOrganizationAsyncProcessor
        /// </summary>
        private readonly UpdateCategoryOrganizationAsyncProcessor updateCategoryOrganizationAsyncProcessor;

        /// <summary>
        /// Initializes a new instance of the <see cref="CategoryServiceInternal" /> class from being created.
        /// </summary>
        /// <param name="logger">Logger.</param>
        /// <param name="editCourseServiceInternal">Instance of IEditCourseServiceInternal injected via Dependency Injection</param>
        /// <param name="dataAccessFactory">Instance of Data Access Factory injected via Dependency Injection</param>
        /// <param name="cloudStorageHelper">Instance of cloud storage helper injected via Dependency Injection</param>
        /// <param name="contentExchangeHelper">Instance of ContentExchangeHelper.</param>
        /// <param name="maskingHelper">The masking helper.</param>
        /// <param name="msDigitalContentImportService">Instance of MsLearnDigitalContentImportService.</param>
        /// <param name="msLearnContentImportService">Instance of MsLearnContentImportService.</param>
        /// <param name="asyncOrchestrator">Async Operation Orchestrator</param>
        /// <param name="updateCategoryOrganizationAsyncProcessor">Instance of UpdateCategoryOrganizationAsyncProcessor.</param>
        public CategoryServiceInternal(
            ILogger<CategoryServiceInternal> logger,
            IEditCourseServiceInternal editCourseServiceInternal,
            IDataAccessFactory dataAccessFactory,
            CloudStorageHelper cloudStorageHelper,
            ContentExchangeHelper contentExchangeHelper,
            MaskingHelper maskingHelper,
            MsLearnContentImportService msLearnContentImportService,
            MsDigitalContentImportService msDigitalContentImportService,
            AsyncOperationOrchestrator asyncOrchestrator,
            UpdateCategoryOrganizationAsyncProcessor updateCategoryOrganizationAsyncProcessor)
        {
            // this.contentKnowledgeBase = contentKnowledgeBase;
            this.logger = logger;
            this.editCourseServiceInternal = editCourseServiceInternal;
            this.dataAccessFactory = dataAccessFactory;
            this.cloudStorageHelper = cloudStorageHelper;
            this.contentExchangeHelper = contentExchangeHelper;
            this.maskingHelper = maskingHelper;

            // [TODO] We just have two kind of content providers in import, as it grows can be moved to factory class so we dont need to
            // inject multiple claases in service class which want to use different kind of import services.
            this.msDigitalContentImportService = msDigitalContentImportService;
            this.msLearnContentImportService = msLearnContentImportService;

            this.asyncOrchestrator = asyncOrchestrator;
            this.updateCategoryOrganizationAsyncProcessor = updateCategoryOrganizationAsyncProcessor;
        }

        /// <summary>
        /// Add a new Category.
        /// Category data is not localized
        /// </summary>
        /// <param name="currentUser">The current user.</param>
        /// <param name="categoryMetadata">Category Data</param>
        /// <returns>The new category id</returns>
        public int AddCategory(MlxUser currentUser, CategoryMetadata categoryMetadata)
        {
            IOrganization orgDbAccessor = this.dataAccessFactory.GetOrganizationInstance();
            string defaultLanguageCode = orgDbAccessor.GetDefaultLanguageCode(Constants.DefaultOrganizationId);

            string localizedNames = null;
            if (!string.IsNullOrWhiteSpace(categoryMetadata.CategoryName))
            {
                LocalizedData localizedName = new LocalizedData { LanguageCode = defaultLanguageCode, Value = categoryMetadata.CategoryName };
                List<LocalizedData> localizedNamesList = new List<LocalizedData>();
                localizedNamesList.Add(localizedName);
                localizedNames = JsonConvert.SerializeObject(localizedNamesList);
            }

            CategoryLocalizedMetadata categoryLocalizedMetadata = new CategoryLocalizedMetadata
            {
                CategoryName = categoryMetadata.CategoryName,
                LocalizedCategoryNames = localizedNames,
                DefaultLanguageCode = defaultLanguageCode,
                LogoUrl = categoryMetadata.LogoUrl,
                OrganizationId = categoryMetadata.OrganizationId,
                Uuid = categoryMetadata.Uuid
            };

            return this.dataAccessFactory.GetCategoryInstance().AddCategory(currentUser, categoryLocalizedMetadata);
        }

        /// <summary>
        /// Add a new Category.
        /// Category data is localized
        /// </summary>
        /// <param name="currentUser">The current user.</param>
        /// <param name="categoryLocalizedUIMetadata">Category Data</param>
        /// <returns>The new category id</returns>
        public int AddCategoryV2(MlxUser currentUser, CategoryLocalizedUIMetadata categoryLocalizedUIMetadata)
        {
            string categoryName = null;
            if (categoryLocalizedUIMetadata.CategoryNames?.Any() == true && categoryLocalizedUIMetadata.CategoryNames.Exists((item) => string.Equals(item.LanguageCode, categoryLocalizedUIMetadata.DefaultLanguageCode)))
            {
                categoryName = categoryLocalizedUIMetadata.CategoryNames.Find((item) => string.Equals(item.LanguageCode, categoryLocalizedUIMetadata.DefaultLanguageCode)).Value;
            }

            CategoryLocalizedMetadata categoryLocalizedMetadata = new CategoryLocalizedMetadata
            {
                CategoryName = categoryName,
                LocalizedCategoryNames = JsonConvert.SerializeObject(categoryLocalizedUIMetadata.CategoryNames),
                DefaultLanguageCode = categoryLocalizedUIMetadata.DefaultLanguageCode,
                LogoUrl = categoryLocalizedUIMetadata.LogoUrl,
                OrganizationId = categoryLocalizedUIMetadata.OrganizationId,
                Uuid = categoryLocalizedUIMetadata.Uuid
            };

            return this.dataAccessFactory.GetCategoryInstance().AddCategory(currentUser, categoryLocalizedMetadata);
        }

        /// <summary>
        /// Updates an existing category
        /// Category data is not localized
        /// </summary>
        /// <param name="categoryId">Category Id for the update</param>
        /// <param name="userId">The user Id.</param>
        /// <param name="categoryMetadata">Category Data</param>
        public void UpdateCategory(int categoryId, int userId, CategoryMetadata categoryMetadata)
        {
            IOrganization orgDbAccessor = this.dataAccessFactory.GetOrganizationInstance();
            string defaultLanguageCode = orgDbAccessor.GetDefaultLanguageCode(Constants.DefaultOrganizationId);

            string localizedNames = null;
            if (!string.IsNullOrWhiteSpace(categoryMetadata.CategoryName))
            {
                LocalizedData localizedName = new LocalizedData { LanguageCode = defaultLanguageCode, Value = categoryMetadata.CategoryName };
                List<LocalizedData> localizedNamesList = new List<LocalizedData>();
                localizedNamesList.Add(localizedName);
                localizedNames = JsonConvert.SerializeObject(localizedNamesList);
            }

            CategoryLocalizedMetadata categoryLocalizedMetadata = new CategoryLocalizedMetadata
            {
                CategoryName = categoryMetadata.CategoryName,
                LocalizedCategoryNames = localizedNames,
                DefaultLanguageCode = defaultLanguageCode,
                LogoUrl = categoryMetadata.LogoUrl,
                OrganizationId = categoryMetadata.OrganizationId,
                Uuid = ContentDeliveryHelper.GetRelativeContentUrl(categoryMetadata.LogoUrl)
            };

            this.dataAccessFactory.GetCategoryInstance().UpdateCategory(categoryId, userId, categoryLocalizedMetadata);

            // Trigger indexer to update corresponding documents in the search index
            // contentKnowledgeBase.SyncSearchIndexFromSqlDbAsync();
        }

        /// <summary>
        /// Updates an existing category
        /// Cattegory data is localized
        /// </summary>
        /// <param name="categoryId">Category Id for the update</param>
        /// <param name="userId">The user Id.</param>
        /// <param name="categoryLocalizedUIMetadata">Category Data</param>
        public void UpdateCategoryV2(int categoryId, int userId, CategoryLocalizedUIMetadata categoryLocalizedUIMetadata)
        {
            string categoryName = null;
            if (categoryLocalizedUIMetadata.CategoryNames?.Any() == true && categoryLocalizedUIMetadata.CategoryNames.Exists((item) => string.Equals(item.LanguageCode, categoryLocalizedUIMetadata.DefaultLanguageCode)))
            {
                categoryName = categoryLocalizedUIMetadata.CategoryNames.Find((item) => string.Equals(item.LanguageCode, categoryLocalizedUIMetadata.DefaultLanguageCode)).Value;
            }

            CategoryLocalizedMetadata categoryLocalizedMetadata = new CategoryLocalizedMetadata
            {
                CategoryName = categoryName,
                LocalizedCategoryNames = JsonConvert.SerializeObject(categoryLocalizedUIMetadata.CategoryNames),
                DefaultLanguageCode = categoryLocalizedUIMetadata.DefaultLanguageCode,
                LogoUrl = ContentDeliveryHelper.GetRelativeContentUrl(categoryLocalizedUIMetadata.LogoUrl),
                OrganizationId = categoryLocalizedUIMetadata.OrganizationId,
                Uuid = categoryLocalizedUIMetadata.Uuid
            };

            this.dataAccessFactory.GetCategoryInstance().UpdateCategory(categoryId, userId, categoryLocalizedMetadata);

            // Trigger indexer to update corresponding documents in the search index
            // contentKnowledgeBase.SyncSearchIndexFromSqlDbAsync();
        }

        /// <summary>
        /// Deletes the category for the specified category Id
        /// </summary>
        /// <param name="categoryId">Category Id</param>
        /// <param name="userId">The user Id.</param>
        public void DeleteCategory(int categoryId, int userId)
        {
            // Get array of course item ids for lessons present in the course
            // List<int> lessonsInCategory = this.dataAccessFactory.GetLessonInstance().GetPublishedLessonsInCategory(categoryId);
            // Remove documents or lessons of this course from the search index
            // contentKnowledgeBase.DeleteDocumentsFromCKBIndexAsync(lessonsInCategory.Select(x => x.ToString()));
            this.dataAccessFactory.GetCategoryInstance().DeleteCategory(categoryId, userId);
        }

        /// <summary>
        /// Adds category admins.
        /// </summary>
        /// <param name="categoryId">The category identifier.</param>
        /// <param name="adminsToAdd">The admins to add.</param>
        /// <param name="userId">The user identifier.</param>
        public void AddCategoryAdmins(int categoryId, List<string> adminsToAdd, int userId)
        {
            var offerAdmin = this.dataAccessFactory.GetOfferAdminInstance();
            foreach (string adminContact in adminsToAdd)
            {
                offerAdmin.AddCategoryAdmin(adminContact, categoryId, userId);
            }
        }

        /// <summary>
        /// Removes category admins.
        /// </summary>
        /// <param name="categoryId">The category identifier.</param>
        /// <param name="adminsToRemove">The admins to remove.</param>
        /// <param name="userId">The user identifier.</param>
        public void RemoveCategoryAdmins(int categoryId, List<string> adminsToRemove, int userId)
        {
            var offerAdmin = this.dataAccessFactory.GetOfferAdminInstance();
            foreach (string adminContact in adminsToRemove)
            {
                offerAdmin.RemoveCategoryAdmin(adminContact, categoryId, userId);
            }
        }

        /// <inheritdoc/>
        public void RemoveCategoryAdmin(int categoryId, int adminUserId, int userId)
        {
            IUser userDAO = dataAccessFactory.GetUserInstance();
            ContactsDataHolder contactsDataHolder = new ContactsDataHolder
            {
                Contacts = new List<string>
                {
                    userDAO.Get(adminUserId).EmailAddress
                }
            };

            this.RemoveCategoryAdmins(categoryId, contactsDataHolder.Contacts, userId);
        }

        /// <summary>
        /// Adds a new course in the specified category
        /// </summary>
        /// <param name="categoryId">The category id</param>
        /// <param name="userId">The user Id.</param>
        /// <param name="courseMetadata">The course data</param>
        /// <returns>The course Id</returns>
        public int AddCourse(int categoryId, int userId, CourseMetadata courseMetadata)
        {
            logger.LogDebug($"Inside AddCourse. Params: {categoryId} {userId} {LoggerHelper.ScrubLog(courseMetadata.ToJsonString())}");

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

            return courseDao.AddCourse(categoryId, userId, courseMetadata);
        }

        /// <summary>
        /// Bulk add courses in a category
        /// </summary>
        /// <param name="categoryId">The category id</param>
        /// <param name="userId">The user Id.</param>
        /// <param name="fileNames">File names (Zip/JSON) for bulk upload content.</param>
        public async Task AddCoursesAsync(int categoryId, int userId, List<string> fileNames)
        {
            foreach (string fileName in fileNames)
            {
                CategoryBulk categoryBulk = new CategoryBulk(), categoryBulkOverride = new CategoryBulk();
                string localFilePath = this.cloudStorageHelper.DownloadFileFromContainerToLocalDir(Constants.ClientContentUploadContainer, fileName, Constants.TempDirectory);
                await this.cloudStorageHelper.DeleteBlobAsync(fileName, Constants.ClientContentUploadContainer, Constants.ClientContentUploadContainer);

                string currentDirectory = string.Empty;

                // Currently supported content sources, can be extended further
                if (Path.GetExtension(localFilePath).Equals(Constants.JsonFileExtension))
                {
                    categoryBulk.ContentSource = SourceType.Json;

                    try
                    {
                        string coursesData = string.Empty;

                        using (StreamReader streamReader = new StreamReader(localFilePath))
                        {
                            coursesData = await streamReader.ReadToEndAsync();
                        }

                        categoryBulk.Courses.AddRange(JsonConvert.DeserializeObject<CategoryBulk>(coursesData).Courses);

                        // Deleting the file
                        File.Delete(localFilePath);
                    }
                    catch (JsonSerializationException ex)
                    {
                        throw new HttpException(
                            httpStatus: HttpStatusCode.BadRequest,
                            code: ErrorCode.InvalidRequest.ToString(),
                            message: string.Format(ErrorResource.ErrorInvalidParameterValue, ex.Message),
                            innerException: ex);
                    }

                    this.contentExchangeHelper.BulkValidateCourseUrls(categoryBulk.Courses);
                }
                else if (Path.GetExtension(localFilePath).Equals(Constants.ZipExtension))
                {
                    categoryBulk.ContentSource = SourceType.Zip;

                    // Creating new directory with random name to ensure thread safety when multiple bulk upload calls are made
                    currentDirectory = Path.Combine(Constants.TempDirectory, CommonHelper.GenerateRandomString());

                    if (!Directory.Exists(currentDirectory))
                    {
                        Directory.CreateDirectory(currentDirectory);
                    }

                    // Extracting the zip file
                    ZipFile.ExtractToDirectory(localFilePath, currentDirectory);

                    // Deleting the downloaded file.
                    File.Delete(localFilePath);

                    string overrideJsonPath = Path.Combine(currentDirectory, "content-metadata.json");

                    try
                    {
                        if (File.Exists(overrideJsonPath))
                        {
                            categoryBulkOverride = JsonConvert.DeserializeObject<CategoryBulk>(File.ReadAllText(overrideJsonPath));

                            //// Populate lesson type & file extension from file type if not set
                            foreach (CourseBulk course in categoryBulkOverride.Courses)
                            {
                                foreach (LessonBulk lesson in course.Lessons)
                                {
                                    if (lesson.LessonType == LessonType.Unknown && !string.IsNullOrWhiteSpace(lesson.FileType))
                                    {
                                        lesson.FileExtension = string.Concat(".", lesson.FileType.ToLower());
                                        if (Constants.ExtensionToLessonTypeMap.ContainsKey(lesson.FileExtension))
                                        {
                                            lesson.LessonType = Constants.ExtensionToLessonTypeMap[lesson.FileExtension];
                                        }
                                    }
                                }
                            }
                        }

                        categoryBulk.Courses.AddRange(this.contentExchangeHelper.BulkValidateCourseDirectories(currentDirectory, categoryBulkOverride));
                    }
                    catch (Exception)
                    {
                        Directory.Delete(currentDirectory, true);
                        throw;
                    }
                }
                else
                {
                    throw new HttpException(
                        httpStatus: HttpStatusCode.UnsupportedMediaType,
                        code: ErrorCode.UnsupportedFileType.ToString(),
                        message: ErrorResource.ErrorInvalidBulkUploadFileType);
                }

                _ = Task.Run(async () =>
                    {
                        try
                        {
                            await this.AddUpdateCoursesAsync(categoryId, userId, categoryBulk);
                        }
                        finally
                        {
                            if (!string.IsNullOrWhiteSpace(currentDirectory))
                            {
                                Directory.Delete(currentDirectory, true);
                            }
                        }
                    });
            }
        }

        /// <summary>
        /// Bulk add courses in a category
        /// </summary>
        /// <param name="categoryId">The category Id.</param>
        /// <param name="userId">The user Id.</param>
        /// <param name="importContent">Import content.</param>
        /// <param name="requestBaseUrl">The request base URL</param>
        public async Task AddCoursesAsync(int categoryId, int userId, ImportContent importContent, string requestBaseUrl)
        {
            switch (importContent.ImportType)
            {
                case ImportContentType.MsDigitalContent:
                    await this.msDigitalContentImportService.ImportContentAsync(importContent.ContentBody, categoryId, userId, requestBaseUrl);
                    break;

                case ImportContentType.MsLearn:
                    await this.msLearnContentImportService.ImportContentAsync(importContent.ContentBody, categoryId, userId, requestBaseUrl);
                    break;

                case ImportContentType.UploadCoursesByFile:
                    // [TODO] need to add cotent import using file upload in the content import service flow.
                    throw new InvalidOperationException();
            }
        }

        /// <summary>
        /// Adds or Updates the entire list of courses including all of their content. For Update, Course UUID is required.
        /// </summary>
        /// <param name="categoryId">The category id</param>
        /// <param name="userId">The user id</param>
        /// <param name="categoryBulk">The root object</param>
        /// <param name="contentSync">Content sync flag</param>
        public async Task AddUpdateCoursesAsync(int categoryId, int userId, CategoryBulk categoryBulk, bool contentSync = false)
        {
            // For parallely collecting exceptions in all threads
            ConcurrentQueue<Exception> exceptions = new ConcurrentQueue<Exception>();

            await categoryBulk.Courses.ForEachAsync(Constants.BulkUploadMaxDegreeOfParallelism, async courseBulk =>
            {
                try
                {
                    logger.LogInformation($"Inside AddUpdateCoursesAsync... CourseUUID: {courseBulk.Uuid} CourseName: {courseBulk.CourseName}");
                    ICourse courseDao = this.dataAccessFactory.GetCourseInstance();

                    // Parallely creating all courses inside this category, and adding relevant lessons into it
                    courseBulk.ImgUrl = (await this.contentExchangeHelper.UploadGenericFileToBlobAsync(courseBulk.ImgUrl, string.Empty, "image", "Course", categoryBulk.ContentSource, contentSync)).Url;
                    courseBulk.ContentSource = categoryBulk.ContentSource;

                    CourseDTO course = courseBulk.Uuid != null ? await this.dataAccessFactory.GetCourseInstance().GetCourseByUUIDAsync(courseBulk.Uuid) : default;
                    int courseId;

                    // Adding new course, if already present then performing update.
                    if (course == default(CourseDTO))
                    {
                        if (ConfigHelper.HubDevice)
                        {
                            // If course is child course
                            if (courseBulk.ParentCourseUUId != null)
                            {
                                logger.LogInformation($"Course is a child course... CourseUUID: {courseBulk.Uuid} ");

                                CourseDTO parentcourseData = await courseDao.GetCourseByUUIDAsync(courseBulk.ParentCourseUUId);
                                if (parentcourseData != null)
                                {
                                    logger.LogInformation($"Parent course (UUID - {parentcourseData.Uuid}) found for course (UUID - {courseBulk.Uuid})...");
                                    courseBulk.ParentCourseId = parentcourseData.CourseID;
                                }
                                else
                                {
                                    throw new HttpException(
                                        httpStatus: HttpStatusCode.NotFound,
                                        code: ErrorCode.InvalidRequest.ToString(),
                                        message: "Parent Course is not yet synced");
                                }
                            }
                        }
                       
                        courseId = this.AddCourse(categoryId, userId, courseBulk);
                    }
                    else
                    {
                        if (courseBulk.ParentCourseUUId != null)
                        {
                            CourseDTO parentcourseData = await courseDao.GetCourseByUUIDAsync(courseBulk.ParentCourseUUId);
                            if (parentcourseData != null)
                            {
                                courseBulk.ParentCourseId = parentcourseData.CourseID;
                            }
                        }
                        else
                        {
                            courseId = course.CourseID;
                            courseBulk.ParentCourseId = courseId;
                        }

                        courseId = course.CourseID;
                        await editCourseServiceInternal.UploadCourseMetadataAsync(course.CourseID, courseBulk, userId);
                    }

                    // Creating shallow copy of courseBulk beforehand, as following methods modifies lessons and KCs fields during error handling
                    await this.editCourseServiceInternal.AddUpdateLessonsAsync(courseId, userId, courseBulk.ShallowCopy(), contentSync: contentSync);
                    await this.editCourseServiceInternal.AddUpdateKCsAsync(courseId, userId, courseBulk.ShallowCopy());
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
        /// Get the category administrators.
        /// </summary>
        /// <param name="userId">The user identifier.</param>
        /// <param name="roleBitmask">Role bitmask.</param>
        /// <param name="offerId">The offer identifier.</param>
        /// <param name="organizationId">The organization identifier.</param>
        /// <returns>category admin details</returns>
        public CategoryOfferEntity GetCategoryAdmins(int userId, long roleBitmask, int offerId, int organizationId)
        {
            CategoryOfferEntity categoryOfferEntity = this.dataAccessFactory.GetCategoryInstance().GetCategoryAdmins(userId, roleBitmask, offerId, organizationId);
            if (ConfigHelper.IsProfileFieldsMaskEnabled)
            {
                categoryOfferEntity.AdminModel.Admins = categoryOfferEntity.AdminModel.Admins.ToList();
                maskingHelper.Mask(categoryOfferEntity.AdminModel.Admins, typeof(Mlx.Models.Admin));
            }

            return categoryOfferEntity;
        }

        /// <inheritdoc/>
        public async Task<CategoryMetadata> GetAsync(int categoryId)
        {
            return await this.dataAccessFactory.GetCategoryInstance().GetAsync(categoryId);
        }

        /// <inheritdoc/>
        public async Task<CategoryMetadata> UpdateCategoryOrganizationAsync(
            int categoryId,
            int fromOrg,
            int toOrgId,
            int apiCaller,
            bool isAsync)
        {
            //// Update category org.
            //// 1. Move all the courses in the selected category to the new organization.
            //// 2. Remove courses assigned to the users in current organization.
            //// 3. Remove category and its courses from learning paths in current org.
            //// 4. Remove category and courses assigned to groups in current organization.
            //// 5. Update category organization.

            // 1. Move all the courses in the selected category to the new organization.
            //      Fetch all the courses in current category.
            //      Update their organization.

            // This 'courseIds' returned list of course ids contains child courses as well.
            var categoryDao = this.dataAccessFactory.GetCategoryInstance();
            List<int> courseIds = (await categoryDao.GetCategoryCoursesAsync(categoryId))
                .Select(c => c.CourseIdKey).ToList();

            ICourse courseDAO = dataAccessFactory.GetCourseInstance();
            await courseDAO.UpdateCoursesOrganizationAsync(courseIds, toOrgId);

            // If content is being moved to default org and global content is switched on.
            // Do not break any relationships. Update the category organization and return.
            if (toOrgId == Constants.DefaultOrganizationId && ConfigHelper.IsGlobalContentEnabled)
            {
                return await categoryDao.UpdateOrganizationAsync(categoryId, toOrgId, apiCaller);
            }
            else
            {
                // 2. Remove courses assigned to the users in current organization
                //      Else remove all entries in 'CourseUser' table of the courses present in the selected category.
                // 3. Remove category and its courses from learning paths in current organization.
                //      Remove all entries in 'LearningPathCourseMap' table of the courses present in current category.
                //      TODO: check if LP progress needs to be recalculated.
                // 4. Remove category and courses assigned to groups.
                //      Remove all entries in 'CourseGroup' table of the courses present in current category.
                var updateCategoryOrganization = new UpdateCategoryOrganization 
                { 
                    CategoryId = categoryId,
                    ToOrgId = toOrgId,
                    FromOrgId = fromOrg,
                    ByUserId = apiCaller
                };
                await asyncOrchestrator.ProcessAsync(
                    updateCategoryOrganizationAsyncProcessor,
                    updateCategoryOrganization,
                    AsyncTaskActionType.UpdateCategoryOrganization,
                    !isAsync);
            }

            return await categoryDao.UpdateOrganizationAsync(categoryId, toOrgId, apiCaller);
        }
    }
}
