// ***********************************************************************
// <copyright file="RetakeKCResult.cs" company="Microsoft Corporation">
// Copyright (c) Microsoft Corporation. All rights reserved.
// </copyright>
// <summary></summary>
// ***********************************************************************
namespace Microsoft.Learning.Mlx.SAL.Models
{
    /// <summary>
    /// Class RetakeKCResult.
    /// </summary>
    public class RetakeKCResult
    {
        /// <summary>
        /// Gets or sets the retake identifier.
        /// </summary>
        /// <value>The retake identifier.</value>
        public int RetakeId { get; set; }

        /// <summary>
        /// Gets or sets the error message.
        /// </summary>
        /// <value>The error message.</value>
        public string ErrorMessage { get; set; }
    }
}