// ***********************************************************************
// <copyright file="CKBAutocompleteResult.cs" company="Microsoft Corporation">
// Copyright (c) Microsoft Corporation. All rights reserved.
// </copyright>
// <summary></summary>
// ***********************************************************************

namespace Microsoft.Learning.Mlx.Models.CKBModels
{
    /// <summary>
    /// Model object representing an autocomplete result
    /// </summary>
    public class CKBAutocompleteResult
    {
        /// <summary>
        /// Gets or sets the completed term
        /// </summary>
        public string Text { get; set; }

        /// <summary>
        /// Gets or sets the completed term along with query text
        /// </summary>
        public string QueryPlusText { get; set; }
    }
}
