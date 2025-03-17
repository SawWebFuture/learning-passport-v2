// ***********************************************************************
// <copyright file="TopModulesByCompletion.cs" company="Microsoft Corporation">
// Copyright (c) Microsoft Corporation. All rights reserved.
// </copyright>
// <summary></summary>
// ***********************************************************************

namespace Microsoft.Learning.Mlx.Models
{
    /// <summary>
    /// Top Modules By Completion
    /// </summary>
    public class TopModulesByCompletion
    {
        /// <summary>
        /// Gets or sets the name of the module.
        /// </summary>
        /// <value>
        /// The name of the module.
        /// </value>
        public string ModuleName { get; set; }

        /// <summary>
        /// Gets or sets the total learners completed.
        /// </summary>
        /// <value>
        /// The total learners completed.
        /// </value>
        public int TotalLearnersCompleted { get; set; }
    }
}