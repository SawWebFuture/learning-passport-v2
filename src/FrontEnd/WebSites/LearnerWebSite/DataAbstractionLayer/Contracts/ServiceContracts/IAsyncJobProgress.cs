// ***********************************************************************
// <copyright file="IAsyncJobProgress.cs" company="Microsoft Corporation">
// Copyright (c) Microsoft Corporation. All rights reserved.
// </copyright>
// <summary></summary>
// ***********************************************************************

namespace Microsoft.Learning.Mlx.DAL.Contracts
{
    using System;
    using System.Collections.Generic;
    using System.Linq;
    using System.Threading.Tasks;
    using Microsoft.Learning.Mlx.DataAccess.Entities;
    using Microsoft.Learning.Mlx.Models;

    /// <summary>
    /// Interface for Async Job progress related functions
    /// </summary>
    public interface IAsyncJobProgress
    {
        /// <summary>
        /// Add Async job for tracking.
        /// </summary>
        /// <param name="queueMessage">The message for Async Job queue.</param>
        /// <param name="trackingId">The tracking ID for the message.</param>
        Task AddJobAsync(AsyncTaskExecutorMessage queueMessage, Guid trackingId);

        /// <summary>
        /// Update job's status
        /// </summary>
        /// <param name="jobId">Job id</param>
        /// <param name="progress">Job progress</param>
        /// <param name="jobStatus">Job status</param>
        /// <param name="exceptionMetaData">Metadata of the exception thrown</param>
        Task UpdateJobStatusAsync(string jobId, double progress, AsyncJobStatus jobStatus, Dictionary<string, string> exceptionMetaData = null);

        /// <summary>
        /// Get job's current progress
        /// </summary>
        /// <param name="jobId">Job id</param>
        /// <returns>Job progress</returns>
        Task<AsyncJobProgress> GetJobProgressAsync(string jobId);

        /// <summary>
        /// Get jobs progress for a list of tracking IDs
        /// </summary>
        /// <param name="trackingIds">List of tracking IDs</param>
        /// <returns>List of Jobs</returns>
        Task<List<AsyncJobProgress>> GetJobsProgressByTrackingIdsAsync(List<string> trackingIds);
    }
}