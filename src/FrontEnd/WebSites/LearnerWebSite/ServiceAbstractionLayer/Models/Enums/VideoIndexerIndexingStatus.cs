// <copyright file="VideoIndexerIndexingStatus.cs" company="Microsoft Corporation">
// Copyright (c) Microsoft Corporation. All rights reserved.
// </copyright>

using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Microsoft.Learning.Mlx.SAL.Models.Enums
{
    /// <summary>
    /// Video Indexer Indexing status enum
    /// </summary>
    public enum VideoIndexerIndexingStatus
    {
        /// <summary>
        /// Processing state
        /// </summary>
        Processing = 0,

        /// <summary>
        /// Processed state
        /// </summary>
        Processed = 1,

        /// <summary>
        /// Failed State
        /// </summary>
        Failed = 2
    }
}
