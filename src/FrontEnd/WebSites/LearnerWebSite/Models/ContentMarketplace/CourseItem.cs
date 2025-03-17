// <copyright file="CourseItem.cs" company="Microsoft Corporation">
// Copyright (c) Microsoft Corporation. All rights reserved.
// </copyright>
// <summary></summary>
// ***********************************************************************

namespace Microsoft.Learning.Mlx.Models
{
    /// <summary>
    /// Represents an individual course with details such as name, description, and resources.
    /// </summary>
    public class CourseItem
    {
        /// <summary>
        /// ID of the course.
        /// </summary>
        public string CourseId { get; set; }

        /// <summary>
        /// Name of the course.
        /// </summary>
        public string CourseName { get; set; }

        /// <summary>
        /// URL to access the course.
        /// </summary>
        public string CourseURL { get; set; }

        /// <summary>
        /// URL of the course logo.
        /// </summary>
        public string LogoURL { get; set; }

        /// <summary>
        /// Detailed description of the course.
        /// </summary>
        public string CourseDescription { get; set; }

        /// <summary>
        /// Language in which the course is offered.
        /// </summary>
        public string CourseLanguage { get; set; }

        /// <summary>
        /// Brief summary of the course.
        /// </summary>
        public string CourseSummary { get; set; }

        /// <summary>
        /// URL for supplementary learning resources related to the course.
        /// </summary>
        public string SupplementaryResourcesURL { get; set; }

        /// <summary>
        /// URL of the course thumbnail image.
        /// </summary>
        public string ThumbnailURL { get; set; }
    }
}
