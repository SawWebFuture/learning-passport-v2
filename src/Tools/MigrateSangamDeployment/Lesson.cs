// ***********************************************************************
// <copyright file="Lesson.cs" company="Microsoft corporation">
//     Copyright (c) . All rights reserved.
// </copyright>
// <summary>Lesson class</summary>
// ***********************************************************************

namespace MigrateSangamDeployment
{
    using System;
    using System.Collections.Generic;
    using System.Linq;
    using System.Text;
    using System.Threading.Tasks;

    /// <summary>
    /// Lesson class
    /// </summary>
    public class Lesson
    {
        /// <summary>
        /// Gets or sets Id
        /// </summary>
        public int Id { get; set; }

        /// <summary>
        /// Gets or sets Title
        /// </summary>
        public string Title { get; set; }

        /// <summary>
        /// Gets or sets Description
        /// </summary>
        public string Description { get; set; }

        /// <summary>
        /// Gets or sets Url
        /// </summary>
        public string Url { get; set; }

        /// <summary>
        /// Gets or sets DownloadUrl
        /// </summary>
        public string DownloadUrl { get; set; }

        /// <summary>
        /// Gets or sets ThumbnailUrl
        /// </summary>
        public string ThumbnailUrl { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether the content is protected
        /// </summary>
        /// <value>
        ///     <c>true</c> indicating that the content is protected, otherwise <c>false</c>
        /// </value>
        public bool IsProtected { get; set; }

        /// <summary>
        /// Gets or sets FileType
        /// </summary>
        public string FileType { get; set; }

        /// <summary>
        /// Gets or sets CourseItemID
        /// </summary>
        public int CourseItemID { get; set; }

        /// <summary>
        /// Gets or sets CourseID
        /// </summary>
        public int CourseID { get; set; }

        /// <summary>
        /// Gets or sets DisplayOrder
        /// </summary>
        public int DisplayOrder { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether the content is published
        /// </summary>
        /// <value>
        ///     <c>true</c> indicating that the content is published, otherwise <c>false</c>
        /// </value>
        public bool IsPublished { get; set; }
    }
}
