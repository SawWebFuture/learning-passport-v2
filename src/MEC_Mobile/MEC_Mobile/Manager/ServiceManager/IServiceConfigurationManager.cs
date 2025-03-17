// ***********************************************************************
// <copyright file="IServiceConfigurationManager.cs" 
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
    /// Defines the <see cref="IServiceConfigurationManager" />
    /// </summary>
    public interface IServiceConfigurationManager : IServiceCourseContentManager, IServiceLoginManager
    {
        /// <summary>
        /// The SubmitAnswersToQuiz
        /// </summary>
        /// <param name="quizId">The quizId<see cref="int"/></param>
        /// <param name="submitAnswers">The submitAnswers<see cref="List{SubmitAnswer}"/></param>
        /// <returns>The <see cref="Task{SubmitQuizResponse}"/></returns>
        Task<SubmitQuizResponse> SubmitAnswersToQuiz(int quizId, List<SubmitAnswer> submitAnswers);

        /// <summary>
        /// The UploadUserImageOnExamQuiz
        /// </summary>
        /// <param name="quizId">The quizId<see cref="int"/></param>
        /// <param name="imageDataStreamList">The imageDataStreamList<see cref="List{Stream}"/></param>
        /// <returns>The <see cref="Task{Status}"/></returns>
        Task<Status> UploadUserImageOnExamQuiz(int quizId, List<Stream> imageDataStreamList);

        /// <summary>
        /// The GetAllCourses
        /// </summary>
        /// <returns>The <see cref="Task{List{Course}}"/></returns>
        Task<List<Course>> GetAllCourses();

        /// <summary>
        /// The GetRegisteredCategoriesData
        /// </summary>
        /// <returns>The <see cref="Task{List{Category}}"/></returns>
        Task<List<Category>> GetRegisteredCategoriesData();

        /// <summary>
        /// Gets search results from service.
        /// </summary>
        /// <param name="searchString">The search string.</param>
        /// <returns>Response model object with required results</returns>
        Task<CKBSearchResponse> GetCKBSearchResults(string searchString);

        /// <summary>
        /// The GetCourseDetails
        /// </summary>
        void GetCourseDetails();

        /// <summary>
        /// The SetCourseComplete
        /// </summary>
        void SetCourseComplete();

        /// <summary>
        /// The DownloadCourse
        /// </summary>
        void DownloadCourse();

        /// <summary>
        /// The UpdateCourseModuleStatus
        /// </summary>
        /// <param name="list">The list<see cref="ModulesList"/></param>
        /// <returns>The <see cref="Task{CourseModuleResponseList}"/></returns>
        Task<CourseModuleResponseList> UpdateCourseModuleStatus(ModulesList list);

        /// <summary>
        /// Gets the content of the course meta.
        /// </summary>
        /// <param name="courseId">The course identifier.</param>
        /// <returns>Task<CourseMetaContent></returns>
        Task<CourseMetaContent> GetCourseMetaContent(int courseId);

        /// <summary>
        /// The GetAllJobs
        /// </summary>
        /// <param name="start">The start<see cref="int"/></param>
        /// <param name="count">The count<see cref="int"/></param>
        /// <returns>The <see cref="Task{List{Job}}"/></returns>
        Task<List<Job>> GetAllJobs(int start, int count);

        /// <summary>
        /// The GetJobDetails
        /// </summary>
        /// <param name="Id">The Id<see cref="int"/></param>
        /// <returns>The <see cref="List{Lesson}"/></returns>
        List<Lesson> GetJobDetails(int Id);

        /// <summary>
        /// The SetJobDetails
        /// </summary>
        /// <param name="Job">The Job<see cref="Model.Job"/></param>
        /// <param name="CourseValue">The CourseValue<see cref="int"/></param>
        void SetJobDetails(Model.Job Job, int CourseValue);

        /// <summary>
        /// The SetJobDetails
        /// </summary>
        /// <param name="Job">The Job<see cref="List{Model.Job}"/></param>
        /// <param name="CourseValue">The CourseValue<see cref="int"/></param>
        void SetJobDetails(List<Model.Job> Job, int CourseValue);

        /// <summary>
        /// The ApplyJob
        /// </summary>
        /// <param name="selectedJob">The selectedJob<see cref="Job"/></param>
        /// <returns>The <see cref="Task{JobApplyStatus}"/></returns>
        Task<JobApplyStatus> ApplyJob(Job selectedJob);

        /// <summary>
        /// The GetLessonDetails
        /// </summary>
        /// <param name="Id">The Id<see cref="int"/></param>
        /// <returns>The <see cref="List{Lesson}"/></returns>
        List<Lesson> GetLessonDetails(int Id);

        /// <summary>
        /// The GetAllDownloadedLessons
        /// </summary>
        /// <returns>The <see cref="List{Lesson}"/></returns>
        List<Lesson> GetAllDownloadedLessons();

        /// <summary>
        /// The SetLessonComplete
        /// </summary>
        void SetLessonComplete();

        /// <summary>
        /// The DownloadLesson
        /// </summary>
        /// <param name="Id">The Id<see cref="int"/></param>
        void DownloadLesson(int Id);

        /// <summary>
        /// The GetValidBlobUrl
        /// </summary>
        /// <param name="lessonBlobUrl">The lessonBlobUrl<see cref="string"/></param>
        /// <param name="lessonId">The lessonId<see cref="int"/></param>
        /// <returns>The <see cref="Task{string}"/></returns>
        Task<string> GetValidBlobUrl(string lessonBlobUrl, int lessonId);

        /// <summary>
        /// The GetAllLessonValidBlobUrl
        /// </summary>
        /// <param name="courseId">The courseId<see cref="int"/></param>
        /// <returns>The <see cref="Task{List{Lesson}}"/></returns>
        Task<List<Lesson>> GetAllLessonValidBlobUrl(int courseId);

        /// <summary>
        /// The GetVideoLessonCourseToken
        /// </summary>
        /// <param name="courseId">The courseId<see cref="int"/></param>
        /// <returns>The <see cref="Task{string}"/></returns>
        Task<string> GetVideoLessonCourseToken(int courseId);

        /// <summary>
        /// The GetAllOrganizations
        /// </summary>
        void GetAllOrganizations();

        /// <summary>
        /// The GetOrganizationDetails
        /// </summary>
        /// <param name="Id">The Id<see cref="int"/></param>
        void GetOrganizationDetails(int Id);

        /// <summary>
        /// The SetOrganizationDetails
        /// </summary>
        /// <param name="organization">The organization<see cref="Model.Category"/></param>
        void SetOrganizationDetails(Model.Category organization);

        /// <summary>
        /// The GetForumCommentsForLesson
        /// </summary>
        /// <param name="lessonId">The lessonId<see cref="int"/></param>
        /// <returns>The <see cref="Task{List{ForumComment}}"/></returns>
        Task<List<ForumComment>> GetForumCommentsForLesson(int lessonId);

        /// <summary>
        /// The SubmitForumCommentForLesson
        /// </summary>
        /// <param name="lessonId">The lessonId<see cref="int"/></param>
        /// <param name="postMessage">The postMessage<see cref="string"/></param>
        /// <param name="parentPost">The parentPost<see cref="string"/></param>
        /// <returns>The <see cref="Task{ForumComment}"/></returns>
        Task<ForumComment> SubmitForumCommentForLesson(int lessonId, string postMessage, string parentPost);

        /// <summary>
        /// The SubmitReplyCommentForLesson
        /// </summary>
        /// <param name="lessonId">The lessonId<see cref="int"/></param>
        /// <param name="postMessage">The postMessage<see cref="string"/></param>
        /// <param name="parentPost">The parentPost<see cref="string"/></param>
        /// <returns>The <see cref="Task{Reply}"/></returns>
        Task<Reply> SubmitReplyCommentForLesson(int lessonId, string postMessage, string parentPost);

        /// <summary>
        /// Refresh token
        /// </summary>
        /// <param name="identityProvider">Identity provider</param>
        /// <param name="refreshToken">Refresh token</param>
        /// <returns>New token obtained</returns>
        Task<TokenRefreshResponse> RefreshToken(IdentityProvider identityProvider, string refreshToken);

        /// <summary>
        /// The GetUserProfileDetailsFromAPI
        /// </summary>
        /// <returns>The <see cref="Task{List{UserProfileItem}}"/></returns>
        Task<List<UserProfileItem>> GetUserProfileDetailsFromAPI();

        /// <summary>
        /// The UpdateUserDetailsAPI
        /// </summary>
        /// <param name="userProfile">The userProfile<see cref="List{UserProfileItem}"/></param>
        /// <returns>The <see cref="Task{Status}"/></returns>
        Task<Status> UpdateUserDetailsAPI(List<UserProfileItem> userProfile);

        /// <summary>
        /// The UpdateProfilePictureAPI
        /// </summary>
        /// <param name="profilePicData">The profilePicData<see cref="ProfilePicture"/></param>
        /// <returns>The <see cref="Task{string}"/></returns>
        Task<string> UpdateProfilePictureAPI(ProfilePicture profilePicData);

        /// <summary>
        /// Gets all unregistered courses.
        /// </summary>
        /// <returns>The <see cref="Task{List{Category}}"/></returns>
        Task<List<Category>> GetUnRegisteredCategoriesData();

        /// <summary>
        /// Registers the course.
        /// </summary>
        /// <param name="courseData">The course data.</param>
        /// <returns>The <see cref="Task{Status}"/></returns>
        Task<Status> RegisterCourse(Course courseData);

        /// <summary>
        /// The GetCertificateFromService
        /// </summary>
        /// <param name="CourseId">The CourseId<see cref="int"/></param>
        /// <returns>The <see cref="Task{string}"/></returns>
        Task<string> GetCertificateFromService(int CourseId);

        /// <summary>
        /// The GetCertificatesAchieved
        /// </summary>
        void GetCertificatesAchieved();

        /// <summary>
        /// The GetAllNotificationsForUser
        /// </summary>
        /// <param name="adminOnlyNotifications">The adminOnlyNotifications<see cref="bool"/></param>
        /// <param name="retrieveAnnouncementsOnly">The retrieveAnnouncementsOnly<see cref="bool"/></param>
        /// <returns>The <see cref="Task{List{Notification}}"/></returns>
        Task<List<Notification>> GetAllNotificationsForUser(bool adminOnlyNotifications, bool retrieveAnnouncementsOnly);

        /// <summary>
        /// The GetNotificationsForUser
        /// </summary>
        /// <param name="createdBefore">The createdBefore<see cref="DateTime"/></param>
        /// <param name="adminOnlyNotifications">The adminOnlyNotifications<see cref="bool"/></param>
        /// <param name="retrieveAnnouncementsOnly">The retrieveAnnouncementsOnly<see cref="bool"/></param>
        /// <returns>The <see cref="Task{NotificationServiceResponseEntity}"/></returns>
        Task<NotificationServiceResponseEntity> GetNotificationsForUser(DateTime createdBefore, bool adminOnlyNotifications, bool retrieveAnnouncementsOnly);

        /// <summary>
        /// The UpdateNotificationStatus
        /// </summary>
        /// <param name="notificationStatusUpdates">The notificationStatusUpdates<see cref="List{NotificationStatusUpdate}"/></param>
        /// <returns>The <see cref="Task{List{NotificationStatusUpdateResponse}}"/></returns>
        Task<List<NotificationStatusUpdateResponse>> UpdateNotificationStatus(List<NotificationStatusUpdate> notificationStatusUpdates);
    }
}
