// ***********************************************************************
// <copyright file="ForumThread.cs" company="Microsoft Corporation">
// Copyright (c) Microsoft Corporation. All rights reserved.
// </copyright>
// <summary></summary>
// ***********************************************************************

namespace Microsoft.Learning.Mlx.Models
{
    using System;
    using System.Collections.Generic;

    /// <summary>
    /// Class Forum Thread.
    /// </summary>
    public class ForumThread
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="ForumThread"/> class.
        /// </summary>
        public ForumThread()
        {
        }

        /// <summary>
        /// Gets or sets the thread description.
        /// </summary>
        /// <value>The thread description.</value>
        public string ThreadDescription { get; set; }

        /// <summary>
        /// Gets or sets the thread identifier.
        /// </summary>
        /// <value>The thread identifier.</value>
        public string ThreadId { get; set; }

        /// <summary>
        /// Gets or sets the creation time.
        /// </summary>
        /// <value>The creation time.</value>
        public DateTime CreationTime { get; set; }

        /// <summary>
        /// Gets or sets the posts.
        /// </summary>
        /// <value>The posts.</value>
        public IEnumerable<ForumPost> Posts { get; set; }

        /// <summary>
        /// Gets or sets the thread change time.
        /// </summary>
        /// <value>The thread change time.</value>
        public string ThreadChangeTime { get; set; }

        /// <summary>
        /// Gets or sets the category.
        /// </summary>
        /// <value>The category.</value>
        public int Category { get; set; }

        /// <summary>
        /// Gets or sets the post count.
        /// </summary>
        /// <value>The post count.</value>
        public int PostCount { get; set; }
    }
}
