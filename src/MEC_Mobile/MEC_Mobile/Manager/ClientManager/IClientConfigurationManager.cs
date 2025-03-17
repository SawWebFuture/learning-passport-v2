// ***********************************************************************
// <copyright file="IClientConfigurationManager.cs" 
//    company="Microsoft Corporation">
//    (c) © 2013 Microsoft Corporation. All rights reserved.
// </copyright>
// <summary></summary>
// ***********************************************************************;

namespace MEC_Mobile.Manager.ClientManager
{
    using System;
    using System.Collections.Generic;
    using System.Threading.Tasks;
    using MEC_Mobile.Model;
    using MEC_Mobile.Model.CKBModels;
    using MEC_Mobile.Model.T;
    using static MEC_Mobile.Helpers.EnumHelper;
    using static MEC_Mobile.Manager.ClientManager.ClientConstants;

    /// <summary>
    /// Defines the <see cref="IClientConfigurationManager" />
    /// </summary>
    public interface IClientConfigurationManager : IClientLoginManager
    {
        /// <summary>
        /// Gets the quiz questions.
        /// </summary>
        /// <param name="quizId">The quiz identifier.</param>
        /// <param name="callback">The callback.</param>
        void GetQuizQuestions(int quizId, ClientConstants.QuizQuestionsResponseListener callback);

        /// <summary>
        /// Uns the register get quiz questions.
        /// </summary>
        /// <param name="callback">The callback.</param>
        void UnRegisterGetQuizQuestions(ClientConstants.QuizQuestionsResponseListener callback);

        /// <summary>
        /// Gets the content of the course meta.
        /// </summary>
        /// <param name="getCourseMetaData">The get course meta data.</param>
        /// <param name="id">The identifier.</param>
        Task<CourseMetaContent> GetCourseMetaContent(int courseId);

        /// <summary>
        /// Submits the answers to quiz.
        /// </summary>
        /// <param name="quizId">The quiz identifier.</param>
        /// <param name="submitAnswers">The submit answers.</param>
        /// <param name="completionPercentage">The completionPercentage<see cref="double"/></param>
        /// <returns></returns>
        Task<SubmitQuizResponse> SubmitAnswersToQuiz(int quizId, List<SubmitAnswer> submitAnswers, double completionPercentage, int quizType);

        /// <summary>
        /// Saves the user quiz attempt.
        /// </summary>
        /// <param name="quizId">The quiz identifier.</param>
        /// <param name="submitAnswer">The submit answer.</param>
        /// <param name="completionPercentage">The completion percentage.</param>
        /// <returns></returns>
        Status SaveUserQuizAttempt(int quizId, List<SubmitAnswer> submitAnswer, double completionPercentage);

        /// <summary>
        /// Updates the user score.
        /// </summary>
        /// <param name="score">The score.</param>
        /// <param name="quizId">The quiz identifier.</param>
        void UpdateLocalUserScore(double score, int quizId);

        /// <summary>
        /// Updates the user attempts on exam quiz.
        /// </summary>
        /// <param name="userAttempts">The user attempts.</param>
        /// <param name="quizId">The quiz identifier.</param>
        void UpdateExamAttempts(int userAttempts, int quizId);

        /// <summary>
        /// Uploads the user image on exam quiz.
        /// </summary>
        /// <param name="quizId">The quiz identifier.</param>
        /// <returns></returns>
        Task<Status> UploadUserImageOnExamQuiz(int quizId);

        /// <summary>
        /// Gets the number of quiz questions.
        /// </summary>
        /// <param name="quizId">The quiz identifier.</param>
        /// <returns></returns>
        int GetNumberOfQuizQuestions(int quizId);

        /// <summary>
        /// Deletes the temporary user images for exam.
        /// </summary>
        void DeleteTempUserImagesForExam();

        /// <summary>
        /// The GetAllJobs
        /// </summary>
        /// <param name="start">The start<see cref="int"/></param>
        /// <param name="count">The count<see cref="int"/></param>
        /// <param name="callback">The callback<see cref="ClientConstants.JobResponseListener"/></param>
        /// <returns>The <see cref="Task"/></returns>
        Task GetAllJobs(int start, int count, ClientConstants.JobResponseListener callback);

        /// <summary>
        /// The GetJobDetails
        /// </summary>
        /// <param name="Id">The Id<see cref="int"/></param>
        /// <returns>The <see cref="List{Job}"/></returns>
        List<Job> GetJobDetails(int Id);

