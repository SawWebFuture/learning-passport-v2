// ***********************************************************************
// <copyright file="ILesson.cs" company="Microsoft Corporation">
// Copyright (c) Microsoft Corporation. All rights reserved.
// </copyright>
// <summary></summary>
// ***********************************************************************

namespace Microsoft.Learning.Mlx.DAL.Contracts
{
    using System;
    using System.Collections.Generic;
    using System.Threading.Tasks;
    using Microsoft.Learning.Mlx.DataAccess.Entities;
    using Microsoft.Learning.Mlx.Models;

    using Lesson = Microsoft.Learning.Mlx.DataAccess.Entities.Lesson;

    /// <summary>
    /// Interface for lesson related functions
    /// </summary>
    public interface ILesson
    {
        /// <summary>
        /// Get an instance of the Lesson
        /// </summary>
        /// <param name="lessonId">Lesson Id</param>
        /// <returns>Lesson object</returns>
        Task<Lesson> GetAsync(int lessonId);

        /// <summary>
        /// Gets the lesson identified by the specified alternativeMediaId
        /// </summary>
        /// <param name="alternativeMediaId">The alternative media identifier associated with the lesson</param>
        /// <returns>lesson object</returns>
        Task<LessonDTO> GetByAlternativeMediaIdAsync(string alternativeMediaId);

        /// <summary>
        /// Gets the course Id where the lesson is contained.
        /// Filter attribute - alternativeMediaId
        /// </summary>
        /// <param name="alternativeMediaId">The alternative media id of the media lesson</param>
        /// <returns>Task containing the course Id of the lesson</returns>
        Task<int> GetCourseIdForLessonAsync(string alternativeMediaId);

        /// <summary>
        /// Gets the media content key identified by the content key Id
        /// </summary>
        /// <param name="contentKeyId">Content key guid</param>
        /// <returns>Base64 encoded content decryption clear key</returns>
        string GetMediaContentKeyFromCache(string contentKeyId);

        /// <summary>
        /// Sets the media content key identified by the content key Id
        /// </summary>
        /// <param name="contentKeyId">The guid for the content key associated with the streaming locator</param>
        /// <param name="contentKey">The content key used for media content encryption/decryption (base64 encoded)</param>
        void SetMediaContentKeyInCache(string contentKeyId, string contentKey);

        /// <summary>
        /// Gets the lesson from course item identifier.
        /// </summary>
        /// <param name="courseItemId">The course item identifier.</param>
        /// <returns>Lesson object</returns>
        Lesson GetLessonFromCourseItemId(int courseItemId);

        /// <summary>
        /// Returns the search results for lessons for a search term
        /// </summary>
        /// <param name="searchTerm">String to be searched</param>
        /// <param name="userId">User Id</param>
        /// <returns>Lessons for the keyword</returns>
        List<spSearchLessons_Result> SearchLessons(string searchTerm, int userId);

        /// <summary>
        /// Add Update lesson
        /// </summary>
        /// <param name="lesson">Lesson object</param>
        /// <param name="courseId">Course Id</param>
        /// <param name="userId">User Id</param>
        /// /// <param name="courseItemUuid">Course Item Uuid</param>
        /// <returns>Lessons Id</returns>
        int AddUpdateLesson(Mlx.Models.Lesson lesson, int courseId, int userId, string courseItemUuid = null);

        /// <summary>
        /// Adds or updates the text tracks to lesson.
        /// </summary>
        /// <param name="courseId">The course identifier.</param>
        /// <param name="lessonId">The lesson identifier.</param>
        /// <param name="textTracksInfo">The text tracks information.</param>
        void AddUpdateTextTracksToLesson(int courseId, int lessonId, string textTracksInfo);

        /// <summary>
        /// Returns a list of all media lessons
        /// </summary>
        /// <returns>List of all media lessons</returns>
        Task<List<Lesson>> ListMediaLessonsAsync();

        /// <summary>
        /// Gets the lessons created by admin.
        /// </summary>
        /// <param name="adminId">The admin identifier.</param>
        /// <returns>List of Lessons</returns>
        List<Lesson> GetLessonsCreatedByAdmin(int adminId);

        /// <summary>
        /// Gets mapping of course item ids for lessons with metadata unique to sync
        /// </summary>
        /// <returns>A list of tuples that represents this mapping</returns>
        List<(int, string)> GetAllLessonsMappingMetadata();

        /// <summary>
        /// Gets an array of course item ids of published lessons present in the specified course
        /// </summary>
        /// <param name="courseId">The specified course id</param>
        /// <returns>An array of course item ids of published lessons present in the specified course</returns>
        List<int> GetPublishedLessonsInCourse(int courseId);

