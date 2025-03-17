// ***********************************************************************
// <copyright file="ICourseServiceInternal.cs" company="Microsoft Corporation">
// Copyright (c) Microsoft Corporation. All rights reserved.
// </copyright>
// <summary></summary>
// ***********************************************************************

namespace Microsoft.Learning.Mlx.SAL.Interfaces
{
    using System.Collections.Generic;
    using System.Threading.Tasks;
    using Microsoft.Learning.Mlx.Models;
    using Microsoft.Learning.Mlx.Models.Enums;
    using Microsoft.Learning.Mlx.SAL.Helpers.Entities;
    using Microsoft.Learning.Mlx.SAL.Models;
    using Microsoft.Learning.Mlx.SAL.Models.DataHolder;

    /// <summary>
    /// Interface for course service
    /// </summary>
    public interface ICourseServiceInternal
    {
        /// <summary>
        /// Delete progress of a user from a course.
        /// </summary>
        /// <param name="currentUserId">The current user identifier.</param>
        /// <param name="courseId">The course identifier</param>
        /// <param name="userIdentifier">User identifier whose progress is to be deleted</param>
        Task DeleteCourseUserProgressAsync(int currentUserId, int courseId, string userIdentifier);

        /// <summary>
        /// Get user courses
        /// </summary>
        /// <param name="userId">User Id</param>
        /// <param name="contentLanguage">Content language</param>
        /// <param name="orgId">Organization Id</param>
        /// <returns>HttpResponseMessage object</returns>
        Task<ContentEntity> GetAllCoursesAsync(int userId, string contentLanguage, int orgId);

        /// <summary>
        /// Get all non admin enrolled courses
        /// </summary>
        /// <param name="userId">User Id</param>
        /// <param name="registrationStatus">Registration status</param>
        /// <param name="contentLanguage">Content language</param>
        /// <returns>HttpResponseMessage object</returns>
        Task<ContentEntity> GetMyCoursesAsync(int userId, string registrationStatus, string contentLanguage);

        /// <summary>
        /// Get all enrolled courses for user
        /// </summary>
        /// <param name="userId">User Id</param>        
        /// <param name="contentLanguage">Content language</param>
        Task<ContentEntity> ListRegisteredCoursesAsync(int userId, string contentLanguage);

        /// <summary>
        /// Create Token
        /// </summary>
        /// <param name="userId">User ID</param>
        /// <param name="courseId">Course ID</param>
        /// <param name="contentLanguage">Content language</param>
        /// <returns>Token to access lesson content</returns>
        Task<MediaServicesToken> CreateTokenAsync(int userId, int courseId, ContentLanguage contentLanguage);

        /// <summary>
        /// Get the course URLs
        /// </summary>
        /// <param name="userId">The context user Id</param>
        /// <param name="courseId">The course identifier.</param>
        /// <param name="requestBaseUrl">The request base URL</param>
        /// <returns>List of Secure Lesson Entity</returns>
        Task<List<SecureLessonEntity>> GetCourseValidLessonUrlsAsync(int userId, int courseId, string requestBaseUrl);

        /// <summary>
        /// Updates the course module status.
        /// </summary>
        /// <param name="modulesList">Input modules statuses</param>
        /// <param name="user">The user.</param>
        /// <param name="currentLanguageCode">The language code.</param>
        /// <returns>Http Response Message.</returns>
        Task<CourseModuleResponseList> UpdateCourseModuleStatusAsync(ModulesList modulesList, MlxUser user, string currentLanguageCode);

        /// <summary>
        /// Gets the content of the course.
        /// </summary>
        /// <param name="user">The context user object.</param>
        /// <param name="courseId">The course identifier.</param>
        /// <param name="contentLanguage">The content language</param>
        /// <param name="requestBaseUrl">The request base URL</param>
        /// <param name="removeCourseName">True, if the course name should be removed, false otherwise</param>
        /// <param name="apiVersion">API Version</param>
        /// <returns>List of content items with sequential learning status</returns>
        Task<CourseContent> GetCourseContentAsync(MlxUser user, int courseId, string contentLanguage, string requestBaseUrl, bool removeCourseName = false, int apiVersion = 4);