        /// <summary>
        /// The ApplyJob
        /// </summary>
        /// <param name="selectedJob">The selectedJob<see cref="Job"/></param>
        /// <returns>The <see cref="Task{JobApplyStatus}"/></returns>
        Task<JobApplyStatus> ApplyJob(Job selectedJob);

        /// <summary>
        /// The RegisterJobResponseListener
        /// </summary>
        /// <param name="callBack">The callBack<see cref="ClientConstants.JobResponseListener"/></param>
        void RegisterJobResponseListener(ClientConstants.JobResponseListener callBack);

        /// <summary>
        /// The UnregisterJobResponseListener
        /// </summary>
        /// <param name="callBack">The callBack<see cref="ClientConstants.JobResponseListener"/></param>
        void UnregisterJobResponseListener(ClientConstants.JobResponseListener callBack);

        /// <summary>
        /// The GetUserStatus
        /// </summary>
        /// <returns>The <see cref="Task{ClientConstants.ClientConfigUserResponse}"/></returns>
        Task<ClientConstants.ClientConfigUserResponse> GetUserStatus();

        /// <summary>
        /// The GetRegisteredCourses
        /// </summary>
        /// <param name="callback">The callback<see cref="ClientConstants.CourseResponseListener"/></param>
        /// <returns>The <see cref="Task{bool}"/></returns>
        Task<bool> GetRegisteredCourses(ClientConstants.CourseResponseListener callback);

        /// <summary>
        /// The DownloadCourse
        /// </summary>
        void DownloadCourse();

        /// <summary>
        /// The UnRegisterCourseListener
        /// </summary>
        /// <param name="callback">The callback<see cref="ClientConstants.CourseResponseListener"/></param>
        void UnRegisterCourseListener(ClientConstants.CourseResponseListener callback);

        /// <summary>
        /// The SetCourseDetails
        /// </summary>
        /// <param name="course">The course<see cref="Model.Course"/></param>
        /// <param name="OrganizationValue">The OrganizationValue<see cref="int"/></param>
        void SetCourseDetails(Model.Course course, int OrganizationValue);

        /// <summary>
        /// The SetCourseDetails
        /// </summary>
        /// <param name="courses">The courses<see cref="List{Model.Course}"/></param>
        /// <param name="OrganizationValue">The OrganizationValue<see cref="int"/></param>
        void SetCourseDetails(List<Model.Course> courses, int OrganizationValue);

        /// <summary>
        /// The UpdateCourseModuleStatus
        /// </summary>
        /// <param name="list">The list<see cref="ModulesList"/></param>
        /// <returns>The <see cref="Task{CourseCompletionPercentageResponse}"/></returns>
        Task<CourseCompletionPercentageResponse> UpdateCourseModuleStatus(ModulesList list);

        /// <summary>
        /// The GetRegisteredLocalCourses
        /// </summary>
        /// <param name="callback">The callback<see cref="ClientConstants.CourseResponseListener"/></param>
        /// <returns>The <see cref="Task{bool}"/></returns>
        Task<bool> GetRegisteredLocalCourses(ClientConstants.CourseResponseListener callback);

        /// <summary>
        /// Gets the course by identifier.
        /// </summary>
        /// <param name="courseId">The course identifier.</param>
        /// <returns></returns>
        Course GetCourseDetails(int courseId);

        /// <summary>
        /// The UnRegisterLessonListener
        /// </summary>
        /// <param name="callback">The callback<see cref="ClientConstants.LessonResponseListener"/></param>
        void UnRegisterLessonListener(ClientConstants.LessonResponseListener callback);

        /// <summary>
        /// The GetAllDownloadedLessons
        /// </summary>
        /// <param name="callBack">The callBack<see cref="ClientConstants.DownloadLessonsResponseListener"/></param>
        void GetAllDownloadedLessons(ClientConstants.DownloadLessonsResponseListener callBack);

        /// <summary>
        /// The UnRegisterDownloadLessonResponseListener
        /// </summary>
        /// <param name="callback">The callback<see cref="ClientConstants.DownloadCourseItemResponseListener"/></param>
        void UnRegisterDownloadLessonResponseListener(ClientConstants.DownloadCourseItemResponseListener callback);

