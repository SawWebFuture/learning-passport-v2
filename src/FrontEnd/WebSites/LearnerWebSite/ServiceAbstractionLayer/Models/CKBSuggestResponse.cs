// ***********************************************************************
// <copyright file="CKBSuggestResponse.cs" company="Microsoft Corporation">
// Copyright (c) Microsoft Corporation. All rights reserved.
// </copyright>
// <summary></summary>
// ***********************************************************************

namespace Microsoft.Learning.Mlx.SAL.Models
{
    using System.Collections.Generic;
    using Microsoft.Learning.Mlx.Models.CKBModels;

    /// <summary>
    /// Response model object for suggestions and autocomplete functionalities when searching across the content knowledge base
    /// </summary>
    public class CKBSuggestResponse
    {
        /// <summary>
        /// Gets or sets list of lesson search suggestions
        /// </summary>
        public IList<CKBSuggestResult> LessonSuggestResults { get; set; }

        /// <summary>
        /// Gets or sets list of course search suggestions
        /// </summary>
        public IList<CKBSuggestResult> CourseSuggestResults { get; set; }

        /// <summary>
        /// Gets or sets list of autocomplete text results
        /// </summary>
        public IList<CKBAutocompleteResult> AutocompleteResults { get; set; }
    }
}