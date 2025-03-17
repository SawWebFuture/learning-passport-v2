// ***********************************************************************
// <copyright file="PostBodyForGeneratingSignature.cs" company="Microsoft Corporation">
// Copyright (c) Microsoft Corporation. All rights reserved.
// </copyright>
// <summary></summary>
// ***********************************************************************

namespace Microsoft.Learning.Mlx.Models
{
    /// <summary>
    /// Class PostBodyForGeneratingSignature
    /// </summary>
    public class PostBodyForGeneratingSignature
    {
        /// <summary>
        /// Gets or sets the algorithm for signature
        /// </summary>
        public string Alg { get; set; }

        /// <summary>
        /// Gets or sets the value to be signed
        /// </summary>
        public string Value { get; set; }
    }
}