        /// <summary>
        /// The DownloadLesson
        /// </summary>
        /// <param name="lesson">The lesson<see cref="Lesson"/></param>
        /// <param name="_courseId">The _courseId<see cref="int"/></param>
        /// <param name="lessonName">The lessonName<see cref="string"/></param>
        /// <param name="callBack">The callBack<see cref="ClientConstants.LessonDownloadListener"/></param>
        /// <param name="progressCallback">The progressCallback<see cref="ClientConstants.LessonDownloadProgressListener"/></param>
        /// <returns>The <see cref="bool"/></returns>
        bool DownloadLesson(Lesson lesson, int _courseId, string lessonName, ClientConstants.LessonDownloadListener callBack, ClientConstants.LessonDownloadProgressListener progressCallback);

        /// <summary>
        /// The RegisterDownloadListener
        /// </summary>
        /// <param name="callBack">The callBack<see cref="ClientConstants.LessonDownloadListener"/></param>
        void RegisterDownloadListener(ClientConstants.LessonDownloadListener callBack);

        /// <summary>
        /// The UnregisterDownloadListener
        /// </summary>
        /// <param name="callBack">The callBack<see cref="ClientConstants.LessonDownloadListener"/></param>
        void UnregisterDownloadListener(ClientConstants.LessonDownloadListener callBack);

        /// <summary>
        /// The RegisterDownloadProgressListener
        /// </summary>
        /// <param name="callBack">The callBack<see cref="ClientConstants.LessonDownloadProgressListener"/></param>
        void RegisterDownloadProgressListener(ClientConstants.LessonDownloadProgressListener callBack);

        /// <summary>
        /// The UnregisterDownloadProgressListener
        /// </summary>
        /// <param name="callBack">The callBack<see cref="ClientConstants.LessonDownloadProgressListener"/></param>
        void UnregisterDownloadProgressListener(ClientConstants.LessonDownloadProgressListener callBack);

        /// <summary>
        /// The OpenLesson
        /// </summary>
        /// <param name="lessonId">The lessonId<see cref="int"/></param>
        /// <param name="lessonUrl">The lessonUrl<see cref="string"/></param>
        /// <param name="lessonName">The lessonName<see cref="string"/></param>
        /// <param name="callBack">The callBack<see cref="ClientConstants.LessonPlayListener"/></param>
        /// <returns>The <see cref="bool"/></returns>
        bool OpenLesson(int lessonId, string lessonUrl, string lessonName, ClientConstants.LessonPlayListener callBack);

        /// <summary>
        /// The UnregisterLessonPlayerListener
        /// </summary>
        /// <param name="callBack">The callBack<see cref="ClientConstants.LessonPlayListener"/></param>
        void UnregisterLessonPlayerListener(ClientConstants.LessonPlayListener callBack);

        /// <summary>
        /// The SetLessonDetails
        /// </summary>
        /// <param name="Lesson">The Lesson<see cref="Model.Lesson"/></param>
        /// <param name="lessonId">The lessonId<see cref="int"/></param>
        void SetLessonDetails(Model.Lesson Lesson, int lessonId);

        /// <summary>
        /// The SetLessonDetails
        /// </summary>
        /// <param name="LessonList">The LessonList<see cref="List{Model.Lesson}"/></param>
        /// <param name="lessonId">The lessonId<see cref="int"/></param>
        void SetLessonDetails(List<Model.Lesson> LessonList, int lessonId);

        /// <summary>
        /// The IsLessonDownloading
        /// </summary>
        /// <param name="lessonId">The lessonId<see cref="int"/></param>
        /// <returns>The <see cref="bool"/></returns>
        bool IsLessonDownloading(int lessonId);

        /// <summary>
        /// The AddToDownloadingCache
        /// </summary>
        /// <param name="lessonId">The lessonId<see cref="int"/></param>
        void AddToDownloadingCache(int lessonId);

        /// <summary>
        /// The RemoveFromDownloadingCache
        /// </summary>
        /// <param name="lessonId">The lessonId<see cref="int"/></param>
        void RemoveFromDownloadingCache(int lessonId);

        /// <summary>
        /// The GetSecondaryContentOfLesson
        /// </summary>
        /// <param name="lessonId">The lessonId<see cref="int"/></param>
        /// <param name="callBack">The callBack<see cref="ClientConstants.LessonSecondaryContentResponseListener"/></param>
        void GetSecondaryContentOfLesson(int lessonId, ClientConstants.LessonSecondaryContentResponseListener callBack);

