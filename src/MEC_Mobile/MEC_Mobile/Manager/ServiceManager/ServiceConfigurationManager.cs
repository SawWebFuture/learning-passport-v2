// ***********************************************************************
// <copyright file="ServiceConfigurationManager.cs" 
//    company="Microsoft Corporation">
//    (c) © 2013 Microsoft Corporation. All rights reserved.
// </copyright>
// <summary></summary>
// ***********************************************************************;

namespace MEC_Mobile.Manager.ServiceManager
{
    using System;
    using System.Collections.Generic;
    using System.IO;
    using System.Threading.Tasks;
    using MEC_Mobile.Model;
    using MEC_Mobile.Model.CKBModels;
    using MEC_Mobile.Model.ExternalAuthentication;
    using MEC_Mobile.Model.T;
    using static MEC_Mobile.Helpers.EnumHelper;

    /// <summary>
    /// Defines the <see cref="ServiceConfigurationManager" />
    /// </summary>
    public class ServiceConfigurationManager : IServiceConfigurationManager
    {
        /// <summary>
        /// The GetCertificateFromService
        /// </summary>
        /// <param name="courseId">The courseId<see cref="int"/></param>
        /// <returns>The <see cref="Task{string}"/></returns>
        public async Task<string> GetCertificateFromService(int courseId)
        {
            IServiceCertificateManager certificateManager = ServiceCertificateManager.Instance;
            return await certificateManager.GetCertificateFromService(courseId);
        }

        /// <summary>
        /// The GetCertificatesAchieved
        /// </summary>
        public void GetCertificatesAchieved()
        {
            IServiceCertificateManager certificateManager = ServiceCertificateManager.Instance;
            certificateManager.GetCertificatesAchieved();
        }

        /// <summary>
        /// The GetUserProfileDetailsFromAPI
        /// </summary>
        /// <returns>The <see cref="Task{List{UserProfileItem}}"/></returns>
        public async Task<List<UserProfileItem>> GetUserProfileDetailsFromAPI()
        {
            IServiceUserManager serviceUserManager = ServiceUserManager.Instance;
            return await serviceUserManager.GetUserProfileDetailsFromAPI();
        }

        /// <summary>
        /// The UpdateUserDetailsAPI
        /// </summary>
        /// <param name="userProfile">The userProfile<see cref="List{UserProfileItem}"/></param>
        /// <returns>The <see cref="Task{Status}"/></returns>
        public async Task<Status> UpdateUserDetailsAPI(List<UserProfileItem> userProfile)
        {
            IServiceUserManager serviceUserManager = ServiceUserManager.Instance;
            return await serviceUserManager.UpdateUserDetailsAPI(userProfile);
        }

        /// <summary>
        /// The UpdateProfilePictureAPI
        /// </summary>
        /// <param name="profilePicData">The profilePicData<see cref="ProfilePicture"/></param>
        /// <returns>The <see cref="Task{string}"/></returns>
        public async Task<string> UpdateProfilePictureAPI(ProfilePicture profilePicData)
        {
            IServiceUserManager serviceUserManager = ServiceUserManager.Instance;
            return await serviceUserManager.UpdateProfilePictureAPI(profilePicData);
        }

        /// <summary>
        /// The SubmitAnswersToQuiz
        /// </summary>
        /// <param name="quizId">The quizId<see cref="int"/></param>
        /// <param name="submitAnswers">The submitAnswers<see cref="List{SubmitAnswer}"/></param>
        /// <returns>The <see cref="Task{Status}"/></returns>
        public async Task<SubmitQuizResponse> SubmitAnswersToQuiz(int quizId, List<SubmitAnswer> submitAnswers)
        {
            IServiceQuizManager serviceQuizManager = ServiceQuizManager.Instance;
            return await serviceQuizManager.SubmitAnswersToQuiz(quizId, submitAnswers);
        }

