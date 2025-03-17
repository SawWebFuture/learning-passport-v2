// ***********************************************************************
// <copyright file="ServerForumComment.cs" 
//    company="Microsoft Corporation">
//    (c) © 2013 Microsoft Corporation. All rights reserved.
// </copyright>
// <summary></summary>
// ***********************************************************************;

namespace MEC_Mobile.Manager.ServiceManager
{
    /// <summary>
    /// Defines the <see cref="ServerForumComment" />
    /// </summary>
    public class ServerForumComment
    {
        /// <summary>
        /// Gets or sets the Id
        /// </summary>
        public string Id { get; set; }

        /// <summary>
        /// Gets or sets the AuthorId
        /// </summary>
        public int AuthorId { get; set; }

        /// <summary>
        /// Gets or sets the AuthorName
        /// </summary>
        public string AuthorName { get; set; }

        /// <summary>
        /// Gets or sets the AuthorProfileImage
        /// </summary>
        public string AuthorProfileImage { get; set; }

        /// <summary>
        /// Gets or sets the DatePosted
        /// </summary>
        public string DatePosted { get; set; }

        /// <summary>
        /// Gets or sets the PostMessage
        /// </summary>
        public string PostMessage { get; set; }

        /// <summary>
        /// Gets or sets the ParentPost
        /// </summary>
        public string ParentPost { get; set; }
    }
}