        /// <summary>
        /// The SetSecondaryContentDetails
        /// </summary>
        /// <param name="secondaryContentList">The secondaryContentList<see cref="List{SecondaryContent}"/></param>
        /// <param name="lessonId">The lessonId<see cref="int"/></param>
        void SetSecondaryContentDetails(List<SecondaryContent> secondaryContentList, int lessonId);

        /// <summary>
        /// The DeleteDownloadedLesson
        /// </summary>
        /// <param name="lesson">The lesson<see cref="Lesson"/></param>
        /// <param name="callBack">The callBack<see cref="ClientConstants.LessonDeleteListener"/></param>
        void DeleteDownloadedLesson(Lesson lesson, ClientConstants.LessonDeleteListener callBack);

        /// <summary>
        /// The GetValidBlobUrl
        /// </summary>
        /// <param name="lessonBlobUrl">The lessonBlobUrl<see cref="string"/></param>
        /// <param name="lessonId">The lessonId<see cref="int"/></param>
        /// <returns>The <see cref="Task{string}"/></returns>
        Task<string> GetValidBlobUrl(string lessonBlobUrl, int lessonId);

        /// <summary>
        /// The OpenLesson
        /// </summary>
        /// <param name="lessonId">The lessonId<see cref="int"/></param>
        /// <param name="lessonUrl">The lessonUrl<see cref="string"/></param>
        /// <param name="courseDBPrimaryKey">The courseDBPrimaryKey<see cref="int"/></param>
        /// <param name="lessonName">The lessonName<see cref="string"/></param>
        /// <param name="callBack">The callBack<see cref="ClientConstants.LessonPlayListener"/></param>
        /// <returns>The <see cref="Task{bool}"/></returns>
        Task<bool> OpenLesson(int lessonId, string lessonUrl, int courseDBPrimaryKey, string lessonName, ClientConstants.LessonPlayListener callBack);

        /// <summary>
        /// The UpdateCourseToken
        /// </summary>
        /// <param name="courseId">The courseId<see cref="int"/></param>
        /// <param name="token">The token<see cref="string"/></param>
        /// <param name="timestamp">The timestamp<see cref="double"/></param>
        void UpdateCourseToken(int courseId, string token, double timestamp);

        /// <summary>
        /// The GetVideoLessonCourseToken
        /// </summary>
        /// <param name="course">The course<see cref="Course"/></param>
        /// <returns>The <see cref="Task"/></returns>
        Task GetVideoLessonCourseToken(Course course);

        /// <summary>
        /// The GetLessonName
        /// </summary>
        /// <param name="lessonId">The lessonId<see cref="int"/></param>
        /// <returns>The <see cref="string"/></returns>
        string GetLessonName(int lessonId);

        /// <summary>
        /// The GetAllCategories
        /// </summary>
        void GetAllCategories();

        /// <summary>
        /// The GetCategoryDetails
        /// </summary>
        /// <param name="id">The id<see cref="int"/></param>
        void GetCategoryDetails(int id);

        /// <summary>
        /// The SetCategoryDetails
        /// </summary>
        /// <param name="category">The category<see cref="Model.Category"/></param>
        void SetCategoryDetails(Model.Category category);

        /// <summary>
        /// The SetAllCategoryDetails
        /// </summary>
        /// <param name="categoryList">The categoryList<see cref="List{Category}"/></param>
        void SetAllCategoryDetails(List<Category> categoryList);

        /// <summary>
        /// The GetCourseContentFromService
        /// </summary>
        /// <param name="courseId">The courseId<see cref="Course"/></param>
        /// <param name="callback">The callback<see cref="ClientConstants.CourseItemsListener"/></param>
        void GetCourseContentFromService(Course courseId, ClientConstants.CourseItemsListener callback);

        /// <summary>
        /// The GetAllDownloadedCourseItems
        /// </summary>
        /// <param name="callBack">The callBack<see cref="ClientConstants.DownloadCourseItemResponseListener"/></param>
        void GetAllDownloadedCourseItems(ClientConstants.DownloadCourseItemResponseListener callBack);

        /// <summary>
        /// The DeleteDownloadedCourseItem
        /// </summary>
        /// <param name="courseItem">The courseItem<see cref="CourseItem"/></param>
        /// <param name="callBack">The callBack<see cref="ClientConstants.CourseItemDeleteListener"/></param>
        void DeleteDownloadedCourseItem(CourseItem courseItem, ClientConstants.CourseItemDeleteListener callBack);

        /// <summary>
        /// The UnRegisterCourseItemListener
        /// </summary>
        /// <param name="callback">The callback<see cref="ClientConstants.CourseItemsListener"/></param>
        void UnRegisterCourseItemListener(ClientConstants.CourseItemsListener callback);

