// ***********************************************************************
// <copyright file="IDBJobManager.cs" 
//    company="Microsoft Corporation">
//    (c) © 2013 Microsoft Corporation. All rights reserved.
// </copyright>
// <summary></summary>
// ***********************************************************************;

namespace MEC_Mobile.Manager.DBManager
{
    using System.Collections.Generic;
    using MEC_Mobile.Model;

    /// <summary>
    /// Defines the <see cref="IDBJobManager" />
    /// </summary>
    public interface IDBJobManager
    {
        /// <summary>
        /// The GetAllJobs
        /// </summary>
        /// <returns>The <see cref="List{Job}"/></returns>
        List<Job> GetAllJobs();

        /// <summary>
        /// The GetJobDetails
        /// </summary>
        /// <param name="Id">The Id<see cref="int"/></param>
        /// <returns>The <see cref="List{Job}"/></returns>
        List<Job> GetJobDetails(int Id);

        /// <summary>
        /// The GetAllDownloadedJobs
        /// </summary>
        /// <returns>The <see cref="List{Job}"/></returns>
        List<Job> GetAllDownloadedJobs();

        /// <summary>
        /// The SetJobDetails
        /// </summary>
        /// <param name="Job">The Job<see cref="Model.Job"/></param>
        /// <param name="CourseValue">The CourseValue<see cref="int"/></param>
        void SetJobDetails(Model.Job Job, int CourseValue);

        /// <summary>
        /// The SetJobDetails
        /// </summary>
        /// <param name="JobList">The JobList<see cref="List{Model.Job}"/></param>
        void SetJobDetails(List<Model.Job> JobList);

        /// <summary>
        /// The DeleteJobs
        /// </summary>
        /// <param name="JobsList">The JobsList<see cref="List{Job}"/></param>
        void DeleteJobs(List<Job> JobsList);

        /// <summary>
        /// The UpdateJobs
        /// </summary>
        /// <param name="JobsList">The JobsList<see cref="List{Job}"/></param>
        void UpdateJobs(List<Job> JobsList);
    }
}