        /// <summary>
        /// Get the course meta data
        /// </summary>
        /// <param name="courseId">Course Id</param>
        /// <returns>Returns the LearnerCourseModel</returns>
        CourseOutlineModel GetCourseMetaData(int courseId);

        /// <summary>
        /// List of users with email Address or first name or last name matches the search term for a given course Id.
        /// </summary>
        /// <param name="searchTerm">The search term.</param>
        /// <param name="courseId">Course id.</param>
        /// <returns>List of users as HttpResponseMessage.</returns>
        List<Mlx.Models.User> SearchUsers(string searchTerm, int courseId);

        /// <summary>
        /// Get the course offer.
        /// </summary>
        /// <param name="courseId">The course identifier.</param>
        /// <param name="skip">Number of rows to skip.</param>
        /// <param name="pageSize">Required page size.</param>
        /// <param name="roleBitMask">Role bit mask.</param>
        /// <returns>Returns user and admin details</returns>
        CourseOfferEntity GetCourseAdmins(int courseId, int skip, int pageSize, long roleBitMask);

        /// <summary>
        /// Marks the course as complete for the provided list of users
        /// </summary>
        /// <param name="courseId">The course identifier</param>
        /// <param name="currentUserId">The user identifier of the caller</param>
        /// <param name="userContacts">The list of user contacts</param>
        /// <param name="requestBaseUrl">The request base URL</param>
        /// <returns>List of error messages if any for failed course user updates</returns>
        Task<IEnumerable<string>> CompleteUsersProgressAsync(int courseId, int currentUserId, UserContactsDataHolder userContacts, string requestBaseUrl);

        /// <summary>
        /// Marks the course as complete for user if course is from external content provider, for now it is MS learn
        /// </summary>
        /// <param name="courseId">The course identifier</param>
        /// <param name="user">MLX User</param>
        /// <param name="contentLanguage">Content Language</param>
        /// <param name="requestBaseUrl">The request base URL</param>
        public Task CompleteCourseForUserAsync(int courseId, MlxUser user, string contentLanguage, string requestBaseUrl);

        /// <summary>
        /// Get groups for the course
        /// </summary>
        /// <param name="courseId">The course identifier</param>
        /// <returns>Groups for the course</returns>
        Task<List<CourseGroupInfo>> GetCourseGroupsAsync(int courseId);

        /// <summary>
        /// Updates the course module status.
        /// </summary>
        /// <param name="courseId">Course Id whose progress has to be imported</param>
        /// <param name="lessonProgress">Input modules statuses</param>
        /// <param name="currentLanguageCode">Currently active language</param>
        /// <returns>Http Response Message.</returns>
        public Task<CourseModuleResponseList> ImportLessonProgressAsync(int courseId, ImportLessonProgressHolder lessonProgress, string currentLanguageCode);

        /// <summary>
        /// Calling openAI conversational bot function
        /// </summary>
        /// <param name="request">Study buddy learner bot request</param>
        /// <param name="courseId">Course ID param</param>
        /// <param name="userId">User ID param</param>
        /// <returns> Http post response</returns>
        public Task<string> GetConversationalBotAnswersAsync(StudyBuddyLearnerBotRequest request, int courseId, int userId);

        /// <summary>
        /// Updates last viewed progress for a lesson.
        /// </summary>
        /// <param name="courseItemId">Course Item ID</param>
        /// <param name="courseModuleProgress">Course Module Progress</param>
        /// <param name="user">The user.</param>
        /// <returns>Http Response Message.</returns>
        public Task UpdateCourseModuleProgressAsync(int courseItemId, CourseModuleProgress courseModuleProgress, MlxUser user);
    }
}