        /// <summary>
        /// The RegisterCourseItemListener
        /// </summary>
        /// <param name="callback">The callback<see cref="ClientConstants.CourseItemsListener"/></param>
        void RegisterCourseItemListener(ClientConstants.CourseItemsListener callback);

        /// <summary>
        /// The SyncOfflineLessonAndQuiz
        /// </summary>
        /// <returns>The <see cref="Task{Status}"/></returns>
        Task<Status> SyncOfflineLessonAndQuiz();

        /// <summary>
        /// The GetForumCommentsForLesson
        /// </summary>
        /// <param name="lessonId">The lessonId<see cref="int"/></param>
        /// <param name="callback">The callback<see cref="ClientConstants.ForumsDataListener"/></param>
        void GetForumCommentsForLesson(int lessonId, ClientConstants.ForumsDataListener callback);

        /// <summary>
        /// The SubmitForumCommentForLesson
        /// </summary>
        /// <param name="lessonId">The lessonId<see cref="int"/></param>
        /// <param name="postMessage">The postMessage<see cref="string"/></param>
        /// <param name="parentPost">The parentPost<see cref="string"/></param>
        /// <param name="callback">The callback<see cref="ClientConstants.SubmitForumsDataListener"/></param>
        void SubmitForumCommentForLesson(int lessonId, string postMessage, string parentPost, ClientConstants.SubmitForumsDataListener callback);

        /// <summary>
        /// The UnRegisterForumDataListener
        /// </summary>
        /// <param name="callback">The callback<see cref="ClientConstants.ForumsDataListener"/></param>
        void UnRegisterForumDataListener(ClientConstants.ForumsDataListener callback);

        /// <summary>
        /// The UnRegisterSubmitForumDataListener
        /// </summary>
        /// <param name="callback">The callback<see cref="ClientConstants.SubmitForumsDataListener"/></param>
        void UnRegisterSubmitForumDataListener(ClientConstants.SubmitForumsDataListener callback);

        /// <summary>
        /// The GetUnregisteredCategoriesData
        /// </summary>
        /// <param name="callback">The callback<see cref="ClientConstants.UnregisteredCourseDataResponseListener"/></param>
        void GetUnregisteredCategoriesData(ClientConstants.UnregisteredCourseDataResponseListener callback);

        /// <summary>
        /// Gets search results for specified search term.
        /// </summary>
        /// <param name="searchString">The search string.</param>
        /// <returns>Model object with required results</returns>
        Task<CKBSearchResponse> GetCKBSearchResults(string searchString);

        /// <summary>
        /// The UnregisterCategoriesListener
        /// </summary>
        /// <param name="callback">The callback<see cref="ClientConstants.UnregisteredCourseDataResponseListener"/></param>
        void UnregisterCategoriesListener(ClientConstants.UnregisteredCourseDataResponseListener callback);

        /// <summary>
        /// The RegisterCourse
        /// </summary>
        /// <param name="courseData">The courseData<see cref="Course"/></param>
        /// <returns>The <see cref="Task{Status}"/></returns>
        Task<Status> RegisterCourse(Course courseData, ClientConstants.UnregisteredCourseDataResponseListener callback);

        /// <summary>
        /// The InitializeDataBase
        /// </summary>
        void InitializeDataBase();

        /// <summary>
        /// The GetCertificateFromService
        /// </summary>
        /// <param name="courseObj">The courseObj<see cref="Course"/></param>
        /// <returns>The <see cref="Task{Tuple{Status, string}}"/></returns>
        Task<Tuple<Status, string>> GetCertificateFromService(Course courseObj);

        /// <summary>
        /// The GetCertificatesAchieved
        /// </summary>
        void GetCertificatesAchieved();

        /// <summary>
        /// The UpdateNotificationStatus
        /// </summary>
        /// <param name="notifications">The notifications<see cref="List{Notification}"/></param>
        void UpdateNotificationStatus(List<Notification> notifications);

        /// <summary>
        /// The GetNotifications
        /// </summary>
        /// <param name="createdBefore">The createdBefore<see cref="DateTime"/></param>
        /// <param name="callback">The callback<see cref="ClientConstants.NotificationDataListener"/></param>
        void GetNotifications(DateTime createdBefore, ClientConstants.NotificationDataListener callback);

