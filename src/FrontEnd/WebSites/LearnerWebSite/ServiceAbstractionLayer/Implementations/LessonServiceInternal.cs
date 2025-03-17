// ***********************************************************************
// <copyright file="LessonServiceInternal.cs" company="Microsoft Corporation">
// Copyright (c) Microsoft Corporation. All rights reserved.
// </copyright>
// <summary></summary>
// ***********************************************************************

namespace Microsoft.Learning.Mlx.SAL.Implementations
{
    using System;
    using System.Collections.Generic;
    using System.Globalization;
    using System.Linq;
    using System.Net;
    using System.Threading.Tasks;

    using global::Azure.Storage.Blobs;
    using global::Azure.Storage.Blobs.Models;
    
    using Microsoft.Extensions.Logging;
    using Microsoft.Learning.Mlx.Commons;
    using Microsoft.Learning.Mlx.Commons.Enums;
    using Microsoft.Learning.Mlx.Commons.Exception;
    using Microsoft.Learning.Mlx.DAL;
    using Microsoft.Learning.Mlx.DAL.Contracts;
    using Microsoft.Learning.Mlx.DataAccess;
    using Microsoft.Learning.Mlx.Diagnostics;
    using Microsoft.Learning.Mlx.Models;
    using Microsoft.Learning.Mlx.SAL.Helpers;
    using Microsoft.Learning.Mlx.SAL.Helpers.Entities;
    using Microsoft.Learning.Mlx.SAL.Interfaces;
    using Microsoft.Learning.Mlx.SAL.Models;
    
    using Newtonsoft.Json;
    
    using ForumPost = Microsoft.Learning.Mlx.SAL.Helpers.Entities.ForumPost;

    /// <summary>
    /// LessonServiceInternal class
    /// </summary>
    public sealed class LessonServiceInternal : ILessonServiceInternal
    {
        /// <summary>
        /// Logger.
        /// </summary>
        private readonly ILogger<LessonServiceInternal> logger;

        /// <summary>
        /// Private instance of the injected DataAccessFactory
        /// </summary>
        private readonly IDataAccessFactory dataAccessFactory;

        /// <summary>
        /// NotificationHelper class instance, for publishing change notifications.
        /// </summary>
        private readonly NotificationHelper notificationHelper;

        /// <summary>
        /// ForumsProvider class instance, for Forum chats.
        /// </summary>
        private readonly IForumsProvider forumsProvider;

        /// <summary>
        /// Initializes a new instance of the <see cref="LessonServiceInternal" /> class.
        /// </summary>
        /// <param name="logger">Logger.</param>
        /// <param name="dataAccessFactory"> Instance of dataAccessorFactory </param>
        /// <param name="notificationHelper"> Instance of NotificationHelper </param>
        /// <param name="forumsProvider"> Instance of IForumsProvider </param>
        public LessonServiceInternal(
            ILogger<LessonServiceInternal> logger,
            IDataAccessFactory dataAccessFactory,
            NotificationHelper notificationHelper,
            IForumsProvider forumsProvider)
        {
            this.logger = logger;
            this.dataAccessFactory = dataAccessFactory;
            this.notificationHelper = notificationHelper;
            this.forumsProvider = forumsProvider;
        }

        #region Public

        /// <summary>
        /// Gets the lesson forums.
        /// </summary>
        /// <param name="userId">The user identifier.</param>
        /// <param name="lessonId">The lesson identifier.</param>
        /// <returns>List of forum posts</returns>
        public async Task<List<ForumPost>> GetLessonForumsAsync(int userId, int lessonId)
        {
            IUser userDAO = dataAccessFactory.GetUserInstance();
            int courseId = (await dataAccessFactory.GetLessonInstance().GetCourseItemFromLessonAsync(lessonId)).CourseId;
            string threadId = LocResources.GlobalResource.LessonThreadIdPrefix + lessonId;
            var posts = forumsProvider.GetForumPosts(courseId.ToString(CultureInfo.InvariantCulture), threadId);
            var userIds = posts.Select(p => p.AuthorId).ToList();
            var profilePicUrls = userDAO.GetUserProfilePic(userIds);

            /*
             * DatePosted in forums refers to the time in UTC. The client should appropriately set the offset and convert to local time.
             */
            var postList = posts.Select(
                p => new ForumPost
                {
                    Id = p.RowKey,
                    AuthorId = p.AuthorId,
                    AuthorName = (p.AuthorFirstName + " " + p.AuthorLastName).Trim(),
                    DatePosted = p.DatePosted,
                    PostMessage = p.PostMessage,
                    ParentPost = p.ParentPost,
                    AuthorProfileImage = profilePicUrls.Where(u => u.UserId == p.AuthorId).Select(u => u.ProfileImage).FirstOrDefault()
                }).ToList();
            return postList.ToList();
        }

