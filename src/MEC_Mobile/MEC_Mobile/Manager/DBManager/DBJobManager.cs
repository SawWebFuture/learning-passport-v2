// ***********************************************************************
// <copyright file="DBJobManager.cs" 
//    company="Microsoft Corporation">
//    (c) © 2013 Microsoft Corporation. All rights reserved.
// </copyright>
// <summary></summary>
// ***********************************************************************;

namespace MEC_Mobile.Manager.DBManager
{
    using System;
    using System.Collections.Generic;
    using System.Diagnostics;
    using MEC_Mobile.Model;

    /// <summary>
    /// Defines the <see cref="DBJobManager" />
    /// </summary>
    internal class DBJobManager : IDBJobManager
    {
        /// <summary>
        /// Defines the LOG_TAG
        /// </summary>
        internal const string LOG_TAG = "DBJobManager ";

        /// <summary>
        /// Lazy instance
        /// </summary>
        private static readonly Lazy<DBJobManager> DBJob =
            new Lazy<DBJobManager>(() => new DBJobManager());

        /// <summary>
        /// Gets or sets the dbAccessLayer
        /// </summary>
        public DBAccessLayer dbAccessLayer { get; set; }

        /// <summary>
        /// Prevents a default instance of the <see cref="DBJobManager"/> class from being created.
        /// </summary>
        private DBJobManager()
        {
            this.dbAccessLayer = DBAccessLayer.Instance;
        }

        /// <summary>
        /// Gets the Instance
        /// </summary>
        public static DBJobManager Instance => DBJob.Value;

        /// <summary>
        /// The GetAllJobs
        /// </summary>
        /// <returns>The <see cref="List{Job}"/></returns>
        public List<Job> GetAllJobs()
        {
            List<Job> jobList = new List<Job>();
            try
            {
                jobList.AddRange(this.dbAccessLayer.GetAllJobs());
            }
            catch (ErrorManager.DBManagerError ex)
            {
                Debug.WriteLine(LOG_TAG + "Error GetAllJobs " + ex.Message);
                throw;
            }
            return jobList;
        }

        /// <summary>
        /// The GetJobDetails
        /// </summary>
        /// <param name="Id">The Id<see cref="int"/></param>
        /// <returns>The <see cref="List{Job}"/></returns>
        public List<Job> GetJobDetails(int Id)
        {
            List<Job> jobList = new List<Job>();
            try
            {
                jobList.AddRange(this.dbAccessLayer.GetJobsByCourse(Id));
            }
            catch (ErrorManager.DBManagerError ex)
            {
                Debug.WriteLine(LOG_TAG + "Error GetJobDetails " + ex.Message);
                throw;
            }
            return jobList;
        }

        /// <summary>
        /// The GetAllDownloadedJobs
        /// </summary>
        /// <returns>The <see cref="List{Job}"/></returns>
        public List<Job> GetAllDownloadedJobs()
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
        /// <param name="JobList">The JobList<see cref="List{Job}"/></param>
        public void SetJobDetails(List<Job> JobList)
        {
            try
            {
                this.dbAccessLayer.insertCourseJobs(JobList);
            }
            catch (ErrorManager.DBManagerError ex)
            {
                Debug.WriteLine(LOG_TAG + "Error SetJobDetails " + ex.Message);
                throw;
            }
        }

        /// <summary>
        /// The DeleteJobs
        /// </summary>
        /// <param name="JobsList">The JobsList<see cref="List{Job}"/></param>
        public void DeleteJobs(List<Job> JobsList)
        {
            try
            {
                this.dbAccessLayer.delete(DatabaseConstants.TABLE_JOB, JobsList);
            }
            catch (ErrorManager.DBManagerError ex)
            {
                Debug.WriteLine(LOG_TAG + "Error DeleteJobs " + ex.Message);
                throw;
            }
        }

        /// <summary>
        /// The UpdateJobs
        /// </summary>
        /// <param name="JobsList">The JobsList<see cref="List{Job}"/></param>
        public void UpdateJobs(List<Job> JobsList)
        {
            try
            {
                this.dbAccessLayer.update(DatabaseConstants.TABLE_JOB, JobsList);
            }
            catch (ErrorManager.DBManagerError ex)
            {
                Debug.WriteLine(LOG_TAG + "Error UpdateJobs " + ex.Message);
                throw;
            }
        }
    }
}
