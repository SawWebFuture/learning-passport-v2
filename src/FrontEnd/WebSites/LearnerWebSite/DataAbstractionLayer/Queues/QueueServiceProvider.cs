// ***********************************************************************
// <copyright file="QueueServiceProvider.cs" company="Microsoft Corporation">
// Copyright (c) Microsoft Corporation. All rights reserved.
// </copyright>
// <summary></summary>
// ***********************************************************************

namespace Microsoft.Learning.Mlx.DAL.Queues
{
    using Microsoft.Learning.Mlx.StAL;

    /// <summary>
    /// Class QueueServiceProvider.
    /// </summary>
    public class QueueServiceProvider
    {
        /// <summary>
        /// StoargeQueueInstance. 
        /// </summary>
        private StorageQueue storageQueue;

        /// <summary>
        /// Initializes a new instance of the <see cref="QueueServiceProvider"/> class.
        /// </summary>
        /// <param name="cloudStorageHelper">Instance of CloudStorageHelper.</param>
        public QueueServiceProvider(CloudStorageHelper cloudStorageHelper)
        {
            this.storageQueue = new StorageQueue(cloudStorageHelper);
        }

        /// <summary>
        /// Gets the queue service.
        /// </summary>
        /// <param name="type">The type.</param>
        /// <returns>Instance of Queue</returns>
        public virtual IQueue GetQueueService(QueueType type = QueueType.Storage)
        {
            if (type == QueueType.Storage)
            {
                return storageQueue;
            }
            else
            {
                return null;
            }
        }
    }
}