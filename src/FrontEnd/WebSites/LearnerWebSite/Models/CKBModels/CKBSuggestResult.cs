// ***********************************************************************
// <copyright file="CKBSuggestResult.cs" company="Microsoft Corporation">
// Copyright (c) Microsoft Corporation. All rights reserved.
// </copyright>
// <summary></summary>
// ***********************************************************************

namespace Microsoft.Learning.Mlx.Models.CKBModels
{
    /// <summary>
    /// Model object representing suggest results
    /// </summary>
    public class CKBSuggestResult : CKBCommonResult
    {
        /// <summary>
        /// Gets or sets the suggestion text property
        /// </summary>
        public string Text { get; set; }
    }
}
