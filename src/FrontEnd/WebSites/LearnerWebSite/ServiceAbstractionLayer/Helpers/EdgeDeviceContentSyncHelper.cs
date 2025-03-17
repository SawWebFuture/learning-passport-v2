// <copyright file="EdgeDeviceContentSyncHelper.cs" company="Microsoft Corporation">
// Copyright (c) Microsoft Corporation. All rights reserved.
// </copyright>

namespace Microsoft.Learning.Mlx.SAL.Helpers
{
    using System;
    using System.Collections.Concurrent;
    using System.Collections.Generic;
    using System.Diagnostics.CodeAnalysis;
    using System.IO;
    using System.Linq;
    using System.Threading.Tasks;
    using Microsoft.Azure.Storage.Blob;
    using Microsoft.Extensions.Logging;
    using Microsoft.Learning.Mlx.Commons;
    using Microsoft.Learning.Mlx.Commons.Extensions;
    using Microsoft.Learning.Mlx.DAL;
    using Microsoft.Learning.Mlx.DataAccess.Entities;
    using Microsoft.Learning.Mlx.Diagnostics;
    using Microsoft.Learning.Mlx.Models;
    using Microsoft.Learning.Mlx.Models.Offline;
    using Microsoft.Learning.Mlx.SAL.Interfaces;
    using Microsoft.Learning.Mlx.SAL.Models;
    using Microsoft.Learning.Mlx.SAL.Models.BulkContent;
    using Newtonsoft.Json;
    using static Microsoft.Learning.Mlx.Diagnostics.LoggingConstants;

    /// <summary>
    /// All content synchronization related operations for Edge device
    /// </summary>
    public class EdgeDeviceContentSyncHelper
    {
        /// <summary>
        /// Instance of logger object
        /// </summary>
        private readonly ILogger<EdgeDeviceContentSyncHelper> logger;

        /// <summary>
        /// Instance of ICategoryServiceInternal
        /// </summary>
        private readonly ICategoryServiceInternal categoryService;

        /// <summary>
        /// Instance of IEditCourseServiceInternal
        /// </summary>
        private readonly IEditCourseServiceInternal editCourseService;

        /// <summary>
        /// Instance of ContentExchangeHelper.
        /// </summary>
        private readonly ContentExchangeHelper contentExchangeHelper;

        /// <summary>
        /// Instance of dataAccessFactory to  access data accessors
        /// </summary>
        private readonly IDataAccessFactory dataAccessFactory;

        #region Constructor

        /// <summary>
        /// Initializes a new instance of the <see cref="EdgeDeviceContentSyncHelper"/> class.
        /// </summary>
        /// <param name="logger"> Instance if ILogger</param>
        /// <param name="categoryService">Instance of ICategoryServiceInternal</param>
        /// <param name="contentExchangeHelper">Instance of ContentExchangeHelper.</param>
        /// <param name="dataAccessFactory">Instance of IDataAccessFactory</param>
        /// <param name="editCourseService">Instance of IEditCourseServiceInternal</param>
        public EdgeDeviceContentSyncHelper(
            ILogger<EdgeDeviceContentSyncHelper> logger,
            ICategoryServiceInternal categoryService,
            ContentExchangeHelper contentExchangeHelper,
            IDataAccessFactory dataAccessFactory,
            IEditCourseServiceInternal editCourseService)
        {
            this.logger = logger;
            this.categoryService = categoryService;
            this.contentExchangeHelper = contentExchangeHelper;
            this.dataAccessFactory = dataAccessFactory;
            this.editCourseService = editCourseService;
        }
        #endregion

        #region Public Methods

