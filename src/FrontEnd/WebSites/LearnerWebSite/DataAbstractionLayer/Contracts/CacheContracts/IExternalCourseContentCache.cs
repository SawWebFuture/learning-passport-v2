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
        /// <param name="contentProviderId">Id of Content Provider.</param>
        /// <returns>List of all external courses</returns>
        List<ExternalContentCourseModel> Get(int contentProviderId);

        /// <summary>
        /// Set external course content in cache
        /// </summary>
        /// <param name="externalDigitalContentCourseModels">List of external courses from MSlearn</param>
        /// <param name="contentProviderId">Id of contentProvider</param>
        public void Set(List<ExternalContentCourseModel> externalDigitalContentCourseModels, int contentProviderId);
    }
}
