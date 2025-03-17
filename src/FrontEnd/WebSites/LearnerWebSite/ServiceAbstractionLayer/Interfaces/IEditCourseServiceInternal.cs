// ***********************************************************************
// <copyright file="IEditCourseServiceInternal.cs" company="Microsoft Corporation">
// Copyright (c) Microsoft Corporation. All rights reserved.
// </copyright>
// <summary></summary>
// ***********************************************************************

namespace Microsoft.Learning.Mlx.SAL.Interfaces
{
    using System.Collections.Generic;
    using System.IO;
    using System.Threading.Tasks;

    using Microsoft.AspNetCore.Http;
    using Microsoft.Learning.Mlx.Commons;
    using Microsoft.Learning.Mlx.DAL.Models;
    using Microsoft.Learning.Mlx.Models;
    using Microsoft.Learning.Mlx.SAL.Helpers.Entities;
    using Microsoft.Learning.Mlx.SAL.Models;
    using Microsoft.Learning.Mlx.SAL.Models.BulkContent;
    using Microsoft.Learning.Mlx.SAL.Models.DataHolder;

    /// <summary>
    /// Interface for Edit Course Service
    /// </summary>
    public interface IEditCourseServiceInternal
    {
        /// <summary>
        /// Adds the update lesson.
        /// </summary>
        /// <param name="courseId">The course identifier.</param>
        /// <param name="lessonContent">The lesson object.</param>
        /// <param name="userId">User Id.</param>
        /// <param name="courseItemUuid">Course Item Uuid</param>
        /// <returns>Lesson id</returns>
        Task<int> AddUpdateLessonAsync(int courseId, Lesson lessonContent, int userId, string courseItemUuid = null);

        /// <summary>
        /// Gets all active media jobs for the required course
        /// </summary>
        /// <param name="courseId">The course identifier.</param>
        /// <param name="userId">User Id</param>
        /// <returns>List of all active media jobs</returns>
        List<LessonStatus> GetLessonsStatus(int courseId, int userId);

        /// <summary>
        /// Add or update KC.
        /// </summary>
        /// <param name="courseId">The course identifier.</param>
        /// <param name="knowledgeCheckContent">The KC object.</param>
        /// <param name="userId">User Id</param>
        /// <param name="courseItemUuid">CourseItem Uuid</param>
        /// <returns>KC Id.</returns>
        int AddUpdateKC(int courseId, KC knowledgeCheckContent, int userId, string courseItemUuid = null);

        /// <summary>
        /// Removes the course item.
        /// </summary>
        /// <param name="courseId">The course identifier.</param>
        /// <param name="courseItemContent">The course Item Content</param>
        /// <param name="userId">User Id</param>
        Task RemoveCourseItemAsync(int courseId, RemoveCourseItem courseItemContent, int userId);

        /// <summary>
        /// Adds or updates the text tracks to lesson.
        /// </summary>
        /// <param name="courseId">The course identifier.</param>
        /// <param name="lessonId">The lesson identifier.</param>
        /// <param name="language">The language.</param>
        /// <param name="textTrackFile">The text track file.</param>
        /// <param name="userId">The user identifier.</param>
        /// <returns>A <see cref="Task"/> representing the asynchronous operation.</returns>
        Task AddUpdateTextTracksToLessonAsync(int courseId, int lessonId, string language, IFormFile textTrackFile, int userId);

        /// <summary>
        /// Removes the text tracks from lesson.
        /// </summary>
        /// <param name="courseId">The course identifier.</param>
        /// <param name="lessonId">The lesson identifier.</param>
        /// <param name="language">The language.</param>
        /// <param name="userId">The user identifier.</param>
        Task RemoveTextTracksFromLessonAsync(int courseId, int lessonId, string language, int userId);

