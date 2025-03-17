// ***********************************************************************
// <copyright file="ForumsProvider.cs" company="Microsoft Corporation">
// Copyright (c) Microsoft Corporation. All rights reserved.
// </copyright>
// <summary></summary>
// ***********************************************************************

namespace Microsoft.Learning.Mlx.DataAccess
{
    using System;
    using System.Collections.Generic;
    using System.Linq;
    using System.Net;
    using System.Threading.Tasks;
    using Microsoft.Azure.Cosmos.Table;
    using Microsoft.Learning.Mlx.Commons;
    using Microsoft.Learning.Mlx.Diagnostics;
    using Microsoft.Learning.Mlx.Models;

    /// <summary>
    /// Class ForumsProvider.
    /// </summary>
    /// <seealso cref="Microsoft.Learning.Mlx.DataAccess.IForumsProvider" />
    public class ForumsProvider : IForumsProvider
    {
        /// <summary>
        /// The c forum post notification format
        /// </summary>
        public const string ConstantForumPostNotificationFormat = @"<p>A new forum post is made. To review to post and reply, <a href='$SITEROOT$/learner#/course/$COURSEID$/item/$LESSONID$'>Click here</a>.</p> <p>Post Details:<br/><br/>Course Name: $COURSENAME$<br/>User: $FIRSTNAME$ $LASTNAME$<br/>Content: <br/>$POSTCONTENT$</p>";

        /// <summary>
        /// The forums table store context
        /// </summary>
        private ForumsTableStoreContext forumsTableStoreContext;

        /// <summary>
        /// Gets the forum threads.
        /// </summary>
        /// <param name="courseId">The course identifier.</param>
        /// <param name="startIndex">The start index.</param>
        /// <param name="count">The count.</param>
        /// <param name="sortMethod">The sort method.</param>
        /// <returns>Forum Thread Entry.</returns>
        public IEnumerable<ForumThreadEntry> GetForumThreads(string courseId, int startIndex, int count, int sortMethod)
        {
            this.EnsureCreateContext();

            this.forumsTableStoreContext.CreateForumIfDoesntExist(courseId);

            var forumTable = this.forumsTableStoreContext.GetTable(this.forumsTableStoreContext.GetForumThreadTableName());
            var forumThreads = from threads in forumTable.CreateQuery<ForumThreadEntry>()
                               where threads.PartitionKey == courseId
                               select threads;

            var sortedResponse = forumThreads.ToList();

            switch (sortMethod)
            {
                case 0:
                    sortedResponse = sortedResponse.OrderByDescending(x => x.ThreadChangeTime).ToList();
                    break;
                case 1:
                    sortedResponse = sortedResponse.OrderByDescending(x => x.PostCount).ThenByDescending(x => x.ThreadChangeTime).ToList();
                    break;
                default:
                    sortedResponse = sortedResponse.OrderByDescending(x => x.ThreadChangeTime).ToList();
                    break;
            }

            // a count < 0 means take all
            if (count < 0)
            {
                return sortedResponse.Skip(startIndex);
            }
            else
            {
                return sortedResponse.Skip(startIndex).Take(count);
            }
        }

        /// <summary>
        /// Gets the forum posts.
        /// </summary>
        /// <param name="courseId">The course identifier.</param>
        /// <param name="threadId">The thread identifier.</param>
        /// <returns>Forum Post Entry.</returns>
        public IEnumerable<ForumPostEntry> GetForumPosts(string courseId, string threadId)
        {
            this.EnsureCreateContext();

            this.forumsTableStoreContext.CreateForumIfDoesntExist(courseId);

            var forumTable = this.forumsTableStoreContext.GetTable(this.forumsTableStoreContext.GetForumPostTableName(courseId));
            var result = (from posts in forumTable.CreateQuery<ForumPostEntry>()
                          where posts.PartitionKey == threadId
                          select posts).ToArray();
            return result;
        }

