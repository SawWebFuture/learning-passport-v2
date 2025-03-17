// <copyright file="CollegesModel.cs" company="Microsoft Corporation">
// Copyright (c) Microsoft Corporation. All rights reserved.
// </copyright>
//-----------------------------------------------------------------------
namespace Microsoft.Learning.Mlx.SAL.Models
{
    using System.Collections.Generic;
    using Microsoft.Learning.Mlx.Models;

    /// <summary>
    /// Collages Model
    /// </summary>
    public class CollegesModel
    {
        /// <summary>
        /// Gets or sets the colleges.
        /// </summary>
        /// <value>
        /// The colleges.
        /// </value>
        public ICollection<CollegeModel> Colleges { get; set; }

        /// <summary>
        /// Gets or sets the name of the university.
        /// </summary>
        /// <value>
        /// The name of the university.
        /// </value>
        public string UniversityName { get; set; }

        /// <summary>
        /// Gets or sets the university logo.
        /// </summary>
        /// <value>
        /// The university logo.
        /// </value>
        public string UniversityLogo { get; set; }

        /// <summary>
        /// Gets or sets the university identifier.
        /// </summary>
        /// <value>
        /// The university identifier.
        /// </value>
        public int UniversityId { get; set; }
    }
}