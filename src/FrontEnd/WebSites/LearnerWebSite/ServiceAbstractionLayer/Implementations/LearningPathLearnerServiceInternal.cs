// ***********************************************************************
// <copyright file="LearningPathLearnerServiceInternal.cs" company="Microsoft Corporation">
// Copyright (c) Microsoft Corporation. All rights reserved.
// </copyright>
// <summary></summary>
// ***********************************************************************

namespace Microsoft.Learning.Mlx.SAL.Implementations
{
    using System;
    using System.Collections.Generic;
    using System.Linq;
    using System.Net;
    using System.Threading.Tasks;

    using Microsoft.Learning.Mlx.Commons;
    using Microsoft.Learning.Mlx.Commons.Enums;
    using Microsoft.Learning.Mlx.Commons.Exception;
    using Microsoft.Learning.Mlx.Commons.Helpers;
    using Microsoft.Learning.Mlx.DAL;
    using Microsoft.Learning.Mlx.DAL.Helpers;
    using Microsoft.Learning.Mlx.DataAccess.Entities;
    using Microsoft.Learning.Mlx.Models;
    using Microsoft.Learning.Mlx.Models.Enums;
    using Microsoft.Learning.Mlx.Models.QueueContract;
    using Microsoft.Learning.Mlx.SAL.Async;
    using Microsoft.Learning.Mlx.SAL.Async.Operations;
    using Microsoft.Learning.Mlx.SAL.Interfaces;
    using Microsoft.Learning.Mlx.SAL.Models;
    using Newtonsoft.Json;

    /// <summary>
    /// Instance for Learning path admin Service.
    /// </summary>
    public sealed class LearningPathLearnerServiceInternal : ILearningPathLearnerServiceInternal
    {
        /// <summary>
        /// Private instance of the injected DataAccessFactory.
        /// </summary>
        private readonly IDataAccessFactory dataAccessFactory;

        /// <summary>
        /// Private instance of the injected AsyncOperationOrchestrator
        /// </summary>
        private readonly AsyncOperationOrchestrator asyncOrchestrator;

        /// <summary>
        /// Instance of SecureAccessHelper
        /// </summary>
        private readonly SecureAccessHelper secureAccessHelper;

        /// <summary>
        /// Private instance of the injected LearningPathCertificateGenerationAsyncProcessor
        /// </summary>
        private readonly LearningPathCertificateGenerationAsyncProcessor learningPathCertificateGenerationAsyncProcessor;

        /// <summary>
        /// Initializes a new instance of the <see cref="LearningPathLearnerServiceInternal" /> class from being created.
        /// </summary>
        /// <param name="dataAccessFactory">Instance of Data Access Factory injected via Dependency Injection.</param>
        /// <param name="asyncOrchestrator">Async Operation Orchestrator</param>
        /// <param name="secureAccessHelper"> Secure Access Helper</param>
        /// <param name="learningPathCertificateGenerationAsyncProcessor"> Instance of LearningPathCertificateGenerationAsyncProcessor.</param>
        public LearningPathLearnerServiceInternal(IDataAccessFactory dataAccessFactory, AsyncOperationOrchestrator asyncOrchestrator, SecureAccessHelper secureAccessHelper, LearningPathCertificateGenerationAsyncProcessor learningPathCertificateGenerationAsyncProcessor)
        {
            this.dataAccessFactory = dataAccessFactory;
            this.asyncOrchestrator = asyncOrchestrator;
            this.secureAccessHelper = secureAccessHelper;
            this.learningPathCertificateGenerationAsyncProcessor = learningPathCertificateGenerationAsyncProcessor;
        }