        /// <summary>
        /// Posts to forum.
        /// </summary>
        /// <param name="courseId">The course identifier.</param>
        /// <param name="threadName">Name of the thread.</param>
        /// <param name="category">The category.</param>
        /// <param name="post">The post.</param>
        /// <returns>Forum Post Entry.</returns>
        /// <exception cref="ArgumentNullException">Throws exception</exception>
        /// <exception cref="SangamException">Throws exception
        /// </exception>
        public async Task<ForumPostEntry> PostToForumAsync(string courseId, string threadName, int category, ForumPostEntry post)
        {
            if (post == null)
            {
                throw new ArgumentNullException("post");
            }

            this.EnsureCreateContext();

            string threadId = post.PartitionKey;

            if (category > 2 || category < 0)
            {
                category = 0;
            }

            threadId = this.CreateThreadIfDoesntExist(courseId, threadName, category, post);

            /*
             * Currently we don't have a check to prevent adding a child to a post, 
             * which is already a child of another post. Also, we dont't have a check to prevent adding
             * a post with invalid parent-post id. It is assumed that the client 
             * would not make such a request
             * 
             * Adding these two scenarios assuming there can be only 2 levels: Parent and child. (Child of a child not permitted.)
             * 
             * ToDo: Need to handle response on web client
             */
            var forumTableForThreads = this.forumsTableStoreContext.GetTable(this.forumsTableStoreContext.GetForumPostTableName(courseId));

            if (post.ParentPost != null)
            {
                IEnumerable<ForumPostEntry> forumPostEntries =
                from posts in forumTableForThreads.CreateQuery<ForumPostEntry>()
                where posts.RowKey == post.ParentPost
                select posts;

                if (forumPostEntries.Count() == 0)
                {
                    throw new SangamException(ErrorResource.ErrorInvalidParentPostId, ErrorResourceCode.ErrorInvalidParentPostId, HttpStatusCode.BadRequest);
                }

                ForumPostEntry parentPost = forumPostEntries.ElementAt(0);
                if (parentPost.ParentPost != null)
                {
                    throw new SangamException(ErrorResource.ErrorMaximumDepthReached, ErrorResourceCode.ErrorInvalidParentPostId, HttpStatusCode.PreconditionFailed);
                }
            }

            var forumTable = this.forumsTableStoreContext.GetTable(this.forumsTableStoreContext.GetForumThreadTableName());
            IEnumerable<ForumThreadEntry> threadEntries =
                from threads in forumTable.CreateQuery<ForumThreadEntry>()
                where threads.RowKey == threadId
                select threads;
            ForumThreadEntry thread = threadEntries.ElementAt(0);
            thread.ThreadChangeTime = DateTime.UtcNow;
            thread.PostCount++;

            TableOperation operation = TableOperation.InsertOrReplace(thread);
            await forumTable.ExecuteAsync(operation);

            post.PartitionKey = threadId;
            post.Likes = 0;
            post.FeedbackUsers = string.Empty;
            operation = TableOperation.Insert(post);

            await forumTableForThreads.ExecuteAsync(operation);

            return post;
        }

        /// <summary>
        /// Deletes the forum posts.
        /// </summary>
        /// <param name="courseId">The course identifier.</param>
        /// <param name="postId">The post identifier.</param>
        /// <param name="auditMessage">The audit message.</param>
        /// <param name="lessonId">The lesson identifier.</param>
        /// <param name="lessonUrl">The lesson URL.</param>
        /// <exception cref="System.ArgumentNullException">audit Message</exception>
        public async Task DeleteForumPostsAsync(string courseId, string postId, string auditMessage, string lessonId, string lessonUrl)
        {
            if (auditMessage == null)
            {
                throw new ArgumentNullException("auditMessage");
            }

            this.EnsureCreateContext();

            var forumPostTable = this.forumsTableStoreContext.GetTable(this.forumsTableStoreContext.GetForumPostTableName(courseId));
            IEnumerable<RemoveForumPostEntity> postEntries =
            from posts in forumPostTable.CreateQuery<RemoveForumPostEntity>()
            where posts.RowKey == postId
            select posts;

            IEnumerable<RemoveForumPostEntity> postEntriesChildren =
            from posts in forumPostTable.CreateQuery<RemoveForumPostEntity>()
            where posts.ParentPost == postId
            select posts;
            foreach (var postEntry in postEntries)
            {
                await this.DeleteFromForumTableStoreAsync(forumPostTable, postEntry, auditMessage, courseId, lessonId, lessonUrl);
            }

            if (postEntriesChildren.Count() > 0)
            {
                foreach (var postEntryChild in postEntriesChildren)
                {
                    await this.DeleteFromForumTableStoreAsync(forumPostTable, postEntryChild, auditMessage, courseId, lessonId, lessonUrl);
                }
            }
        }

        /// <summary>
        /// Likes the dislike post.
        /// </summary>
        /// <param name="courseId">The course identifier.</param>
        /// <param name="postId">The post identifier.</param>
        /// <param name="likePost">if set to <c>true</c> [like post].</param>
        /// <param name="userId">The user identifier.</param>
        /// <returns>Forum Post Entry.</returns>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Globalization", "CA1305:SpecifyIFormatProvider", MessageId = "System.Int32.ToString", Justification = "Justified")]
        public ForumPostEntry LikeDislikePost(string courseId, string postId, bool likePost, int userId)
        {
            int retries = 0;
            this.EnsureCreateContext();
            ForumPostEntry fpe = new ForumPostEntry();

            while (true && retries < 4)
            {
                var forumTable = this.forumsTableStoreContext.GetTable(this.forumsTableStoreContext.GetForumPostTableName(courseId));
                IEnumerable<ForumPostEntry> postEntries =
                from posts in forumTable.CreateQuery<ForumPostEntry>()
                where posts.RowKey == postId
                select posts;

                fpe = postEntries.ElementAt(0);

                if (fpe.FeedbackUsers.Contains(userId.ToString()))
                {
                    return fpe;
                }

                if (likePost)
                {
                    fpe.Likes++;
                }
                else
                {
                    fpe.Likes--;
                }

                fpe.FeedbackUsers += " " + userId.ToString();

                TableOperation operation = TableOperation.InsertOrReplace(fpe);
                var result = forumTable.ExecuteAsync(operation);
                if ((int)result.Status.GetTypeCode() == 200)
                {
                    break;
                }

                retries++;
            }

            return fpe;
        }

