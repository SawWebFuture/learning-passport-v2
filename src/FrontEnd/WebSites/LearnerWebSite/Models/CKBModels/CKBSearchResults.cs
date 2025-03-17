// ***********************************************************************
// <copyright file="CKBSearchResults.cs" company="Microsoft Corporation">
// Copyright (c) Microsoft Corporation. All rights reserved.
// </copyright>
// <summary></summary>
// ***********************************************************************

namespace Microsoft.Learning.Mlx.Models.CKBModels
{
    using System.Collections.Generic;

    /// <summary>
    /// Model object representing a collection of search results
    /// </summary>
    public class CKBSearchResults
    {
        /// <summary>
        /// Gets or sets the total count of search results irrespective of pagination
        /// </summary>
        public long TotalResultsCount { get; set; }

        /// <summary>
        /// Gets or sets the list of search result model objects
        /// </summary>
        public IList<CKBSearchResult> Results { get; set; }
    }
}
