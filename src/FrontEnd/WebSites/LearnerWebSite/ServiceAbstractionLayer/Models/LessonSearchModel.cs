//-------------------------------------------------------------------------------------
// <copyright file="LessonSearchModel.cs" company="Microsoft Corporation">
// Copyright (c) Microsoft Corporation. All rights reserved.
// </copyright>
//-------------------------------------------------------------------------------------

namespace Microsoft.Learning.Mlx.SAL.Models
{
    using Microsoft.Learning.Mlx.Models;

    /// <summary>
    /// Common LessonSearchModel that can be used for lesson type responses
    /// </summary>
    /// <seealso cref="Microsoft.Learning.Mlx.Models.BaseCourseContentResult" />
    public class LessonSearchModel : BaseCourseContentResult
    {
        /// <summary>
        /// Gets or sets the identifier.
        /// </summary>
        /// <value>
        /// The identifier.
        /// </value>
        public int Id { get; set; }

        /// <summary>
        /// Gets or sets the course identifier.
        /// </summary>
        /// <value>The course identifier.</value>
        public int CourseId { get; set; }

        /// <summary>
        /// Gets or sets the course item identifier.
        /// </summary>
        /// <value>The course item identifier.</value>
        public int CourseItemId { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether this instance is registered.
        /// </summary>
        /// <value>
        ///   <c>true</c> if this instance is registered; otherwise, <c>false</c>.
        /// </value>
        public bool IsRegistered { get; set; }
    }
}