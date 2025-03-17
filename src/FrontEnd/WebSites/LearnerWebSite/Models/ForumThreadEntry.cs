// ***********************************************************************
// <copyright file="ForumThreadEntry.cs" company="Microsoft Corporation">
// Copyright (c) Microsoft Corporation. All rights reserved.
// </copyright>
// <summary></summary>
// ***********************************************************************

namespace Microsoft.Learning.Mlx.Models
{
    using System;
    using Microsoft.Azure.Cosmos.Table;

    /// <summary>
    /// Class ForumThreadEntry.
    /// </summary>
    /// <seealso cref="TableEntity" />
    public class ForumThreadEntry : TableEntity
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="ForumThreadEntry"/> class.
        /// </summary>
        /// <param name="partitionKey">A string containing the partition key of the <see cref="T:Microsoft.WindowsAzure.Storage.Table.TableEntity" /> to be initialized.</param>
        /// <param name="rowKey">A string containing the row key of the <see cref="T:Microsoft.WindowsAzure.Storage.Table.TableEntity" /> to be initialized.</param>
        public ForumThreadEntry(string partitionKey, string rowKey)
            : base(partitionKey, rowKey)
        {
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="ForumThreadEntry"/> class.
        /// </summary>
        public ForumThreadEntry()
        {
        }

        /// <summary>
        /// Gets or sets the thread description.
        /// </summary>
        /// <value>The thread description.</value>
        public string ThreadDescription { get; set; }

        /// <summary>
        /// Gets or sets the creation time.
        /// </summary>
        /// <value>The creation time.</value>
        public DateTime CreationTime { get; set; }

        /// <summary>
        /// Gets or sets the thread change time.
        /// </summary>
        /// <value>The thread change time.</value>
        public DateTime ThreadChangeTime { get; set; }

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