        /// <summary>
        /// Synchronizes the Edge instance with the content from online instance
        /// </summary>
        /// <param name="desiredContentSyncData">The content sync data from online instance</param>
        /// <param name="reportedContentSyncData">The content sync data reported by Edge instance</param>
        /// <param name="requestBaseUrl">The request base URL</param>
        /// <returns>The Content Sync data to be reported</returns>
        public async Task<ContentSyncModel> SyncEdgeDeviceContentAsync(ContentSyncModel desiredContentSyncData, ContentSyncModel reportedContentSyncData, string requestBaseUrl)
        {
            List<ContentSyncRequest> syncRequests = new List<ContentSyncRequest>(desiredContentSyncData.Requests);

            // Get list of acknowledged requests from reportedProperties if present
            reportedContentSyncData.Acknowledgements ??= new List<ContentSyncMessage>();
            List<ContentSyncMessage> acknowledgedSyncRequests = reportedContentSyncData.Acknowledgements;

            // Remove previously acknowledged requests from Upload/Delete request lists
            foreach (ContentSyncMessage acknowledgement in acknowledgedSyncRequests)
            {
                syncRequests.RemoveAll(request => request.Id == acknowledgement.Id);
            }

            List<int> completedRequestIDs = new List<int>();

            if (syncRequests.Any())
            {
                logger.LogInformation(string.Format("Content sync request count : {0}", syncRequests.Count));

                MLXUser defaultUser = this.dataAccessFactory.GetUserInstance().Get(Constants.DefaultUserId);
                MlxUser defaultMlxUser = new MlxUser
                {
                    EmailAddress = defaultUser.EmailAddress,
                    Id = defaultUser.UserID
                };

                List<Task<int>> listOfTasks = new List<Task<int>>();
                string containerSasUrl = desiredContentSyncData.ContainerSasUrl;

                // Download the blob for each upload course request and create the course.
                foreach (ContentSyncRequest item in syncRequests)
                {
                    switch (item.Action)
                    {
                        case ContentSyncActionType.CourseUpload:
                            listOfTasks.Add(this.RetrieveAndUploadCourseOnEdgeDeviceAsync(item, containerSasUrl, defaultMlxUser, requestBaseUrl));
                            break;
                        case ContentSyncActionType.CourseDelete:
                            listOfTasks.Add(this.DeleteCourseOnEdgeDeviceAsync(item, defaultMlxUser));
                            break;
                        case ContentSyncActionType.SyncBranding:
                            listOfTasks.Add(this.RetrieveAndUploadOrgBrandingSettingOnEdgeDeviceAsync(item, containerSasUrl, defaultMlxUser, requestBaseUrl));
                            break;
                    }
                }

                // adding a timeout of an hour
                await Task.WhenAny(Task.WhenAll(listOfTasks), Task.Delay(ConfigHelper.EdgeDeviceContentSyncTimeout * 1000));
                completedRequestIDs.AddRange(listOfTasks.Where(t => t.Status == TaskStatus.RanToCompletion).Select(t => t.Result).ToList());

                logger.LogInformation(string.Format("Failed content sync tasks : {0}", listOfTasks.Count - completedRequestIDs.Count));
            }

            // Create acknowledgements for each completed request and append to reported properties
            foreach (int id in completedRequestIDs)
            {
                reportedContentSyncData.Acknowledgements.Add(CreateAcknowledgementsForID(id));
            }

            // Clear any redundant acknowledgements from Reported Properties
            reportedContentSyncData = ClearRedundantAcknowldgements(reportedContentSyncData, desiredContentSyncData);

            // Update space related information for the edge device to reported properties
            reportedContentSyncData.SpaceInfo = GetEdgeDeviceSpaceInfo();

            return reportedContentSyncData;
        }

        /// <summary>
        /// Clears the redundant acknowledgements from instance's reported properties.
        /// Note: Redundant acknowledgements are those acknowledgements which do not have a sync request with the same ID in the instance's desired properties
        /// </summary>
        /// <param name="reportedPropertiesContentSyncData">The properties that are set by this instance</param>
        /// <param name="desiredPropertiesContentSyncData">The properties that are set by the twin instance (The twin for Edge instance is the online instance, and vice-versa)</param>
        public ContentSyncModel ClearRedundantAcknowldgements(ContentSyncModel reportedPropertiesContentSyncData, ContentSyncModel desiredPropertiesContentSyncData)
        {
            logger.LogDebug("Clearing redundant acknowledgements...");

            // Get list of sync requests from the properties set by the twin instance
            List<ContentSyncRequest> syncRequestsFromDesiredProperties = desiredPropertiesContentSyncData.Requests;
            
            // Get list of acknowledged requests from the properties set by the current instance
            List<ContentSyncMessage> acknowledgedSyncRequests = reportedPropertiesContentSyncData.Acknowledgements;
            
            reportedPropertiesContentSyncData.Acknowledgements.RemoveAll(acknowledgement => !syncRequestsFromDesiredProperties.Exists(request => request.Id == acknowledgement.Id));

            return reportedPropertiesContentSyncData;
        }

