// ***********************************************************************
// <copyright file="CKBSearchResponse.cs" company="Microsoft Corporation">
// Copyright (c) Microsoft Corporation. All rights reserved.
// </copyright>
// <summary></summary>
// ***********************************************************************

namespace Microsoft.Learning.Mlx.SAL.Models
{
    using Microsoft.Learning.Mlx.Models.CKBModels;

    /// <summary>
    /// Response model object for search results when searching across the content knowledge base
    /// </summary>
    public class CKBSearchResponse
    {
        /// <summary>
        /// Gets or sets list of lesson search results
        /// </summary>
        public CKBSearchResults LessonSearchResults { get; set; }

        /// <summary>
        /// Gets or sets list of course search results
        /// </summary>
        public CKBSearchResults CourseSearchResults { get; set; }
    }
}