        /// <summary>
        /// The UploadUserImageOnExamQuiz
        /// </summary>
        /// <param name="quizId">The quizId<see cref="int"/></param>
        /// <param name="imageDataStreamList">The imageDataStreamList<see cref="List{Stream}"/></param>
        /// <returns>The <see cref="Task{Status}"/></returns>
        public async Task<Status> UploadUserImageOnExamQuiz(int quizId, List<Stream> imageDataStreamList)
        {
            IServiceQuizManager serviceQuizManager = ServiceQuizManager.Instance;
            return await serviceQuizManager.UploadUserImageOnExamQuiz(quizId, imageDataStreamList);
        }

        /// <summary>
        /// The GetAllJobs
        /// </summary>
        /// <param name="start">The start<see cref="int"/></param>
        /// <param name="count">The count<see cref="int"/></param>
        /// <returns>The <see cref="Task{List{Job}}"/></returns>
        public async Task<List<Job>> GetAllJobs(int start, int count)
        {
            IServiceJobManager serviceJobManager = ServiceJobManager.Instance;
            return await serviceJobManager.GetAllJobs(start, count);
        }

        /// <summary>
        /// The GetJobDetails
        /// </summary>
        /// <param name="Id">The Id<see cref="int"/></param>
        /// <returns>The <see cref="List{Lesson}"/></returns>
        public List<Lesson> GetJobDetails(int Id)
        {
            IServiceJobManager serviceJobManager = ServiceJobManager.Instance;
            return serviceJobManager.GetJobDetails(Id);
        }

        /// <summary>
        /// The SetJobDetails
        /// </summary>
        /// <param name="Job">The Job<see cref="Job"/></param>
        /// <param name="CourseValue">The CourseValue<see cref="int"/></param>
        public void SetJobDetails(Job Job, int CourseValue)
        {
            IServiceJobManager serviceJobManager = ServiceJobManager.Instance;
            serviceJobManager.SetJobDetails(Job, CourseValue);
        }

        /// <summary>
        /// The SetJobDetails
        /// </summary>
        /// <param name="Job">The Job<see cref="List{Job}"/></param>
        /// <param name="CourseValue">The CourseValue<see cref="int"/></param>
        public void SetJobDetails(List<Job> Job, int CourseValue)
        {
            IServiceJobManager serviceJobManager = ServiceJobManager.Instance;
            serviceJobManager.SetJobDetails(Job, CourseValue);
        }

        /// <summary>
        /// The ApplyJob
        /// </summary>
        /// <param name="selectedJob">The selectedJob<see cref="Job"/></param>
        /// <returns>The <see cref="Task{JobApplyStatus}"/></returns>
        public async Task<JobApplyStatus> ApplyJob(Job selectedJob)
        {
            IServiceJobManager serviceJobManager = ServiceJobManager.Instance;
            return await serviceJobManager.ApplyJob(selectedJob);
        }

        //Only those courses a user has registered for
        /// <summary>
        /// The GetAllCourses
        /// </summary>
        /// <returns>The <see cref="Task{List{Course}}"/></returns>
        public async Task<List<Course>> GetAllCourses()
        {
            IServiceCourseManager servicCourseManager = ServiceCourseManager.Instance;
            return await servicCourseManager.GetAllCourses();
        }

        /// <summary>
        /// The GetRegisteredCategoriesData
        /// </summary>
        /// <returns>The <see cref="Task{List{Category}}"/></returns>
        public async Task<List<Category>> GetRegisteredCategoriesData()
        {
            IServiceCourseManager servicCourseManager = ServiceCourseManager.Instance;
            return await servicCourseManager.GetRegisteredCategoriesData();
        }

        /// <summary>
        /// Gets search results from service.
        /// </summary>
        /// <param name="searchString">The search string.</param>
        /// <returns>Response model object with required results</returns>
        public async Task<CKBSearchResponse> GetCKBSearchResults(string searchString)
        {
            IServiceCourseManager servicCourseManager = ServiceCourseManager.Instance;
            return await servicCourseManager.GetCKBSearchResults(searchString);
        }

