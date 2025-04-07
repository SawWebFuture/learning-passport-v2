// ***********************************************************************
// <copyright file="IActiveMediaJobs.cs" company="Microsoft Corporation">
// Copyright (c) Microsoft Corporation. All rights reserved.
// </copyright>
// <summary>Taxonomy data access methods</summary>
// ***********************************************************************

namespace Microsoft.Learning.Mlx.DAL.Contracts
{
    using System.Collections.Generic;
    using System.Threading.Tasks;
    using Microsoft.Learning.Mlx.DataAccess.Entities;
    using Microsoft.Learning.Mlx.Models;
    using Microsoft.Learning.Mlx.Models.Enums;

    // using Microsoft.WindowsAzure.MediaServices.Client;

    /// <summary>
    /// Contract for active media jobs table related functionalities. To be called from DAL Layer only
    /// </summary>
    public interface IActiveMediaJobs
    {
        /// <summary>
        /// Returns an instance of all lesson encoding statuses
        /// </summary>
        /// <param name="courseId">Course Id</param>
        /// <returns>List of Lesson statuses</returns>
        List<LessonStatus> GetLessonsStatus(int courseId);

        /// <summary>
        /// Get Active Media Job instance by Asset Id.
        /// </summary>
        /// <param name="assetId">Asset Id</param>
        /// <returns>Return Active Media Job instance.</returns>
        ActiveMediaJobs GetJobByAssetId(string assetId);

        /// <summary>
        /// Returns a list of all active media jobs
        /// </summary>
        /// <returns>List of all active media jobs</returns>
        Task<List<ActiveMediaJobDto>> ListAsync();

        /// <summary>
        /// Adds a new active media job row into the active media jobs table
        /// </summary>
        /// <param name="assetId">The media services asset id</param>
        /// <param name="jobName">The media services job name</param>
        /// <param name="lessonId">The lesson identifier.</param>
        Task AddAsync(string assetId, string jobName, int lessonId);

        /// <summary>
        /// Updates the status of the ActiveMediaJob
        /// </summary>
        /// <param name="assetId">Asset Id</param>
        /// <param name="status">Job status</param>
        Task UpdateEncodingStatusAsync(string assetId, ActiveMediaJobEncodingStatus status);

        /// <summary>
        /// Updates the encoding progress of the ActiveMediaJob
        /// </summary>
        /// <param name="assetId">assetId Id</param>
        /// <param name="progress">Progress of the job</param>
        /// <returns>A <see cref="Task"/> representing the result of the asynchronous operation.</returns>
        Task UpdateEncodingProgressAsync(string assetId, double progress);

        /// <summary>
        /// Deletes the job from the active media jobs table
        /// </summary>
        /// <param name="assetId">Asset Id</param>
        Task DeleteActiveMediaJobAsync(string assetId);

        /// <summary>
        /// Asynchronously gets the Active Media Job instance by Asset Id.
        /// </summary>
        /// <param name="assetId">The media services asset id.</param>
        /// <returns>A task that represents the asynchronous operation. The task result contains the Active Media Job instance.</returns>
        Task<ActiveMediaJobDto> GetByAssetIdAsync(string assetId);
    }
}
