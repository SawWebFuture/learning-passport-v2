// ***********************************************************************
// <copyright file="ProductProgress.cs" company="Microsoft Corporation">
// Copyright (c) Microsoft Corporation. All rights reserved.
// </copyright>
// <summary></summary>
// ***********************************************************************

namespace Microsoft.Learning.Mlx.Models
{
    /// <summary>
    /// Represents progress of a product/course
    /// </summary>
    public class ProductProgress
    {
        /// <summary>
        /// Gets or sets the id.
        /// </summary>
        /// <value>The id.</value>
        public int Id { get; set; }

        /// <summary>
        /// Gets or sets the name.
        /// </summary>
        /// <value>The name.</value>
        public string Name { get; set; }

        /// <summary>
        /// Gets or sets the percentage completed.
        /// Represents the percentage of assigned learners/unmanaged access codes that have completed this course.
        /// </summary>
        /// <value>The percentage completed.</value>
        public decimal PercentageCompleted { get; set; }
    }
}