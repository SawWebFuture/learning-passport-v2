// ***********************************************************************
// <copyright file="ImportLessonProgressHolder.cs" company="Microsoft Corporation">
// Copyright (c) Microsoft Corporation. All rights reserved.
// </copyright>
// <summary></summary>
// ***********************************************************************

namespace Microsoft.Learning.Mlx.SAL.Models
{
    using System.Collections.Generic;
    using Microsoft.Learning.Mlx.Models;
    using Newtonsoft.Json;

    /// <summary>
    /// Dataholder for importing lesson progress
    /// </summary>
    public class ImportLessonProgressHolder
    {
        /// <summary>
        /// Gets or sets the user contact.
        /// </summary>
        /// <value>
        /// The user contact
        /// </value>
        [JsonProperty(PropertyName = "userContact", Required = Required.Always)]
        public string UserContact { get; set; }

        /// <summary>
        /// Gets or sets the lesson progress
        /// </summary>
        /// <value>
        /// The lesson progress
        /// </value>
        [JsonProperty(PropertyName = "lessonProgress", Required = Required.Always)]
        public List<CourseModule> LessonProgress { get; set; }
    }
}