// *******************************************************************
// <copyright file="IExportServiceInternal.cs" company="Microsoft Corporation">
// Copyright (c) Microsoft Corporation. All rights reserved.
// </copyright>
// <summary></summary>
// ***********************************************************************

namespace Microsoft.Learning.Mlx.SAL.Interfaces
{
    using System.Collections.Generic;
    using System.Threading.Tasks;
    using Microsoft.Learning.Mlx.SAL.Models.BulkContent;

    /// <summary>
    /// Interface for admin courses service
    /// </summary>
    public interface IExportServiceInternal
    {
        /// <summary>
        /// Download all content for the specified course ids
        /// </summary>
        /// <param name="courseIds">The list of course ids to be exported</param>
        /// <param name="userId">The user id.</param>
        /// <param name="requestBaseUrl">The request base URL</param>
        /// <returns>Local address of the resulting content zip file</returns>
        Task<CategoryBulk> ExportCoursesAsync(List<int> courseIds, int userId, string requestBaseUrl);
    }
}
