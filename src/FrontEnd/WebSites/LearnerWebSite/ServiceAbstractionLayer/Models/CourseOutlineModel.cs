//-------------------------------------------------------------------------------------
// <copyright file="CourseOutlineModel.cs" company="Microsoft Corporation">
// Copyright (c) Microsoft Corporation. All rights reserved.
// </copyright>
//-------------------------------------------------------------------------------------

namespace Microsoft.Learning.Mlx.SAL.Models
{
    using System.Collections.Generic;
    using Microsoft.Learning.Mlx.Models;
    using Newtonsoft.Json;
    using Newtonsoft.Json.Converters;

    /// <summary>
    /// Learner Course model
    /// </summary>
    public class CourseOutlineModel : BaseCourseModel
    {
        /// <summary>
        /// Gets or sets list of lesson titles.
        /// </summary>
        /// <value>
        /// Gets or sets the lesson titles.
        /// </value>
        public List<string> CourseItems { get; set; }

        /// <summary>
        /// Gets or sets the import content type.
        /// </summary>
        public int ImportContentType { get; set; }

        /// <summary>
        /// Gets or sets the import content url.
        /// </summary>
        public string ImportContentURL { get; set; }

        /// <summary>
        /// Gets or sets the course registration flow.
        /// </summary>
        [JsonConverter(typeof(StringEnumConverter))]
        public CourseRegistrationFlow CourseRegistrationFlow { get; set; }
    }
}