        /// <summary>
        /// The GetAnnouncements
        /// </summary>
        /// <param name="createdBefore">The createdBefore<see cref="DateTime"/></param>
        /// <param name="callback">The callback<see cref="ClientConstants.AnnouncementDataListener"/></param>
        void GetAnnouncements(DateTime createdBefore, ClientConstants.AnnouncementDataListener callback);

        /// <summary>
        /// The SyncOfflineNotifications
        /// </summary>
        /// <returns>The <see cref="Task{Status}"/></returns>
        Task<Status> SyncOfflineNotifications();

        /// <summary>
        /// The GetUnreadNotificationsStatus
        /// </summary>
        /// <param name="callback">The callback<see cref="ClientConstants.NotificationStatusListener"/></param>
        void GetUnreadNotificationsStatus(ClientConstants.NotificationStatusListener callback);

        /// <summary>
        /// The GetUnreadAnnouncementsStatus
        /// </summary>
        /// <param name="callback">The callback<see cref="ClientConstants.AnnouncementStatusListener"/></param>
        void GetUnreadAnnouncementsStatus(ClientConstants.AnnouncementStatusListener callback);

        /// <summary>
        /// The GetNewNotifications
        /// </summary>
        /// <param name="callback">The callback<see cref="ClientConstants.NotificationStatusListener"/></param>
        void GetNewNotifications(ClientConstants.NotificationStatusListener callback);

        /// <summary>
        /// The GetNewAnnouncements
        /// </summary>
        /// <param name="callback">The callback<see cref="ClientConstants.AnnouncementStatusListener"/></param>
        void GetNewAnnouncements(ClientConstants.AnnouncementStatusListener callback);

        /// <summary>
        /// The UnregisterNotificationsListener
        /// </summary>
        /// <param name="callback">The callback<see cref="ClientConstants.NotificationDataListener"/></param>
        void UnregisterNotificationsListener(ClientConstants.NotificationDataListener callback);

        /// <summary>
        /// The UnregisterAnnouncementsListener
        /// </summary>
        /// <param name="callback">The callback<see cref="ClientConstants.AnnouncementDataListener"/></param>
        void UnregisterAnnouncementsListener(ClientConstants.AnnouncementDataListener callback);

        /// <summary>
        /// The SyncOfflineData
        /// </summary>
        /// <returns>The <see cref="Task{Status}"/></returns>
        Task<Status> SyncOfflineData();

        /// <summary>
        /// Gets the user profile details.
        /// </summary>
        /// <returns></returns>
        Task<Tuple<List<UserProfileItem>, Status>> GetUserProfileDetailsFromService(Action<Status> callback = null);

        /// <summary>
        /// The UpdateUserInfoFromService
        /// </summary>
        /// <param name="profileElem">The profileElem<see cref="List{UserProfileItem}"/></param>
        /// <returns>The <see cref="Task{List{UserProfileFields}}"/></returns>
        Task<Status> UpdateUserProfileDetailsAPI(List<UserProfileItem> profileElem);

        /// <summary>
        /// Gets the local user details.
        /// </summary>
        /// <returns>retuns the user profile </returns>
        List<UserProfileItem> GetUserProfileDetailsFromDB();

        /// <summary>
        /// The SetUserDetailsToLocalDB
        /// </summary>
        /// <param name="userProfileItems">The userProfileItems<see cref="List{UserProfileItem}"/></param>
        void SaveAndUpdateUserProfileDetailsInDB(List<UserProfileItem> userProfileItems);

        /// <summary>
        /// Updates the profile picture.
        /// </summary>
        /// <param name="profilePicData">The profile pic data.</param>
        /// <returns>returns the profile picture url</returns>
        Task<string> UpdateProfilePictureAPI(ProfilePicture profilePicData);

        /// <summary>
        /// Gets the course list from database.
        /// </summary>
        /// <returns>course list</returns>
        List<Course> GetAllCoursesFromDB();

        /// <summary>
        /// Checks the should allow download course from database.
        /// </summary>
        /// <returns></returns>
        int CheckShouldAllowDownloadCourseFromDB();

        /// <summary>
        /// Adds the course to download queue.
        /// </summary>
        /// <returns></returns>
        bool AddCourseToDownloadQueue(int courseId);

        /// <summary>
        /// Removes the course entry from download queue.
        /// </summary>
        /// <param name="course">The course.</param>
        /// <returns></returns>
        bool RemoveCourseEntryFromDownloadQueue(DownloadQueue course);
    }
}
