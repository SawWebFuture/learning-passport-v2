// ***********************************************************************
// <copyright file="IServiceForumManager.cs" 
//    company="Microsoft Corporation">
//    (c) © 2013 Microsoft Corporation. All rights reserved.
// </copyright>
// <summary></summary>
// ***********************************************************************;

namespace MEC_Mobile.Manager.ServiceManager
{
    using System.Collections.Generic;
    using System.Threading.Tasks;
    using MEC_Mobile.Model;

    /// <summary>
    /// Defines the <see cref="IServiceForumManager" />
    /// </summary>
    internal interface IServiceForumManager
    {
        /// <summary>
        /// The GetForumCommentsForLesson
        /// </summary>
        /// <param name="lessonId">The lessonId<see cref="int"/></param>
        /// <returns>The <see cref="Task{List{ForumComment}}"/></returns>
        Task<List<ForumComment>> GetForumCommentsForLesson(int lessonId);

        /// <summary>
        /// The SubmitForumCommentForLesson
        /// </summary>
        /// <param name="lessonId">The lessonId<see cref="int"/></param>
        /// <param name="postMessage">The postMessage<see cref="string"/></param>
        /// <param name="parentPost">The parentPost<see cref="string"/></param>
        /// <returns>The <see cref="Task{ForumComment}"/></returns>
        Task<ForumComment> SubmitForumCommentForLesson(int lessonId, string postMessage, string parentPost);

        /// <summary>
        /// The SubmitReplyCommentForLesson
        /// </summary>
        /// <param name="lessonId">The lessonId<see cref="int"/></param>
        /// <param name="postMessage">The postMessage<see cref="string"/></param>
        /// <param name="parentPost">The parentPost<see cref="string"/></param>
        /// <returns>The <see cref="Task{Reply}"/></returns>
        Task<Reply> SubmitReplyCommentForLesson(int lessonId, string postMessage, string parentPost);
    }
}
