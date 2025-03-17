//-------------------------------------------------------------------------------------
// <copyright file="ExternalDigitalContentPaginatedResponse.cs" company="Microsoft Corporation">
// Copyright (c) Microsoft Corporation. All rights reserved.
// </copyright>
//-------------------------------------------------------------------------------------

namespace Microsoft.Learning.Mlx.Models
{
    using System.Collections.Generic;
    using Microsoft.Azure.Cosmos.Table;

    /// <summary>
    /// External digital content paginated response.
    /// </summary>
    public class ExternalDigitalContentPaginatedResponse
    {
        /// <summary>
        /// Gets or sets the content provider Id.
        /// </summary>
        /// <value>
        /// The external content provider Id.
        /// </value>
        public List<ExternalContentCourseModel> courseList { get; set; }

        /// <summary>
        /// Gets or sets the content provider Id.
        /// </summary>
        /// <value>
        /// The external content provider Id.
        /// </value>
        public int totalCourses { get; set; }
    }
}