// ***********************************************************************
// <copyright file="IServiceRefitApi.cs" 
//    company="Microsoft Corporation">
//    (c) © 2013 Microsoft Corporation. All rights reserved.
// </copyright>
// <summary></summary>
// ***********************************************************************;

namespace MEC_Mobile.Manager.ServiceManager
{
    using System.Collections.Generic;
    using System.Net.Http;
    using System.Threading.Tasks;
    using MEC_Mobile.Model;
    using Refit;

    /// <summary>
    /// Defines the <see cref="IServiceRefitApi" />
    /// </summary>
    internal interface IServiceRefitApi
    {
        /// <summary>
        /// The GetOrganisations
        /// </summary>
        /// <returns>The <see cref="Task{List{Category}}"/></returns>
        [Get("/organizations/AllOrganizations")]
        Task<List<Category>> GetOrganisations();

        /// <summary>
        /// The GetOffersByOrgId
        /// </summary>
        /// <param name="orgId">The orgId<see cref="int"/></param>
        /// <returns>The <see cref="Task{List{Offer}}"/></returns>
        [Get("/organizations/{orgId}/Offers")]
        Task<List<Offer>> GetOffersByOrgId([AliasAs("orgId")] int orgId);

        /// <summary>
        /// The GetCourcesByOfferID
        /// </summary>
        /// <param name="offerID">The offerID<see cref="int"/></param>
        /// <returns>The <see cref="Task{List{Course}}"/></returns>
        [Get("/organizations/{offerId}/OfferProducts")]
        Task<List<Course>> GetCourcesByOfferID([AliasAs("offerId")] int offerID);

        /// <summary>
        /// The GetUserCourses
        /// </summary>
        /// <param name="MyCoursesUri">The MyCoursesUri<see cref="string"/></param>
        /// <param name="access_token">The access_token<see cref="string"/></param>
        /// <returns>The <see cref="Task{HttpResponseMessage}"/></returns>
        [Headers("Content-Type: application/json")]
        [Get("/{MyCoursesUri}")]
        Task<HttpResponseMessage> GetUserCourses(string MyCoursesUri, [Header("Authorization")] string access_token);


        /// <summary>Gets the course meta data.</summary>
        /// <param name="MyCourseDetails">My course details.</param>
        /// <param name="courseId">The course identifier.</param>
        /// <param name="access_token">The access token.</param>
        /// <returns></returns>
        [Headers("Content-Type: application/json")]
        [Get("/{MyCourseDetails}/{courseId}/Metadata")]
        Task<HttpResponseMessage> GetCourseMetaData(string MyCourseDetails, [AliasAs("courseId")] int courseId, [Header("Authorization")] string access_token);

        /// <summary>
        /// The GetUserProfileFields
        /// </summary>
        /// <param name="GetProfileFieldsUri">The GetProfileFieldsUri<see cref="string"/></param>
        /// <param name="access_token">The access_token<see cref="string"/></param>
        /// <returns>The <see cref="Task{HttpResponseMessage}"/></returns>
        [Headers("Content-Type: application/json")]
        [Get("/{GetProfileFieldsUri}")]
        Task<HttpResponseMessage> GetUserProfileFields(string GetProfileFieldsUri, [Header("Authorization")] string access_token);

        /// <summary>
        /// The GetUserProfileDetails
        /// </summary>
        /// <param name="GetProfileDataUri">The GetProfileDataUri<see cref="string"/></param>
        /// <param name="access_token">The access_token<see cref="string"/></param>
        /// <returns>The <see cref="Task{HttpResponseMessage}"/></returns>
        [Headers("Content-Type: application/json")]
        [Get("/{GetProfileDataUri}")]
        Task<HttpResponseMessage> GetUserProfileDetails(string GetProfileDataUri, [Header("Authorization")] string access_token);