        /// <summary>
        /// Creates a list of acknowledgement messages for a given list of Request IDs
        /// </summary>
        /// <param name="requestID">List of Request IDs</param>
        /// <returns>List of acknowledgements</returns>
        public ContentSyncMessage CreateAcknowledgementsForID(int requestID)
        {
            ContentSyncMessage acknowledgement = new ContentSyncMessage
            {
                Id = requestID,
                Body = null
            };

            return acknowledgement;
        }

        /// <summary>
        /// Gets the collection of content sync requests for a given sync action type.
        /// </summary>
        /// <param name="requests">List of content sync requests</param>
        /// <param name="syncActionType">The action type for which IDs are to be retrieved</param>
        /// <returns>Collection of requests</returns>
        [ExcludeFromCodeCoverage]
        public IEnumerable<ContentSyncRequest> GetContentSyncRequestsForActionType(List<ContentSyncRequest> requests, ContentSyncActionType syncActionType)
        {
            return requests.Where(request => request.Action == syncActionType);
        }
        #endregion

        #region Private Methods

        /// <summary>
        /// Retrieves course JSON file from cloud and uploads the course onto Edge instance
        /// </summary>
        /// <param name="contentSyncRequest">The Content sync request object</param>
        /// <param name="containerSasUrl">The container SAS URL from where course zip file is downloaded</param>
        /// <param name="user">User object</param>
        /// <param name="requestBaseUrl">The request base URL</param>
        /// <returns>ID of Upload Request</returns>
        private async Task<int> RetrieveAndUploadCourseOnEdgeDeviceAsync(ContentSyncRequest contentSyncRequest, string containerSasUrl, MlxUser user, string requestBaseUrl)
        {
            CourseUploadSyncMessage uploadRequest = JsonConvert.DeserializeObject<CourseUploadSyncMessage>(contentSyncRequest.Body);
            int requestId = contentSyncRequest.Id;

            try
            {
                if (this.dataAccessFactory.GetOfflineSyncTrackInstance().CheckIfContentSynced(requestId, Guid.Parse(uploadRequest.Id)))
                {
                    logger.LogInformation(string.Format("Course is already synced with course uuid:{0}", uploadRequest.Id));
                    return requestId;
                }

                logger.LogInformation(string.Format("Uploading course uuid:{0} to edge device", uploadRequest.Id));
               
                string courseUUID = uploadRequest.Id;
                CategoryBulk categoryBulk = await RetrieveDataFromCloudAsync<CategoryBulk>(courseUUID, containerSasUrl);

                // Details of category under which course is to be uploaded
                CategoryMetadata categoryMetadata = new CategoryMetadata()
                {
                    Uuid = uploadRequest.CategoryId,
                    CategoryName = uploadRequest.CategoryName,
                    OrganizationId = Constants.DefaultOrganizationId
                };

                IOrganization orgDbAccessor = this.dataAccessFactory.GetOrganizationInstance();
                string defaultLanguageCode = orgDbAccessor.GetDefaultLanguageCode(Constants.DefaultOrganizationId);

                string localizedNames = null;
                if (uploadRequest.CategoryName != null)
                {
                    LocalizedData localizedName = new LocalizedData { LanguageCode = defaultLanguageCode, Value = uploadRequest.CategoryName };
                    List<LocalizedData> localizedNamesList = new List<LocalizedData>();
                    localizedNamesList.Add(localizedName);
                    localizedNames = JsonConvert.SerializeObject(localizedNamesList);
                }

                    // Details of category under which course is to be uploaded
                CategoryLocalizedMetadata categoryLocalizedMetadata = new CategoryLocalizedMetadata()
                {
                    Uuid = uploadRequest.CategoryId,
                    CategoryName = uploadRequest.CategoryName,
                    LocalizedCategoryNames = localizedNames,
                    DefaultLanguageCode = defaultLanguageCode,
                    OrganizationId = Constants.DefaultOrganizationId
                };

                    // Get category ID
                int categoryId = await this.dataAccessFactory.GetCategoryInstance().FindOrCreateCategoryAsync(categoryLocalizedMetadata, user);

                await UploadCourseOnEdgeDeviceAsync(categoryId, categoryBulk, user);
                CourseDTO course = await this.dataAccessFactory.GetCourseInstance().GetCourseByUUIDAsync(courseUUID);

                // Publish course
                await this.editCourseService.PublishCourseAsync(course.CourseID, user.Id, requestBaseUrl);

                logger.LogInformation(string.Format("Upload completed for course uuid : {0} to edge device", uploadRequest.Id));

                // Add synced course details with the corresponding request Id and content type
                OfflineSyncTrack offlineSyncTrack = new OfflineSyncTrack()
                {
                    RequestId = requestId,
                    UniqueId = Guid.Parse(uploadRequest.Id),
                    ContentTypeId = (int)Mlx.Models.Offline.ContentType.Course,
                    SyncedAt = System.DateTime.Now
                };
                await this.dataAccessFactory.GetOfflineSyncTrackInstance().AddOfflineContentAsync(offlineSyncTrack);
              
                return requestId;
            }
            catch (Exception ex)
            {
                Dictionary<string, string> exceptionMetaData = new Dictionary<string, string>()
                {
                    { "CourseUploadSyncRequestID",  requestId.ToString() }
                };
                logger.LogError(ex, LoggerHelper.PrepareLogMessage(ex, exceptionMetaData, ScenarioTags.EdgeDeviceContentSync));
                return 0;
            }
        }

