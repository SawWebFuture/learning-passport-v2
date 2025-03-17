// ***********************************************************************
// <copyright file="AsyncJobStatus.cs" company="Microsoft Corporation">
// Copyright (c) Microsoft Corporation. All rights reserved.
// </copyright>
// <summary></summary>
// ***********************************************************************

namespace Microsoft.Learning.Mlx.Models
{
    /// <summary>
    /// Processing status enum
    /// </summary>
    public enum AsyncJobStatus : byte
    {
        /// <summary>
        /// Submitted for processing
        /// </summary>
        Submitted = 0,

        /// <summary>
        /// Already in progress
        /// </summary>
        InProgress = 1,

        /// <summary>
        /// Processing completed successfully
        /// </summary>
        Succeeded = 2,

        /// <summary>
        /// Processing failed
        /// </summary>
        Failed = 3
    }
}