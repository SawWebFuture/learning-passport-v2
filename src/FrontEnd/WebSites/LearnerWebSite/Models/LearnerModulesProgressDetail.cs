// ***********************************************************************
// <copyright file="LearnerModulesProgressDetail.cs" company="Microsoft Corporation">
// Copyright (c) Microsoft Corporation. All rights reserved.
// </copyright>
// <summary></summary>
// ***********************************************************************

[module: System.Diagnostics.CodeAnalysis.SuppressMessage("StyleCop.CSharp.DocumentationRules", "*", Justification = "Suppression is OK here.")]

namespace Microsoft.Learning.Mlx.Models
{
    /// <summary>
    /// Learner module's progress detail.
    /// </summary>
    public class LearnerModulesProgressDetail
    {
        /// <summary>
        /// Gets or sets learner module identifier.
        /// </summary>
        /// <value>The module identifier.</value>
        public int ModuleId { get; set; }

        /// <summary>
        /// Gets or sets indicates whether this module is completed.
        /// </summary>
        /// <value><c>true</c> if this instance is completed; otherwise, <c>false</c>.</value>
        public string IsCompleted { get; set; }

        /// <summary>
        /// Gets or sets the module's score.
        /// </summary>
        /// <value>The score.</value>
        public float Score { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether indicates whether this instance is KC.
        /// </summary>
        /// <value><c>true</c> if this instance is KC; otherwise, <c>false</c>.</value>
        public bool IsKC { get; set; }

        /// <summary>
        /// Gets or sets module title.
        /// </summary>
        /// <value>The title.</value>
        public string Title { get; set; }
    }
}