        /// <summary>
        /// Gets an array of course item ids of published lessons present in the specified category
        /// </summary>
        /// <param name="categoryId">The specified category id</param>
        /// <returns>An array of course item ids of published lessons present in the specified category</returns>
        List<int> GetPublishedLessonsInCategory(int categoryId);

        /// <summary>
        /// Fetches an enumeration of course ids containing a media lesson.
        /// </summary>
        /// <returns>An enumeration of course ids containing a media lesson.</returns>
        IEnumerable<int> GetMediaCourseIds();

        /// <summary>
        /// Gets the list containing metadata relevant to AMSv3 migration of all media course items
        /// </summary>
        /// <returns>An enumeration of media course items</returns>
        IEnumerable<Mlx.Models.MediaCourseItem> GetMediaCourseItems();

        /// <summary>
        /// Fetch lessons with secure content caching policy.
        /// </summary>
        /// <returns>An enumeration of target lessons.</returns>
        IEnumerable<Lesson> FetchSecureLessons();

        /// <summary>
        /// Get lesson by UUID
        /// </summary>
        /// <param name="lessonUUID">Lesson UUID</param>
        Task<LessonDTO> GetLessonByUUIDAsync(string lessonUUID);

        /// <summary>
        /// Update the streaming URL of the lesson based on the new streaming locator ID
        /// </summary>
        Task<bool> MigrateStreamingUrlAsync(int lessonId, int courseId, Guid altMediaId, string newDashStreamingUrl);

        /// <summary>
        /// Updates the Summary Generation Status for a lesson
        /// </summary>
        /// <param name="courseId">Id of the course to be updated</param>
        /// <param name="lessonId">Id of the lesson to be updated</param>
        /// <param name="summaryGenerationStatus">Status of the Summary Generation</param>
        Task UpdateSummaryGenerationStatusAsync(int courseId, int lessonId, int summaryGenerationStatus);

        /// <summary>
        /// Updates the Summary Url for a lesson
        /// </summary>
        /// <param name="courseId">Id of the course to be udpated</param>
        /// <param name="lessonId">Id of the lesson to be updated</param>
        /// <param name="summaryGenerationStatus">Status of the Summary Generation</param>
        /// <param name="summaryUrl">Blob url of the summary generated</param>
        Task UpdateLessonSummaryStatusAndUrlAsync(int courseId, int lessonId, int summaryGenerationStatus, string summaryUrl);

        /// <summary>
        /// Get course Items by lesson
        /// </summary>
        /// <param name="lessonId">Lesson identifier</param>
        Task<CourseItems> GetCourseItemFromLessonAsync(int lessonId);

        /// <summary>
        /// Get the lesson of Summary type
        /// </summary>
        /// <param name="courseId">Id of the course for which summary lesson is being retrieved for</param>
        /// <returns>Lesson DTO Object</returns>
        Task<Lesson> GetSummaryLessonAsync(int courseId);

        /// <summary>
        /// Updates the video indexer video id in Lesson table
        /// </summary>
        /// <param name="lessonId">Lesson identifier</param>
        /// <param name="videoId">video id from video indexer</param>
        Task UpdateVideoIndexerVideoIdAsync(int lessonId, string videoId);

        /// <summary>
        /// Retrieves the VideoIndexer VideoId of the lesson
        /// </summary>
        /// <param name="lessonId">Id of the lesson for which video id is retrieved</param>
        /// <returns>Video Indexer Video Id</returns>
        Task<string> GetVideoIndexerVideoIdAsync(int lessonId);

        /// <summary>
        /// Gets the list of lessons based on list of lesson Ids
        /// </summary>
        /// <param name="lessonIds">List of lesson Ids</param>
        /// <returns>A dictionary object for representing and retrieving from this mapping</returns>
        Task<Dictionary<int, Lesson>> GetLessonsByLessonIdsAsync(HashSet<int> lessonIds);

        /// <summary>
        /// Updates the Streaming and Download URLs for the lesson
        /// </summary>
        /// <param name="courseId">Course Id</param>
        /// <param name="lessonId">Lesson Id</param>
        /// <param name="url">Streaming URL</param>
        /// <param name="playbackUrl">Playback URL</param>
        /// <param name="downloadUrl">Download URL</param>
        /// <param name="isVideoFile">Is Video File</param>
        /// <param name="thumbnailUrl">Thumbnail URL</param>
        /// <param name="videoAsset">Video Asset</param>
        Task UpdateLessonUrlsAsync(int courseId, int lessonId, string url, string playbackUrl, string downloadUrl, bool isVideoFile, string thumbnailUrl, string videoAsset);
    }
}