        /// <summary>
        /// Retrieve the Online org branding
        /// And upload the same on edge device
        /// </summary>
        /// <param name="contentSyncRequest">The Content sync request object</param>
        /// <param name="containerSasUrl">The container SAS URL from where course zip file is downloaded</param>
        /// <param name="user">User object</param>
        /// <param name="requestBaseUrl">The request base URL</param>
        /// <returns>ID of Upload Request</returns>
        private async Task<int> RetrieveAndUploadOrgBrandingSettingOnEdgeDeviceAsync(ContentSyncRequest contentSyncRequest, string containerSasUrl, MlxUser user, string requestBaseUrl)
        {
            OrgBrandingSyncMessage uploadRequest = JsonConvert.DeserializeObject<OrgBrandingSyncMessage>(contentSyncRequest.Body);
            int requestId = contentSyncRequest.Id;

            try
            {
                logger.LogInformation(string.Format("Uploading org branding content uuid:{0} to edge device", uploadRequest.Id));

                string contentUuid = uploadRequest.Id;
                OrgSettingSyncModel orgSettingSyncModel = await RetrieveDataFromCloudAsync<OrgSettingSyncModel>(contentUuid, containerSasUrl);
                OrganizationSetting newSettings = orgSettingSyncModel.organizationSetting;

                newSettings.BannerBgImage = (await this.contentExchangeHelper.UploadGenericFileToBlobAsync(newSettings.BannerBgImage, string.Empty, string.Empty, "images", SourceType.Json, true)).Url;
                newSettings.LogoUrl = (await this.contentExchangeHelper.UploadGenericFileToBlobAsync(newSettings.LogoUrl, string.Empty, string.Empty, "images", SourceType.Json, true)).Url;
                newSettings.MobileLogoUrl = (await this.contentExchangeHelper.UploadGenericFileToBlobAsync(newSettings.MobileLogoUrl, string.Empty, string.Empty, "images", SourceType.Json, true)).Url;

                if (newSettings.MobileLogoUrlCollection != null)
                {
                    foreach (string key in newSettings.MobileLogoUrlCollection.Keys)
                    {
                        newSettings.MobileLogoUrlCollection[key] = (await this.contentExchangeHelper.UploadGenericFileToBlobAsync(newSettings.MobileLogoUrlCollection[key], string.Empty, string.Empty, "images", SourceType.Json, true)).Url;
                    }
                }

                List<CertificateTemplate> existingcertificateTemplates = this.dataAccessFactory.GetCertificateTemplateInstance().GetAllTemplates().ToList();
                List<CertificateTemplate> skipcertificateTemplates = orgSettingSyncModel.certificateTemplates
                                                                     .Where(orgTemplate => existingcertificateTemplates.
                                                                      Any(existingTemplate => existingTemplate.Name == orgTemplate.Name)).ToList();
                if (skipcertificateTemplates.Any())
                {
                    foreach (var template in skipcertificateTemplates)
                    {
                        logger.LogInformation(string.Format("Certificate Template {0} already present on Edge device", template.Name));
                    }
                }

                if (orgSettingSyncModel.certificateTemplates.Any() && existingcertificateTemplates.Any())
                {
                    orgSettingSyncModel.certificateTemplates.RemoveAll(item => existingcertificateTemplates.Any(x => x.Name == item.Name));
                }

                // upload certificate template on edge device
                foreach (CertificateTemplate certificateTemplate in orgSettingSyncModel.certificateTemplates)
                {
                    certificateTemplate.TemplateUrl = (await this.contentExchangeHelper.UploadGenericFileToBlobAsync(certificateTemplate.TemplateUrl, string.Empty, string.Empty, SAL.Constants.CertificateUploadType, SourceType.Json, true)).Url;
                    this.dataAccessFactory.GetCertificateTemplateInstance().AddTemplate(certificateTemplate);
                }

                this.dataAccessFactory.GetOrganizationInstance().UpdateOrganizationSettings(Constants.DefaultOrganizationId, newSettings);
                await this.dataAccessFactory.GetOrganizationConfigNewInstance().UpdateCustomProfileFieldsAsync(Constants.DefaultOrganizationId, orgSettingSyncModel.profileFields);
                
                return requestId;
            }
            catch (Exception ex)
            {
                Dictionary<string, string> exceptionMetaData = new Dictionary<string, string>()
                {
                    { "OrgBrandingSyncReqiestId",  requestId.ToString() }
                };
                logger.LogError(ex, LoggerHelper.PrepareLogMessage(ex, exceptionMetaData, ScenarioTags.EdgeDeviceContentSync));
                return 0;
            }
        }

