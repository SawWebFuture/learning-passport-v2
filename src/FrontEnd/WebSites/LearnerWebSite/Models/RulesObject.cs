// ***********************************************************************
// <copyright file="RulesObject.cs" company="Microsoft Corporation">
// Copyright (c) Microsoft Corporation. All rights reserved.
// </copyright>
// <summary></summary>
// ***********************************************************************
namespace Microsoft.Learning.Mlx.Models
{
    using System.Collections.Generic;

    /// <summary>
    /// Represents the entire rules object.
    /// </summary>
    public class RulesObject
    {
        /// <summary>
        /// Gets or sets the list of rules for a smart group.
        /// </summary>
        public List<Query> Query { get; set; }

        /// <summary>
        /// Gets or sets the inter-rule operator.
        /// </summary>
        public string QueryOp { get; set; }
    }
}