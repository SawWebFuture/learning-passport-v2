//-------------------------------------------------------------------------------------
// <copyright file="CourseItemsDisplayOrder.cs" company="Microsoft Corporation">
// Copyright (c) Microsoft Corporation. All rights reserved.
// </copyright>
//-------------------------------------------------------------------------------------
namespace Microsoft.Learning.Mlx.SAL.Helpers.Entities
{
    /// <summary>
    /// Course items display order
    /// </summary>
    public class CourseItemsDisplayOrder
    {
        /// <summary>
        /// Gets or sets the course item identifier.
        /// </summary>
        /// <value>
        /// The course item identifier.
        /// </value>
        public int CourseItemId { get; set; }

        /// <summary>
        /// Gets or sets the identifier.
        /// </summary>
        /// <value>
        /// The identifier.
        /// </value>
        public int Id { get; set; }

        /// <summary>
        /// Gets or sets the display order.
        /// </summary>
        /// <value>
        /// The display order.
        /// </value>
        public int DisplayOrder { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether this instance is published.
        /// </summary>
        /// <value>
        ///   <c>true</c> if this instance is published; otherwise, <c>false</c>.
        /// </value>
        public bool IsPublished { get; set; }
    }
}