// ***********************************************************************
// <copyright file="UserStatus.cs" company="Microsoft Corporation">
// Copyright (c) Microsoft Corporation. All rights reserved.
// </copyright>
// <summary></summary>
// ***********************************************************************

namespace Microsoft.Learning.Mlx.Models
{
    using System.ComponentModel;

    /// <summary>
    /// Enumeration User Status
    /// </summary>
    public enum UserStatus
    {
        /// <summary>
        /// Not Processed Status
        /// </summary>
        [Description("Not Processed")]
        NotProcessed = 0,

        /// <summary>
        /// Processed Status
        /// </summary>
        [Description("Processed")]
        Processed = 1,

        /// <summary>
        /// Processing Status
        /// </summary>
        [Description("Processing")]
        Processing = 2,

        /// <summary>
        /// Deleted Status
        /// </summary>
        [Description("Deleted")]
        Deleted = 3
    }
}