        /// <summary>
        /// Submits the lesson forum post.
        /// </summary>
        /// <param name="forumComment">Forum comment.</param>
        /// <param name="user">The user object.</param>
        /// <param name="lessonId">The lesson identifier.</param>
        /// <returns>Forum post</returns>
        public async Task<ForumPost> SubmitLessonForumPostAsync(ForumComment forumComment, MlxUser user, int lessonId)
        {
            ILesson lessonDAO = dataAccessFactory.GetLessonInstance();
            var lesson = await lessonDAO.GetAsync(lessonId);
            int courseId = (await lessonDAO.GetCourseItemFromLessonAsync(lessonId)).CourseId;
            string lessonTitle = lesson != null ? lesson.Title : string.Empty;

            string threadId = LocResources.GlobalResource.LessonThreadIdPrefix + lessonId;
            IForumsProvider forumsProvider = new ForumsProvider();

            // Third parameter refers to the category which currently is always 0
            var postToReturn = await forumsProvider.PostToForumAsync(
                courseId.ToString(CultureInfo.InvariantCulture),
                lessonTitle,
                0,
                new ForumPostEntry()
                {
                    RowKey = Guid.NewGuid().ToString(),
                    AuthorId = user.Id,
                    AuthorFirstName = user.FirstName,
                    AuthorLastName = user.LastName,
                    DatePosted = DateTime.UtcNow,
                    FeedbackUsers = string.Empty,
                    PostMessage = forumComment.PostMessage,
                    Likes = 0,
                    PartitionKey = threadId,
                    ParentPost = forumComment.ParentPost
                });

            notificationHelper.GenerateForumReplyNotification(postToReturn, courseId.ToString(), user.Id);

            return new ForumPost
            {
                Id = postToReturn.RowKey,
                AuthorId = postToReturn.AuthorId,
                AuthorName = (postToReturn.AuthorFirstName + " " + postToReturn.AuthorLastName).Trim(),
                AuthorProfileImage = user.ProfilePicUrl,
                DatePosted = postToReturn.DatePosted,
                PostMessage = postToReturn.PostMessage,
                ParentPost = postToReturn.ParentPost
            };
        }

        /// <inheritdoc/>
        public async Task<QAResponse> GetQAAsync(int userId, int courseItemId, int courseId)
        {
            AppInsightsTelemetryHelper.TrackInfoMessage($"[AssessYourselfFeature] UserId: {userId}");
            AppInsightsTelemetryHelper.TrackInfoMessage($"[AssessYourselfFeature] CourseId: {courseId}");
            AppInsightsTelemetryHelper.TrackInfoMessage($"[AssessYourselfFeature] CourseItemId: {courseItemId}");

            DataAccess.Entities.Lesson lesson = dataAccessFactory.GetLessonInstance().GetLessonFromCourseItemId(courseItemId);

            QAResponse qAResponse = new QAResponse();

            try 
            {
                    QAResponse qAResponseAPI = await GetQAForLessonAsync(courseId, lesson);

                    // Generate a random index
                    Random random = new Random();
                    int randomIndex = random.Next(0, qAResponseAPI.Questions.Count);

                    List<QA> lqa = new List<QA>() { qAResponseAPI.Questions[randomIndex] };
                    qAResponse.Questions = lqa;
            }
            catch (Exception e)
            {
                throw new HttpException(
                   httpStatus: HttpStatusCode.InternalServerError,
                   code: ErrorCode.InternalServerError.ToString(),
                   message: ErrorResource.AssessYourselfFeatureFailed,
                   innerException: e);
            }

            return qAResponse;
        }

        /// <summary>
        /// Gets QA
        /// </summary>
        private async Task<QAResponse> GetQAForLessonAsync(int courseId, DataAccess.Entities.Lesson lesson)
        {                        
            var qaResponse = await GetQAFromQuestionBankAsync(courseId, lesson.LessonId);

            return qaResponse;
        }

        private async Task<QAResponse> GetQAFromQuestionBankAsync(int courseId, int lessonId)
        {
            string containerName = "qabankcontainer";
            string blobName = string.Concat(courseId.ToString(), "_", lessonId, ".json");
            string downloadedData;

            try
            {
                BlobClient blobClient = new BlobClient(Secrets.GetStorageConnectionString(), containerName, blobName);
                BlobDownloadResult downloadResult = await blobClient.DownloadContentAsync();
                downloadedData = downloadResult.Content.ToString();
            }
            catch (Exception e)
            {
                throw new HttpException(
                    httpStatus: HttpStatusCode.InternalServerError,
                    code: ErrorCode.InternalServerError.ToString(),
                    message: ErrorResource.InternalServerError,
                    innerException: e);
            }

            QAResponse qaResponse = JsonConvert.DeserializeObject<QAResponse>(downloadedData);
            return qaResponse;
        }

        #endregion
    }
}