        /// <summary>
        /// The UpdateUserProfileDetails
        /// </summary>
        /// <param name="UpdateProfileUri">The UpdateProfileUri<see cref="string"/></param>
        /// <param name="access_token">The access_token<see cref="string"/></param>
        /// <param name="body">The body<see cref="string"/></param>
        /// <returns>The <see cref="Task{HttpResponseMessage}"/></returns>
        [Headers("Content-Type: application/json")]
        [Put("/{UpdateProfileUri}")]
        Task<HttpResponseMessage> UpdateUserProfileDetails(string UpdateProfileUri, [Header("Authorization")] string access_token, [Body] string body);

        /// <summary>
        /// The UpdateUserProfilePicture
        /// </summary>
        /// <param name="UpdateProfilePicture">The UpdateProfilePicture<see cref="string"/></param>
        /// <param name="access_token">The access_token<see cref="string"/></param>
        /// <param name="stream">The stream<see cref="StreamPart"/></param>
        /// <returns>The <see cref="Task{HttpResponseMessage}"/></returns>
        [Multipart]
        [Post("/{UpdateProfilePicture}")]
        Task<HttpResponseMessage> UpdateUserProfilePicture(string UpdateProfilePicture, [Header("Authorization")] string access_token, [AliasAs("profileImageKey")] StreamPart stream);

        /// <summary>
        /// The UploadUserImageOnExamQuiz
        /// </summary>
        /// <param name="UploadUserImageOnExamQuiz">The UploadUserImageOnExamQuiz<see cref="string"/></param>
        /// <param name="quizId">The quizId<see cref="int"/></param>
        /// <param name="access_token">The access_token<see cref="string"/></param>
        /// <param name="stream">The stream<see cref="StreamPart"/></param>
        /// <returns>The <see cref="Task{HttpResponseMessage}"/></returns>
        [Multipart]
        [Post("/{UploadUserImageOnExamQuiz}/{quizId}/UserImages")]
        Task<HttpResponseMessage> UploadUserImageOnExamQuiz(string UploadUserImageOnExamQuiz, [AliasAs("quizId")] int quizId, [Header("Authorization")] string access_token, StreamPart stream);

        /// <summary>
        /// Gets search results from service.
        /// </summary>
        /// <param name="searchApi">The search API.</param>
        /// <param name="searchTerm">The search term.</param>
        /// <param name="access_token">The access token.</param>
        /// <returns>Response model object with required results</returns>
        [Headers("Content-Type: application/json")]
        [Get("/{searchApi}?search={searchTerm}")]
        Task<HttpResponseMessage> GetCKBSearchResults(string searchApi, [AliasAs("searchTerm")] string searchTerm, [Header("Authorization")] string access_token);

        /// <summary>
        /// The ApplyJob
        /// </summary>
        /// <param name="BasicJobApplicationApi">The BasicJobApplicationApi<see cref="string"/></param>
        /// <param name="access_token">The access_token<see cref="string"/></param>
        /// <param name="body">The body<see cref="string"/></param>
        /// <returns>The <see cref="Task{HttpResponseMessage}"/></returns>
        [Headers("Content-Type: application/json")]
        [Post("/{BasicJobApplicationApi}")]
        Task<HttpResponseMessage> ApplyJob(string BasicJobApplicationApi, [Header("Authorization")] string access_token, [Body] string body);

        /// <summary>
        /// The GetCourseQuizzes
        /// </summary>
        /// <param name="CourseQuizzesApi">The CourseQuizzesApi<see cref="string"/></param>
        /// <param name="courseId">The courseId<see cref="int"/></param>
        /// <returns>The <see cref="Task{string}"/></returns>
        [Get("/{CourseQuizzesApi}/{courseId}")]
        Task<string> GetCourseQuizzes(string CourseQuizzesApi, [AliasAs("courseId")] int courseId);

