// <copyright file="CommonUtils.cs" company="Microsoft Corporation">
// Copyright (c) Microsoft Corporation. All rights reserved.
// </copyright>

namespace Microsoft.Learning.Mlx.SAL.Async
{
    using System;
    using System.Threading.Tasks;

    /// <summary>
    /// Async operation processor common utility functions
    /// </summary>
    public static class CommonUtils
    {
        /// <summary>
        /// Max number of threads.
        /// </summary>
        public static ParallelOptions GetParallelOptions()
        {
            // Create 1 thread for each cpu cores.
            return new ParallelOptions
            {
                MaxDegreeOfParallelism = Environment.ProcessorCount
            };
        }
    }
}
