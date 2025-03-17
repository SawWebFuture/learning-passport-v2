// ***********************************************************************
// <copyright file="JobsView.xaml.cs" 
//    company="Microsoft Corporation">
//    (c) © 2013 Microsoft Corporation. All rights reserved.
// </copyright>
// <summary></summary>
// ***********************************************************************;

namespace MEC_Mobile.View
{
    using System;
    using MEC_Mobile.Helpers;
    using MEC_Mobile.LocResources;
    using MEC_Mobile.Manager;
    using MEC_Mobile.Model;
    using MEC_Mobile.ViewModel;
    using Plugin.Connectivity;
    using Xamarin.Forms;
    using static MEC_Mobile.Helpers.ConversionHelper;
    using static MEC_Mobile.Helpers.EnumHelper;

    /// <summary>
    /// Defines the <see cref="JobsView" />
    /// </summary>
    public partial class JobsView : BaseContentView
    {
        /// <summary>
        /// Gets or sets the jobGroup
        /// </summary>
        internal JobGroup jobGroup { get; set; }

        /// <summary>
        /// Gets or sets the jobsViewModel
        /// </summary>
        internal JobsViewModel jobsViewModel { get; set; }

        /// <summary>
        /// Defines the jobNameAndID
        /// </summary>
        internal string jobNameAndID;

        /// <summary>
        /// Initializes a new instance of the <see cref="JobsView"/> class.
        /// </summary>
        public JobsView()
        {
            this.InitializeComponent();
            this.jobsViewModel = new JobsViewModel();
            this.BindingContext = this.jobsViewModel;
            this.jobsListView.ItemTapped += (sender, e) =>
            {
                this.jobsListView.SelectedItem = null;
            };
            this.jobsViewModel.IsJobAvailableUpdate += this.UpdateJobAvailableStatus;
        }

        /// <summary>
        /// The JobsHeader_Clicked
        /// </summary>
        /// <param name="sender">The sender<see cref="object"/></param>
        /// <param name="e">The e<see cref="EventArgs"/></param>
        public void JobsHeader_Clicked(object sender, EventArgs e)
        {
            JobGroup selectedJob = (JobGroup)((TappedEventArgs)e).Parameter;
            this.jobNameAndID = "Name- " + selectedJob.job.JobName + "," + "ID- " + selectedJob.job.Id;


            //This refreshes the layout and redraws the list, essentially scrolling up the list.
            //jobsListView.ItemsSource = null;

            /*
             * Collaps the previously expanded list item
             */
            if (this.jobGroup != null && this.jobGroup != selectedJob)
                this.expandList(this.jobGroup);

            /*
             * Expands and collaps the list item
             */
            this.jobGroup = selectedJob;
            this.expandList(this.jobGroup);
            this.jobsListView.ItemsSource = this.jobsViewModel.JobsData;
        }

        /// <summary>
        /// The expandList
        /// </summary>
        /// <param name="selectedJob">The selectedJob<see cref="JobGroup"/></param>
        private void expandList(JobGroup selectedJob)
        {
            if (selectedJob != null)
            {
                int jobIndex = this.jobsViewModel.JobsData.IndexOf(selectedJob);
                if (selectedJob.Count > 0)
                {
                    selectedJob.RemoveAt(0);
                    this.jobGroup = null;
                }
                else
                    selectedJob.Add(new JobItem
                    {

                        jobDescription = selectedJob.job.JobDescription,
                        jobLink = selectedJob.job.JobLink,
                        jobDescriptionTextColor = this.jobsViewModel.JobDescriptionTextColor,
                        jobDescriptionFontSize = this.jobsViewModel.JobDescriptionFontSize,
                        applyStatus = selectedJob.job.ApplyStatus,
                        jobData = selectedJob.job,

                    });

                this.jobsViewModel.JobsData[jobIndex] = selectedJob;
            }
        }

        /// <summary>
        /// The Apply_Clicked
        /// </summary>
        /// <param name="sender">The sender<see cref="object"/></param>
        /// <param name="e">The e<see cref="EventArgs"/></param>
        private void Apply_Clicked(object sender, EventArgs e)
        {
            Button applyBtn = (Button)sender;
            Job selectedJob = (Job)applyBtn.CommandParameter;
            if (selectedJob.ApplyStatus == ConvertValue<int>(JobApplyStatus.NotApplied))
            {
                if (!CrossConnectivity.Current.IsConnected)
                {
                    DependencyService.Get<IToastImpl>().ShowToast(ErrorHelper.GetErrorMessage(ErrorHelper.EnumRestApi.None, ErrorHelper.StatusCodes.No_Internet_Connectivity));
                    return;
                }
                this.jobsViewModel.UpdateViewAndApplyJob(selectedJob);
            }
            else
            {
                DependencyService.Get<IToastImpl>().ShowToast(AppResource.JobAlreadyApplied);
            }
        }

        /// <summary>
        /// The KnowMore_Clicked
        /// </summary>
        /// <param name="sender">The sender<see cref="object"/></param>
        /// <param name="e">The e<see cref="EventArgs"/></param>
        private void KnowMore_Clicked(object sender, EventArgs e)
        {
            Button knowMoreBtn = (Button)sender;
            Device.OpenUri(new Uri(knowMoreBtn.CommandParameter.ToString()));
        }

        /// <summary>
        /// The GetAllJobs
        /// </summary>
        public void GetAllJobs()
        {
            if (this.callTime == null || this.DiffTime > 30)
            {
                this.jobsViewModel.GetAllJobs();
            }
        }

        /// <summary>
        /// The UpdateJobAvailableStatus
        /// </summary>
        /// <param name="sender">The sender<see cref="object"/></param>
        /// <param name="viewEventArgs">The viewEventArgs<see cref="ViewEventArgs{string}"/></param>
        private void UpdateJobAvailableStatus(object sender, ViewEventArgs<string> viewEventArgs)
        {
            if (viewEventArgs.Status == Status.Success)
            {
                this.callTime = DateTime.Now;
                this.jobsViewModel.IsJobAvailableUpdate -= this.UpdateJobAvailableStatus;
            }
        }

        /// <summary>
        /// The OnAppearing
        /// </summary>
        protected override void OnAppearing()
        {
            base.OnAppearing();
            if (this.callTime != null || this.DiffTime > 30)
            {
                this.GetAllJobs();
            }
        }

        /// <summary>
        /// The OnDisappearing
        /// </summary>
        protected override void OnDisappearing()
        {
            base.OnDisappearing();
        }

        /// <summary>
        /// The OnParentSet
        /// </summary>
        protected override void OnParentSet()
        {
            base.OnParentSet();

            if (this.Parent == null)
            {
                this.jobsViewModel.IsJobAvailableUpdate -= this.UpdateJobAvailableStatus;
            }
        }
    }
}
