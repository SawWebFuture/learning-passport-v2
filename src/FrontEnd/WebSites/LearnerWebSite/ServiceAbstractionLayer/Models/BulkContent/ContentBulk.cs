//-----------// ***********************************************************************
// <copyright file="ContentBulk.cs" company="Microsoft Corporation">
// Copyright (c) Microsoft Corporation. All rights reserved.
// </copyright>
// <summary></summary>
// ***********************************************************************

namespace Microsoft.Learning.Mlx.SAL.Models.BulkContent
{
    using System.Collections.Generic;
    using System.ComponentModel;
    using Microsoft.Learning.Mlx.Models;
    using Newtonsoft.Json;

    /// <summary>
    /// Base model for the entire content schema
    /// </summary>
    public class ContentBulk
    {
        /// <summary>
        /// Gets or sets a List of all categories along with their content
        /// </summary>
        [JsonProperty(Required = Required.Always)]
        public List<CategoryBulk> Categories { get; set; }

        /// <summary>
        /// Gets or sets the content source type
        /// </summary>
        [DefaultValue(SourceType.Json)]
        [JsonProperty(DefaultValueHandling = DefaultValueHandling.IgnoreAndPopulate)]
        public SourceType ContentSource { get; set; }
    }
}