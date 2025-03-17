//-------------------------------------------------------------------------------------
// <copyright file="ForumComment.cs" company="Microsoft Corporation">
// Copyright (c) Microsoft Corporation. All rights reserved.
// </copyright>
//-------------------------------------------------------------------------------------
namespace Microsoft.Learning.Mlx.SAL.Helpers.Entities
{
    /// <summary>
    /// Forum comment
    /// </summary>
    public class ForumComment
    {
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