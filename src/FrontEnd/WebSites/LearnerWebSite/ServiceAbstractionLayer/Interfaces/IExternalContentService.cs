// ***********************************************************************
// <copyright file="IExternalContentService.cs" company="Microsoft Corporation">
// Copyright (c) Microsoft Corporation. All rights reserved.
// </copyright>
// <summary></summary>
// ***********************************************************************

namespace Microsoft.Learning.Mlx.SAL.Interfaces
{
    using System.Collections.Generic;
    using System.Threading.Tasks;
    using Microsoft.Learning.Mlx.Commons;
    using Microsoft.Learning.Mlx.Models;

    /// <summary>
    /// Interface for External Content Service
    /// </summary>
    public interface IExternalContentService
    {
        /// <summary>
        /// Get list of all content providers.
        /// </summary>
        /// <returns>Returns list of content providers.</returns>
        public List<ContentProviderModel> GetContentProviders();

        /// <summary>
        /// Get course content by content provider Id.
        /// </summary>
        /// <param name="contentProviderId">Content provider Id.</param>
        /// <param name="pageSize">Number of records.</param>
        /// <param name="skip">Number of records to be skipped.</param>
        /// <returns>Returns list of external courses.</returns>
        Task<ExternalDigitalContentPaginatedResponse> GetExternalContentProvidersAsync(int contentProviderId, int pageSize, int skip);

        /// <summary>
        /// Searches the external content providers asynchronous.
        /// </summary>
        /// <param name="searchTerm">The search term.</param>
        /// <param name="contentProviderId">The content provider identifier.</param>
        /// <param name="pageSize">Size of the page.</param>
        /// <param name="skip">The skip.</param>
        /// <returns>
        /// List of external courses matching search term.
        /// </returns>
        Task<ExternalDigitalContentPaginatedResponse> SearchExternalContentProvidersAsync(string searchTerm, int contentProviderId, int pageSize, int skip);
    }
}