        /// <summary>
        /// The GetCourseDetails
        /// </summary>
        public void GetCourseDetails()
        {
            IServiceCourseManager servicCourseManager = ServiceCourseManager.Instance;
            servicCourseManager.GetCourseDetails();
        }

        /// <summary>
        /// The SetCourseComplete
        /// </summary>
        public void SetCourseComplete()
        {
            IServiceCourseManager servicCourseManager = ServiceCourseManager.Instance;
            servicCourseManager.SetCourseComplete();
        }

        /// <summary>
        /// The DownloadCourse
        /// </summary>
        void IServiceConfigurationManager.DownloadCourse()
        {
            IServiceCourseManager servicCourseManager = ServiceCourseManager.Instance;
            servicCourseManager.DownloadCourse();
        }

        /// <summary>
        /// The UpdateCourseModuleStatus
        /// </summary>
        /// <param name="list">The list<see cref="ModulesList"/></param>
        /// <returns>The <see cref="Task{CourseModuleResponseList}"/></returns>
        public async Task<CourseModuleResponseList> UpdateCourseModuleStatus(ModulesList list)
        {
            IServiceCourseManager servicCourseManager = ServiceCourseManager.Instance;
            return await servicCourseManager.UpdateCourseModuleStatus(list);
        }

        /// <summary>Gets the content of the course meta.</summary>
        /// <param name="courseId">The course identifier.</param>
        /// <returns>Task<CourseMetaContent></returns>
        public async Task<CourseMetaContent> GetCourseMetaContent(int courseId)
        {
            IServiceCourseManager servicCourseManager = ServiceCourseManager.Instance;
            return await servicCourseManager.GetCourseMetaDataAsync(courseId);
        }

        /// <summary>
        /// The GetVideoLessonCourseToken
        /// </summary>
        /// <param name="courseId">The courseId<see cref="int"/></param>
        /// <returns>The <see cref="Task{string}"/></returns>
        public async Task<string> GetVideoLessonCourseToken(int courseId)
        {
            try
            {
                IServiceCourseManager serviceCourseManager = ServiceCourseManager.Instance;
                return (await serviceCourseManager.GetVideoLessonCourseToken(courseId));
            }
            catch (Exception)
            {
                throw;
            }
        }

        /// <summary>
        /// The GetLessonDetails
        /// </summary>
        /// <param name="Id">The Id<see cref="int"/></param>
        /// <returns>The <see cref="List{Lesson}"/></returns>
        public List<Lesson> GetLessonDetails(int Id)
        {
            IServiceLessonManager servicLessonManager = ServiceLessonManager.Instance;
            return servicLessonManager.GetLessonDetails(Id);
        }

        /// <summary>
        /// The GetAllDownloadedLessons
        /// </summary>
        /// <returns>The <see cref="List{Lesson}"/></returns>
        public List<Lesson> GetAllDownloadedLessons()
        {
            IServiceLessonManager servicLessonManager = ServiceLessonManager.Instance;
            return servicLessonManager.GetAllDownloadedLessons();
        }

        /// <summary>
        /// The SetLessonComplete
        /// </summary>
        public void SetLessonComplete()
        {
            IServiceLessonManager servicLessonManager = ServiceLessonManager.Instance;
            servicLessonManager.SetLessonComplete();
        }

        /// <summary>
        /// The DownloadLesson
        /// </summary>
        /// <param name="Id">The Id<see cref="int"/></param>
        public void DownloadLesson(int Id)
        {
            IServiceLessonManager servicLessonManager = ServiceLessonManager.Instance;
            servicLessonManager.DownloadLesson(Id);
        }

