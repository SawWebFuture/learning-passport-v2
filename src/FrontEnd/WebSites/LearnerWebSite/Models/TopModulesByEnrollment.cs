// ***********************************************************************
// <copyright file="TopModulesByEnrollment.cs" company="Microsoft Corporation">
// Copyright (c) Microsoft Corporation. All rights reserved.
// </copyright>
// <summary></summary>
// ***********************************************************************

namespace Microsoft.Learning.Mlx.Models
{
    /// <summary>
    /// Top Modules By Enrollment
    /// </summary>
    public class TopModulesByEnrollment
    {
        /// <summary>
        /// Gets or sets the name of the module.
        /// </summary>
        /// <value>
        /// The name of the module.
        /// </value>
        public string ModuleName { get; set; }

        /// <summary>
        /// Gets or sets the total learners.
        /// </summary>
        /// <value>
        /// The total learners.
        /// </value>
        public int TotalLearners { get; set; }
    }
}