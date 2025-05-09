// ***********************************************************************
// <copyright file="LessonDataAccessor.cs" company="Microsoft Corporation">
// Copyright (c) Microsoft Corporation. All rights reserved.
// </copyright>
// <summary></summary>
// ***********************************************************************

namespace Microsoft.Learning.Mlx.DAL.DataAccessors
{
    using System;
    using System.Collections.Generic;
    using System.Data.Entity;
    using System.Linq;        
    using System.Threading.Tasks;
    
    using AutoMapper;
    using Microsoft.Extensions.Logging;
    using Microsoft.Learning.Mlx.DAL.Cache;
    using Microsoft.Learning.Mlx.DAL.Contracts;
    using Microsoft.Learning.Mlx.DAL.Contracts.CacheContracts;
    using Microsoft.Learning.Mlx.DAL.Contracts.DatabaseContracts;
    using Microsoft.Learning.Mlx.DAL.Implementations.CacheImplementations;
    using Microsoft.Learning.Mlx.DAL.Implementations.DatabaseImplementations;
    using Microsoft.Learning.Mlx.DataAccess.Entities;
    using Microsoft.Learning.Mlx.Models;

    using Lesson = Microsoft.Learning.Mlx.DataAccess.Entities.Lesson;

    /// <summary>
    /// SQL Implementation of ILesson interface
    /// </summary>
    public class LessonDataAccessor : ILesson
    {
        /// <summary>
        /// Instance of DB Lesson service
        /// </summary>
        private readonly IDBLesson lessonDb;

        /// <summary>
        /// Instance of Cache Course service
        /// </summary>
        private readonly ICCourse courseCache;

        /// <summary>
        /// Lesson cache instance to manage cache objects 
        /// </summary>
        private readonly ILessonCache lessonCache;

        /// <summary>
        /// Instance of Mapper
        /// </summary>
        private readonly IMapper mapper;

        /// <summary>
        /// Initializes a new instance of the <see cref="LessonDataAccessor"/> class.
        /// </summary>
        /// <param name="logger">Logger</param>
        /// <param name="mapper">Mapper</param>
        /// <param name="type">Database type</param>
        public LessonDataAccessor(
            ILogger logger,
            IMapper mapper,
            DatabaseType type = DatabaseType.MSSQL)
        {
            if (type == DatabaseType.MSSQL)
            {
                this.lessonDb = new SqlLesson();
            }

            this.courseCache = new CacheCourse(logger, CacheFactory.GetCacheInstance());
            this.lessonCache = new LessonCache(logger, CacheFactory.GetCacheInstance());
            this.mapper = mapper;
        }

        /// <summary>
        /// Add Update lesson
        /// </summary>
        /// <param name="lesson">Lesson object</param>
        /// <param name="courseId">Course Id</param>
        /// <param name="userId">User Id</param>
        /// <param name="courseItemUuid">Course Item Uuid</param>
        /// <returns>Lessons Id</returns>
        public int AddUpdateLesson(Mlx.Models.Lesson lesson, int courseId, int userId, string courseItemUuid = null)
        {
            this.courseCache.RemoveCourseMetaData(courseId);
            return this.lessonDb.AddUpdateLesson(lesson, courseId, userId, courseItemUuid);
        }

        /// <summary>
        /// Get an instance of the Lesson
        /// </summary>
        /// <param name="lessonId">Lesson Id</param>
        /// <returns>Lesson object</returns>
        public Task<Lesson> GetAsync(int lessonId)
        {
            return this.lessonDb.GetAsync(lessonId);
        }

        /// <inheritdoc />
        public async Task<LessonDTO> GetByAlternativeMediaIdAsync(string alternativeMediaId)
        {
            var courseItem = await GetLessonCourseItemByAlternativeMediaIdAsync(alternativeMediaId);
            return mapper.Map<LessonDTO>(courseItem.Lesson.FirstOrDefault());
        }

        /// <inheritdoc />
        public async Task<int> GetCourseIdForLessonAsync(string alternativeMediaId)
        {
            var courseItem = await GetLessonCourseItemByAlternativeMediaIdAsync(alternativeMediaId);
            return courseItem?.CourseId ?? default;
        }

