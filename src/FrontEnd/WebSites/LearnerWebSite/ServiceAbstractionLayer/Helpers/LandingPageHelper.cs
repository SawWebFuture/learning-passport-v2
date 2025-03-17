// ***********************************************************************
// <copyright file="LandingPageHelper.cs" company="Microsoft Corporation">
// Copyright (c) Microsoft Corporation. All rights reserved.
// </copyright>
// <summary>For blob Tasks</summary>
// ***********************************************************************

namespace Microsoft.Learning.Mlx.SAL.Helpers
{
    using System.Collections.Generic;
    using System.Linq;
    using Microsoft.Learning.Mlx.SAL.Models;

    /// <summary>
    /// Class LandingPageHelper. Contains Utility function for Landing Page.
    /// </summary>
    public class LandingPageHelper
    {
        /// <summary>
        /// Sorts Categories and Courses alphabetically by names
        /// </summary>
        /// <param name="contentEntity">Courses by Category Object</param>
        /// <returns>Returns List of sorted categories</returns>
        public virtual List<CategoryEntity> SortCategoriesAndCourses(ContentEntity contentEntity)
        {
            var sorted = new List<CategoryEntity>();
            if (contentEntity.CategoryEntityList != null)
            {
                sorted = contentEntity.CategoryEntityList.OrderBy(category => category.CategoryName).ToList();
                sorted = sorted.Select((CategoryEntity category) =>
                {
                    category.Courses = category.Courses.OrderBy(course => course.CourseName).ToList();
                    return category;
                }).ToList();
            }

            return sorted;
        }
    }
}