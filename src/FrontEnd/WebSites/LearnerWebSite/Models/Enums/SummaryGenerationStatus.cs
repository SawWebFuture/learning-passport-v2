// ***********************************************************************
// <copyright file="SummaryGenerationStatus.cs" company="Microsoft Corporation">
// Copyright (c) Microsoft Corporation. All rights reserved.
// </copyright>
// <summary></summary>
// ***********************************************************************

namespace Microsoft.Learning.Mlx.Models
{
    /// <summary>
    /// Enumeration Summary Generation Status
    /// </summary>
    public enum SummaryGenerationStatus
    {
        /// <summary>
        /// When Summary Generation Status is null
        /// </summary>
        None = 0,

        /// <summary>
        /// When Summary Generation is In-Progress
        /// </summary>
        Processing = 1,

        /// <summary>
        /// When Summary Generation is Generated
        /// </summary>
        Generated = 2,

        /// <summary>
        /// When Summary Generation is Failed
        /// </summary>
        Failed = 3
    }
}
