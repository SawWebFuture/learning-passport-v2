// ***********************************************************************
// <copyright file="IExternalCourseContentCache.cs" company="Microsoft Corporation">
// Copyright (c) Microsoft Corporation. All rights reserved.
// </copyright>
// <summary></summary>
// ***********************************************************************

namespace Microsoft.Learning.Mlx.DAL.Contracts.CacheContracts
{
    using System.Collections.Generic;
    using Microsoft.Learning.Mlx.Models;

    /// <summary>
    /// Interface ICCourse
    /// </summary>
    public interface IExternalCourseContentCache
    {
        /// <summary>
        /// Get all external courses
        /// </summary>
        /// <returns>List of all external courses</returns>
        List<ExternalContentCourseModel> Get();

        /// <summary>
        /// Set external course content in cache
        /// </summary>
        /// <param name="externalDigitalContentCourseModels">List of external courses from MSlearn</param>
        public void Set(List<ExternalContentCourseModel> externalDigitalContentCourseModels);
    }
}
