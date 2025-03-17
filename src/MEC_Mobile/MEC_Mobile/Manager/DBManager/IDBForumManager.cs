// ***********************************************************************
// <copyright file="IDBForumManager.cs" 
//    company="Microsoft Corporation">
//    (c) © 2013 Microsoft Corporation. All rights reserved.
// </copyright>
// <summary></summary>
// ***********************************************************************;

namespace MEC_Mobile.Manager.DBManager
{
    using System.Collections.Generic;
    using MEC_Mobile.Model;

    /// <summary>
    /// Defines the <see cref="IDBForumManager" />
    /// </summary>
    internal interface IDBForumManager
    {
        /// <summary>
        /// The SetAllForumComments
        /// </summary>
        /// <param name="insertList">The insertList<see cref="List{ForumComment}"/></param>
        /// <param name="updateList">The updateList<see cref="List{ForumComment}"/></param>
        /// <param name="deleteMainCommentList">The deleteMainCommentList<see cref="List{ForumComment}"/></param>
        /// <param name="replyDeleteList">The replyDeleteList<see cref="List{Reply}"/></param>
        /// <param name="lessonId">The lessonId<see cref="int"/></param>
        void SetAllForumComments(List<ForumComment> insertList, List<ForumComment> updateList, List<ForumComment> deleteMainCommentList, List<Reply> replyDeleteList, int lessonId);

        /// <summary>
        /// The SetForumCommentForLesson
        /// </summary>
        /// <param name="forumData">The forumData<see cref="ForumComment"/></param>
        /// <param name="lessonId">The lessonId<see cref="int"/></param>
        void SetForumCommentForLesson(ForumComment forumData, int lessonId);

        /// <summary>
        /// The GetForumCommentsForLesson
        /// </summary>
        /// <param name="lessonId">The lessonId<see cref="int"/></param>
        /// <returns>The <see cref="List{ForumComment}"/></returns>
        List<ForumComment> GetForumCommentsForLesson(int lessonId);

        /// <summary>
        /// The GetForumCommentForLesson
        /// </summary>
        /// <param name="forumCommentId">The forumCommentId<see cref="string"/></param>
        /// <param name="lessonId">The lessonId<see cref="int"/></param>
        /// <returns>The <see cref="ForumComment"/></returns>
        ForumComment GetForumCommentForLesson(string forumCommentId, int lessonId);
    }
}