        /// <summary>
        /// The GetQuizQuestions
        /// </summary>
        /// <param name="QuizQuestionsApi">The QuizQuestionsApi<see cref="string"/></param>
        /// <param name="quizId">The quizId<see cref="int"/></param>
        /// <param name="access_token">The access_token<see cref="string"/></param>
        /// <returns>The <see cref="Task{string}"/></returns>
        [Get("/{QuizQuestionsApi}/{quizId}")]
        Task<string> GetQuizQuestions(string QuizQuestionsApi, [AliasAs("quizId")] int quizId, [Header("Authorization")] string access_token);

        /// <summary>
        /// The SubmitAnswersToQuiz
        /// </summary>
        /// <param name="SubmitAnswersApi">The SubmitAnswersApi<see cref="string"/></param>
        /// <param name="kcid">The kcid<see cref="int"/></param>
        /// <param name="access_token">The access_token<see cref="string"/></param>
        /// <param name="body">The body<see cref="string"/></param>
        /// <returns>The <see cref="Task{HttpResponseMessage}"/></returns>
        [Headers("Content-Type: application/json")]
        [Post("/{SubmitAnswersApi}/{kcid}/answer")]
        Task<HttpResponseMessage> SubmitAnswersToQuiz(string SubmitAnswersApi, [AliasAs("kcid")] int kcid, [Header("Authorization")] string access_token, [Body] string body);

        /// <summary>
        /// The UpdateCourseModuleStatus
        /// </summary>
        /// <param name="UpdateCourseModuleApi">The UpdateCourseModuleApi<see cref="string"/></param>
        /// <param name="access_token">The access_token<see cref="string"/></param>
        /// <param name="body">The body<see cref="string"/></param>
        /// <returns>The <see cref="Task{HttpResponseMessage}"/></returns>
        [Headers("Content-Type: application/json")]
        [Put("/{UpdateCourseModuleApi}")]
        Task<HttpResponseMessage> UpdateCourseModuleStatus(string UpdateCourseModuleApi, [Header("Authorization")] string access_token, [Body] string body);

        /// <summary>
        /// The GetCourseItems
        /// </summary>
        /// <param name="CourseItemUri">The CourseItemUri<see cref="string"/></param>
        /// <param name="courseId">The courseId<see cref="int"/></param>
        /// <param name="access_token">The access_token<see cref="string"/></param>
        /// <returns>The <see cref="Task{string}"/></returns>
        [Headers("Content-Type: application/json")]
        [Get("/{CourseItemUri}/{courseId}/Content")]
        Task<string> GetCourseItems(string CourseItemUri, [AliasAs("courseId")] int courseId, [Header("Authorization")] string access_token);

        /// <summary>
        /// The GetForumCommentsForLesson
        /// </summary>
        /// <param name="ForumCommentApi">The ForumCommentApi<see cref="string"/></param>
        /// <param name="lessonId">The lessonId<see cref="int"/></param>
        /// <param name="access_token">The access_token<see cref="string"/></param>
        /// <returns>The <see cref="Task{HttpResponseMessage}"/></returns>
        [Get("/{ForumCommentApi}/{lessonId}/forums")]
        Task<HttpResponseMessage> GetForumCommentsForLesson(string ForumCommentApi, [AliasAs("lessonId")] int lessonId, [Header("Authorization")] string access_token);

        /// <summary>
        /// The SubmitForumCommentForLesson
        /// </summary>
        /// <param name="SubmitForumCommentApi">The SubmitForumCommentApi<see cref="string"/></param>
        /// <param name="lessonId">The lessonId<see cref="int"/></param>
        /// <param name="access_token">The access_token<see cref="string"/></param>
        /// <param name="body">The body<see cref="string"/></param>
        /// <returns>The <see cref="Task{HttpResponseMessage}"/></returns>
        [Headers("Content-Type: application/json")]
        [Post("/{SubmitForumCommentApi}/{lessonId}/forums")]
        Task<HttpResponseMessage> SubmitForumCommentForLesson(string SubmitForumCommentApi, [AliasAs("lessonId")] int lessonId, [Header("Authorization")] string access_token, [Body] string body);

