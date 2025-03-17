// ***********************************************************************
// <copyright file="IClientForumManager.cs" 
//    company="Microsoft Corporation">
//    (c) © 2013 Microsoft Corporation. All rights reserved.
// </copyright>
// <summary></summary>
// ***********************************************************************;

namespace MEC_Mobile.Manager.ClientManager
{
    /// <summary>
    /// Interface for Client Forum Manager
    /// </summary>
    internal interface IClientForumManager
    {
        /// <summary>
        /// Occurs when [forum data listener].
        /// </summary>
        event ClientConstants.ForumsDataListener ForumDataListener;

        /// <summary>
        /// Occurs when [submit forum data listener].
        /// </summary>
        event ClientConstants.SubmitForumsDataListener SubmitForumDataListener;

        /// <summary>
        /// Gets the forum comments for lesson.
        /// </summary>
        /// <param name="lessonId">The lesson identifier.</param>
        void GetForumCommentsForLesson(int lessonId);

        /// <summary>
        /// Submits the forum comment for lesson.
        /// </summary>
        /// <param name="lessonId">The lesson identifier.</param>
        /// <param name="postMessage">The post message.</param>
        /// <param name="parentPost">The parent post.</param>
        void SubmitForumCommentForLesson(int lessonId, string postMessage, string parentPost);

        /// <summary>
        /// Sets the type of the login object.
        /// </summary>
        /// <param name="loginObject">The login object.</param>
        void SetLoginObjectType(IClientLoginManager loginObject);
    }
}
