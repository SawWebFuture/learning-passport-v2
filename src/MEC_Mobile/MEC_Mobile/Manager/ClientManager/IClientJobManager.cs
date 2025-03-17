// ***********************************************************************
// <copyright file="IClientJobManager.cs" 
//    company="Microsoft Corporation">
//    (c) © 2013 Microsoft Corporation. All rights reserved.
// </copyright>
// <summary></summary>
// ***********************************************************************;

namespace MEC_Mobile.Manager.ClientManager
{
    using System.Collections.Generic;
    using System.Threading.Tasks;
    using MEC_Mobile.Model;
    using static MEC_Mobile.Helpers.EnumHelper;

    /// <summary>
    /// Interface for ClientJobManager
    /// </summary>
    public interface IClientJobManager
    {
        /// <summary>
        /// Occurs when [view job listener].
        /// </summary>
        event ClientConstants.JobResponseListener ViewJobListener;

        /// <summary>
        /// Gets all jobs.
        /// </summary>
        /// <param name="start">The start.</param>
        /// <param name="count">The count.</param>
        /// <returns>Task of All Jobs</returns>
        Task GetAllJobs(int start, int count);

        /// <summary>
        /// Gets the job details.
        /// </summary>
        /// <param name="id">The identifier.</param>
        /// <returns>List of Jobs</returns>
        List<Job> GetJobDetails(int id);

        /// <summary>
        /// Applies the job.
        /// </summary>
        /// <param name="selectedJob">The selected job.</param>
        /// <returns>Job Apply Status</returns>
        Task<JobApplyStatus> ApplyJob(Job selectedJob);
    }
}
