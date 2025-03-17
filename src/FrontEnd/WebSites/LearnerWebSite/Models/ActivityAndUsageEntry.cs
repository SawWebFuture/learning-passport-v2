// ***********************************************************************
// <copyright file="ActivityAndUsageEntry.cs" company="Microsoft Corporation">
// Copyright (c) Microsoft Corporation. All rights reserved.
// </copyright>
// <summary></summary>
// ***********************************************************************

namespace Microsoft.Learning.Mlx.Models
{
    using Microsoft.Azure.Cosmos.Table;

    /// <summary>
    /// Class ActivityAndUsageEntry
    /// </summary>
    /// <seealso cref="TableEntity" />
    public class ActivityAndUsageEntry : TableEntity
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="ActivityAndUsageEntry"/> class.
        /// </summary>
        /// <param name="partitionKey">A string containing the partition key of the <see cref="T:Microsoft.WindowsAzure.Storage.Table.TableEntity" /> to be initialized.
        /// CourseId will be stored as partition key for this entry.</param>
        /// <param name="rowKey">A string containing the row key of the <see cref="T:Microsoft.WindowsAzure.Storage.Table.TableEntity" /> to be initialized.</param>
        public ActivityAndUsageEntry(string partitionKey, string rowKey)
            : base(partitionKey, rowKey)
        {
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="ActivityAndUsageEntry" /> class.
        /// </summary>
        public ActivityAndUsageEntry()
        {
        }

        /// <summary>
        /// Gets or sets the page visits.
        /// </summary>
        /// <value>
        /// The page visits.
        /// </value>
        public int PageVisits { get; set; }

        /// <summary>
        /// Gets or sets the time spent.
        /// </summary>
        /// <value>
        /// The time spent.
        /// </value>
        public int TimeSpent { get; set; }
    }
}