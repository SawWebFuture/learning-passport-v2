// ***********************************************************************
// <copyright file="CKBSearchResult.cs" company="Microsoft Corporation">
// Copyright (c) Microsoft Corporation. All rights reserved.
// </copyright>
// <summary></summary>
// ***********************************************************************

namespace Microsoft.Learning.Mlx.Models.CKBModels
{
    using System.Collections.Generic;

    /// <summary>
    /// Model object representing a single search result
    /// </summary>
    public class CKBSearchResult : CKBCommonResult
    {
        /// <summary>
        /// Gets or sets the search result's confidence score
        /// </summary>
        public double Score { get; set; }

        /// <summary>
        /// Gets or sets a mapping of fields and corresponding highlights in these fields
        /// </summary>
        public IDictionary<string, IList<string>> Highlights { get; set; }
    }
}