        /// <summary>
        /// Get courses assigned to a learning path.
        /// </summary>
        /// <param name="currentUser">Current User Object.</param>
        /// <param name="learningPathId">Learning path Id</param>
        /// <param name="contentLanguage">Content language</param>
        /// <returns>List of Courses assigned to the user through the specified learning path along with learning path information and content language.</returns>
        public async Task<LearningPathResponseEntity> GetLearningPathCoursesAsync(MlxUser currentUser, int learningPathId, string contentLanguage)
        {
            int userId = currentUser.Id;
            string currentLanguageCode = contentLanguage;
            Enum.TryParse(contentLanguage.Replace("-", "_").ToUpper(), true, out ContentLanguage contentLanguageEnum);

            List<spGetRegisteredLearningPathCourses_Result> rawLearningPathCourses = this.dataAccessFactory.GetLearningPathCourseInstance(this.dataAccessFactory).GetCoursesForRegisteredLearningPathUser(userId, learningPathId, (int)contentLanguageEnum).ToList();

            List<CommonModel> learningPathCourseList = new List<CommonModel>();

            string name = null;
            string description = null;
            if (rawLearningPathCourses.Count != 0)
            {
                string defaultLanguageCode = rawLearningPathCourses[0].LearningPathDefaultLanguageCode;

                if (rawLearningPathCourses[0].LocalizedLearningPathNames != null)
                {
                    List<LocalizedData> localizedNames = JsonConvert.DeserializeObject<List<LocalizedData>>(rawLearningPathCourses[0].LocalizedLearningPathNames);
                    if (localizedNames.Exists((item) => string.Equals(item.LanguageCode, currentLanguageCode)))
                    {
                        name = localizedNames.Find((item) => string.Equals(item.LanguageCode, currentLanguageCode))?.Value;
                    }

                    if (name == null)
                    {
                        name = rawLearningPathCourses[0].LearningPathName;
                    }
                }
                else
                {
                    name = rawLearningPathCourses[0].LearningPathName;
                }

                if (rawLearningPathCourses[0].LocalizedLearningPathDescriptions != null)
                {
                    List<LocalizedData> localizedDescriptions = JsonConvert.DeserializeObject<List<LocalizedData>>(rawLearningPathCourses[0].LocalizedLearningPathDescriptions);

                    if (localizedDescriptions.Exists((item) => string.Equals(item.LanguageCode, currentLanguageCode)))
                    {
                        description = localizedDescriptions.Find((item) => string.Equals(item.LanguageCode, currentLanguageCode))?.Value;
                    }

                    if (description == null)
                    {
                        description = rawLearningPathCourses[0].LearningPathDescription;
                    }
                }
                else
                {
                    description = rawLearningPathCourses[0].LearningPathDescription;
                }

                foreach (spGetRegisteredLearningPathCourses_Result course in rawLearningPathCourses)
                {
                    string parentName = null;
                    if (!string.IsNullOrWhiteSpace(course.LocalizedOfferNames))
                    {
                        List<LocalizedData> parentNames = JsonConvert.DeserializeObject<List<LocalizedData>>(course.LocalizedOfferNames);
                        if (parentNames.Exists((item) => string.Equals(item.LanguageCode, contentLanguage)))
                        {
                            parentName = parentNames.Find((item) => string.Equals(item.LanguageCode, contentLanguage)).Value;
                        }
                        else
                        {
                            parentName = course.OfferName;
                        }
                    }
                    else
                    {
                        parentName = course.OfferName;
                    }

                    CommonModel learningPathCourse = new CommonModel
                    {
                        LearningPathName = name,
                        LearningPathDescription = description,
                        LearningPathLogo = course.LearningPathLogo,
                        LearningPathOrderRestricted = course.LearningPathOrderRestricted,
                        CourseDisplayOrder = course.CourseDisplayOrder,
                        ParentId = course.OfferID,
                        ParentName = parentName,
                        CourseIconFileURL = course.CourseIconFileURL,
                        Id = course.CourseID,
                        Description = course.Description,
                        Name = course.CourseName,
                        CertificateStatus = course.CertificateStatus,
                        NumPublishedLessons = course.NumPublishedLessons,
                        ParentCourseId = course.ParentCourseId,
                        ContentLanguage = ((ContentLanguage)course.ContentLanguage).ToString().Replace("_", "-"),
                        CompletionPercentage = course.CompletionPercentage ?? 0,
                        ImportContentType = (ImportContentType)course.ImportContentType,
                        ImportContentURL = course.ImportContentURL
                    };
                    learningPathCourseList.Add(learningPathCourse);
                }
            }

            Dictionary<int, int> maxCourseUserPrioritiesTask = await this.dataAccessFactory.GetGroupInstance().GetCoursePrioritiesForUserAsync(userId);
            learningPathCourseList = CommonHelper.GetUniqueCourseListWithMaxPriority(learningPathCourseList, maxCourseUserPrioritiesTask);
            learningPathCourseList = CommonHelper.HandleChildCourseByLanguage(learningPathCourseList, contentLanguage.ToUpper());
            if (ConfigHelper.IsLowerPriorityCourseViewBlockedForLearner)
            {
                learningPathCourseList = CommonHelper.BlockLowerPriorityCourseViewBlockedForLearner(learningPathCourseList, CoursePriority.Required);
            }

            if (learningPathCourseList.Count == 0)
            {
                throw new HttpException(
                    httpStatus: HttpStatusCode.NotFound,
                    code: ErrorCode.ResourseNotFound.ToString(),
                    message: string.Format(ErrorResource.ErrorLearningPathCourseNotFound, learningPathId));
            }

            LearningPathResponseEntity learningPathCourseInfo = new LearningPathResponseEntity
            {
                Id = learningPathId,
                Name = name,
                Description = description,
                Logo = secureAccessHelper.GetBlobSasUri(ContentDeliveryHelper.GetAbsoluteContentUrl(learningPathCourseList[0].LearningPathLogo)),
                IsOrderRestrictionEnabled = learningPathCourseList[0].LearningPathOrderRestricted,
                Courses = new List<LearningPathResponseEntity.LearningPathCourseEntity>(),
            };

            int coursesCompleted = 0;
            learningPathCourseList = learningPathCourseList.OrderBy(lpc => lpc.CourseDisplayOrder).ToList();
            int maxCoursePriority = (int)CoursePriority.Default;
            learningPathCourseList.ForEach(lpc =>
            {
                learningPathCourseInfo.Courses.Add(new LearningPathResponseEntity.LearningPathCourseEntity
                {
                    CourseName = lpc.Name,
                    CourseDescription = lpc.Description,
                    ProductId = lpc.Id,
                    CourseImage = secureAccessHelper.GetBlobSasUri(ContentDeliveryHelper.GetAbsoluteContentUrl(lpc.CourseIconFileURL)),
                    CompletionPercentage = lpc.CompletionPercentage,
                    PublishedLessonCount = lpc.NumPublishedLessons,
                    Priority = lpc.Priority.ToString(),
                    CategoryId = lpc.ParentId,
                    CategoryName = lpc.ParentName,
                    ImportContentType = lpc.ImportContentType,
                    ImportContentURL = lpc.ImportContentURL
                });
                maxCoursePriority = Math.Max((int)maxCoursePriority, (int)lpc.Priority);

                if (lpc.CompletionPercentage == Constants.Hundred)
                {
                    coursesCompleted++;
                }
            });

            LearningPathUserCertificate learningPathUserCertificate = await GetLearningPathUserCertificateAsync(currentUser.Id, learningPathId, currentLanguageCode);
            
            learningPathCourseInfo.CertificateUrl = learningPathUserCertificate.CertificateUrl;
            learningPathCourseInfo.CertificateStatus = learningPathUserCertificate.LearningPathCertificateStatus;
            learningPathCourseInfo.CompletionPercentage = (coursesCompleted * Constants.Hundred) / learningPathCourseList.Count;
            learningPathCourseInfo.Priority = ((CoursePriority)Math.Max((int)CoursePriority.Default, maxCoursePriority)).ToString();

            // Rectifying LP Completion Status if incorrect
            if (learningPathUserCertificate.LearningPathCompletionStatus != (byte)LearningPathCompletionStatus.Completed && learningPathCourseInfo.CompletionPercentage == 100 && learningPathCourseList.Count != 0)
            {
                // Taking one of learningPath's course id to feed into LP 'update completionStatus' flow
                var learningPathFirstCourseId = learningPathCourseList[0].Id;
                
                ICourse courseDAO = dataAccessFactory.GetCourseInstance();
                courseDAO.UpdateLearningPathCompletionStatus(userId, learningPathFirstCourseId);
            }

            // Re-generate certificate if required and get certificate URL
            await this.EnsureCertificateIfApplicableAsync(currentUser.Id, currentUser.EmailAddress, learningPathId, learningPathUserCertificate, currentLanguageCode);

            return learningPathCourseInfo;
        }

