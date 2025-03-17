// ***********************************************************************
// <copyright file="IQueue.cs" company="Microsoft Corporation">
// Copyright (c) Microsoft Corporation. All rights reserved.
// </copyright>
// <summary></summary>
// ***********************************************************************

using System.Threading.Tasks;

namespace Microsoft.Learning.Mlx.DAL.Queues
{
    /// <summary>
    /// Interface for Queue needed for triggers
    /// </summary>
    public interface IQueue
    {
        /// <summary>
        /// Inserts into the queue.
        /// </summary>
        /// <param name="queueName">Name of the queue.</param>
        /// <param name="queueData">The queue data.</param>
        void InsertIntoQueue(string queueName, string queueData);

        /// <summary>
        /// Clears all messages from the queue
        /// </summary>
        /// <param name="queueName">Name of the queue</param>
        Task ClearQueueAsync(string queueName);
    }
}
