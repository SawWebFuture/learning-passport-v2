//-------------------------------------------------------------------------------------
// <copyright file="CategoryListLocalizedInfo.cs" company="Microsoft Corporation">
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
    public class CategoryListLocalizedInfo
    {
        /// <summary>
        /// Gets or sets the Category Id.
        /// </summary>
        /// <value>The Category Id.</value>
        public int Id { get; set; }

        /// <summary>
        /// Gets or sets the Category Name.
        /// </summary>
        /// <value>The Category Name.</value>
        [JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
        public string Name { get; set; }

        /// <summary>
        /// Gets or sets the localized category names.
        /// </summary>
        /// <value>
        /// The localized category names names.
        /// </value>
        [JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
        public string LocalizedNames { get; set; }

        /// <summary>
        /// Gets or sets the default language code.
        /// </summary>
        /// <value>
        /// The default language code.
        /// </value>
        [JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
        public string DefaultLanguageCode { get; set; }

        /// <summary>
        /// Gets or sets the Category Logo URL.
        /// </summary>
        /// <value>The Category Logo URL.</value>
        public string Logo { get; set; }

        /// <summary>
        /// Gets or sets the Category Organization Identifier.
        /// </summary>
        /// <value>The Organization Identifier.</value>
        public int OrganizationId { get; set; }

        /// <summary>
        /// Gets or sets the category organization name.
        /// </summary>
        /// <value>
        /// The category organization name.
        /// </value>
        public string OrganizationName { get; set; }

        /// <summary>
        /// Gets or sets the category Uuid
        /// </summary>
        /// <value>
        /// The category Uuid
        /// </value>
        public string Uuid { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether this instance has edit access.
        /// </summary>
        /// <value>
        ///   <c>true</c> if this instance has edit access; otherwise, <c>false</c>.
        /// </value>
        [JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
        public bool HasEditAccess { get; set; } = true;
    }
}