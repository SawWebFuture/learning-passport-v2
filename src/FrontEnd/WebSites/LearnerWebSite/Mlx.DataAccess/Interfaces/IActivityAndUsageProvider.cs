// ***********************************************************************
// <copyright file="IActivityAndUsageProvider.cs" company="Microsoft Corporation">
// Copyright (c) Microsoft Corporation. All rights reserved.
// </copyright>
// <summary></summary>
// ***********************************************************************

namespace Microsoft.Learning.Mlx.DataAccess
{
    using Microsoft.Learning.Mlx.Models;

    /// <summary>
    /// ICourseUsageProvider interface
    /// </summary>
    public interface IActivityAndUsageProvider
    {
        /// <summary>
        /// PostToCourse method
        /// </summary>
        /// <param name="entity">ActivityAndUsageEntry model object</param>
        /// <param name="organizationID">OrganizationID parameter</param>
        /// <returns>Returns whether successful or unsuccessful response status</returns>
        int AddOrUpdateCourseUsageData(ActivityAndUsageEntry entity, string organizationID);
    }
}