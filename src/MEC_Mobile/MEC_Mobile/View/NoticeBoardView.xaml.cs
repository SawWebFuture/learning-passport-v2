// ***********************************************************************
// <copyright file="NoticeBoardView.xaml.cs" 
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
    using MEC_Mobile.Model;
    using MEC_Mobile.ViewModel;
    using Xamarin.Forms;
    using Xamarin.Forms.Xaml;

    /// <summary>
    /// NoticeBoardView to handle UI events
    /// </summary>
    [XamlCompilation(XamlCompilationOptions.Compile)]
    public partial class NoticeBoardView : BaseContentView
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="NoticeBoardView"/> class.
        /// </summary>
        /// <param name="courseView">The course view.</param>
        public NoticeBoardView(CourseView courseView)
        {
            this.InitializeComponent();
            this.CourseViewObj = courseView;
            this.NoticeBoardViewModelObj = new NoticeBoardViewModel();
            this.BindingContext = this.NoticeBoardViewModelObj;

            ToolbarItem findCoursesItem = new ToolbarItem { Icon = IconConstantsHelper.SearchIcon, Order = ToolbarItemOrder.Primary, Priority = 0 };
            AutomationProperties.SetIsInAccessibleTree(findCoursesItem, true);
            AutomationProperties.SetHelpText(findCoursesItem, AccessibilityResource.FindMoreCoursesHelpText);
            findCoursesItem.Clicked += this.FindCoursesItem_Activated;
            this.ToolbarItems.Add(findCoursesItem);

            this.NoticeBoardList.ItemAppearing += (sender, e) =>
            {
                if (this.NoticeBoardViewModelObj.unReadAnnouncements != null && this.NoticeBoardViewModelObj.unReadAnnouncements.Count > 0)
                {
                    this.NoticeBoardViewModelObj.UpdateAnnouncementsReadState();
                }

                Notification notification = (Notification)e.Item;

                if (notification != null)
                {
                    int visibleNotificationIndex = this.NoticeBoardViewModelObj.NoticeBoardAnnouncements.IndexOf(notification);
                    if (this.NoticeBoardViewModelObj.NoticeBoardAnnouncements.Count - 1 == visibleNotificationIndex && this.NoticeBoardViewModelObj.NoticeBoardAnnouncements.Count >= StringConstants.NotificationPageSize)
                    {
                        this.NoticeBoardViewModelObj.ShowMoreAnnouncements();
                    }
                }
            };
        }

        /// <summary>
        /// The selected item index
        /// </summary>
        private int SelectedItemIndex = -1;

        /// <summary>
        /// Gets or sets the notice board view model.
        /// </summary>
        private NoticeBoardViewModel NoticeBoardViewModelObj { set; get; }

        /// <summary>
        /// Gets or sets the CourseViewObj
        /// The course view
        /// </summary>
        private CourseView CourseViewObj { set; get; }

        /// <summary>
        /// Defines the RefreshData
        /// </summary>
        internal bool RefreshData;

        /// <summary>
        /// Gets the new announcements.
        /// </summary>
        public void GetNewAnnouncements()
        {
            this.NoticeBoardViewModelObj.GetAnnouncements();
        }

        /// <summary>
        /// The OnAppearing
        /// </summary>
        protected override void OnAppearing()
        {
            base.OnAppearing();
            if (this.RefreshData || (this.callTime != null && this.DiffTime > StringConstants.ServiceCallHoldDuration))
            {
                this.NoticeBoardViewModelObj.GetAnnouncements();
                this.RefreshData = false;
            }
        }

        /// <summary>
        /// Announcements the clicked.
        /// </summary>
        /// <param name="sender">The sender.</param>
        /// <param name="e">The <see cref="ItemTappedEventArgs"/> instance containing the event data.</param>
        public void AnnouncementClicked(object sender, ItemTappedEventArgs e)
        {
            ((ListView)sender).SelectedItem = null;
            Notification notification = (Notification)e.Item;
            if (this.SelectedItemIndex != -1)
            {
                this.NoticeBoardViewModelObj.NoticeBoardAnnouncements[this.SelectedItemIndex].IsHighlightSelectedItem = false;
            }
            this.SelectedItemIndex = this.NoticeBoardViewModelObj.NoticeBoardAnnouncements.IndexOf(notification);
            this.NoticeBoardViewModelObj.NoticeBoardAnnouncements[this.SelectedItemIndex].IsHighlightSelectedItem = true;
            this.NoticeBoardViewModelObj.UpdateActionPerformedState(notification);
        }

        /// <summary>
        /// Handles the Activated event of the FindCoursesItem control.
        /// </summary>
        /// <param name="sender">The source of the event.</param>
        /// <param name="e">The <see cref="EventArgs"/> instance containing the event data.</param>
        private async void FindCoursesItem_Activated(object sender, EventArgs e)
        {
            if (Device.Idiom == TargetIdiom.Phone)
            {
                await this.Navigation.PushAsync(new UnRegisteredCoursesView(this.CourseViewObj));
            }
            else
            {
                await this.Navigation.PushAsync(new UnRegisteredTabletCoursesView(this.CourseViewObj));
            }
        }

        /// <summary>
        /// The OnDisappearing
        /// </summary>
        protected override void OnDisappearing()
        {
            base.OnDisappearing();
            this.NoticeBoardViewModelObj.OnViewDisappear();
        }
    }
}
