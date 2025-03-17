// ***********************************************************************
// <copyright file="ClientJobManager.cs" 
//    company="Microsoft Corporation">
//    (c) © 2013 Microsoft Corporation. All rights reserved.
// </copyright>
// <summary></summary>
// ***********************************************************************;

namespace MEC_Mobile.Manager.ClientManager
{
    using System;
    using System.Collections.Generic;
    using System.Collections.ObjectModel;
    using System.Diagnostics;
    using System.Linq;
    using System.Threading.Tasks;
    using MEC_Mobile.Helpers;
    using MEC_Mobile.Model;
    using static MEC_Mobile.Helpers.ConversionHelper;
    using static MEC_Mobile.Helpers.EnumHelper;

    /// <summary>
    /// Class for ClientJobManager
    /// </summary>
    internal class ClientJobManager : IClientJobManager
    {
        /// <summary>
        /// Prevents a default instance of the <see cref="ClientJobManager"/> class from being created.
        /// </summary>
        private ClientJobManager()
        {
        }

        /// <summary>
        /// Lazy instance
        /// </summary>
        private static readonly Lazy<ClientJobManager> CJobManager =
            new Lazy<ClientJobManager>(() => new ClientJobManager());

        /// <summary>
        /// Occurs when [view job listener].
        /// </summary>
        public event ClientConstants.JobResponseListener ViewJobListener;

        /// <summary>
        /// Gets the Instance
        /// </summary>
        public static ClientJobManager Instance => CJobManager.Value;

        /// <summary>
        /// Applies the job.
        /// </summary>
        /// <param name="selectedJob">The selected job.</param>
        /// <returns>The <see cref="Task{JobApplyStatus}"/></returns>
        async Task<JobApplyStatus> IClientJobManager.ApplyJob(Job selectedJob)
        {
            JobApplyStatus jobApplyStatus = JobApplyStatus.NotApplied;
            if (selectedJob != null)
            {
                await Task.Run(async () =>
                {
                    try
                    {
                        jobApplyStatus = await ServiceAbstractionLayer.Instance().GetDefaultService().ApplyJob(selectedJob);
                        if (jobApplyStatus == JobApplyStatus.Applied)
                        {
                            selectedJob.ApplyStatus = ConvertValue<int>(jobApplyStatus);
                            this.SetJobDetails(selectedJob);
                        }

                    }
                    catch (ErrorManager.ServiceManagerError)
                    {
                        throw;
                    }
                    catch (ErrorManager.DBManagerError)
                    {
                        return jobApplyStatus;
                    }
                    catch (Exception ex)
                    {
                        ErrorManager.ExceptionHandler.HandleException("Error in ClientJobManage.ApplyJob: ", ex);
                    }

                    return jobApplyStatus;
                });
            }

            return jobApplyStatus;
        }

        /// <summary>
        /// Gets all jobs.
        /// </summary>
        /// <param name="start">The start.</param>
        /// <param name="count">The count.</param>
        /// <returns>The <see cref="Task"/></returns>
        public async Task GetAllJobs(int start, int count)
        {
            await Task.Run(async () =>
            {
                List<Job> savedJobsList = null;
                try
                {
                    await Task.Delay(500);
                    savedJobsList = DBAbstractionLayer.Instance().GetDefaultDB().GetAllJobs();
                    if (savedJobsList != null && savedJobsList.Count > 0)
                    {
                        this.UpdateJobsView(savedJobsList, Status.Success, string.Empty);
                    }
                }
                catch (ErrorManager.DBManagerError ex)
                {
                    /**
                     * Ignore exception.
                     */
                    Debug.WriteLine("Exception: {0}", ex.Message);
                }

                List<Job> serverJobsList = null;
                try
                {

                    serverJobsList = await ServiceAbstractionLayer.Instance().GetDefaultService().GetAllJobs(start, count);
                    this.CompareJobsList(serverJobsList, savedJobsList);
                    foreach (Job serverJob in serverJobsList)
                    {
                        this.SetJobDetails(serverJob);
                    }

                    this.UpdateJobsView(serverJobsList, Status.Success, string.Empty);
                }
                catch (ErrorManager.ServiceManagerError ex)
                {
                    if (savedJobsList.Count > 0)
                    {
                        /**
                         * Local downloaded lessons exist,
                         * ignoring service exception.
                         */
                        return;
                    }
                    else
                    {
                        /**
                         * No lessons from server due to exception and no lesson in local db. 
                         * Event to UI : SERVICE_ERROR_NO_LESSON
                         */
                        Tuple<ErrorHelper.EnumRestApi, ErrorHelper.StatusCodes> errorInfo = ex.GetErrorInfo();
                        this.UpdateJobsView(serverJobsList, Status.Failure, ErrorHelper.GetErrorMessage(errorInfo.Item1, errorInfo.Item2));
                    }
                }
                catch (ErrorManager.DBManagerError)
                {
                    if (savedJobsList.Count > 0)
                    {
                        /**
                         * Local downloaded lesson exists,
                         * ignoring Database update exception from service
                         */
                        return;
                    }
                    else
                    {
                        /**
                         * Save database failed due to exception and no lessons in local db. 
                         */
                        this.UpdateJobsView(serverJobsList, Status.Failure, ErrorHelper.GetErrorMessage(ErrorHelper.EnumRestApi.None, ErrorHelper.StatusCodes.Data_Fetch_Error));
                    }
                }
            }).ConfigureAwait(false);
        }

