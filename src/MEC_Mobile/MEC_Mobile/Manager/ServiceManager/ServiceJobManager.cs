// ***********************************************************************
// <copyright file="ServiceJobManager.cs" 
//    company="Microsoft Corporation">
//    (c) © 2013 Microsoft Corporation. All rights reserved.
// </copyright>
// <summary></summary>
// ***********************************************************************;

namespace MEC_Mobile.Manager.ServiceManager
{
    using System;
    using System.Collections.Generic;
    using System.Threading.Tasks;
    using MEC_Mobile.Model;
    using static MEC_Mobile.Helpers.EnumHelper;

    /// <summary>
    /// Defines the <see cref="ServiceJobManager" />
    /// </summary>
    internal class ServiceJobManager : IServiceJobManager
    {
        /// <summary>
        /// Defines the irest
        /// </summary>
        private IRestService irest;

        /// <summary>
        /// Lazy instance
        /// </summary>
        private static readonly Lazy<ServiceJobManager> ServiceJob =
            new Lazy<ServiceJobManager>(() => new ServiceJobManager());

        /// <summary>
        /// Prevents a default instance of the <see cref="ServiceJobManager"/> class from being created.
        /// </summary>
        private ServiceJobManager()
        {
        }

        /// <summary>
        /// Gets the Instance
        /// </summary>
        public static ServiceJobManager Instance => ServiceJob.Value;

        /// <summary>
        /// The GetAllJobs
        /// </summary>
        /// <param name="start">The start<see cref="int"/></param>
        /// <param name="count">The count<see cref="int"/></param>
        /// <returns>The <see cref="Task{List{Job}}"/></returns>
        public async Task<List<Job>> GetAllJobs(int start, int count)
        {
            List<Job> jobsList = null;
            try
            {

                jobsList = await ILinkedInService.Instance.GetAllJobs(start, count);


            }
            catch (Exception)
            {
                throw;
            }

            return jobsList;
        }

        /// <summary>
        /// The GetJobDetails
        /// </summary>
        /// <param name="Id">The Id<see cref="int"/></param>
        /// <returns>The <see cref="List{Lesson}"/></returns>
        public List<Lesson> GetJobDetails(int Id)
        {
            throw new NotImplementedException();
        }

        /// <summary>
        /// The SetJobDetails
        /// </summary>
        /// <param name="Job">The Job<see cref="Job"/></param>
        /// <param name="CourseValue">The CourseValue<see cref="int"/></param>
        public void SetJobDetails(Job Job, int CourseValue)
        {
            throw new NotImplementedException();
        }

        /// <summary>
        /// The SetJobDetails
        /// </summary>
        /// <param name="Job">The Job<see cref="List{Job}"/></param>
        /// <param name="CourseValue">The CourseValue<see cref="int"/></param>
        public void SetJobDetails(List<Job> Job, int CourseValue)
        {
            throw new NotImplementedException();
        }

        /// <summary>
        /// The ApplyJob
        /// </summary>
        /// <param name="selectedJob">The selectedJob<see cref="Job"/></param>
        /// <returns>The <see cref="Task{JobApplyStatus}"/></returns>
        async Task<JobApplyStatus> IServiceJobManager.ApplyJob(Job selectedJob)
        {
            try
            {
                this.irest = IRestService.Instance;
                JobApplyStatus status = await this.irest.ApplyJob(selectedJob);

                return status;

            }
            catch (Exception)
            {
                throw;
            }
        }
    }
}
