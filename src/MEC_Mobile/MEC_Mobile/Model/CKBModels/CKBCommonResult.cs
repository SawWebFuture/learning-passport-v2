// ***********************************************************************
// <copyright file="CKBCommonResult.cs" 
//    company="Microsoft Corporation">
//    (c) © 2019 Microsoft Corporation. All rights reserved.
// </copyright>
// <summary></summary>
// ***********************************************************************;

namespace MEC_Mobile.Model.CKBModels
{
    /// <summary>
    /// Properties from the search index definition that are common to all or most of the query results
    /// </summary>
    public class CKBCommonResult
    {
        /// <summary>
        /// Gets or sets the course item id
        /// </summary>
        public string CourseItemId { get; set; }

        /// <summary>
        /// Gets or sets the lesson id
        /// </summary>
        public int LessonId { get; set; }

        /// <summary>
        /// Gets or sets the lesson title
        /// </summary>
        public string Title { get; set; }

        /// <summary>
        /// Gets or sets the lesson filetype
        /// </summary>
        public string FileType { get; set; }

        /// <summary>
        /// Gets or sets the lesson thumbnail url
        /// </summary>
        public string LessonThumbnailUrl { get; set; }

        /// <summary>
        /// Gets or sets the course id
        /// </summary>
        public string CourseId { get; set; }

        /// <summary>
        /// Gets or sets the course name
        /// </summary>
        public string CourseName { get; set; }

        /// <summary>
        /// Gets or sets the course description
        /// </summary>
        public string CourseDescription { get; set; }

        /// <summary>
        /// Gets or sets the course icon file url
        /// </summary>
        public string CourseThumbnailUrl { get; set; }

        /// <summary>
        /// Gets or sets the category id field
        /// </summary>
        public int CategoryId { get; set; }

        /// <summary>
        /// Gets or sets the category name field
        /// </summary>
        public string CategoryName { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether the course item is registered by the user
        /// </summary>
        public bool IsRegistered { get; set; } = false;
    }
}