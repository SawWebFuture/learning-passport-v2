// ***********************************************************************
// <copyright file="ForumTopic.cs" company="Microsoft Corporation">
// Copyright (c) Microsoft Corporation. All rights reserved.
// </copyright>
// <summary></summary>
// ***********************************************************************

namespace Microsoft.Learning.Mlx.Models
{
    /// <summary>
    /// Class ForumTopic.
    /// </summary>
    public class ForumTopic
    {
        /// <summary>
        /// Gets or sets the identifier.
        /// </summary>
        /// <value>The identifier.</value>
        public int Id { get; set; }

        /// <summary>
        /// Gets or sets the name of the topic.
        /// </summary>
        /// <value>The name of the topic.</value>
        public string TopicName { get; set; }

        /// <summary>
        /// Gets or sets the topic owner.
        /// </summary>
        /// <value>The topic owner.</value>
        public string TopicOwner { get; set; }

        /// <summary>
        /// Gets or sets the number of posts.
        /// </summary>
        /// <value>The number of posts.</value>
        public int NumberOfPosts { get; set; }
    }
}
