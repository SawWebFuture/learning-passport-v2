// ***********************************************************************
// <copyright file="DownloadsView.xaml.cs" 
//    company="Microsoft Corporation">
//    (c) © 2013 Microsoft Corporation. All rights reserved.
// </copyright>
// <summary></summary>
// ***********************************************************************;

namespace MEC_Mobile.View
{
    using System;
    using System.Collections.Generic;
    using MEC_Mobile.Helpers;
    using MEC_Mobile.ViewModel;
    using static MEC_Mobile.Helpers.UtilityHelper;

    /// <summary>
    /// Defines the <see cref="DownloadsView" />
    /// </summary>
    public partial class DownloadsView : BaseContentView
    {
        /// <summary>
        /// Defines the CourseServerId
        /// </summary>
        private int CourseServerId;

        /// <summary>
        /// Defines the CourseItemId
        /// </summary>
        private int CourseItemId;

        /// <summary>
        /// Gets or sets the downloadsVM
        /// </summary>
        private DownloadsViewModel downloadsVM { get; set; }

        /// <summary>
        /// Initializes a new instance of the <see cref="DownloadsView"/> class.
        /// </summary>
        public DownloadsView()
        {
            this.InitializeComponent();
            this.downloadsVM = new DownloadsViewModel(this.Navigation);
            this.BindingContext = this.downloadsVM;
            this.listView.ItemTapped += (sender, e) =>
            {
                this.listView.SelectedItem = null;
            };
        }
        /// <summary>
        /// The TrackPageVisit
        /// </summary>
        /// <param name="pageVisitDurationInMilliseconds">The pageVisitDurationInMilliseconds<see cref="double"/></param>
        public void TrackPageVisit(double pageVisitDurationInMilliseconds = 0)
        {
            Dictionary<string, object> properties = new Dictionary<string, object>
            {
                { StringConstants.CourseIdProperty, this.CourseServerId },
                { StringConstants.CourseItemIdProperty, this.CourseItemId },
                { StringConstants.NumOfVisit, 1 },
                { StringConstants.PageViewEventProperty, StringConstants.LessonPageViewEvent },

                { StringConstants.PageVisitTimeSpent, pageVisitDurationInMilliseconds },

                { StringConstants.PageVisitDateStamp, GetCurrentDate(StringConstants.PageAnalyticsCurrentDateFormat) }
            };
            AnalyticsTrackLogger.LogPageViewData(properties);
        }

        /// <summary>
        /// The OnParentSet
        /// </summary>
        protected override void OnParentSet()
        {
            base.OnParentSet();
            if (this.Parent == null)
            {
                this.downloadsVM.OnViewDisappear();
            }
        }


        /// <summary>
        /// The OnAppearing
        /// </summary>
        protected override void OnAppearing()
        {
            base.OnAppearing();

            try
            {
                this.downloadsVM?.GetAllDownloadedCourses();
            }
            catch (Exception ex)
            {
                Manager.ErrorManager.ExceptionHandler.HandleException("Error in DownloadsView.OnAppearing", ex);
            }

        }
    }
}