        /// <summary>
        /// Gets the job details.
        /// </summary>
        /// <param name="Id">The identifier.</param>
        /// <returns></returns>
        public List<Job> GetJobDetails(int Id)
        {
            List<Job> listJobs = null;
            try
            {
                listJobs = DBAbstractionLayer.Instance().GetDefaultDB().GetJobDetails(Id);
            }
            catch (ErrorManager.DBManagerError)
            {
                throw;
            }
            return listJobs;
        }

        /// <summary>
        /// Sets the job details.
        /// </summary>
        /// <param name="job">The job.</param>
        public void SetJobDetails(Job job)
        {
            List<Job> jobList = new List<Job>
            {
                job
            };
            this.SetJobDetails(jobList);
        }

        /// <summary>
        /// Sets the job details.
        /// </summary>
        /// <param name="JobList">The job list.</param>
        public void SetJobDetails(List<Job> JobList)
        {
            try
            {
                DBAbstractionLayer.Instance().GetDefaultDB().SetJobDetails(JobList);
            }
            catch (ErrorManager.DBManagerError)
            {
                throw;
            }
        }

        /// <summary>
        /// Compares the jobs list.
        /// </summary>
        /// <param name="serverList">The server list.</param>
        /// <param name="localList">The local list.</param>
        private void CompareJobsList(List<Job> serverList, List<Job> localList)
        {
            List<Job> deleteList = new List<Job>();
            List<Job> updateList = new List<Job>();

            foreach (Job job in localList)
            {
                if (serverList.Any(p => p.Id == job.Id) == false)
                {
                    deleteList.Add(job);
                }
            }

            if (deleteList.Count > 0)
            {
                DBAbstractionLayer.Instance().GetDefaultDB().DeleteJobs(deleteList);
            }

            foreach (Job job in serverList)
            {
                if (localList.Any(p => p.Id == job.Id) == true)
                {
                    Job localJob = localList.FirstOrDefault(p => p.Id == job.Id);
                    if (!localJob.Compare(job))
                        updateList.Add(job);
                }
            }

            if (updateList.Count > 0)
            {
                DBAbstractionLayer.Instance().GetDefaultDB().UpdateJobs(updateList);
            }
        }

        /// <summary>
        /// Updates the jobs view.
        /// </summary>
        /// <param name="jobsList">The jobs list.</param>
        /// <param name="status">The status.</param>
        /// <param name="errorText">The error text.</param>
        internal void UpdateJobsView(List<Job> jobsList, Status status, string errorText)
        {
            ViewEventArgs<Job> viewEventArgs = new ViewEventArgs<Job>
            {
                Result = null
            };
            if (jobsList != null)
            {
                viewEventArgs.Result = new ObservableCollection<Job>(jobsList);
            }
            viewEventArgs.ParentId = 0;
            viewEventArgs.Status = status;
            viewEventArgs.ErrorText = errorText;

            ViewJobListener?.Invoke(this, viewEventArgs);
        }
    }
}
