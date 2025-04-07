//-------------------------------------------------------------------------------------
// <copyright file="IExternalCourse.cs" company="Microsoft Corporation">
// Copyright (c) Microsoft Corporation. All rights reserved.
// </copyright>
namespace Microsoft.Learning.Mlx.DAL.Contracts
{
    using System.Threading.Tasks;
    using Microsoft.Learning.Mlx.Models;

    /// <summary>
    /// Interface for external course content operations.
    /// </summary>
    public interface IExternalCourse
    {
        /// <summary>
        /// Get external courses.
        /// </summary>
        /// <param name="contentProviderId">Id of content provider.</param>
        /// <param name="pageSize">Number of record in page.</param>
        /// <param name="skip">Number of record to skip.</param>
        /// <returns>Paginated list of the external courses.</returns>
        Task<ExternalDigitalContentPaginatedResponse> GetExternalCoursesAsync(int contentProviderId, int pageSize, int skip);

        /// <summary>
        /// Searches the external courses asynchronous.
        /// </summary>
        /// <param name="contentProviderId">Id of content provider.</param>
        /// <param name="searchTerm">The search term.</param>
        /// <param name="pageSize">Size of the page.</param>
        /// <param name="skip">The skip.</param>
        /// <returns>
        /// List of external courses matching search term
        /// </returns>
        Task<ExternalDigitalContentPaginatedResponse> SearchExternalCoursesAsync(int contentProviderId, string searchTerm, int pageSize, int skip);
    }
}