        /// <summary>
        /// Adds the questions to KC.
        /// </summary>
        /// <param name="courseId">The course identifier.</param>
        /// <param name="knowledgeCheckId">Knowledge check Id.</param>
        /// <param name="questionContent">Questions content.</param>
        /// <param name="userId">User Id.</param>
        void AddQuestionsToKC(int courseId, int knowledgeCheckId, AddKCQuestions questionContent, int userId);

        /// <summary>
        /// Adds the update question.
        /// </summary>
        /// <param name="courseId">The course identifier.</param>
        /// <param name="inputQuestionId">The Q identifier.</param>
        /// <param name="questionContent">The Question content.</param>
        /// <param name="userId">User Id.</param>
        /// <returns>System Integer.</returns>
        int AddUpdateQuestion(int courseId, int inputQuestionId, AddUpdateQuestion questionContent, int userId);

        /// <summary>
        /// Publishes the course.
        /// </summary>
        /// <param name="courseId">The course identifier.</param>
        /// <param name="userId">User Id.</param>
        /// <param name="requestBaseUrl">The request base URL</param>
        /// <returns>Lesson and Quiz Publish Info.</returns>
        Task<LessonQuizPublishInfo> PublishCourseAsync(int courseId, int userId, string requestBaseUrl);

        /// <summary>
        /// Gets the course content.
        /// </summary>
        /// <param name="courseId">The course identifier.</param>
        /// <param name="userId">User Id.</param>
        /// <param name="requestBaseUrl">The request base URL</param>
        /// <returns>Course content.</returns>
        Task<List<CourseContentItem>> GetCourseContentAsync(int courseId, int userId, string requestBaseUrl);

        /// <summary>
        /// Import questions
        /// </summary>
        /// <param name="request">Incoming request</param>
        /// <param name="source">Source of questions</param>
        /// <param name="userId">User Id</param>
        /// <param name="file">Incoming file</param>
        /// <returns>Imported questions</returns>
        StringResult ImportQuestions(HttpRequest request, string source, int userId, IFormFile file);

        /// <summary>
        /// Uploads the course metadata.
        /// </summary>
        /// <param name="courseId">The course identifier.</param>
        /// <param name="changedCourseContent">The changed course.</param>
        /// <param name="userId">The user identifier.</param>
        /// <returns>System String.</returns>
        Task<string> UploadCourseMetadataAsync(int courseId, CourseMetadata changedCourseContent, int userId);

        /// <summary>
        /// Get all child courses.
        /// </summary>
        /// <param name="parentCourseId">Course identifier</param>
        /// <returns>List of child courses.</returns>
        public List<CourseCategoryInfo> GetChildCourses(int parentCourseId);

        /// <summary>
        /// Deletes the course.
        /// </summary>
        /// <param name="courseId">The course identifier.</param>
        /// <param name="userId">User Id.</param>
        Task DeleteCourseAsync(int courseId, int userId);

        /// <summary>
        /// Updates the items order.
        /// </summary>
        /// <param name="courseId">The course identifier.</param>
        /// <param name="courseItemIdsCsvContent">The item ids CSV.</param>
        /// <param name="userId">User Id.</param>
        void UpdateItemsOrder(int courseId, UpdateItemsOrder courseItemIdsCsvContent, int userId);

        /// <summary>
        /// Removes users from course.
        /// </summary>
        /// <param name="courseId">The course identifier.</param>
        /// <param name="usersToRemove">The users to remove.</param>
        /// <param name="currentUserId">The current user identifier.</param>
        void RemoveUsersFromCourse(int courseId, UserIdDataHolder usersToRemove, int currentUserId);

        /// <summary>
        /// Adds admins to a course
        /// </summary>
        /// <param name="courseId">the product id</param>
        /// <param name="adminsToAdd">The admins to add.</param>
        /// <param name="currentUserId">The current user identifier.</param>
        void AddCourseAdmins(int courseId, ContactsDataHolder adminsToAdd, int currentUserId);

