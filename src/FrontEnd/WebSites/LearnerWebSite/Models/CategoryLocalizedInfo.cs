//-------------------------------------------------------------------------------------
// <copyright file="CategoryLocalizedInfo.cs" company="Microsoft Corporation">
// Copyright (c) Microsoft Corporation. All rights reserved.
// </copyright>
//-------------------------------------------------------------------------------------
using System.Collections.Generic;
using Newtonsoft.Json;

namespace Microsoft.Learning.Mlx.Models
{
    /// <summary>
    /// Information associated to Category.
    /// </summary>
    public class CategoryLocalizedInfo
    {
        /// <summary>
        /// Gets or sets the Category Id.
        /// </summary>
        /// <value>The Category Id.</value>
        public int CategoryIdKey { get; set; }

        /// <summary>
        /// Gets or sets the Category Name.
        /// </summary>
        /// <value>The Category Name.</value>
        [JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
        public string CategoryName { get; set; }

        /// <summary>
        /// Gets or sets the localized category names.
        /// </summary>
        /// <value>
        /// The localized category names.
        /// </value>
        [JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
        public string CategoryNames { get; set; }

        /// <summary>
        /// Gets or sets the default language code.
        /// </summary>
        /// <value>
        /// The default language code.
        /// </value>
        [JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
        public string DefaultLanguageCode { get; set; }
    }
}