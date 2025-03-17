// ***********************************************************************
// <copyright file="ProcessingStatus.cs" company="Microsoft Corporation">
// Copyright (c) Microsoft Corporation. All rights reserved.
// </copyright>
// <summary></summary>
// ***********************************************************************

namespace Microsoft.Learning.Mlx.Models
{
    /// <summary>
    /// Processing status enum
    /// </summary>
    public enum ProcessingStatus
    {
        /// <summary>
        /// Started processing
        /// </summary>
        Started = 0,

        /// <summary>
        /// Already in progress
        /// </summary>
        InProgress = 1,

        /// <summary>
        /// Processing done
        /// </summary>
        Done = 2
    }
}