        /// <inheritdoc />
        public string GetMediaContentKeyFromCache(string contentKeyId)
        {
            return this.lessonCache.GetMediaContentKey(contentKeyId);            
        }

        /// <inheritdoc />
        public void SetMediaContentKeyInCache(string contentKeyId, string contentKey)
        {
            this.lessonCache.SetMediaContentKey(contentKeyId, contentKey);
        }

        /// <summary>
        /// Returns the search results for lessons for a search term
        /// </summary>
        /// <param name="searchTerm">String to be searched</param>
        /// <param name="userId">User Id</param>
        /// <returns>Lessons for the search keyword</returns>
        public List<spSearchLessons_Result> SearchLessons(string searchTerm, int userId)
        {
            return this.lessonDb.SearchLessons(searchTerm, userId);
        }

        /// <summary>
        /// Returns a list of all media lessons
        /// </summary>
        /// <returns>List of all media lessons</returns>
        public async Task<List<Lesson>> ListMediaLessonsAsync()
        {
            return await this.lessonDb.ListMediaLessons()
                                      .ToListAsync();
        }

        /// <summary>
        /// Gets the lessons created by admin.
        /// </summary>
        /// <param name="adminId">The admin identifier.</param>
        /// <returns>List of Lessons</returns>
        public List<Lesson> GetLessonsCreatedByAdmin(int adminId)
        {
            return this.lessonDb.GetLessonsCreatedByAdmin(adminId);
        }

        /// <summary>
        /// Adds or updates the text tracks to lesson.
        /// </summary>
        /// <param name="courseId">The course identifier.</param>
        /// <param name="lessonId">The lesson identifier.</param>
        /// <param name="textTracksInfo">The text tracks information.</param>
        public void AddUpdateTextTracksToLesson(int courseId, int lessonId, string textTracksInfo)
        {
            this.courseCache.RemoveCourseMetaData(courseId);
            this.lessonDb.AddUpdateTextTracksToLesson(lessonId, textTracksInfo);
        }

        /// <summary>
        /// Gets the lesson from course item identifier.
        /// </summary>
        /// <param name="courseItemId">The course item identifier.</param>
        /// <returns>Lesson object</returns>
        public Lesson GetLessonFromCourseItemId(int courseItemId)
        {
            return this.lessonDb.GetLessonFromCourseItemId(courseItemId);
        }

        /// <summary>
        /// Gets mapping of course item ids for lessons with metadata unique to sync
        /// </summary>
        /// <returns>A list of tuples that represents this mapping</returns>
        public List<(int, string)> GetAllLessonsMappingMetadata()
        {
            return this.lessonDb.GetAllLessonsMappingMetadata();
        }

        /// <summary>
        /// Gets an array of course item ids of published lessons present in the specified course
        /// </summary>
        /// <param name="courseId">The specified course id</param>
        /// <returns>An array of course item ids of published lessons present in the specified course</returns>
        public List<int> GetPublishedLessonsInCourse(int courseId)
        {
            return this.lessonDb.GetPublishedLessonsInCourse(courseId);
        }

        /// <summary>
        /// Gets an array of course item ids of published lessons present in the specified category
        /// </summary>
        /// <param name="categoryId">The specified category id</param>
        /// <returns>An array of course item ids of published lessons present in the specified category</returns>
        public List<int> GetPublishedLessonsInCategory(int categoryId)
        {
            return this.lessonDb.GetPublishedLessonsInCategory(categoryId);
        }

        /// <summary>
        /// Fetches an enumeration of course ids containing a media lesson.
        /// </summary>
        /// <returns>An enumeration of course ids containing a media lesson.</returns>
        public IEnumerable<int> GetMediaCourseIds()
        {
            return this.lessonDb.GetMediaCourseIds();
        }

        /// <summary>
        /// Gets the list containing metadata relevant to AMSv3 migration of all media course items
        /// </summary>
        /// <returns>An enumeration of media course items</returns>
        public IEnumerable<MediaCourseItem> GetMediaCourseItems()
        {
            return this.lessonDb.GetMediaCourseItems();
        }

        /// <summary>
        /// Fetch lessons with secure content caching policy.
        /// </summary>
        /// <returns>An enumeration of target lessons.</returns>
        public IEnumerable<Lesson> FetchSecureLessons()
        {
            return this.lessonDb.FetchSecureLessons();
        }

