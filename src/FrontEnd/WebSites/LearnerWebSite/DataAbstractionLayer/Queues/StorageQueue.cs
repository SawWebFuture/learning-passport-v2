// ***********************************************************************
// <copyright file="StorageQueue.cs" company="Microsoft Corporation">
// Copyright (c) Microsoft Corporation. All rights reserved.
// </copyright>
// <summary></summary>
// ***********************************************************************

namespace Microsoft.Learning.Mlx.DAL.Queues
{
    using System.Threading.Tasks;
    using Microsoft.Azure.Storage.Queue;
    using Microsoft.Learning.Mlx.StAL;

    /// <summary>
    /// Storage Queue implementation for queue needed for triggers.
    /// </summary>
    /// <seealso cref="IQueue" />
    public class StorageQueue : IQueue
    {
        /// <summary>
        /// The queue client.
        /// </summary>
        private readonly CloudQueueClient queueClient;

        /// <summary>
        /// Initializes a new instance of the <see cref="StorageQueue"/> class.
        /// </summary>
        /// <param name="cloudStorageHelper"> Instance of cloudStorageHelper.</param>
        public StorageQueue(CloudStorageHelper cloudStorageHelper)
        {
            this.queueClient = cloudStorageHelper.Storage.GetCloudQueueClient();
        }

        /// <summary>
        /// Inserts into the queue.
        /// </summary>
        /// <param name="queueName">Name of the queue.</param>
        /// <param name="queueData">The queue data.</param>
        public void InsertIntoQueue(string queueName, string queueData)
        {
            // Retrieve a reference to a queue.
            CloudQueue queue = this.queueClient.GetQueueReference(queueName);

            // Create the queue if it doesn't already exist.
            queue.CreateIfNotExists();

            // Add data to the queue.
            CloudQueueMessage message = new CloudQueueMessage(queueData);
            queue.AddMessage(message);
        }

        /// <summary>
        /// Clears all messages from the queue
        /// </summary>
        /// <param name="queueName">Name of the queue</param>
        public async Task ClearQueueAsync(string queueName)
        {
            CloudQueue queue = this.queueClient.GetQueueReference(queueName);

            // If queue exists, clear all messages
            if (await queue.ExistsAsync())
            {
                await queue.ClearAsync();
            }
        }
    }
}
