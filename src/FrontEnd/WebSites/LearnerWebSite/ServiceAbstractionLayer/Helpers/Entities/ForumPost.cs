//-------------------------------------------------------------------------------------
// <copyright file="ForumPost.cs" company="Microsoft Corporation">
// Copyright (c) Microsoft Corporation. All rights reserved.
// </copyright>
//-------------------------------------------------------------------------------------
namespace Microsoft.Learning.Mlx.SAL.Helpers.Entities
{
    using System;

    /// <summary>
    /// Forum post
    /// </summary>
    public class ForumPost
    {
        /// <summary>
        /// Gets or sets the identifier.
        /// </summary>
        /// <value>
        /// The identifier.
        /// </value>
        public string Id { get; set; }

        /// <summary>
        /// Gets or sets the author identifier.
        /// </summary>
        /// <value>
        /// The author identifier.
        /// </value>
        public int AuthorId { get; set; }

        /// <summary>
        /// Gets or sets the name of the author.
        /// </summary>
        /// <value>
        /// The name of the author.
        /// </value>
        public string AuthorName { get; set; }

        /// <summary>
        /// Gets or sets the author profile image.
        /// </summary>
        /// <value>
        /// The author profile image.
        /// </value>
        public string AuthorProfileImage { get; set; }

        /// <summary>
        /// Gets or sets the date posted.
        /// </summary>
        /// <value>
        /// The date posted.
        /// </value>
        public DateTime DatePosted { get; set; }

        /// <summary>
        /// Gets or sets the post message.
        /// </summary>
        /// <value>
        /// The post message.
        /// </value>
        public string PostMessage { get; set; }

        /// <summary>
        /// Gets or sets the parent post.
        /// </summary>
        /// <value>
        /// The parent post.
        /// </value>
        public string ParentPost { get; set; }
    }
}