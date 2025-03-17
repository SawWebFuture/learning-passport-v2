// ***********************************************************************
// <copyright file="ForumPostEntry.cs" company="Microsoft Corporation">
// Copyright (c) Microsoft Corporation. All rights reserved.
// </copyright>
// <summary></summary>
// ***********************************************************************

[module: System.Diagnostics.CodeAnalysis.SuppressMessage("StyleCop.CSharp.MaintainabilityRules", "*", Justification = "Suppression is OK here.")]

namespace Microsoft.Learning.Mlx.Models
{
    using System;
    using Microsoft.Azure.Cosmos.Table;

    /// <summary>
    /// Class ForumPostEntry.
    /// </summary>
    /// <seealso cref="TableEntity" />
    public class ForumPostEntry : TableEntity
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="ForumPostEntry"/> class.
        /// </summary>
        /// <param name="partitionKey">A string containing the partition key of the <see cref="T:Microsoft.WindowsAzure.Storage.Table.TableEntity" /> to be initialized.</param>
        /// <param name="rowKey">A string containing the row key of the <see cref="T:Microsoft.WindowsAzure.Storage.Table.TableEntity" /> to be initialized.</param>
        public ForumPostEntry(string partitionKey, string rowKey)
            : base(partitionKey, rowKey)
        {
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="ForumPostEntry"/> class.
        /// </summary>
        public ForumPostEntry()
        {
        }

        /// <summary>
        /// Gets or sets the author identifier.
        /// </summary>
        /// <value>The author identifier.</value>
        public int AuthorId { get; set; }

        /// <summary>
        /// Gets or sets the first name of the author.
        /// </summary>
        /// <value>The first name of the author.</value>
        public string AuthorFirstName { get; set; }

        /// <summary>
        /// Gets or sets the last name of the author.
        /// </summary>
        /// <value>The last name of the author.</value>
        public string AuthorLastName { get; set; }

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

    /// <summary>
    /// Class RemoveForumPostEntity.
    /// </summary>
    /// <seealso cref="TableEntity" />
    public class RemoveForumPostEntity : TableEntity
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="RemoveForumPostEntity"/> class.
        /// </summary>
        public RemoveForumPostEntity()
        {
        }

        /// <summary>
        /// Gets or sets the lesson identifier.
        /// </summary>
        /// <value>The lesson identifier.</value>
        public string LessonId { get; set; }

        /// <summary>
        /// Gets or sets the audit message.
        /// </summary>
        /// <value>The audit message.</value>
        public string AuditMessage { get; set; }

        /// <summary>
        /// Gets or sets the post message.
        /// </summary>
        /// <value>The post message.</value>
        public string PostMessage { get; set; }

        /// <summary>
        /// Gets or sets the date posted.
        /// </summary>
        /// <value>The date posted.</value>
        public DateTime DatePosted { get; set; }

        /// <summary>
        /// Gets or sets the author identifier.
        /// </summary>
        /// <value>The author identifier.</value>
        public int AuthorId { get; set; }

        /// <summary>
        /// Gets or sets the parent post.
        /// </summary>
        /// <value>The parent post.</value>
        public string ParentPost { get; set; }

        /// <summary>
        /// Gets or sets the lesson URL.
        /// </summary>
        /// <value>The lesson URL.</value>
        public string LessonUrl { get; set; }
    }
}
