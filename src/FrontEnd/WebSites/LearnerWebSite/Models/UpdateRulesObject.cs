// ***********************************************************************
// <copyright file="UpdateRulesObject.cs" company="Microsoft Corporation">
// Copyright (c) Microsoft Corporation. All rights reserved.
// </copyright>
// <summary></summary>
// ***********************************************************************
namespace Microsoft.Learning.Mlx.Models
{
    using System.Collections.Generic;

    /// <summary>
    /// Represents the entire update rules object.
    /// </summary>
    public class UpdateRulesObject
    {
        /// <summary>
        /// Gets or sets the rules object for a smart group.
        /// </summary>
        public RulesObject RulesObject { get; set; }

        /// <summary>
        /// Gets or sets the update rules scenario.
        /// </summary>
        public string Scenario { get; set; }
    }
}