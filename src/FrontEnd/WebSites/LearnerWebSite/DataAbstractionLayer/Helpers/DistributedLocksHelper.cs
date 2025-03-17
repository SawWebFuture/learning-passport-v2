// ***********************************************************************
// <copyright file="DistributedLocksHelper.cs" company="Microsoft Corporation">
// Copyright (c) Microsoft Corporation. All rights reserved.
// </copyright>
// <summary></summary>
// ***********************************************************************

namespace Microsoft.Learning.Mlx.DAL.Helpers
{
    using System;
    using Microsoft.Azure.Storage;
    using Microsoft.Azure.Storage.Blob;
    using Microsoft.Learning.Mlx.StAL;

    /// <summary>
    /// Class DistributedLocksHelper.
    /// </summary>
    public class DistributedLocksHelper
    {
        /// <summary>
        /// Instance of CloudStorageHelper.
        /// </summary>
        private readonly CloudStorageHelper cloudStorageHelper;

        /// <summary>
        /// Initializes a new instance of the <see cref="DistributedLocksHelper"/> class.
        /// </summary>
        /// <param name="cloudStorageHelper">Instance of CloudStorageHelper.</param>
        public DistributedLocksHelper(CloudStorageHelper cloudStorageHelper)
        {
            this.cloudStorageHelper = cloudStorageHelper;
        }

        /// <summary>
        /// Acquire lock on blob.
        /// </summary>
        /// <param name="containerName">Blob container name</param>
        /// <param name="blobName">Blob name</param>
        /// <returns>Lease Id</returns>
        public string AcquireBlobLock(string containerName, string blobName)
        {
            if (string.IsNullOrWhiteSpace(containerName) || string.IsNullOrWhiteSpace(blobName))
            {
                return null;
            }

            CloudBlobContainer container = cloudStorageHelper.Storage.GetContainerReference(containerName);
            container.CreateIfNotExists();
            CloudBlockBlob blob = container.GetBlockBlobReference(blobName);
            if (!blob.Exists())
            {
                blob.UploadText(string.Empty);
                blob.SetProperties();
            }

            return blob.AcquireLease(new TimeSpan(0, 1, 0), null);
        }

        /// <summary>
        /// Release lock on blob
        /// </summary>
        /// <param name="leaseId">Lease Id</param>
        /// <param name="containerName">Blob container name</param>
        /// <param name="blobName">Blob name</param>
        public void ReleaseLock(string leaseId, string containerName, string blobName)
        {
            if (string.IsNullOrWhiteSpace(leaseId) || string.IsNullOrWhiteSpace(containerName) || string.IsNullOrWhiteSpace(blobName))
            {
                return;
            }

            CloudBlobContainer container = cloudStorageHelper.Storage.GetContainerReference(containerName);
            container.CreateIfNotExists();
            CloudBlockBlob blob = container.GetBlockBlobReference(blobName);
            blob.ReleaseLease(new AccessCondition { LeaseId = leaseId });
        }
    }
}