// ***********************************************************************
// <copyright file="HealthStatus.cs" company="Microsoft Corporation">
// Copyright (c) Microsoft Corporation. All rights reserved.
// </copyright>
// <summary></summary>
// ***********************************************************************

namespace Microsoft.Learning.Mlx.Models
{
    /// <summary>
    /// Health Status
    /// </summary>
    public enum HealthStatus
    {
        /// <summary>
        /// Green : all Good
        /// </summary>
        Green = 0,

        /// <summary>
        /// Yellow : warning
        /// </summary>
        Yellow = 1,

        /// <summary>
        /// Red : Critical
        /// </summary>
        Red = 2
    }
}
