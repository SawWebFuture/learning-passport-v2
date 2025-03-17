// ***********************************************************************
// <copyright file="CourseStorageEntity.cs" company="Microsoft Corporation">
// Copyright (c) Microsoft Corporation. All rights reserved.
// </copyright>
// <summary></summary>
// ***********************************************************************

namespace Microsoft.Learning.Mlx.Models
{
    using System;
    using Microsoft.Azure.Cosmos.Table;

    /// <summary>
    /// Represents a course entity stored in Azure Table Storage, including course details 
    /// and metadata related to the content provider.
    /// </summary>
    public class CourseStorageEntity : TableEntity
    {
        /// <summary>
        /// Unique identifier for the course.
        /// </summary>
        public string CourseId { get; set; }

        /// <summary>
        /// Foreign key referencing the content provider.
        /// </summary>
        public int ContentProviderId { get; set; }

        /// <summary>
        /// Name of the content provider offering the course.
        /// </summary>
        public string ContentProviderName { get; set; }

        /// <summary>
        /// Name of the course.
        /// </summary>
        public string CourseName { get; set; }

        /// <summary>
        /// URL where the course can be accessed.
        /// </summary>
        public string CourseURL { get; set; }

        /// <summary>
        /// Detailed description of the course.
        /// </summary>
        public string CourseDescription { get; set; }

        /// <summary>
        /// Language in which the course is available.
        /// </summary>
        public string CourseLanguage { get; set; }

        /// <summary>
        /// Brief summary of the course content.
        /// </summary>
        public string CourseSummary { get; set; }

        /// <summary>
        /// URL for additional learning resources related to the course.
        /// </summary>
        public string SupplementaryURL { get; set; }

        /// <summary>
        /// URL for the course thumbnail image.
        /// </summary>
        public string ThumbnailURL { get; set; }

        /// <summary>
        /// URL for the course logo.
        /// </summary>
        public string LogoURL { get; set; }

        /// <summary>
        /// Initializes a new instance of the <see cref="CourseStorageEntity"/> class.
        /// </summary>
        public CourseStorageEntity()
        {
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="CourseStorageEntity"/> class.
        /// </summary>
        public CourseStorageEntity(int contentProviderId, string contentProviderName, CourseItem course)
        {
            PartitionKey = "default";
            RowKey = Guid.NewGuid().ToString();
            CourseId = course.CourseId; // Store as unique identifier
            ContentProviderId = contentProviderId;
            ContentProviderName = contentProviderName;
            CourseName = course.CourseName;
            CourseURL = course.CourseURL;
            CourseDescription = course.CourseDescription;
            CourseLanguage = course.CourseLanguage;
            CourseSummary = course.CourseSummary;
            SupplementaryURL = course.SupplementaryResourcesURL;
            ThumbnailURL = course.ThumbnailURL;
            LogoURL = course.LogoURL;
        }
    }
}