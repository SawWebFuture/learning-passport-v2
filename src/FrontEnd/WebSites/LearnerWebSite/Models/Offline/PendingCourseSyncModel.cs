// <copyright file="PendingCourseSyncModel.cs" company="Microsoft Corporation">
// Copyright (c) Microsoft Corporation. All rights reserved.
// </copyright>
//-----------------------------------------------------------------------

namespace Microsoft.Learning.Mlx.Models.Offline
{
    using System.Collections.Generic;
    using Newtonsoft.Json;

    /// <summary>
    /// Model for returning count of pending course to be synced
    /// </summary>
    public class PendingCourseSyncModel
    {
        /// <summary>
        /// The total number of pending courses to be synced
        /// </summary>
        [JsonProperty(PropertyName = "courseuuid")]
        public System.Guid CourseUuid { get; set; }

        /// <summary>
        /// The total number of pending courses to be synced
        /// </summary>
        [JsonProperty(PropertyName = "coursename")]
        public string CourseName { get; set; }

        /// <summary>
        /// The total number of pending courses to be synced
        /// </summary>
        [JsonProperty(PropertyName = "retrycount")]
        public byte? RetryCount { get; set; }

        /// <summary>
        /// content synced flag
        /// </summary>
        [JsonProperty(PropertyName = "iscontentsynced")]
        public bool? IsContentSynced { get; set; }
    }
}