        /// <summary>
        /// Deletes a course from the Edge instance
        /// </summary>
        /// <param name="contentSyncRequest">The Content sync request object</param>
        /// <param name="user">User object</param>
        /// <returns>ID of Delete request</returns>
        private async Task<int> DeleteCourseOnEdgeDeviceAsync(ContentSyncRequest contentSyncRequest, MlxUser user)
        {
            CourseDeleteSyncMessage deleteRequest = JsonConvert.DeserializeObject<CourseDeleteSyncMessage>(contentSyncRequest.Body);
            int requestId = contentSyncRequest.Id;

            try
            {
                string courseUUID = deleteRequest.Id;
                
                logger.LogDebug($"Deleting course with UUID: {courseUUID} on edge device");
                
                ICourse courseDAO = this.dataAccessFactory.GetCourseInstance();
                CourseDTO course = await courseDAO.GetCourseByUUIDAsync(courseUUID);
                if (course == null)
                {
                    logger.LogInformation($"Course with Id {courseUUID} not found on edge device");
                    return requestId;
                }

                courseDAO.Delete(course.CourseID, user.Id);
               
                return requestId;
            }
            catch (Exception ex)
            {
                Dictionary<string, string> exceptionMetaData = new Dictionary<string, string>()
                {
                    { "CourseDeleteSyncRequestID",  requestId.ToString() }
                };
                logger.LogError(ex, LoggerHelper.PrepareLogMessage(ex, exceptionMetaData, ScenarioTags.EdgeDeviceContentSync));
                return 0;
            }
        }

