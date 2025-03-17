// ***********************************************************************
// <copyright file="IServiceJobManager.cs" 
//    company="Microsoft Corporation">
//    (c) © 2013 Microsoft Corporation. All rights reserved.
// </copyright>
// <summary></summary>
// ***********************************************************************;

namespace MEC_Mobile.Manager.ServiceManager
{
    using System.Collections.Generic;
    using System.Threading.Tasks;
    using MEC_Mobile.Model;
    using static MEC_Mobile.Helpers.EnumHelper;

    /// <summary>
    /// Defines the <see cref="IServiceJobManager" />
    /// </summary>
    public interface IServiceJobManager
    {
        /// <summary>
        /// The GetAllJobs
        /// </summary>
        /// <param name="start">The start<see cref="int"/></param>
        /// <param name="count">The count<see cref="int"/></param>
        /// <returns>The <see cref="Task{List{Job}}"/></returns>
        Task<List<Job>> GetAllJobs(int start, int count);

        /// <summary>
        /// The GetJobDetails
        /// </summary>
        /// <param name="Id">The Id<see cref="int"/></param>
        /// <returns>The <see cref="List{Lesson}"/></returns>
        List<Lesson> GetJobDetails(int Id);

        /// <summary>
        /// The SetJobDetails
        /// </summary>
        /// <param name="Job">The Job<see cref="Model.Job"/></param>
        /// <param name="CourseValue">The CourseValue<see cref="int"/></param>
        void SetJobDetails(Model.Job Job, int CourseValue);

        /// <summary>
        /// The SetJobDetails
        /// </summary>
        /// <param name="Job">The Job<see cref="List{Model.Job}"/></param>
        /// <param name="CourseValue">The CourseValue<see cref="int"/></param>
        void SetJobDetails(List<Model.Job> Job, int CourseValue);

        /// <summary>
        /// The ApplyJob
        /// </summary>
        /// <param name="selectedJob">The selectedJob<see cref="Job"/></param>
        /// <returns>The <see cref="Task{JobApplyStatus}"/></returns>
        Task<JobApplyStatus> ApplyJob(Job selectedJob);
    }
}
