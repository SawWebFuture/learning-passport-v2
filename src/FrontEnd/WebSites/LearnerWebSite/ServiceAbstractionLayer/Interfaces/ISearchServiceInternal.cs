// ***********************************************************************
// <copyright file="ISearchServiceInternal.cs" company="Microsoft Corporation">
// Copyright (c) Microsoft Corporation. All rights reserved.
// </copyright>
// <summary></summary>
// ***********************************************************************

namespace Microsoft.Learning.Mlx.SAL.Interfaces
{
    using System.Net.Http;
    using System.Threading.Tasks;
    using Microsoft.AspNetCore.Mvc;
    using Microsoft.Learning.Mlx.SAL.Models;

    /// <summary>
    /// Interface to search service
    /// </summary>
    public interface ISearchServiceInternal
    {
        /// <summary>
        /// Searches the courses and lessons.
        /// </summary>
        /// <param name="searchTerm">The search term.</param>
        /// <param name="userId">The user identifier.</param>
        /// <returns>Search Results.</returns>
        SearchResults SearchCoursesAndLessons(string searchTerm, int userId);

        /// <summary>
        /// Searches across the content knowledge base and returns relevant items
        /// </summary>
        /// <param name="search">The provided search term</param>
        /// <param name="id">The user id</param>
        /// <returns>Search response for the provided search term</returns>
        CKBSearchResponse SearchFromCKBIndex(string search, int id);

        /// <summary>
        /// Searches across the content knowledge base and returns relevant suggestions
        /// </summary>
        /// <param name="suggest">The term entered so far</param>
        /// <param name="id">The user id</param>
        /// <returns>Suggestion response for the provided search term</returns>
        Task<CKBSuggestResponse> SuggestFromCKBIndexAsync(string suggest, int id);
    }
}
