// <copyright file="RegisteredCourse.cs" company="Microsoft Corporation">
// Copyright (c) Microsoft Corporation. All rights reserved.
// </copyright>

namespace Microsoft.Learning.Mlx.Models
{
    using System;

    using Microsoft.Learning.Mlx.Models.Enums;

    /// <summary>
    /// Service layer class to store unified data of a course
    /// course + parent category details + assigned highest priority
    /// </summary>
    public class RegisteredCourse
    {
        /// <summary>
        /// Gets or sets the parent category id
        /// </summary>
        public int CategoryId { get; set; }

        /// <summary>
        /// Gets or sets the parent category name
        /// </summary>
        public string CategoryName { get; set; }

        /// <summary>
        /// Gets or sets the json data string holding localized parent category names
        /// </summary>
        public string LocalizedCategoryNames { get; set; }

        /// <summary>
        /// Gets or sets the default language code for setting the parent category name
        /// </summary>
        public string DefaultLanguageCode { get; set; }

        /// <summary>
        /// Gets or sets the course id
        /// </summary>
        public int CourseId { get; set; }

        /// <summary>
        /// Gets or sets the course name
        /// </summary>
        public string CourseName { get; set; }

        /// <summary>
        /// Gets or sets the course description
        /// </summary>
        public string CourseDescription { get; set; }

        /// <summary>
        /// Gets or sets the course thumbnail storage URL 
        /// </summary>
        public string CourseIconFileURL { get; set; }

        /// <summary>
        /// Gets or sets the course's certificate enablement status
        /// </summary>
        public int CertificateStatus { get; set; }

        /// <summary>
        /// Gets or sets the course's registration flow
        /// </summary>
        public int CourseRegistrationFlow { get; set; }

        /// <summary>
        /// Gets or sets the course's import content type
        /// for e.g - self curated or imported from digital learn/ms learn
        /// </summary>
        public ImportContentType ImportContentType { get; set; }

        /// <summary>
        /// Gets or sets the course's import content URL
        /// </summary>
        public string ImportContentURL { get; set; }

        /// <summary>
        /// Gets or sets the course's parent course id
        /// </summary>
        public int ParentCourseId { get; set; }

        /// <summary>
        /// Gets or sets the course's content language
        /// </summary>
        public ContentLanguage ContentLanguage { get; set; }

        /// <summary>
        /// Gets or sets the completion percentage of the course
        /// </summary>
        public double CompletionPercentage { get; set; }

        /// <summary>
        /// Gets or sets the course completion date time structure
        /// </summary>
        public DateTime? CourseEndDateTime { get; set; }

        /// <summary>
        /// Gets or sets the total number of items in the course
        /// </summary>
        public int ChildCount { get; set; }

        /// <summary>
        /// Gets or sets the maximum assigned priority to the course for the user
        /// </summary>
        public int Priority { get; set; }
    }
}
