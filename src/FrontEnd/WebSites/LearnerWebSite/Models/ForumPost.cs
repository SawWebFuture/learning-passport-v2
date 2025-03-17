// ***********************************************************************
// <copyright file="ForumPost.cs" company="Microsoft Corporation">
// Copyright (c) Microsoft Corporation. All rights reserved.
// </copyright>
// <summary></summary>
// ***********************************************************************

namespace Microsoft.Learning.Mlx.Models
{
    using System;

    /// <summary>
    /// Class Forum Post.
    /// </summary>
    public class ForumPost
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="ForumPost"/> class.
        /// </summary>
        public ForumPost()
        {
        }

        /// <summary>
        /// Gets or sets the identifier.
        /// </summary>
        /// <value>The identifier.</value>
        public string Id { get; set; }

        /// <summary>
        /// Gets or sets the thread identifier.
        /// </summary>
        /// <value>The thread identifier.</value>
        public string ThreadId { get; set; }

        /// <summary>
        /// Gets or sets the thread description.
        /// </summary>
        /// <value>The thread description.</value>
        public string ThreadDescription { get; set; }

        /// <summary>
        /// Gets or sets the author.
        /// </summary>
        /// <value>The author.</value>
        public User Author { get; set; }

        /// <summary>
        /// Gets or sets the date posted.
        /// </summary>
        /// <value>The date posted.</value>
        public DateTime DatePosted { get; set; }

        /// <summary>
        /// Gets or sets the post message.
        /// </summary>
        /// <value>The post message.</value>
        public string PostMessage { get; set; }

        /// <summary>
        /// Gets or sets the likes.
        /// </summary>
        /// <value>The likes.</value>
        public int Likes { get; set; }

        /// <summary>
        /// Gets or sets the feedback users.
        /// </summary>
        /// <value>The feedback users.</value>
        public string FeedbackUsers { get; set; }

        /// <summary>
        /// Gets or sets the parent post.
        /// </summary>
        /// <value>The parent post.</value>
        public string ParentPost { get; set; }
    }
}
