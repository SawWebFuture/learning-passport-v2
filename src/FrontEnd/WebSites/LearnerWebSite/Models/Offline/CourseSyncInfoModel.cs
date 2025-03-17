// <copyright file="CourseSyncInfoModel.cs" company="Microsoft Corporation">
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
    public class CourseSyncInfoModel
    {
        /// <summary>
        /// The total number of pending courses to be synced
        /// </summary>
        [JsonProperty(PropertyName = "pendingcoursesynccount")]
        public int PendingCourseSyncCount { get; set; }

        /// <summary>
        /// List of pending courses to be synced
        /// </summary>
        [JsonProperty(PropertyName = "pendingcourses")]
        public List<PendingCourseSyncModel> PendingCourseSync { get; set; }
    }
}