        /// <summary>
        /// The GetValidBlobUrl
        /// </summary>
        /// <param name="lessonBlobUrl">The lessonBlobUrl<see cref="string"/></param>
        /// <param name="lessonId">The lessonId<see cref="int"/></param>
        /// <returns>The <see cref="Task{string}"/></returns>
        public Task<string> GetValidBlobUrl(string lessonBlobUrl, int lessonId)
        {
            IServiceLessonManager servicLessonManager = ServiceLessonManager.Instance;
            return servicLessonManager.GetValidBlobUrl(lessonBlobUrl, lessonId);
        }

        /// <summary>
        /// The GetAllLessonValidBlobUrl
        /// </summary>
        /// <param name="courseId">The courseId<see cref="int"/></param>
        /// <returns>The <see cref="Task{List{Lesson}}"/></returns>
        public async Task<List<Lesson>> GetAllLessonValidBlobUrl(int courseId)
        {
            IServiceLessonManager servicLessonManager = ServiceLessonManager.Instance;
            return (await servicLessonManager.GetAllLessonValidBlobUrl(courseId));
        }

        /// <summary>
        /// The GetAllOrganizations
        /// </summary>
        public void GetAllOrganizations()
        {
            IServiceOrgManager servicOrganizationManager = ServiceOrganizationManager.Instance;
            servicOrganizationManager.GetAllOrganizations();
        }

        /// <summary>
        /// The GetOrganizationDetails
        /// </summary>
        /// <param name="Id">The Id<see cref="int"/></param>
        public void GetOrganizationDetails(int Id)
        {
            IServiceOrgManager servicOrganizationManager = ServiceOrganizationManager.Instance;
            servicOrganizationManager.GetOrganizationDetails(Id);
        }

        /// <summary>
        /// The SetOrganizationDetails
        /// </summary>
        /// <param name="organization">The organization<see cref="Category"/></param>
        public void SetOrganizationDetails(Category organization)
        {
            IServiceOrgManager servicOrganizationManager = ServiceOrganizationManager.Instance;
            servicOrganizationManager.SetOrganizationDetails(organization);
        }

        /// <summary>
        /// The GetAllCourseContent
        /// </summary>
        /// <param name="courseObj">The courseObj<see cref="Course"/></param>
        /// <returns>The <see cref="CourseContent"/></returns>
        public Task<CourseContent> GetAllCourseContent(Course courseObj)
        {
            IServiceCourseContentManager serviceCourseContentManager = ServiceCourseContentManager.Instance;
            return serviceCourseContentManager.GetAllCourseContent(courseObj);
        }

        /// <summary>
        /// The GetForumCommentsForLesson
        /// </summary>
        /// <param name="lessonId">The lessonId<see cref="int"/></param>
        /// <returns>The <see cref="Task{List{ForumComment}}"/></returns>
        public Task<List<ForumComment>> GetForumCommentsForLesson(int lessonId)
        {
            IServiceForumManager serviceForumManager = ServiceForumManager.Instance;
            return serviceForumManager.GetForumCommentsForLesson(lessonId);
        }

        /// <summary>
        /// The SubmitForumCommentForLesson
        /// </summary>
        /// <param name="lessonId">The lessonId<see cref="int"/></param>
        /// <param name="postMessage">The postMessage<see cref="string"/></param>
        /// <param name="parentPost">The parentPost<see cref="string"/></param>
        /// <returns>The <see cref="Task{ForumComment}"/></returns>
        public Task<ForumComment> SubmitForumCommentForLesson(int lessonId, string postMessage, string parentPost)
        {
            IServiceForumManager serviceForumManager = ServiceForumManager.Instance;
            return serviceForumManager.SubmitForumCommentForLesson(lessonId, postMessage, parentPost);
        }

        /// <summary>
        /// The SubmitReplyCommentForLesson
        /// </summary>
        /// <param name="lessonId">The lessonId<see cref="int"/></param>
        /// <param name="postMessage">The postMessage<see cref="string"/></param>
        /// <param name="parentPost">The parentPost<see cref="string"/></param>
        /// <returns>The <see cref="Task{Reply}"/></returns>
        public Task<Reply> SubmitReplyCommentForLesson(int lessonId, string postMessage, string parentPost)
        {
            IServiceForumManager serviceForumManager = ServiceForumManager.Instance;
            return serviceForumManager.SubmitReplyCommentForLesson(lessonId, postMessage, parentPost);
        }

