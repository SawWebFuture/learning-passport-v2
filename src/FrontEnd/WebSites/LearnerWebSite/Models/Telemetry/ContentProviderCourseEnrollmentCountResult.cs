// <copyright file="ContentProviderCourseEnrollmentCountResult.cs" company="Microsoft Corporation">
// Copyright (c) Microsoft Corporation. All rights reserved.
// </copyright>

namespace Microsoft.Learning.Mlx.Models
{
    /// <summary>
    /// Class to hold result set for querying content provider courses' enrollment count
    /// </summary>
    public class ContentProviderCourseEnrollmentCountResult
    {
        /// <summary>
        /// Gets or sets the course name retrieved in the result set
        /// </summary>
        public string CourseName { get; set; }

        /// <summary>
        /// Gets or sets the import content type enum integer value retrieved in result set
        /// </summary>
        public int ImportContentType { get; set; }

        /// <summary>
        /// Gets or sets the Enrollment count of the course retrieved in the result set
        /// </summary>
        public long EnrollmentCount { get; set; }
    }
}
