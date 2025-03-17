// ***********************************************************************
// <copyright file="Query.cs" company="Microsoft Corporation">
// Copyright (c) Microsoft Corporation. All rights reserved.
// </copyright>
// <summary></summary>
// ***********************************************************************
namespace Microsoft.Learning.Mlx.Models
{
    /// <summary>
    /// Represents the rule and mapping id combination.
    /// </summary>
    public class Query
    {
        /// <summary>
        /// Gets or sets the name of a custom profile field.
        /// </summary>
        public string Field { get; set; }

        /// <summary>
        /// Gets or sets the mapping id of a custom profile field.
        /// </summary>
        public string FieldKey { get; set; }

        /// <summary>
        /// Gets or sets the rule based on the mapping id.
        /// </summary>
        public Expression Expr { get; set; }
    }
}