        /// <summary>
        /// Refresh token
        /// </summary>
        /// <param name="identityProvider">Identity provider</param>
        /// <param name="refreshToken">Refresh token</param>
        /// <returns>New token obtained</returns>
        public Task<TokenRefreshResponse> RefreshToken(IdentityProvider identityProvider, string refreshToken)
        {
            IServiceAuthenticationManager serviceAuthenticationManager = new ServiceAuthenticationManager(identityProvider);
            return serviceAuthenticationManager.RefreshToken(refreshToken);
        }

        /// <summary>
        /// Gets all unregistered courses.
        /// </summary>
        /// <returns></returns>
        public Task<List<Category>> GetUnRegisteredCategoriesData()
        {
            IServiceCourseRegistrationManager serviceCourseRegistrationManager = ServiceCourseRegistrationManager.Instance;
            return serviceCourseRegistrationManager.GetAllUnRegisteredCourses();
        }

        /// <summary>
        /// Registers the course.
        /// </summary>
        /// <param name="courseData">The course data.</param>
        /// <returns>The <see cref="Task{Status}"/></returns>
        public Task<Status> RegisterCourse(Course courseData)
        {
            IServiceCourseRegistrationManager serviceCourseRegistrationManager = ServiceCourseRegistrationManager.Instance;
            return serviceCourseRegistrationManager.RegisterCourse(courseData);
        }

        /// <summary>
        /// The GetAllNotificationsForUser
        /// </summary>
        /// <param name="adminOnlyNotifications">The adminOnlyNotifications<see cref="bool"/></param>
        /// <param name="retrieveAnnouncementsOnly">The retrieveAnnouncementsOnly<see cref="bool"/></param>
        /// <returns>The <see cref="Task{List{Notification}}"/></returns>
        public async Task<List<Notification>> GetAllNotificationsForUser(bool adminOnlyNotifications, bool retrieveAnnouncementsOnly)
        {
            IServiceNotificationManager notificationManager = ServiceNotificationManager.Instance;
            return (await notificationManager.GetAllNotificationsForUser(adminOnlyNotifications, retrieveAnnouncementsOnly));
        }

        /// <summary>
        /// The GetNotificationsForUser
        /// </summary>
        /// <param name="createdBefore">The createdBefore<see cref="DateTime"/></param>
        /// <param name="adminOnlyNotifications">The adminOnlyNotifications<see cref="bool"/></param>
        /// <param name="retrieveAnnouncementsOnly">The retrieveAnnouncementsOnly<see cref="bool"/></param>
        /// <returns>The <see cref="Task{NotificationServiceResponseEntity}"/></returns>
        public async Task<NotificationServiceResponseEntity> GetNotificationsForUser(DateTime createdBefore, bool adminOnlyNotifications, bool retrieveAnnouncementsOnly)
        {
            IServiceNotificationManager notificationManager = ServiceNotificationManager.Instance;
            return (await notificationManager.GetNotificationsForUser(createdBefore, adminOnlyNotifications, retrieveAnnouncementsOnly));
        }

        /// <summary>
        /// The UpdateNotificationStatus
        /// </summary>
        /// <param name="notificationStatusUpdates">The notificationStatusUpdates<see cref="List{NotificationStatusUpdate}"/></param>
        /// <returns>The <see cref="Task{List{NotificationStatusUpdateResponse}}"/></returns>
        public async Task<List<NotificationStatusUpdateResponse>> UpdateNotificationStatus(List<NotificationStatusUpdate> notificationStatusUpdates)
        {
            IServiceNotificationManager notificationManager = ServiceNotificationManager.Instance;
            return (await notificationManager.UpdateNotificationStatus(notificationStatusUpdates));
        }
    }
}
