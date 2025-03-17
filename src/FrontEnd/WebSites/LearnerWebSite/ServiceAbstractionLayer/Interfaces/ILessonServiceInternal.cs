// ***********************************************************************
// <copyright file="ILessonServiceInternal.cs" company="Microsoft Corporation">
// Copyright (c) Microsoft Corporation. All rights reserved.
// </copyright>
// <summary></summary>
// ***********************************************************************

namespace Microsoft.Learning.Mlx.SAL.Interfaces
{
    using System.Collections.Generic;
    using System.Threading.Tasks;
    using Microsoft.Learning.Mlx.SAL.Helpers.Entities;
    using Microsoft.Learning.Mlx.SAL.Models;

    /// <summary>
    /// Interface to lesson service
    /// </summary>
    public interface ILessonServiceInternal
    {
        /// <summary>
        /// Submits the lesson forum post.
        /// </summary>
        /// <param name="forumComment">Forum comment.</param>
        /// <param name="user">The user object.</param>
        /// <param name="lessonId">The lesson identifier.</param>
        /// <returns>Http Response Message.</returns>
        Task<ForumPost> SubmitLessonForumPostAsync(ForumComment forumComment, Mlx.Models.MlxUser user, int lessonId);

        /// <summary>
        /// Gets the lesson forums.
        /// </summary>
        /// <param name="userId">The user identifier.</param>
        /// <param name="lessonId">The lesson identifier.</param>
        /// <returns>Http Response Message.</returns>
        Task<List<ForumPost>> GetLessonForumsAsync(int userId, int lessonId);

        /// <summary>
        /// Gets QnA for the lesson
        /// </summary>
        /// <param name="userId">The user id requesting to generate QnA</param>
        /// <param name="courseItemId">The course item id to generate QnA</param>
        /// <param name="courseId">The course id to generate QnA</param>
        /// <returns>Generated QnA</returns>
        Task<QAResponse> GetQAAsync(int userId, int courseItemId, int courseId);
    }
}
