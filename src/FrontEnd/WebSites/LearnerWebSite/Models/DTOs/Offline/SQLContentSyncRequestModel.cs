// <copyright file="SQLContentSyncRequestModel.cs" company="Microsoft Corporation">
// Copyright (c) Microsoft Corporation. All rights reserved.
// </copyright>

namespace Microsoft.Learning.Mlx.Models.Offline
{
    using System;

    /// <summary>
    /// SQlContent Sync request Model
    /// </summary>
    public class SQLContentSyncRequestModel
    {
        /// <summary>
        /// Id
        /// </summary>
        public int Id { get; set; }

        /// <summary>
        /// Course Action type
        /// </summary>
        public byte ActionType { get; set; }

        /// <summary>
        /// Content id
        /// </summary>
        public int ContentId { get; set; }

        /// <summary>
        /// Content UUID
        /// </summary>
        public System.Guid ContentUuid { get; set; }

        /// <summary>
        /// Course UUID
        /// </summary>
        public Guid? CourseUuid { get; set; }

        /// <summary>
        /// Category Uuid
        /// </summary>
        public Guid? CategoryUuid { get; set; }

        /// <summary>
        /// Category name
        /// </summary>
        public string CategoryName { get; set; }
    }
}
