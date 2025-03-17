// ***********************************************************************
// <copyright file="ServiceForumManager.cs" 
//    company="Microsoft Corporation">
//    (c) © 2013 Microsoft Corporation. All rights reserved.
// </copyright>
// <summary></summary>
// ***********************************************************************;

namespace MEC_Mobile.Manager.ServiceManager
{
    using System;
    using System.Collections.Generic;
    using System.Linq;
    using System.Threading.Tasks;
    using MEC_Mobile.Model;

    /// <summary>
    /// Defines the <see cref="ServiceForumManager" />
    /// </summary>
    internal class ServiceForumManager : IServiceForumManager
    {
        /// <summary>
        /// Lazy instance
        /// </summary>
        private static readonly Lazy<ServiceForumManager> ServiceForum =
            new Lazy<ServiceForumManager>(() => new ServiceForumManager());

        /// <summary>
        /// Defines the irest
        /// </summary>
        private IRestService irest;

        /// <summary>
        /// Prevents a default instance of the <see cref="ServiceForumManager"/> class from being created.
        /// </summary>
        private ServiceForumManager()
        {
        }

        /// <summary>
        /// Gets the Instance
        /// </summary>
        public static ServiceForumManager Instance => ServiceForum.Value;

        /// <summary>
        /// The GetForumCommentsForLesson
        /// </summary>
        /// <param name="lessonId">The lessonId<see cref="int"/></param>
        /// <returns>The <see cref="Task{List{ForumComment}}"/></returns>
        public async Task<List<ForumComment>> GetForumCommentsForLesson(int lessonId)
        {
            try
            {
                this.irest = IRestService.Instance;
                List<ServerForumComment> forumCommentInfoList = await this.irest.GetForumCommentsForLesson(lessonId);
                List<ForumComment> commentsListWithReplies = this.GetCommentsListWithReplies(forumCommentInfoList);
                return commentsListWithReplies;
            }
            catch (Exception)
            {
                throw;
            }
        }

        /// <summary>
        /// The GetCommentsListWithReplies
        /// </summary>
        /// <param name="forumCommentInfoList">The forumCommentInfoList<see cref="List{ServerForumComment}"/></param>
        /// <returns>The <see cref="List{ForumComment}"/></returns>
        private List<ForumComment> GetCommentsListWithReplies(List<ServerForumComment> forumCommentInfoList)
        {
            List<ServerForumComment> mainCommentList = forumCommentInfoList.Where(m => m.ParentPost == null).ToList(); // retrieved maincomments

            List<ForumComment> commentsListWithReplies = new List<ForumComment>();
            foreach (ServerForumComment forumCommentInfo in mainCommentList)     // looping through main comments instead of looping whole comments list(containing comments and reply comments) to reduce number of "for loop" iterations.
            {
                ForumComment commentData = new ForumComment
                {
                    Id = forumCommentInfo.Id,
                    AuthorName = forumCommentInfo.AuthorName,
                    AuthorProfileImage = forumCommentInfo.AuthorProfileImage,
                    ParentPost = forumCommentInfo.ParentPost,
                    PostMessage = forumCommentInfo.PostMessage,
                    DatePosted = forumCommentInfo.DatePosted,
                    AuthorId = forumCommentInfo.AuthorId
                };
                List<ServerForumComment> repliesList = forumCommentInfoList.Where(m => (m.ParentPost != null && m.ParentPost.Equals(forumCommentInfo.Id))).ToList();
                List<Reply> repliesCommentList = new List<Reply>();
                if (null != repliesList && repliesList.Count > 0)
                {
                    foreach (ServerForumComment forumReplyComment in repliesList)
                    {
                        Reply replyCommenttData = new Reply
                        {
                            Id = forumReplyComment.Id,
                            AuthorName = forumReplyComment.AuthorName,
                            AuthorProfileImage = forumReplyComment.AuthorProfileImage,
                            ParentPost = forumReplyComment.ParentPost,
                            PostMessage = forumReplyComment.PostMessage,
                            DatePosted = forumReplyComment.DatePosted,
                            AuthorId = forumReplyComment.AuthorId
                        };
                        repliesCommentList.Add(replyCommenttData);
                    }
                }
                commentData.RepliesList = repliesCommentList;
                commentsListWithReplies.Add(commentData);
            }
            return commentsListWithReplies;
        }

        /// <summary>
        /// The SubmitForumCommentForLesson
        /// </summary>
        /// <param name="lessonId">The lessonId<see cref="int"/></param>
        /// <param name="postMessage">The postMessage<see cref="string"/></param>
        /// <param name="parentPost">The parentPost<see cref="string"/></param>
        /// <returns>The <see cref="Task{ForumComment}"/></returns>
        public async Task<ForumComment> SubmitForumCommentForLesson(int lessonId, string postMessage, string parentPost)
        {
            try
            {
                this.irest = IRestService.Instance;
                ServerForumComment forumCommentInfo = await this.irest.SubmitForumCommentForLesson(lessonId, postMessage, parentPost);
                ForumComment commentData = new ForumComment
                {
                    Id = forumCommentInfo.Id,
                    AuthorName = forumCommentInfo.AuthorName,
                    AuthorProfileImage = forumCommentInfo.AuthorProfileImage,
                    ParentPost = forumCommentInfo.ParentPost,
                    PostMessage = forumCommentInfo.PostMessage,
                    DatePosted = forumCommentInfo.DatePosted,
                    AuthorId = forumCommentInfo.AuthorId,
                    RepliesList = new List<Reply>()
                };
                return commentData;
            }
            catch (Exception)
            {
                throw;
            }
        }

        /// <summary>
        /// The SubmitReplyCommentForLesson
        /// </summary>
        /// <param name="lessonId">The lessonId<see cref="int"/></param>
        /// <param name="postMessage">The postMessage<see cref="string"/></param>
        /// <param name="parentPost">The parentPost<see cref="string"/></param>
        /// <returns>The <see cref="Task{Reply}"/></returns>
        public async Task<Reply> SubmitReplyCommentForLesson(int lessonId, string postMessage, string parentPost)
        {
            try
            {
                this.irest = IRestService.Instance;
                ServerForumComment forumCommentInfo = await this.irest.SubmitForumCommentForLesson(lessonId, postMessage, parentPost);
                Reply replyCommentData = new Reply
                {
                    Id = forumCommentInfo.Id,
                    AuthorName = forumCommentInfo.AuthorName,
                    AuthorProfileImage = forumCommentInfo.AuthorProfileImage,
                    ParentPost = forumCommentInfo.ParentPost,
                    PostMessage = forumCommentInfo.PostMessage,
                    DatePosted = forumCommentInfo.DatePosted,
                    AuthorId = forumCommentInfo.AuthorId
                };
                return replyCommentData;
            }
            catch (Exception)
            {
                throw;
            }
        }
    }
}