        /// <summary>
        /// Class GetForumPostByThreadAndCommentForCourse
        /// </summary>
        /// <param name="courseId">courseId</param>
        /// <param name="threadId">threadId</param>
        /// <param name="postId">postId</param>
        /// <returns>courseId,threadId,postId</returns>
        public ForumPostEntry GetForumPostByThreadAndCommentForCourse(string courseId, string threadId, string postId)
        {
            this.EnsureCreateContext();

            var forumTable = this.forumsTableStoreContext.GetTable(this.forumsTableStoreContext.GetForumPostTableName(courseId));
            var result = (from posts in forumTable.CreateQuery<ForumPostEntry>()
                          where posts.PartitionKey == threadId && posts.RowKey == postId
                          select posts).ToArray();
            return result.FirstOrDefault();
        }

        /// <summary>
        /// Deletes from forum table store.
        /// </summary>
        /// <param name="forumPostTable">The forum post table.</param>
        /// <param name="postEntry">The post entry.</param>
        /// <param name="auditMessage">The audit message.</param>
        /// <param name="courseId">The course identifier.</param>
        /// <param name="lessonId">The lesson identifier.</param>
        /// <param name="lessonUrl">The lesson URL.</param>
        private async Task DeleteFromForumTableStoreAsync(CloudTable forumPostTable, RemoveForumPostEntity postEntry, string auditMessage, string courseId, string lessonId, string lessonUrl)
        {
            // Here we're deleting postEntry object which is technically deleting a row from forum posts table, matching filters defined in "postEntry" object
            // Then we're freeing up the context by calling SaveChanges()
            // Then we're creating a new object/row into forumPostsAuditTable
            TableOperation operation = TableOperation.Delete(postEntry);
            await forumPostTable.ExecuteAsync(operation);

            postEntry.AuditMessage = auditMessage;
            postEntry.PartitionKey = courseId;
            postEntry.LessonId = lessonId;
            postEntry.LessonUrl = lessonUrl;
            operation = TableOperation.Insert(postEntry);
            var deleteAuditTable = this.forumsTableStoreContext.GetTable(this.forumsTableStoreContext.GetForumPostDeleteAuditTableName());
            await deleteAuditTable.ExecuteAsync(operation);
        }

        /// <summary>
        /// Creates the thread if does not exist.
        /// </summary>
        /// <param name="courseId">The course identifier.</param>
        /// <param name="threadName">Name of the thread.</param>
        /// <param name="category">The category.</param>
        /// <param name="post">The post.</param>
        /// <returns>System String.</returns>
        private string CreateThreadIfDoesntExist(string courseId, string threadName, int category, ForumPostEntry post)
        {
            this.forumsTableStoreContext.CreateForumIfDoesntExist(courseId);

            var forumTable = this.forumsTableStoreContext.GetTable(this.forumsTableStoreContext.GetForumThreadTableName());
            IEnumerable<ForumThreadEntry> forumThreads = from threads in forumTable.CreateQuery<ForumThreadEntry>()
                                                         where threads.PartitionKey == courseId
                                                         select threads;

            bool foundThread = false;
            foreach (ForumThreadEntry thread in forumThreads)
            {
                if (thread.RowKey == post.PartitionKey)
                {
                    foundThread = true;
                }
            }

            string threadId = post.PartitionKey;

            if (!foundThread)
            {
                if (string.IsNullOrEmpty(post.PartitionKey))
                {
                    threadId = Guid.NewGuid().ToString();
                }

                ForumThreadEntry forumThreadEntry = new ForumThreadEntry(courseId, threadId)
                {
                    ThreadDescription = threadName,
                    ThreadChangeTime = DateTime.UtcNow,
                    Category = category,
                    CreationTime = DateTime.UtcNow
                };
                TableOperation operation = TableOperation.Insert(forumThreadEntry);
                forumTable.Execute(operation);
            }

            return threadId;
        }

        /// <summary>
        /// Ensures the create context.
        /// </summary>
        private void EnsureCreateContext()
        {
            if (this.forumsTableStoreContext == null)
            {
                this.forumsTableStoreContext = new ForumsTableStoreContext();
            }
        }
    }
}
