//-------------------------------------------------------------------------------------
// <copyright file="ContentProviderModel.cs" company="Microsoft Corporation">
// Copyright (c) Microsoft Corporation. All rights reserved.
// </copyright>
//-------------------------------------------------------------------------------------

using Microsoft.Azure.Cosmos.Table;

namespace Microsoft.Learning.Mlx.Models
{
    /// <summary>
    /// Content provider model.
    /// </summary>
    public class ContentProviderModel : TableEntity
    {
        /// <summary>
        /// Gets or sets the content provider Id.
        /// </summary>
        /// <value>
        /// The external content provider Id.
        /// </value>
        public int ContentProviderId { get; set; }

        /// <summary>
        /// Gets or sets the logo URL.
        /// </summary>
        /// <value>
        /// The logo URL.
        /// </value>
        public string LogoURL { get; set; }

        /// <summary>
        /// Gets or sets the content provider name.
        /// </summary>
        /// <value>
        /// The external content provider name.
        /// </value>
        public string ContentProviderName { get; set; }
    }
}