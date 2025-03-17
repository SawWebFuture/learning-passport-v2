// ***********************************************************************
// <copyright file="IForumsProvider.cs" company="Microsoft Corporation">
// Copyright (c) Microsoft Corporation. All rights reserved.
// </copyright>
// <summary></summary>
// ***********************************************************************

namespace Microsoft.Learning.Mlx.DataAccess
{
    using System.Collections.Generic;
    using System.Threading.Tasks;
    using Microsoft.Learning.Mlx.Models;

    /// <summary>
    /// Interface IForumsProvider
    /// </summary>
    public interface IForumsProvider
    {
        /// <summary>
        /// Gets the forum threads.
        /// </summary>
        /// <param name="courseId">The course identifier.</param>
        /// <param name="startIndex">The start index.</param>
        /// <param name="count">The count.</param>
        /// <param name="sortMethod">The sort method.</param>
        /// <returns>Forum Thread Entry.</returns>
        IEnumerable<ForumThreadEntry> GetForumThreads(string courseId, int startIndex, int count, int sortMethod);

        /// <summary>
        /// Gets the forum posts.
        /// </summary>
        /// <param name="courseId">The course identifier.</param>
        /// <param name="threadId">The thread identifier.</param>
        /// <returns>Forum Post Entry.</returns>
        IEnumerable<ForumPostEntry> GetForumPosts(string courseId, string threadId);
        
        /// <summary>
        /// Posts to forum.
        /// </summary>
        /// <param name="courseId">The course identifier.</param>
        /// <param name="threadName">Name of the thread.</param>
        /// <param name="category">The category.</param>
        /// <param name="post">The post.</param>
        /// <returns>Forum Post Entry.</returns>
        Task<ForumPostEntry> PostToForumAsync(string courseId, string threadName, int category, ForumPostEntry post);

        /// <summary>
        /// Deletes the forum posts.
        /// </summary>
        /// <param name="courseId">The course identifier.</param>
        /// <param name="postId">The post identifier.</param>
        /// <param name="auditMessage">The audit message.</param>
        /// <param name="lessonId">The lesson identifier.</param>
        /// <param name="lessonUrl">The lesson URL.</param>
        Task DeleteForumPostsAsync(string courseId, string postId, string auditMessage, string lessonId, string lessonUrl);

        /// <summary>
        /// Likes the dislike post.
        /// </summary>
        /// <param name="courseId">The course identifier.</param>
        /// <param name="postId">The post identifier.</param>
        /// <param name="likePost">if set to <c>true</c> [like post].</param>
        /// <param name="userId">The user identifier.</param>
        /// <returns>Forum Post Entry.</returns>
        ForumPostEntry LikeDislikePost(string courseId, string postId, bool likePost, int userId);

        /// <summary>
        /// Gets the specific comment for the course
        /// </summary>
        /// <param name="courseId">Course identifier</param>
        /// <param name="threadId">Partition identifier</param>
        /// <param name="postId">Post identifier</param>
        /// <returns>Returns the specific comment for the course</returns>
        ForumPostEntry GetForumPostByThreadAndCommentForCourse(string courseId, string threadId, string postId);
    }
}
