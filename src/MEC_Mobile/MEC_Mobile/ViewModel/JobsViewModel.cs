// ***********************************************************************
// <copyright file="JobsViewModel.cs" 
//    company="Microsoft Corporation">
//    (c) © 2013 Microsoft Corporation. All rights reserved.
// </copyright>
// <summary></summary>
// ***********************************************************************;

namespace MEC_Mobile.ViewModel
{
    using System;
    using System.Collections.ObjectModel;
    using System.Linq;
    using System.Windows.Input;
    using MEC_Mobile.Helpers;
    using MEC_Mobile.LocResources;
    using MEC_Mobile.Manager;
    using MEC_Mobile.Manager.ClientManager;
    using MEC_Mobile.Manager.ErrorManager;
    using MEC_Mobile.Model;
    using Xamarin.Forms;
    using static MEC_Mobile.Helpers.ColorConstants;
    using static MEC_Mobile.Helpers.ConversionHelper;
    using static MEC_Mobile.Helpers.EnumHelper;

    /// <summary>
    /// Defines the <see cref="JobsViewModel" />
    /// </summary>
    internal class JobsViewModel : ActivityIndicatorBase, IBaseViewModel
    {
        /// <summary>
        /// The IsJobAvailableUpdateListener
        /// </summary>
        /// <param name="sender">The sender<see cref="object"/></param>
        /// <param name="eventArgs">The eventArgs<see cref="ViewEventArgs{string}"/></param>
        public delegate void IsJobAvailableUpdateListener(object sender, ViewEventArgs<string> eventArgs);

        /// <summary>
        /// Defines the IsJobAvailableUpdate
        /// </summary>
        public event IsJobAvailableUpdateListener IsJobAvailableUpdate;

        /// <summary>
        /// Gets or sets the JobsHeaderCommand
        /// </summary>
        public ICommand JobsHeaderCommand { get; set; }

        /// <summary>
        /// Gets or sets the JobsData
        /// </summary>
        public ObservableCollection<JobGroup> JobsData { get; set; }

        /// <summary>
        /// Gets or sets the IClientConfigurationManager
        /// </summary>
        internal IClientConfigurationManager iClientConfigurationManager { get; set; }

        /// <summary>
        /// Defines the errorMessageVisible
        /// </summary>
        private bool errorMessageVisible;

        /// <summary>
        /// Gets or sets a value indicating whether ErrorMessageVisible
        /// </summary>
        public bool ErrorMessageVisible
        {
            get => this.errorMessageVisible;

            set
            {
                this.errorMessageVisible = value;
                this.RaisePropertyChanged("ErrorMessageVisible");
            }
        }

        /// <summary>
        /// Defines the errorMessage
        /// </summary>
        private string errorMessage;

