//-------------------------------------------------------------------------------------
// <copyright file="CategoryLocalizedUIMetadata.cs" company="Microsoft Corporation">
// Copyright (c) Microsoft Corporation. All rights reserved.
// </copyright>
//-------------------------------------------------------------------------------------

namespace Microsoft.Learning.Mlx.Models
{
    using System.Collections.Generic;
    using Newtonsoft.Json;

    /// <summary>
    /// Information associated to Category.
    /// </summary>
    public class CategoryLocalizedUIMetadata
    {
        /// <summary>
        /// Gets or sets the Category Name.
        /// </summary>
        /// <value>The Course Name.</value>
        [JsonProperty(Required = Required.Always)]
        public List<LocalizedData> CategoryNames { get; set; }

        /// <summary>
        /// Gets or sets the default language code.
        /// </summary>
        /// <value>
        /// The default language code.
        /// </value>
        [JsonProperty(Required = Required.Always)]
        public string DefaultLanguageCode { get; set; }

        /// <summary>
        /// Gets or sets the Logo Url.
        /// </summary>
        /// <value>The Logo Url.</value>
        public string LogoUrl { get; set; }

        /// <summary>
        /// Gets or sets the organization id to which category belongs to.
        /// </summary>
        /// <value>The organization id.</value>
        [JsonProperty(Required = Required.Always)]
        public int OrganizationId { get; set; }

        /// <summary>
        /// Gets or sets the universally unique identifier for category.
        /// </summary>
        public string Uuid { get; set; }
    }
}