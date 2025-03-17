// ***********************************************************************
// <copyright file="DBForumManager.cs" 
//    company="Microsoft Corporation">
//    (c) © 2013 Microsoft Corporation. All rights reserved.
// </copyright>
// <summary></summary>
// ***********************************************************************;

namespace MEC_Mobile.Manager.DBManager
{
    using System;
    using System.Collections.Generic;
    using System.Diagnostics;
    using MEC_Mobile.Model;

    /// <summary>
    /// Defines the <see cref="DBForumManager" />
    /// </summary>
    internal class DBForumManager : IDBForumManager
    {
        /// <summary>
        /// Defines the LOG_TAG
        /// </summary>
        internal const string LOG_TAG = "DBForumManager ";

        /// <summary>
        /// Gets or sets the dbAccessLayer
        /// </summary>
        public DBAccessLayer dbAccessLayer { get; set; }

        /// <summary>
        /// Lazy instance
        /// </summary>
        private static readonly Lazy<DBForumManager> DBForum =
            new Lazy<DBForumManager>(() => new DBForumManager());

        /// <summary>
        /// Prevents a default instance of the <see cref="DBForumManager"/> class from being created.
        /// </summary>
        private DBForumManager()
        {
            this.dbAccessLayer = DBAccessLayer.Instance;
        }

        /// <summary>
        /// Gets the Instance
        /// </summary>
        public static DBForumManager Instance => DBForum.Value;

        /// <summary>
        /// The GetForumCommentsForLesson
        /// </summary>
        /// <param name="lessonId">The lessonId<see cref="int"/></param>
        /// <returns>The <see cref="List{ForumComment}"/></returns>
        public List<ForumComment> GetForumCommentsForLesson(int lessonId)
        {
            List<ForumComment> forumComments = null;
            try
            {
                forumComments = (this.dbAccessLayer.GetAllComments(lessonId));
            }
            catch (ErrorManager.DBManagerError ex)
            {
                Debug.WriteLine(LOG_TAG + "Error GetForumCommentsForLesson " + ex.Message);
                throw;
            }
            return forumComments;
        }

        /// <summary>
        /// The SetAllForumComments
        /// </summary>
        /// <param name="insertList">The insertList<see cref="List{ForumComment}"/></param>
        /// <param name="updateList">The updateList<see cref="List{ForumComment}"/></param>
        /// <param name="deleteMainCommentList">The deleteMainCommentList<see cref="List{ForumComment}"/></param>
        /// <param name="replyDeleteList">The replyDeleteList<see cref="List{Reply}"/></param>
        /// <param name="lessonId">The lessonId<see cref="int"/></param>
        public void SetAllForumComments(List<ForumComment> insertList, List<ForumComment> updateList, List<ForumComment> deleteMainCommentList, List<Reply> replyDeleteList, int lessonId)
        {
            this.dbAccessLayer.InsertAllForumComment(insertList, updateList, deleteMainCommentList, replyDeleteList, lessonId);
        }

        /// <summary>
        /// The GetForumCommentForLesson
        /// </summary>
        /// <param name="forumCommentId">The forumCommentId<see cref="string"/></param>
        /// <param name="lessonId">The lessonId<see cref="int"/></param>
        /// <returns>The <see cref="ForumComment"/></returns>
        public ForumComment GetForumCommentForLesson(string forumCommentId, int lessonId)
        {
            return this.dbAccessLayer.GetForumComment(forumCommentId, lessonId);
        }

        /// <summary>
        /// The SetForumCommentForLesson
        /// </summary>
        /// <param name="forumData">The forumData<see cref="ForumComment"/></param>
        /// <param name="lessonId">The lessonId<see cref="int"/></param>
        public void SetForumCommentForLesson(ForumComment forumData, int lessonId)
        {
            List<ForumComment> insertList = new List<ForumComment>
            {
                forumData
            };
            this.dbAccessLayer.InsertUpdateCourseItemComments(insertList, lessonId);
        }
    }
}
