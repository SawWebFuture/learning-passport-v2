//-------------------------------------------------------------------------------------
// <copyright file="BaseCourseModel.cs" company="Microsoft Corporation">
// Copyright (c) Microsoft Corporation. All rights reserved.
// </copyright>
//-------------------------------------------------------------------------------------
namespace Microsoft.Learning.Mlx.Models
{
    /// <summary>
    /// Course model
    /// </summary>
    public class BaseCourseModel
    {
        /// <summary>
        /// Gets or sets the name of the course.
        /// </summary>
        public string CourseName { get; set; }

        /// <summary>
        /// Gets or sets the course description.
        /// </summary>
        public string CourseDescription { get; set; }

        /// <summary>
        /// Gets or sets the course identifier.
        /// </summary>
        public int ProductId { get; set; }

        /// <summary>
        /// Gets or sets the course logo url.
        /// </summary>
        public string CourseImage { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether this instance is registered.
        /// </summary>
        /// <value>
        ///   <c>true</c> if this instance is registered; otherwise, <c>false</c>.
        /// </value>
        public bool IsRegistered { get; set; }

        /// <summary>
        /// Gets or sets the URL for the feedback form.
        /// </summary>
        /// <value>
        /// URL of the feedback form
        /// </value>
        public string FeedbackFormURL { get; set; }
    }
}
