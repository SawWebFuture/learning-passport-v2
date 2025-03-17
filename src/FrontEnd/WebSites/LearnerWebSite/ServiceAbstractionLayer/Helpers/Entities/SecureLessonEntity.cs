// ***********************************************************************
// <copyright file="SecureLessonEntity.cs" company="Microsoft Corporation">
// Copyright (c) Microsoft Corporation. All rights reserved.
// </copyright>
// <summary></summary>
// ***********************************************************************

namespace Microsoft.Learning.Mlx.SAL.Helpers.Entities
{
    using System;
    using System.Collections.Generic;
    using System.Linq;
    using System.Web;

    /// <summary>
    /// Helpers for Security of Content
    /// </summary>
    public class SecureLessonEntity
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="SecureLessonEntity"/> class.
        /// </summary>
        /// <param name="lessonId">The Lesson identifier</param>
        /// <param name="url">Input URL</param>
        public SecureLessonEntity(int lessonId, string url)
        {
            this.LessonId = lessonId;
            this.LessonDownloadURL = url;
        }

        /// <summary>
        /// Gets or sets a LessonId
        /// </summary>
        public int LessonId { get; set; }

        /// <summary>
        /// Gets or sets a LessonDownloadURL
        /// </summary>
        public string LessonDownloadURL { get; set; }
    }
}