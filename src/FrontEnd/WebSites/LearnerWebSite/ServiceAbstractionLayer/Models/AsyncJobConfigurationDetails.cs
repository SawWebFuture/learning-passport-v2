// <copyright file="AsyncJobConfigurationDetails.cs" company="Microsoft Corporation">
// Copyright (c) Microsoft Corporation. All rights reserved.
// </copyright>
using System;

namespace Microsoft.Learning.Mlx.SAL.Models
{
    /// <summary>
    /// AsyncJobConfigurationDetails struct is used for Asynchronous jobs configuration.
    /// </summary>
    public struct AsyncJobConfigurationDetails
    {
        /// <summary>
        /// TrackingId of the Asynchronous Job, which is used for tracking the job progress
        /// </summary>
        public Guid TrackingId { get; set; }

        /// <summary>
        /// Creates a new instance of AsyncJobConfigurationDetails struct
        /// </summary>
        /// <param name="trackingId">TrackingId of the job, If not provided it will generate a new Guid</param>
        public AsyncJobConfigurationDetails(Guid trackingId = default)
        {
            TrackingId = trackingId == default ? Guid.NewGuid() : trackingId;
        }
    }
}