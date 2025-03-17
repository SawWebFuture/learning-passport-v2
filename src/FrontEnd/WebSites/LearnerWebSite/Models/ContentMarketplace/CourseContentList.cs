// <copyright file="CourseContentList.cs" company="Microsoft Corporation">
// Copyright (c) Microsoft Corporation. All rights reserved.
// </copyright>
// <summary></summary>
// ***********************************************************************

using System.Collections.Generic;

namespace Microsoft.Learning.Mlx.Models
{
    /// <summary>
    /// Represents the content provider's course offerings, including a list of courses and provider details.
    /// </summary>
    public class CourseContentList
    {
        /// <summary>
        /// List of courses provided by the content provider.
        /// </summary>
        public List<CourseItem> CourseList { get; set; }

        /// <summary>
        /// Unique identifier for the content provider.
        /// </summary>
        public int ContentProviderId { get; set; }

        /// <summary>
        /// Name of the content provider.
        /// </summary>
        public string ContentProviderName { get; set; }
    }
}