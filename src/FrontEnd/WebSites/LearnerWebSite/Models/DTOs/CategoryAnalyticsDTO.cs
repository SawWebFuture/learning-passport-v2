//-----------------------------------------------------------------------
// <copyright file="CategoryAnalyticsDTO.cs" company="Microsoft Corporation">
// Copyright (c) Microsoft Corporation. All rights reserved.
// </copyright>
//-----------------------------------------------------------------------

namespace Microsoft.Learning.Mlx.Models
{
    /// <summary>
    /// The Category analytics Data Transfer class
    /// </summary>
    public class CategoryAnalyticsDTO
    {            
        /// <summary>
        /// Gets or sets the count of categories
        /// </summary>
        public int CategoriesCount { get; set; }

        /// <summary>
        /// Gets or sets the number of course completions
        /// </summary>
        public int? CourseCompletions { get; set; }

        /// <summary>
        /// Gets or sets the serialized object for containing category data
        /// </summary>
        public string CategoryData { get; set; }
    }
}