        /// <summary>
        /// The GetValidBlobUrl
        /// </summary>
        /// <param name="ValidateUriApi">The ValidateUriApi<see cref="string"/></param>
        /// <param name="lessonId">The lessonId<see cref="int"/></param>
        /// <param name="access_token">The access_token<see cref="string"/></param>
        /// <param name="body">The body<see cref="string"/></param>
        /// <returns>The <see cref="Task{HttpResponseMessage}"/></returns>
        [Headers("Content-Type: application/json")]
        [Post("/{ValidateUriApi}/{lessonId}/sasurl")]
        Task<HttpResponseMessage> GetValidBlobUrl(string ValidateUriApi, int lessonId, [Header("Authorization")] string access_token, [Body] string body);

        /// <summary>
        /// The GetAllLessonValidBlobUrl
        /// </summary>
        /// <param name="ValidateAllLessonUrlApi">The ValidateAllLessonUrlApi<see cref="string"/></param>
        /// <param name="courseId">The courseId<see cref="int"/></param>
        /// <param name="access_token">The access_token<see cref="string"/></param>
        /// <returns>The <see cref="Task{HttpResponseMessage}"/></returns>
        [Get("/{ValidateAllLessonUrlApi}/{courseId}/Lesson")]
        Task<HttpResponseMessage> GetAllLessonValidBlobUrl(string ValidateAllLessonUrlApi, [AliasAs("courseId")] int courseId, [Header("Authorization")] string access_token);

        /// <summary>
        /// The GetVideoLessonSecureToken
        /// </summary>
        /// <param name="VideoLessonSecureTokenApi">The VideoLessonSecureTokenApi<see cref="string"/></param>
        /// <param name="courseId">The courseId<see cref="int"/></param>
        /// <param name="access_token">The access_token<see cref="string"/></param>
        /// <returns>The <see cref="Task{HttpResponseMessage}"/></returns>
        [Get("/{VideoLessonSecureTokenApi}/{courseId}/Token")]
        Task<HttpResponseMessage> GetVideoLessonSecureToken(string VideoLessonSecureTokenApi, [AliasAs("courseId")] int courseId, [Header("Authorization")] string access_token);

        /// <summary>
        /// The SubmitPageViewEventAnalytics
        /// </summary>
        /// <param name="SubmitPageViewEventApi">The SubmitPageViewEventApi<see cref="string"/></param>
        /// <param name="access_token">The access_token<see cref="string"/></param>
        /// <param name="body">The body<see cref="string"/></param>
        /// <returns>The <see cref="Task{HttpResponseMessage}"/></returns>
        [Headers("Content-Type: application/json")]
        [Post("/{SubmitPageViewEventApi}")]
        Task<HttpResponseMessage> SubmitPageViewEventAnalytics(string SubmitPageViewEventApi, [Header("Authorization")] string access_token, [Body] string body);

        /// <summary>
        /// The RefreshToken
        /// </summary>
        /// <param name="RefreshTokenEndpoint">The RefreshTokenEndpoint<see cref="string"/></param>
        /// <param name="refreshToken">The refreshToken<see cref="string"/></param>
        /// <param name="identityProvider">The identityProvider<see cref="string"/></param>
        /// <returns>The <see cref="Task{HttpResponseMessage}"/></returns>
        [Headers]
        [Post("/{RefreshTokenEndpoint}/{identityProvider}")]
        Task<HttpResponseMessage> RefreshToken(string RefreshTokenEndpoint, [Body] string refreshToken, string identityProvider);

        /// <summary>
        /// The GetAllModuleCourses
        /// </summary>
        /// <param name="AllModulesCoursesDataUri">The AllModulesCoursesDataUri<see cref="string"/></param>
        /// <param name="access_token">The access_token<see cref="string"/></param>
        /// <returns>The <see cref="Task{HttpResponseMessage}"/></returns>
        [Get("/{AllModulesCoursesDataUri}")]
        Task<HttpResponseMessage> GetAllModuleCourses(string AllModulesCoursesDataUri, [Header("Authorization")] string access_token);

