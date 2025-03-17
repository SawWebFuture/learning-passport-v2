//-----------// ***********************************************************************
// <copyright file="CategoryBulk.cs" company="Microsoft Corporation">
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
    /// Inheriting the Category model and adding a list of courses for bulk schema
    /// </summary>
    public class CategoryBulk : CategoryMetadata
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="CategoryBulk"/> class.
        /// $Parameterless$ Constructor for default instance creation
        /// </summary>
        public CategoryBulk()
        {
            this.Courses = new List<CourseBulk>();
        }

        /// <summary>
        /// Gets or sets a List of all courses along with their content
        /// </summary>
        [JsonProperty(Required = Required.Always)]
        public List<CourseBulk> Courses { get; set; }

        /// <summary>
        /// Gets or sets the content source type
        /// </summary>
        [DefaultValue(SourceType.Json)]
        [JsonProperty(DefaultValueHandling = DefaultValueHandling.IgnoreAndPopulate)]
        public SourceType ContentSource { get; set; }
    }
}