        /// <summary>
        /// Downloads content JSON file from cloud container and Deserializes it
        /// </summary>
        /// <param name="contentUuid">The UUID of the content, which is also filename of the zip file</param>
        /// <param name="containerSasUrl">The container SAS URL from where course zip file is downloaded</param>
        /// <returns>File data in deserialized form</returns>
        private async Task<T> RetrieveDataFromCloudAsync<T>(string contentUuid, string containerSasUrl)
        {
            logger.LogDebug($"Retrieving content from cloud for ContentUUID: {contentUuid}");
            Uri uri = new Uri(containerSasUrl);
            var cloudBlobContainer = new CloudBlobContainer(uri);

            CloudBlockBlob cloudBlockBlob = cloudBlobContainer.GetBlockBlobReference(string.Concat(contentUuid, Constants.JsonFileExtension));
            string courseDataJson = await cloudBlockBlob.DownloadTextAsync();
            return JsonConvert.DeserializeObject<T>(courseDataJson);
        }

        /// <summary>
        /// Uploads the course onto Edge instance under given category
        /// </summary>
        /// <param name="categoryId">The category Id</param>
        /// <param name="categoryBulk">CategoryBulk object having all course data</param>
        /// <param name="user">User object</param>
        private async Task UploadCourseOnEdgeDeviceAsync(int categoryId, CategoryBulk categoryBulk, MlxUser user)
        {
            logger.LogDebug($"UploadCourseOnEdgeDevice... Courses: {categoryBulk.Courses.Select(courseBulk => courseBulk.Uuid)}");
            
            // validating provided courseBulk for content syncing
            if (!validateCategoryBulk(categoryBulk))
            {
                throw new Exception("Invalid category Bulk data");
            }

            // Handles course's MetaData update, lesson update, courseItems order update
            await this.categoryService.AddUpdateCoursesAsync(categoryId, user.Id, categoryBulk, true);

            // For parallely collecting exceptions in all threads
            ConcurrentQueue<Exception> exceptions = new ConcurrentQueue<Exception>();

            await categoryBulk.Courses.ForEachAsync(Constants.BulkUploadMaxDegreeOfParallelism, async courseBulk =>
            {
                try
                {
                    logger.LogDebug($"UploadCourseOnEdgeDevice. Re-order/delete course items for Course: {courseBulk.Uuid}");

                    CourseDTO localCourse = await this.dataAccessFactory.GetCourseInstance().GetCourseByUUIDAsync(courseBulk.Uuid);

                    var lessonCourseItems = courseBulk.Lessons.Select(lesson => new CourseItemsDTO() { Uuid = new Guid(lesson.CourseItemUuid), DisplayOrder = lesson.DisplayOrder });
                    var quizCourseItems = courseBulk.Quizzes.Select(quiz => new CourseItemsDTO() { CourseItemId = quiz.CourseItemId, Uuid = new Guid(quiz.CourseItemUuid), DisplayOrder = quiz.DisplayOrder });
                    var courseItems = lessonCourseItems.Concat(quizCourseItems).OrderBy(item => item.DisplayOrder).ToList();

                    // Handling deleted course items
                    await localCourse.CourseItems.ForEachAsync(Constants.BulkUploadMaxDegreeOfParallelism, async localCourseItem =>
                    {
                        bool itemExists = courseItems.Exists(item => item.Uuid == localCourseItem.Uuid);
                        if (!itemExists)
                        {
                            try
                            {
                                await editCourseService.RemoveCourseItemAsync(localCourse.CourseID, new RemoveCourseItem() { CourseItemId = localCourseItem.CourseItemId, Title = string.Empty }, user.Id);
                            }
                            catch (Exception ex)
                            {
                                {
                                    Dictionary<string, string> exceptionMetaData = new Dictionary<string, string>()
                                    {
                                        { "RemoveCourseItemID",  localCourseItem.CourseItemId.ToString() }
                                    };
                                    logger.LogError(ex, LoggerHelper.PrepareLogMessage(ex, exceptionMetaData, ScenarioTags.EdgeDeviceContentSync));
                                }
                            }
                        }
                    });

                    // Handling courseItems ordering updates
                    var orderedLocalCourseItems = courseItems.Select(item => localCourse.CourseItems.First(localItem => localItem.Uuid == item.Uuid));
                    var itemsOrder = new UpdateItemsOrder() { CourseItemIdsCsv = string.Join(",", orderedLocalCourseItems.Select(localItem => localItem.CourseItemId)) };

                    editCourseService.UpdateItemsOrder(localCourse.CourseID, itemsOrder, -1);
                } 
                catch (Exception ex)
                {
                    Dictionary<string, string> exceptionMetaData = new Dictionary<string, string>()
                {
                    { "CourseBulkUUID",  courseBulk.Uuid.ToString() }
                };
                    logger.LogError(ex, LoggerHelper.PrepareLogMessage(ex, exceptionMetaData, ScenarioTags.EdgeDeviceContentSync));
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
        /// Validates UUIDs of the provided CategoryBulk
        /// </summary>
        /// <param name="categoryBulk">CategoryBulk object having all course data</param>
        /// <returns>True if validation is passed, else False</returns>
        private bool validateCategoryBulk(CategoryBulk categoryBulk)
        {
            foreach (CourseBulk courseBulk in categoryBulk.Courses)
            {
                // validating course uuid
                if (string.IsNullOrWhiteSpace(courseBulk.Uuid))
                {
                    return false;
                }

                // validating course lessons
                foreach (LessonBulk lesson in courseBulk.Lessons)
                {
                    if (string.IsNullOrWhiteSpace(lesson.Uuid) || string.IsNullOrWhiteSpace(lesson.CourseItemUuid))
                    {
                        return false;
                    }
                }

                // validating course quizzes
                foreach (KCBulk quiz in courseBulk.Quizzes)
                {
                    if (string.IsNullOrWhiteSpace(quiz.Uuid) || string.IsNullOrWhiteSpace(quiz.CourseItemUuid))
                    {
                        return false;
                    }

                    // validating questions inside quiz
                    foreach (AddUpdateQuestion question in quiz.Questions)
                    {
                        if (string.IsNullOrEmpty(question.Uuid))
                        {
                            return false;
                        }
                    }
                }
            }

            return true;
        }

        /// <summary>
        /// Create the dictionay by ignoring the duplicates
        /// </summary>
        /// <typeparam name="T">Value class type</typeparam>
        /// <param name="requests">List of request objects</param>
        /// <returns>Dictionary</returns>
        private Dictionary<int, T> createDictionary<T>(List<ContentSyncRequest> requests)
        {
            Dictionary<int, T> keyValuePairs = new Dictionary<int, T>();

            foreach (ContentSyncRequest request in requests)
            {
                if (!keyValuePairs.ContainsKey(request.Id))
                {
                    keyValuePairs.Add(request.Id, JsonConvert.DeserializeObject<T>(request.Body));
                }
            }

            return keyValuePairs;
        }

        /// <summary>
        /// Get the edge device by space metrics
        /// </summary>
        /// <returns>EdgeDeviceInfo</returns>
        private EdgeDeviceInfoModel GetEdgeDeviceSpaceInfo()
        {
            logger.LogInformation("Fetching Hub device Space Metrics...");

            DriveInfo drive = new DriveInfo(Directory.GetDirectoryRoot("/"));
            double totalSpace = (double)drive.TotalSize / Constants.BytetoGbConversion;

            double availableSpace = (double)drive.AvailableFreeSpace / Constants.BytetoGbConversion;
            double usedSpace = totalSpace - availableSpace;
            return new EdgeDeviceInfoModel
            {
                TotalSpace = totalSpace,
                UsedSpace = usedSpace,
                AvailableSpace = availableSpace
            };
        }
        #endregion
    }
}
