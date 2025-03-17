// ***********************************************************************
// <copyright file="SqlLesson.cs" company="Microsoft Corporation">
// Copyright (c) Microsoft Corporation. All rights reserved.
// </copyright>
// <summary></summary>
// ***********************************************************************

namespace Microsoft.Learning.Mlx.DAL.Implementations.DatabaseImplementations
{
    using System;
    using System.Collections.Generic;
    using System.Data.Entity;
    using System.Data.Entity.Core.Objects;
    using System.Globalization;
    using System.Linq;
    using System.Threading.Tasks;
    using Microsoft.Learning.Mlx.DAL.Contracts.DatabaseContracts;
    using Microsoft.Learning.Mlx.DataAccess.Entities;

    /// <summary>
    /// SQL Implementation of ILesson interface
    /// </summary>
    public class SqlLesson : SqlCommonTask, IDBLesson
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="SqlLesson"/> class.
        /// </summary>
        public SqlLesson()
        {
            this.Init(null);
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="SqlLesson" /> class.
        /// </summary>
        /// <param name="mlxContainer">The MLX container.</param>
        public SqlLesson(MlxContainer mlxContainer)
        {
            this.Init(mlxContainer);
        }

        /// <summary>
        /// Add Update lesson
        /// </summary>
        /// <param name="lesson">Lesson object</param>
        /// <param name="courseId">Course Id</param>
        /// <param name="userId">User Id</param>
        /// <param name="courseItemUuid">CourseItem Uuid</param>
        /// <returns>Lessons Id</returns>
        public int AddUpdateLesson(Mlx.Models.Lesson lesson, int courseId, int userId, string courseItemUuid = null)
        {
            int currentLessonId = Convert.ToInt32(lesson.Id, CultureInfo.InvariantCulture);
            var lessonId = new ObjectParameter("lessonId", currentLessonId);
            this.DbContext.spAddUpdateLesson(userId, courseId, lesson.DisplayOrder, lesson.Title, lesson.Description, lesson.Url, lesson.DownloadUrl, lesson.ThumbnailUrl, lesson.Tags, lesson.Uuid, (int)lesson.LessonType, lesson.FileExtension, lesson.Metadata, lessonId, courseItemUuid, lesson.PlaybackUrl);
            return (int)lessonId.Value;
        }

        /// <summary>
        /// Adds or updates the text tracks to lesson.
        /// </summary>
        /// <param name="lessonId">The lesson identifier.</param>
        /// <param name="textTracksInfo">The text tracks information.</param>
        public void AddUpdateTextTracksToLesson(int lessonId, string textTracksInfo)
        {
            Lesson lesson = this.DbContext.Lesson.Where(l => l.LessonId == lessonId).FirstOrDefault();
            if (lesson != null)
            {
                lesson.VideoTextTracks = textTracksInfo;
            }

            this.DbContext.SaveChanges();
        }

        /// <summary>
        /// Get an instance of the Lesson
        /// </summary>
        /// <param name="lessonId">Lesson Id</param>
        /// <returns>Lesson object</returns>
        public Task<Lesson> GetAsync(int lessonId)
        {
            return this.DbContext.Lesson.FirstOrDefaultAsync(l => l.LessonId == lessonId);
        }

        /// <inheritdoc />
        public IQueryable<CourseItems> GetByAlternativeMediaId(string alternativeMediaId)
        {
            Guid alternativeMediaIdGuid = Guid.Parse(alternativeMediaId);
            return this.DbContext.CourseItems
                                    .Join(this.DbContext.Lesson, ci => ci.CourseItemId, l => l.CourseItemId, (ci, l) => new { courseItem = ci, lesson = l })
                                    .Where(j => j.lesson.AlternativeMediaId == alternativeMediaIdGuid)
                                    .Select(j => j.courseItem)
                                    .Include(ci => ci.Lesson);
        }

        /// <summary>
        /// Gets the lesson from course item identifier.
        /// </summary>
        /// <param name="courseItemId">The course item identifier.</param>
        /// <returns>Lesson object</returns>
        public Lesson GetLessonFromCourseItemId(int courseItemId)
        {
            return this.DbContext.Lesson.Where(l => l.CourseItemId == courseItemId).FirstOrDefault();
        }

        /// <summary>
        /// Returns the search results for lessons for a search term
        /// </summary>
        /// <param name="searchTerm">String to be searched</param>
        /// <param name="userId">User Id</param>
        /// <returns>Lessons for the search keyword</returns>
        public List<spSearchLessons_Result> SearchLessons(string searchTerm, int userId)
        {
            return this.DbContext.spSearchLessons(searchTerm, userId).ToList();
        }

        /// <summary>
        /// Returns a list of all media lessons
        /// </summary>
        /// <returns>List of all media lessons</returns>
        public IQueryable<Lesson> ListMediaLessons()
        {
            return this.DbContext.Lesson.Where(x => x.LessonType == (int)Mlx.Models.LessonType.Video || x.LessonType == (int)Mlx.Models.LessonType.Audio);
        }

        /// <summary>
        /// Gets the lessons created by admin.
        /// </summary>
        /// <param name="adminId">The admin identifier.</param>
        /// <returns>List of Lessons</returns>
        public List<Lesson> GetLessonsCreatedByAdmin(int adminId)
        {
            return this.DbContext.Lesson.Where(l => l.AuthorId == adminId).ToList();
        }

        /// <summary>
        /// Gets mapping of lesson Ids and UUID for sync
        /// </summary>
        /// <returns>A list of tuples that represents this mapping</returns>       
        public List<(int, string)> GetAllLessonsMappingMetadata()
        {
            return this.DbContext.Lesson.AsEnumerable().Select(x => (x.LessonId, x.Uuid.ToString())).ToList();
        }

        /// <summary>
        /// Gets an array of course item ids of published lessons present in the specified course
        /// </summary>
        /// <param name="courseId">The specified course id</param>
        /// <returns>An array of course item ids of published lessons present in the specified course</returns>
        public List<int> GetPublishedLessonsInCourse(int courseId)
        {
            return this.DbContext.Lesson.Join(this.DbContext.CourseItems.Where(x => x.CourseId == courseId && x.IsPublished), x => x.CourseItemId, y => y.CourseItemId, (l, ci) => new { l.CourseItemId })
                                        .Select(x => x.CourseItemId)
                                        .ToList();
        }

        /// <summary>
        /// Gets an array of course item ids of published lessons present in the specified category
        /// </summary>
        /// <param name="categoryId">The specified category id</param>
        /// <returns>An array of course item ids of published lessons present in the specified category</returns>
        public List<int> GetPublishedLessonsInCategory(int categoryId)
        {
            return this.DbContext.Offer.Where(x => x.OfferID == categoryId)
                                       .Join(this.DbContext.OfferProduct, x => x.OfferID, y => y.OfferID, (o, op) => new { op.CourseID })
                                       .Join(this.DbContext.CourseItems.Where(x => x.IsPublished), x => x.CourseID, y => y.CourseId, (c, ci) => new { ci.CourseItemId })
                                       .Join(this.DbContext.Lesson, x => x.CourseItemId, y => y.CourseItemId, (ci, l) => new { l.CourseItemId })
                                       .Select(x => x.CourseItemId)
                                       .ToList();
        }

        /// <summary>
        /// Fetches an enumeration of course ids containing a media lesson.
        /// </summary>
        /// <returns>An enumeration of course ids containing a media lesson.</returns>
        public IEnumerable<int> GetMediaCourseIds()
        {
            return this.DbContext.Lesson.Where(l => (l.LessonType == (int)Mlx.Models.LessonType.Video || l.LessonType == (int)Mlx.Models.LessonType.Audio) && l.DownloadUrl != null && l.VideoAsset != null)
                .Join(this.DbContext.CourseItems, lesson => lesson.CourseItemId, ci => ci.CourseItemId, (lesson, ci) => ci.CourseId)
                .Distinct();
        }

        /// <summary>
        /// Gets the list containing metadata relevant to AMSv3 migration of all media course items
        /// </summary>
        /// <returns>An enumeration of media course items</returns>
        public IEnumerable<Mlx.Models.MediaCourseItem> GetMediaCourseItems()
        {
            return this.DbContext.Lesson.Where(l => (l.LessonType == (int)Mlx.Models.LessonType.Video || l.LessonType == (int)Mlx.Models.LessonType.Audio) && l.DownloadUrl != null && l.VideoAsset != null)
                .Join(this.DbContext.CourseItems, l => l.CourseItemId, ci => ci.CourseItemId, (l, ci) => new Mlx.Models.MediaCourseItem
                {
                    LessonId = l.LessonId,
                    CourseId = ci.CourseId,
                    MediaAsset = l.VideoAsset,
                    Url = l.Url,
                    ThumbnailUrl = l.ThumbnailUrl,
                    AlternativeMediaId = l.AlternativeMediaId
                });
        }

        /// <summary>
        /// Fetch lessons with secure content caching policy.
        /// </summary>
        /// <returns>An enumeration of target lessons.</returns>
        public IEnumerable<Lesson> FetchSecureLessons()
        {
            List<string> secureBlobUrls = new List<string>();
            return this.DbContext.Lesson
                .Where(x => x.LessonType != (int)Mlx.Models.LessonType.ExternalLink && x.LessonType != (int)Mlx.Models.LessonType.HTML);
        }

        /// <summary>
        /// Get Lesson by UUID
        /// </summary>
        /// <param name="lessonUUID">Lesson UUID</param>
        public Task<Lesson> GetLessonByUUIDAsync(string lessonUUID)
        {
            Guid lessonGUID = Guid.Parse(lessonUUID);
            return this.DbContext.Lesson.FirstOrDefaultAsync(l => l.Uuid == lessonGUID);
        }

        /// <inheritdoc />
        public async Task<bool> MigrateStreamingUrlAsync(int lessonId, Guid altMediaId, string newDashStreamingUrl)
        {
            var lessonEntity = await this.DbContext.Lesson.FirstOrDefaultAsync(l => l.LessonId == lessonId);
            if (lessonEntity == null)
            {
                return false;
            }

            lessonEntity.Url = newDashStreamingUrl;
            lessonEntity.AlternativeMediaId = altMediaId;
            await this.DbContext.SaveChangesAsync();

            return true;
        }

        /// <inheritdoc/>
        public async Task<string> UpdateSummaryGenerationStatusAsync(int lessonId, int summaryGenerationStatus)
        {
            var lesson = await this.DbContext.Lesson.FirstOrDefaultAsync(l => l.LessonId == lessonId);
            lesson.SummaryGenerationStatus = summaryGenerationStatus;
            await this.DbContext.SaveChangesAsync();
            return lesson.AlternativeMediaId.ToString();
        }

        /// <inheritdoc/>
        public async Task<string> UpdateLessonSummaryStatusAndUrlAsync(int lessonId, int summaryGenerationStatus, string summaryUrl)
        {
            var lesson = await this.DbContext.Lesson.FirstOrDefaultAsync(l => l.LessonId == lessonId);
            lesson.SummaryGenerationStatus = summaryGenerationStatus;
            lesson.SummaryUrl = summaryUrl;
            await this.DbContext.SaveChangesAsync();
            return lesson.AlternativeMediaId.ToString();
        }

        /// <inheritdoc />
        public async Task<CourseItems> GetCourseItemFromLessonAsync(int lessonId)
        {
            return await this.DbContext.Lesson.Where(l => l.LessonId == lessonId).
                Join(this.DbContext.CourseItems.Where(ci => ci.IsPublished == true), lesson => lesson.CourseItemId, ci => ci.CourseItemId, (lesson, ci) => ci).FirstOrDefaultAsync();
        }

        /// <inheritdoc />
        public async Task<Lesson> GetSummaryLessonAsync(int courseId)
        {
            return await this.DbContext.Lesson.Where(l => l.LessonType == (int)Mlx.Models.LessonType.Summary).
                Join(this.DbContext.CourseItems.Where(ci => ci.CourseId == courseId), l => l.CourseItemId, ci => ci.CourseItemId, (l, ci) => l).FirstOrDefaultAsync();
        }

        /// <inheritdoc />
        public async Task<string> UpdateVideoIndexerVideoIdAsync(int lessonId, string videoId)
        {
            var lesson = await this.DbContext.Lesson.FirstOrDefaultAsync(l => l.LessonId == lessonId);
            lesson.VideoIndexerVideoId = videoId;
            await this.DbContext.SaveChangesAsync();
            return lesson.AlternativeMediaId.ToString();
        }

        /// <inheritdoc />
        public async Task<string> GetVideoIndexerVideoIdAsync(int lessonId)
        {
            return await this.DbContext.Lesson.Where(l => l.LessonId == lessonId).Select(l => l.VideoIndexerVideoId).FirstOrDefaultAsync();
        }

        /// <inheritdoc />
        public async Task<Dictionary<int, Lesson>> GetLessonsByLessonIdsAsync(HashSet<int> lessonIds)
        {
            return await this.DbContext.Lesson.Where(l => lessonIds.Contains(l.LessonId)).ToDictionaryAsync(x => x.LessonId, y => y);
        }

        /// <inheritdoc />
        public async Task UpdateLessonUrlsAsync(int lessonId, string url, string playbackUrl, string downloadUrl, bool isVideoFile, string thumbnailUrl, string videoAsset)
        {
            var lesson = await this.DbContext.Lesson.FirstOrDefaultAsync(l => l.LessonId == lessonId);
            lesson.AlternativeMediaId = null;
            lesson.Url = url;
            lesson.PlaybackUrl = playbackUrl;
            lesson.DownloadUrl = downloadUrl;
            lesson.IsProtected = true;
            lesson.VideoAsset = videoAsset;

            if (isVideoFile)
            {
                lesson.ThumbnailUrl = thumbnailUrl;
            }

            await this.DbContext.SaveChangesAsync();
        }
    }
}
