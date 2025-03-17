// <copyright file="ContentProviders.cs" company="Microsoft Corporation">
// Copyright (c) Microsoft Corporation. All rights reserved.
// </copyright>
// <summary></summary>
// ***********************************************************************

using System.Collections.Generic;

namespace Microsoft.Learning.Mlx.Models
{
    /// <summary>
    /// Represents a wrapper for a list of content providers.
    /// </summary>
    public class ContentProviders
    {
        /// <summary>
        /// List of content providers.
        /// </summary>
        public List<ContentProviderDetails> ContentProvidersList { get; set; }
    }
}