        /// <summary>
        /// The GetCoursesData
        /// </summary>
        /// <param name="CoursesDataUri">The CoursesDataUri<see cref="string"/></param>
        /// <param name="RegistrationStatus">The RegistrationStatus<see cref="string"/></param>
        /// <param name="access_token">The access_token<see cref="string"/></param>
        /// <returns>The <see cref="Task{HttpResponseMessage}"/></returns>
        [Get("/{CoursesDataUri}")]
        Task<HttpResponseMessage> GetCoursesData(string CoursesDataUri, [AliasAs("RegistrationStatus")] string RegistrationStatus, [Header("Authorization")] string access_token);

        /// <summary>
        /// The RegisterCourse
        /// </summary>
        /// <param name="RegisterCourseApi">The RegisterCourseApi<see cref="string"/></param>
        /// <param name="courseId">The courseId<see cref="int"/></param>
        /// <param name="access_token">The access_token<see cref="string"/></param>
        /// <returns>The <see cref="Task{HttpResponseMessage}"/></returns>
        [Post("/{RegisterCourseApi}/{courseId}/Register")]
        Task<HttpResponseMessage> RegisterCourse(string RegisterCourseApi, [AliasAs("courseId")] int courseId, [Header("Authorization")] string access_token);

        /// <summary>
        /// The GetCertificate
        /// </summary>
        /// <param name="GetCertificateApi">The GetCertificateApi<see cref="string"/></param>
        /// <param name="courseId">The courseId<see cref="int"/></param>
        /// <param name="access_token">The access_token<see cref="string"/></param>
        /// <returns>The <see cref="Task{HttpResponseMessage}"/></returns>
        [Headers("Content-Type: application/json")]
        [Get("/{GetCertificateApi}/{courseId}/Certificate")]
        Task<HttpResponseMessage> GetCertificate(string GetCertificateApi, [AliasAs("courseId")] int courseId, [Header("Authorization")] string access_token);

        /// <summary>
        /// The UpdateNotificationStatus
        /// </summary>
        /// <param name="UpdateNotificationsApi">The UpdateNotificationsApi<see cref="string"/></param>
        /// <param name="access_token">The access_token<see cref="string"/></param>
        /// <param name="body">The body<see cref="string"/></param>
        /// <returns>The <see cref="Task{HttpResponseMessage}"/></returns>
        [Headers("Content-Type: application/json")]
        [Put("/{UpdateNotificationsApi}")]
        Task<HttpResponseMessage> UpdateNotificationStatus(string UpdateNotificationsApi, [Header("Authorization")] string access_token, [Body] string body);

        /// <summary>
        /// The GetNotifications
        /// </summary>
        /// <param name="GetNotificationsApi">The GetNotificationsApi<see cref="string"/></param>
        /// <param name="access_token">The access_token<see cref="string"/></param>
        /// <param name="createdBefore">The createdBefore<see cref="string"/></param>
        /// <param name="adminNotificationOnly">The adminNotificationOnly<see cref="bool"/></param>
        /// <param name="retrieveAnnouncementOnly">The retrieveAnnouncementOnly<see cref="bool"/></param>
        /// <returns>The <see cref="Task{HttpResponseMessage}"/></returns>
        [Get("/{GetNotificationsApi}?createdBefore={createdBefore}&adminNotificationOnly={adminNotificationOnly}&retrieveAnnouncementOnly={retrieveAnnouncementOnly}")]
        Task<HttpResponseMessage> GetNotifications(string GetNotificationsApi, [Header("Authorization")] string access_token, [AliasAs("createdBefore")] string createdBefore, [AliasAs("adminNotificationOnly")] bool adminNotificationOnly, [AliasAs("retrieveAnnouncementOnly")] bool retrieveAnnouncementOnly);
    }
}
