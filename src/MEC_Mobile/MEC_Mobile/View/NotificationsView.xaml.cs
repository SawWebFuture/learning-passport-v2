// ***********************************************************************
// <copyright file="NotificationsView.xaml.cs" 
//    company="Microsoft Corporation">
//    (c) © 2013 Microsoft Corporation. All rights reserved.
// </copyright>
// <summary></summary>
// ***********************************************************************;

namespace MEC_Mobile.View
{
    using MEC_Mobile.Helpers;
    using MEC_Mobile.Manager;
    using MEC_Mobile.Model;
    using MEC_Mobile.ViewModel;
    using Xamarin.Forms;
    using Xamarin.Forms.Xaml;

    /// <summary>
    /// Notifications view to show the notification and to handle the UI interactions
    /// </summary>
    [XamlCompilation(XamlCompilationOptions.Compile)]
    public partial class NotificationsView : BaseContentView
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="NotificationsView"/> class.
        /// </summary>
        public NotificationsView()
        {
            this.InitializeComponent();

            this.NotificationsViewModel = new NotificationsViewModel();
            this.BindingContext = this.NotificationsViewModel;

            this.NotificationsList.ItemAppearing += (sender, e) =>
            {
                if (this.NotificationsViewModel.UnReadNotifications != null && this.NotificationsViewModel.UnReadNotifications.Count > 0)
                {
                    this.NotificationsViewModel.UpdateNotificationsReadState();
                }

                Notification notification = (Notification)e.Item;
                int SelectedItemIndex = this.NotificationsViewModel.Notifications.IndexOf(notification);
                if (this.NotificationsViewModel.Notifications.Count - 1 == SelectedItemIndex && this.NotificationsViewModel.Notifications.Count >= StringConstants.NotificationPageSize)
                {
                    this.NotificationsViewModel.ShowMoreNotifications();
                }
            };
        }

        /// <summary>
        /// Gets or sets the notifications view model.
        /// </summary>
        private NotificationsViewModel NotificationsViewModel { get; set; }

        /// <summary>
        /// Notifications the clicked.
        /// </summary>
        /// <param name="sender">The sender.</param>
        /// <param name="e">The <see cref="ItemTappedEventArgs"/> instance containing the event data.</param>
        public async void NotificationClicked(object sender, ItemTappedEventArgs e)
        {
            ((ListView)sender).SelectedItem = null;
            Notification notification = (Notification)e.Item;

            EnumHelper.Action notificationAction = (EnumHelper.Action)notification.Action;

            switch (notificationAction)
            {
                case EnumHelper.Action.CourseEnrollment:
                case EnumHelper.Action.CourseAssignment:
                    {
                        Manager.ClientManager.IClientConfigurationManager clientConfigurationManager = ClientAbstractionLayer.Instance().GetDefaultClient();
                        Course course = clientConfigurationManager.GetCourseDetails(notification.Details.CourseId);

                        if (course == null)
                        {
                            course = new Course() { Id = notification.Details.CourseId, Name = notification.Details.CourseName };
                        }

                        await this.Navigation.PushAsync(new LessonsView(course));
                        break;
                    }

                case EnumHelper.Action.ForumReply:
                case EnumHelper.Action.ForumPost:
                    {
                        if (StringConstants.IsPhone)
                        {
                            CourseItem courseItem = new CourseItem() { Id = notification.Details.LessonId, CourseId = notification.Details.CourseId };
                            await this.Navigation.PushAsync(new ForumsView(courseItem, notification.Details.ThreadId));
                        }
                        else
                        {
                            Course course = new Course() { Id = notification.Details.CourseId };
                            CourseItem courseItem = new CourseItem() { Id = notification.Details.LessonId, CourseId = notification.Details.CourseId };
                            await this.Navigation.PushAsync(new LessonsView(course, courseItem));
                        }

                        break;
                    }

                case EnumHelper.Action.CourseAnnouncement:
                case EnumHelper.Action.GroupAnnouncement:
                    {
                        await this.Navigation.PopAsync();
                        MasterDetailsView masterDetailsView = App.NavRootpage as MasterDetailsView;
                        NavigationPage navPage = masterDetailsView.Detail as NavigationPage;
                        TabbedView tabView = navPage.RootPage as TabbedView;
                        tabView.ChangeToAnnouncementTab();
                        break;
                    }

                default:
                    break;
            }

            this.NotificationsViewModel.UpdateActionPerformedState(notification);
        }

        /// <summary>
        /// Called when [disappearing].
        /// </summary>
        protected override void OnDisappearing()
        {
            base.OnDisappearing();
            this.NotificationsViewModel.OnViewDisappear();
        }
    }
}