        /// <summary>
        /// The Certificate URL is generated for all the learning paths that contain the course with courseID and have been marked as completed
        /// </summary>
        /// <param name="userId">User identifier</param>
        /// <param name="emailAddress">User email address</param>
        /// <param name="courseId">Course Id</param>
        /// <param name="currentLanguageCode">Currently active language</param>
        /// <param name="dbConnectionTimeout">Database connection timeout</param>
        public async Task EnsureCompletionAndUpdateAllCertificatesApplicableAsync(int userId, string emailAddress, int courseId, string currentLanguageCode, int? dbConnectionTimeout = null)
        {
            ILearningPathCourse learningPathCourse = dataAccessFactory.GetLearningPathCourseInstance(dataAccessFactory, dbConnectionTimeout);
            IEnumerable<int> learningPathsCollection = learningPathCourse.GetLearningPathsContainingCourse(courseId);
            HashSet<int> learningPathsList = learningPathsCollection.ToHashSet<int>();
            List<Task<LearningPathUserCertificate>> listOfTasks = new List<Task<LearningPathUserCertificate>>();

            // Generate certificate for each of the learning paths. Certificate for each learning path can be generated asynchronously.
            foreach (int learningPathId in learningPathsList)
            {
                listOfTasks.Add(this.EnsureAndGetCertificateIfApplicableAsync(userId, emailAddress, learningPathId, currentLanguageCode, dbConnectionTimeout));
            }

            await Task.WhenAll(listOfTasks);
        }

