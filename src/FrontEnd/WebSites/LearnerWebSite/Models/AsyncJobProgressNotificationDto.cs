// <copyright file="AsyncJobProgressNotificationDto.cs" company="Microsoft Corporation">
// Copyright (c) Microsoft Corporation. All rights reserved.
// </copyright>
namespace Microsoft.Learning.Mlx.Models
{
    using System;

    /// <summary>
    /// Represents the response for asynchronous job progress for admin notification.
    /// </summary>
    public class AsyncJobProgressNotificationDto
    {
        /// <summary>
        /// job ID.
        /// </summary>
        public System.Guid JobId { get; set; }

        /// <summary>
        /// async action type.
        /// </summary>
        public string JobType { get; set; }

        /// <summary>
        /// progress of the job, represented as a percentage.
        /// </summary>
        public int Progress { get; set; }

        /// <summary>
        /// status of the job.
        /// </summary>
        public string JobStatus { get; set; }

        /// <summary>
        /// date and time when the job was created.
        /// </summary>
        public System.DateTime CreateDateTime { get; set; }

        /// <summary>
        /// date and time when the job was last updated.
        /// </summary>
        public System.DateTime LastUpdateDateTime { get; set; }

        /// <summary>
        /// date and time when the job was completed.
        /// </summary>
        public DateTime? CompletionDateTime { get; set; }

        /// <summary>
        /// metadata associated with the job.
        /// </summary>
        public string Metadata { get; set; }

        /// <summary>
        /// tracking ID of the job.
        /// </summary>
        public System.Guid TrackingId { get; set; }
    }
}