        /// <summary>
        /// Get lesson by UUID
        /// </summary>
        /// <param name="lessonUUID">Lesson UUID</param>
        public async Task<LessonDTO> GetLessonByUUIDAsync(string lessonUUID)
        {
            Lesson lesson = await this.lessonDb.GetLessonByUUIDAsync(lessonUUID);
            return mapper.Map<LessonDTO>(lesson);
        }

        /// <inheritdoc />
        public async Task<bool> MigrateStreamingUrlAsync(int lessonId, int courseId, Guid altMediaId, string newDashStreamingUrl)
        {
            // since streaming URL will change for lessons, hence clear course content + metadata cache
            this.courseCache.RemoveCourseMetaData(courseId);
            return await this.lessonDb.MigrateStreamingUrlAsync(lessonId, altMediaId, newDashStreamingUrl);
        }

        /// <inheritdoc/>
        public async Task UpdateSummaryGenerationStatusAsync(int courseId, int lessonId, int summaryGenerationStatus)
        {
            var mediaId = await this.lessonDb.UpdateSummaryGenerationStatusAsync(lessonId, summaryGenerationStatus);
            this.lessonCache.RemoveByAlternativeMediaId(mediaId);
            this.courseCache.RemoveCourseMetaData(courseId);
        }

        /// <inheritdoc/>
        public async Task UpdateLessonSummaryStatusAndUrlAsync(int courseId, int lessonId, int summaryGenerationStatus, string summaryUrl)
        {
            var mediaId = await this.lessonDb.UpdateLessonSummaryStatusAndUrlAsync(lessonId, summaryGenerationStatus, summaryUrl);
            this.lessonCache.RemoveByAlternativeMediaId(mediaId);
            this.courseCache.RemoveCourseMetaData(courseId);
        }

        /// <inheritdoc />
        public Task<CourseItems> GetCourseItemFromLessonAsync(int lessonId)
        {
            return this.lessonDb.GetCourseItemFromLessonAsync(lessonId);
        }

        /// <inheritdoc />
        public async Task<Lesson> GetSummaryLessonAsync(int courseId)
        {
            return await this.lessonDb.GetSummaryLessonAsync(courseId);
        }

        /// <inheritdoc />
        public async Task UpdateVideoIndexerVideoIdAsync(int lessonId, string videoId)
        {
            var mediaId = await this.lessonDb.UpdateVideoIndexerVideoIdAsync(lessonId, videoId);
            this.lessonCache.RemoveByAlternativeMediaId(mediaId);
        }

        /// <inheritdoc />
        public async Task<string> GetVideoIndexerVideoIdAsync(int lessonId)
        {
            return await this.lessonDb.GetVideoIndexerVideoIdAsync(lessonId);
        }

        /// <inheritdoc />
        public async Task<Dictionary<int, Lesson>> GetLessonsByLessonIdsAsync(HashSet<int> lessonIds)
        {
            return await this.lessonDb.GetLessonsByLessonIdsAsync(lessonIds);
        }

        /// <inheritdoc />
        public async Task UpdateLessonUrlsAsync(int courseId, int lessonId, string url, string playbackUrl, string downloadUrl, bool isVideoFile, string thumbnailUrl, string videoAsset)
        {
            await this.lessonDb.UpdateLessonUrlsAsync(lessonId, url, playbackUrl, downloadUrl, isVideoFile, thumbnailUrl, videoAsset);
            this.courseCache.RemoveCourse(courseId);
        }

        /// <summary>
        /// Fetch the lesson course item data (lesson + courseItem)
        ///     if cache hit, return data
        ///     else data get from db and set in cache
        /// </summary>
        private async Task<CourseItems> GetLessonCourseItemByAlternativeMediaIdAsync(string alternativeMediaId)
        {
            var courseItem = this.lessonCache.GetByAlternativeMediaId(alternativeMediaId);
            if (courseItem == null)
            {
                courseItem = await this.lessonDb
                                        .GetByAlternativeMediaId(alternativeMediaId)
                                        .FirstOrDefaultAsync();
                if (courseItem != null)
                {
                    this.lessonCache.SetByAlternativeMediaId(alternativeMediaId, courseItem);
                }
            }

            return courseItem;
        }
    }
}