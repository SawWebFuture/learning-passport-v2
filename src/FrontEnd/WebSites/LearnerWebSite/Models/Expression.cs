// ***********************************************************************
// <copyright file="Expression.cs" company="Microsoft Corporation">
// Copyright (c) Microsoft Corporation. All rights reserved.
// </copyright>
// <summary></summary>
// ***********************************************************************
namespace Microsoft.Learning.Mlx.Models
{
    using System.Collections.Generic;

    /// <summary>
    /// Represents a Rule Expression.
    /// </summary>
    public class Expression
    {
        /// <summary>
        /// Gets or sets the intra-rule operator to be applied on operands.
        /// </summary>
        public string @Operator { get; set; }

        /// <summary>
        /// Gets or sets the list of operands in a rule.
        /// </summary>
        public List<string> Operands { get; set; }
    }
}