        /// <summary>
        /// Removes course admins.
        /// </summary>
        /// <param name="courseId">The course identifier.</param>
        /// <param name="adminsToRemove">The admins to remove.</param>
        /// <param name="currentUserId">The current user identifier.</param>
        void RemoveCourseAdmins(int courseId, ContactsDataHolder adminsToRemove, int currentUserId);

        /// <summary>
        /// Removes course admins.
        /// </summary>
        /// <param name="courseId">The course identifier.</param>
        /// <param name="adminUserId">The admin to remove.</param>
        /// <param name="currentUserId">The current user identifier.</param>
        void RemoveCourseAdmin(int courseId, int adminUserId, int currentUserId);

        /// <summary>
        /// Adds or Updates the entire list of lessons into the provided course id. For Update, lesson UUID is required.
        /// </summary>
        /// <param name="courseId">The course id</param>
        /// <param name="userId">The user id</param>
        /// <param name="courseBulk">The root object</param>
        /// <param name="retryCount">Remaining retry count for current recursion stack</param>
        /// <param name="contentSync">Content sync flag</param>
        Task AddUpdateLessonsAsync(int courseId, int userId, CourseBulk courseBulk, int retryCount = Constants.BulkUploadMaxRetryCount, bool contentSync = false);

        /// <summary>
        /// Adds or Updates the entire list of knowledge check items into the provided course id. For Update, kc UUID is required.
        /// </summary>
        /// <param name="courseId">The course id</param>
        /// <param name="userId">The user id</param>
        /// <param name="courseBulk">The root object</param>
        /// <param name="retryCount">Remaining retry count for current recursion stack</param>
        Task AddUpdateKCsAsync(int courseId, int userId, CourseBulk courseBulk, int retryCount = Constants.BulkUploadMaxRetryCount);

        /// <summary>
        /// Bulk add course items in a course
        /// </summary>
        /// <param name="courseId">The course id</param>
        /// <param name="userId">The user Id.</param>
        /// <param name="fileNames">File names (Zip/JSON) for bulk upload content.</param>
        Task AddCourseItemsAsync(int courseId, int userId, List<string> fileNames);

        /// <summary>
        /// Assigns a course to list of users.
        /// </summary>
        /// <param name="courseId">The course identifier.</param>
        /// <param name="users">List of users.</param>
        /// <param name="apiCaller">The current user identifier.</param>
        /// <param name="isAsync">Flag to indicate whether the operation should be done asynchronously or not. Defaults to true.</param>
        /// <param name="errorLimit">After encountering 'errorLimit' number of errors. Stop processing.</param>
        Task AssignCourseToUsersAsync(
            int courseId,
            List<Mlx.Models.Users.UserDto> users,
            int apiCaller,
            bool isAsync,
            int errorLimit);

        /// <summary>
        /// Summarizes content of the provided SummaryRequest object
        /// </summary>
        /// <param name="userId">Id of the user requesting for summarization</param>
        /// <param name="courseId">Id of the course for which summary needs to be generated</param>
        /// <param name="forceGenerate">To check if the summary generation should be forced</param>
        /// <returns>List of SummaryResponse</returns>
        Task<SummarizeContentResponse> SummarizeContentAsync(int userId, int courseId, bool forceGenerate = false);

        /// <summary>
        /// Summarizes content of the provided SummaryRequest object
        /// </summary>
        /// <param name="userId">Id of the user generating the PDF from summary</param>
        /// <param name="courseId">Id of the course</param>
        /// <param name="request">Request object containing the content to be summarized</param>
        /// <returns>List of SummaryResponse</returns>
        Task<MemoryStream> GetPdfFromSummaryAsync(int userId, int courseId, SummaryRequest request);

        /// <summary>
        /// Gets the summaries of the Lessons passed
        /// </summary>
        /// <param name="courseId">Id of the course</param>
        /// <returns>List of summaries</returns>
        Task<List<SummaryResponse>> GetSummariesAsync(int courseId);
    }
}
