// ***********************************************************************
// <copyright file="LessonBulk.cs" company="Microsoft Corporation">
// Copyright (c) Microsoft Corporation. All rights reserved.
// </copyright>
// <summary></summary>
// ***********************************************************************

namespace Microsoft.Learning.Mlx.SAL.Models.BulkContent
{
    using System;
    using Microsoft.Learning.Mlx.Models;

    /// <summary>
    /// Inheriting the Lesson model used for adding new lessons, and adding an optional course item id property
    /// </summary>
    public class LessonBulk : Lesson
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="LessonBulk"/> class.
        /// $Parameterless$ Constructor for default instance creation
        /// </summary>
        public LessonBulk()
        {
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="LessonBulk"/> class from a course content item object
        /// </summary>
        /// <param name="courseContentItem">Course content item instance</param>
        /// <param name="includeUuid">If uuid field should be included in the LessonBulk object.</param>
        public LessonBulk(CourseContentItem courseContentItem, bool includeUuid = false)
        {
            LessonResult lesson = courseContentItem.Data as LessonResult;
            this.Title = lesson.Title;
            this.Description = lesson.Description;
            this.DownloadUrl = lesson.DownloadUrl;
            this.DisplayOrder = courseContentItem.DisplayOrder;
            this.FileType = lesson.FileType;
            this.FileExtension = lesson.FileExtension;

            Enum.TryParse(lesson.LessonType, out LessonType lessonType);
            this.LessonType = lessonType;

            if (Commons.ConfigHelper.OfflineCloud || Commons.ConfigHelper.HubDevice)
            {
                this.ThumbnailUrl = lesson.ThumbnailUrl;
                this.CourseItemId = courseContentItem.CourseItemId;
            }

            // this is only included for content sync flow where we need uuid to be present on the edge devices as well.
            if (includeUuid)
            {
                this.CourseItemUuid = courseContentItem.Uuid;
                this.Uuid = lesson.Uuid;
            }
        }

        /// <summary>
        /// Gets or sets the course item identifier.
        /// </summary>
        /// <value>
        /// The course item identifier.
        /// </value>
        public int CourseItemId { get; set; }

        /// <summary>
        /// Gets or sets unique GUID for Course item.
        /// </summary>
        public string CourseItemUuid { get; set; }
    }
}