        /// <summary>
        /// Generates Certificate URL if the Learning Path has a certificate and Learning Path is completed.
        /// </summary>
        /// <param name="userId">User identifier</param>
        /// <param name="emailAddress">User email address</param>
        /// <param name="learningPathId">Learning Path Identifier</param>
        /// <param name="currentLanguageCode">Current Language Code</param>
        /// <param name="dbConnectionTimeout">Database connection timeout</param>
        /// <returns>Learning Path User Certificate</returns>
        public async Task<LearningPathUserCertificate> EnsureAndGetCertificateIfApplicableAsync(int userId, string emailAddress, int learningPathId, string currentLanguageCode, int? dbConnectionTimeout = null)
        {
            LearningPathUserCertificate learningPathUserCertificate = await GetLearningPathUserCertificateAsync(userId, learningPathId, currentLanguageCode, dbConnectionTimeout);

            await EnsureCertificateIfApplicableAsync(userId, emailAddress, learningPathId, learningPathUserCertificate, currentLanguageCode, dbConnectionTimeout);

            return learningPathUserCertificate;
        }

        /// <summary>
        /// Get the LearningPathUserCertificate details
        /// </summary>
        /// <param name="userId">User identifier</param>
        /// <param name="learningPathId">Learning Path Identifier</param>
        /// <param name="currentLanguageCode">Currently active language</param>
        /// <param name="dbConnectionTimeout">Database connection timeout</param>
        /// <returns>Learning Path User Certificate</returns>
        public async Task<LearningPathUserCertificate> GetLearningPathUserCertificateAsync(int userId, int learningPathId, string currentLanguageCode, int? dbConnectionTimeout = null)
        {
            ILearningPathUser learningPathUser = dataAccessFactory.GetLearningPathUserInstance(dbConnectionTimeout);
            LearningPath learningPathData = await dataAccessFactory.GetLearningPathInstance(dataAccessFactory, dbConnectionTimeout).GetLearningPathByIdAsync(learningPathId);
            LearningPathUserCertificate learningPathUserCertificate = await learningPathUser.GetLearningPathUserCertificateAsync(userId, learningPathId);

            string learningPathName = string.Empty;
            if (!string.IsNullOrWhiteSpace(learningPathData.LocalizedNames))
            {
                List<LocalizedData> localizedNames = JsonConvert.DeserializeObject<List<LocalizedData>>(learningPathData.LocalizedNames);
                if (localizedNames.Exists((item) => string.Equals(item.LanguageCode, currentLanguageCode)))
                {
                    learningPathName = localizedNames.Find((item) => string.Equals(item.LanguageCode, currentLanguageCode)).Value;
                }
                else
                {
                    learningPathName = learningPathData.Name;
                }
            }
            else
            {
                learningPathName = learningPathData.Name;
            }

            if (learningPathUserCertificate == null)
            {
                return null;
            }

            learningPathUserCertificate.LearningPathName = learningPathName;
            learningPathUserCertificate.LearningPathCertificateStatus = learningPathData.CertificateStatus;
            learningPathUserCertificate.CertificateUrl = secureAccessHelper.GetBlobSasUri(ContentDeliveryHelper.GetAbsoluteContentUrl(learningPathUserCertificate.CertificateUrl));

            return learningPathUserCertificate;
        }