        /// <summary>
        /// Gets or sets the ErrorMessage
        /// </summary>
        public string ErrorMessage
        {
            get => this.errorMessage;

            set
            {
                this.errorMessage = value;
                this.RaisePropertyChanged("ErrorMessage");
            }
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="JobsViewModel"/> class.
        /// </summary>
        public JobsViewModel()
        {
            this.iClientConfigurationManager = ClientAbstractionLayer.Instance().GetDefaultClient();
            this.ErrorMessageVisible = false;
            this.JobsHeaderCommand = new Command(this.JobsHeaderAction);
            this.JobsData = new ObservableCollection<JobGroup>();
        }

        /// <summary>
        /// The GetJobsAsync
        /// </summary>
        private async void GetJobsAsync()
        {

            await this.iClientConfigurationManager.GetAllJobs(StringConstants.StartPositionForJobs, StringConstants.NumberOfJobsToFetch, this.OnJobResult);
        }

        /// <summary>
        /// The GetAllJobs
        /// </summary>
        public void GetAllJobs()
        {
            this.GetJobsAsync();
            this.ShowActiveBarIndicator();
        }

        /// <summary>
        /// The UpdateViewAndApplyJob
        /// </summary>
        /// <param name="selectedJob">The selectedJob<see cref="Job"/></param>
        public async void UpdateViewAndApplyJob(Job selectedJob)
        {
            this.UpdateJobsPageView(selectedJob, JobApplyStatus.Applying, AppResource.ApplyingJobMessage);
            try
            {
                JobApplyStatus status = await this.iClientConfigurationManager.ApplyJob(selectedJob);
                if (status == JobApplyStatus.Applied)
                {
                    this.UpdateJobsPageView(selectedJob, JobApplyStatus.Applied, AppResource.JobApplyStatusUpdateSuccess);
                    string jobNameAndID = "Name- " + selectedJob.JobName + "," + "ID- " + selectedJob.Id;
                }
                else if (status == JobApplyStatus.NotApplied)
                {
                    this.UpdateJobsPageView(selectedJob, JobApplyStatus.NotApplied, ErrorHelper.GetErrorMessage(ErrorHelper.EnumRestApi.None, ErrorHelper.StatusCodes.Data_Fetch_Error));
                }
            }
            catch (ServiceManagerError ex)
            {
                Tuple<ErrorHelper.EnumRestApi, ErrorHelper.StatusCodes> errorInfo = ex.GetErrorInfo();
                this.UpdateJobsPageView(selectedJob, JobApplyStatus.NotApplied, ErrorHelper.GetErrorMessage(errorInfo.Item1, errorInfo.Item2));
            }
        }

        /// <summary>
        /// The UpdateJobsPageView
        /// </summary>
        /// <param name="selectedJob">The selectedJob<see cref="Job"/></param>
        /// <param name="status">The status<see cref="JobApplyStatus"/></param>
        /// <param name="message">The message<see cref="string"/></param>
        private void UpdateJobsPageView(Job selectedJob, JobApplyStatus status, string message)
        {
            this.UpdateExpandableHeader(selectedJob, status);
            DependencyService.Get<IToastImpl>().ShowToast(message);
        }

        /// <summary>
        /// The UpdateExpandableHeader
        /// </summary>
        /// <param name="selectedJob">The selectedJob<see cref="Job"/></param>
        /// <param name="status">The status<see cref="JobApplyStatus"/></param>
        public void UpdateExpandableHeader(Job selectedJob, JobApplyStatus status)
        {
            int index = this.JobsData.IndexOf(this.JobsData.First(p => p.job.Id == selectedJob.Id));
            JobGroup selectedJobGroup = new JobGroup { job = selectedJob };
            this.JobsData[index] = selectedJobGroup;

            selectedJob.ApplyStatus = ConvertValue<int>(status);
            selectedJobGroup.Add(new JobItem
            {

                jobDescription = selectedJob.JobDescription,
                jobLink = selectedJob.JobLink,
                jobDescriptionTextColor = JobDescriptionTextColor,
                jobDescriptionFontSize = JobDescriptionFontSize,
                applyStatus = selectedJob.ApplyStatus,
                jobData = selectedJob,

            });
            this.JobsData[index] = selectedJobGroup;
        }

        /// <summary>
        /// The OnJobResult
        /// </summary>
        /// <param name="sender">The sender<see cref="object"/></param>
        /// <param name="viewEventArgs">The viewEventArgs<see cref="ViewEventArgs{Job}"/></param>
        public void OnJobResult(object sender, ViewEventArgs<Job> viewEventArgs)
        {
            Xamarin.Forms.Device.BeginInvokeOnMainThread(() =>
            {
                if (viewEventArgs.Status == Status.Success)
                {
                    if (viewEventArgs.Result != null && viewEventArgs.Result.Count > 0)
                    {
                        foreach (Job jobObj in viewEventArgs.Result)
                        {
                            //insert opeartion
                            if (this.JobsData.Any(p => p.job.Id == jobObj.Id) == false)
                            {
                                this.JobsData.Add(new JobGroup { job = jobObj });
                            }
                            else
                            //update operation
                            {

                                JobGroup dbJob = this.JobsData.FirstOrDefault(p => p.job.Id == jobObj.Id);
                                if (!dbJob.job.Compare(jobObj))
                                {
                                    int index = this.JobsData.IndexOf(this.JobsData.First(p => p.job.Id == jobObj.Id));
                                    jobObj._id = dbJob.job._id;
                                    this.JobsData[index] = (new JobGroup { job = jobObj });
                                }
                            }
                        }
                        //delete operation
                        foreach (JobGroup jobObj in this.JobsData.ToList())
                        {
                            if (viewEventArgs.Result.Any(p => p.Id == jobObj.job.Id) == false)
                            {
                                this.JobsData.Remove(this.JobsData.First(p => p.job.Id == jobObj.job.Id));
                            }
                        }
                        this.ErrorMessageVisible = false;
                        this.UpdateJobAvailableStatus();
                    }
                    else
                    {
                        this.ErrorMessageVisible = true;
                        this.ErrorMessage = AppResource.JobsNotFound;
                    }
                }
                else
                {
                    this.ErrorMessageVisible = true;
                    this.ErrorMessage = viewEventArgs.ErrorText;
                }

                this.IsLoading = false;
            });
        }

        /// <summary>
        /// The UpdateJobAvailableStatus
        /// </summary>
        private void UpdateJobAvailableStatus()
        {
            if (null != IsJobAvailableUpdate)
            {
                ViewEventArgs<string> viewerEventArgs = new ViewEventArgs<string>
                {
                    Status = Status.Success
                };

                IsJobAvailableUpdate?.Invoke(this, viewerEventArgs);
            }
        }

        /// <summary>
        /// The ShowActiveBarIndicator
        /// </summary>
        public void ShowActiveBarIndicator()
        {
            this.IsLoading = true;
            this.ErrorMessageVisible = false; // Need to hide error message text if loading bar is visible. 
        }

        /// <summary>
        /// The JobsHeaderAction
        /// </summary>
        /// <param name="job">The job<see cref="object"/></param>
        internal void JobsHeaderAction(object job)
        {
        }

        /// <summary>
        /// Gets the JobDescriptionTextColor
        /// </summary>
        public Color JobDescriptionTextColor => StringConstants.IsPhone ? Color.Black : JobCompanyColor;

        /// <summary>
        /// Gets the JobDescriptionFontSize
        /// </summary>
        public double JobDescriptionFontSize => Device.GetNamedSize(StringConstants.IsPhone ? NamedSize.Small : NamedSize.Micro, typeof(Label));

        /// <summary>
        /// The OnViewDisappear
        /// </summary>
        public void OnViewDisappear()
        {
            this.JobsData.Clear();
            this.iClientConfigurationManager.UnregisterJobResponseListener(this.OnJobResult);
        }
    }
}
