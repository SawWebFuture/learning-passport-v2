// ***********************************************************************
// <copyright file="IEnumerableExtensions.cs" company="Microsoft Corporation">
// Copyright (c) Microsoft Corporation. All rights reserved.
// </copyright>
// <summary></summary>
// ************************************************************************

namespace Microsoft.Learning.Mlx.Commons.Extensions
{
    using System;
    using System.Collections.Concurrent;
    using System.Collections.Generic;
    using System.Linq;
    using System.Threading.Tasks;

    /// <summary>
    /// Class consists of extensions methods for <see cref="IEnumerable{T}"/>
    /// </summary>
    public static class IEnumerableExtensions
    {
        /// <summary>
        /// Runs an asynchronous delegate on each item of the source enumerable.
        /// </summary>
        /// <typeparam name="T">Type of object</typeparam>
        /// <param name="source">Enumerable to work on</param>
        /// <param name="parallelism">Degree of parallelism</param>
        /// <param name="body">Function body to execute</param>
        /// <returns>A <see cref="Task"/> representing the result of the asynchronous operation.</returns>
        public static Task ForEachAsync<T>(this IEnumerable<T> source, int parallelism, Func<T, Task> body)
        {
            return Task.WhenAll(
                from partition in Partitioner.Create(source).GetPartitions(parallelism)
                select Task.Run(async () =>
                {
                    using (partition)
                    {
                        while (partition.MoveNext()) 
                        {
                            await body(partition.Current);
                        }
                    }
                }));
        }

        /// <summary>
        /// Creates batches from the provided enumerable
        /// </summary>
        /// <typeparam name="T">Type of Object</typeparam>
        /// <param name="items">Enumerable to work on</param>
        /// <param name="size">Batch size</param>
        /// <returns>Batches of provided enumerable</returns>
        public static IEnumerable<IEnumerable<T>> Batch<T>(this IEnumerable<T> items, int size)
        {
            return items.Select((item, index) => new { item, index })
                        .GroupBy(x => x.index / size)
                        .Select(g => g.Select(x => x.item));
        }
    }
}