        /// <summary>
        /// Generates Certificate URL if the Learning Path has a certificate and Learning Path is completed.
        /// </summary>
        /// <param name="userId">User identifier</param>
        /// <param name="userContact">User contact</param>
        /// <param name="learningPathId">Learning Path Identifier</param>
        /// <param name="learningPathUserCertificate">LearningPathUserCertificate object</param>
        /// <param name="currentLanguageCode">Currently active language</param>
        /// <param name="connectionTimeout">Database connection timeout</param>
        public async Task EnsureCertificateIfApplicableAsync(int userId, string userContact, int learningPathId, LearningPathUserCertificate learningPathUserCertificate, string currentLanguageCode, int? connectionTimeout = null)
        {
            var doesLearningPathHaveCertificate = learningPathUserCertificate.LearningPathCertificateStatus == (byte)CertificateStatus.CompletionStatus && learningPathUserCertificate.LearningPathCompletionStatus == (byte)LearningPathCompletionStatus.Completed;
            var isCertificateRegenerationNeeded = learningPathUserCertificate.LearningPathUserCertificateStatus == (byte)CertificateGenerationStatus.Regenerate || string.IsNullOrWhiteSpace(learningPathUserCertificate.CertificateUrl);

            if (doesLearningPathHaveCertificate && isCertificateRegenerationNeeded)
            {
                LearningPathCertificateGenerationMessage certificateGenerationMessage = new LearningPathCertificateGenerationMessage
                {
                    LearningPathId = learningPathId,
                    UserContact = userContact,
                    CurrentCertificateUrl = learningPathUserCertificate.CertificateUrl,
                    CertificateDateTime = learningPathUserCertificate.ChangeDatetime,
                    CurrentLanguageCode = currentLanguageCode
                };

                // Marking Certificate as Generating
                ILearningPathUser learningPathUser = dataAccessFactory.GetLearningPathUserInstance(connectionTimeout);
                await learningPathUser.UpdateCertificateStatusAsync(userId, learningPathId, (byte)CertificateGenerationStatus.Generating);

                await asyncOrchestrator.ProcessAsync(learningPathCertificateGenerationAsyncProcessor, certificateGenerationMessage, AsyncTaskActionType.LearningPathCertificateGeneration);
            }
        }
    }
}