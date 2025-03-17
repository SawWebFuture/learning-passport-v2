// ***********************************************************************
// <copyright file="TabbedView.xaml.cs" 
//    company="Microsoft Corporation">
//    (c) © 2013 Microsoft Corporation. All rights reserved.
// </copyright>
// <summary></summary>
// ***********************************************************************;

namespace MEC_Mobile.View
{
    using System.Collections.Specialized;
    using System.Diagnostics;
    using System.Runtime.InteropServices;
    using MEC_Mobile.Helpers;
    using MEC_Mobile.LocResources;
    using Xamarin.Forms;
    using static MEC_Mobile.Helpers.IconConstantsHelper;

    /// <summary>
    /// Defines the <see cref="TabbedView" />
    /// </summary>
    [ComVisible(false)]
    public partial class TabbedView : TabbedPage
    {
        /// <summary>
        /// Defines the NoticeBoardIConProperty
        /// </summary>
        public static readonly BindableProperty NoticeBoardIConProperty =
                 BindableProperty.Create(nameof(NoticeBoardICon), typeof(string), typeof(TabbedView), default(string));

        /// <summary>
        /// Gets or sets the NoticeBoardICon
        /// </summary>
        public string NoticeBoardICon { get => (string)this.GetValue(NoticeBoardIConProperty); set => this.SetValue(NoticeBoardIConProperty, value); }

        /// <summary>
        /// Gets or sets the jobsView
        /// </summary>
        private JobsView jobsView { get; set; }

        /// <summary>
        /// Gets or sets the courseView
        /// </summary>
        private CourseView courseView { get; set; }

        /// <summary>
        /// Gets or sets the noticeBoardView
        /// </summary>
        private NoticeBoardView noticeBoardView { get; set; }

        /// <summary>
        /// Initializes a new instance of the <see cref="TabbedView"/> class.
        /// </summary>
        public TabbedView()
        {
            this.InitializeComponent();
            AutomationProperties.SetHelpText(this, AccessibilityResource.BackHelpText);
            this.AutomationId = AutomationConstants.TabsPage;
            if (Device.Idiom != TargetIdiom.Phone)
            {
                this.BarTextColor = UtilityHelper.GetColorFromKey("AppHeaderTextColor");
            }
            this.Title = DeploymentConstants.AppTitle;
            this.BackgroundColor = UtilityHelper.GetColorFromKey("AppBackgroundColor");
            this.BarBackgroundColor = ColorConstants.AppHeaderColor;
            this.courseView = new CourseView { Icon = LearnIcon };
            this.Children.Add(this.courseView);
            if (StringConstants.ViewJobs)
            {
                this.jobsView = new JobsView { Icon = JobsIcon, AutomationId = AutomationConstants.JobsPage };
                this.Children.Add(this.jobsView);
            }

            this.noticeBoardView = new NoticeBoardView(this.courseView) { Icon = CoursesViewModelLocator.CoursesViewModel.AnnouncementStatusIcon };
            this.Children.Add(this.noticeBoardView);
        }

        /// <summary>
        /// The OnCurrentPageChanged
        /// </summary>
        protected override void OnCurrentPageChanged()
        {
            base.OnCurrentPageChanged();

            if (this.jobsView != null && this.CurrentPage == this.jobsView)
            {
                if (Settings.AuthData != string.Empty)
                {
                    this.jobsView.GetAllJobs();
                }

            }
            else if (this.courseView != null && this.CurrentPage == this.noticeBoardView)
            {
                this.NoticeBoardICon = IconConstantsHelper.NoticeBoardIcon;
            }
        }

        /// <summary>
        /// The OnPagesChanged
        /// </summary>
        /// <param name="e">The e<see cref="NotifyCollectionChangedEventArgs"/></param>
        protected override void OnPagesChanged(NotifyCollectionChangedEventArgs e)
        {
            Debug.WriteLine("OnPagesChanged jobs ");
        }

        /// <summary>
        /// The ChangeToAnnouncementTab
        /// </summary>
        public void ChangeToAnnouncementTab()
        {
            this.CurrentPage = this.noticeBoardView;
            if (Settings.AuthData != string.Empty)
            {
                this.noticeBoardView.GetNewAnnouncements();
            }
        }
    }
}
