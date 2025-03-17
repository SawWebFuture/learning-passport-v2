// ***********************************************************************
// <copyright file="NoticeBoardViewModel.cs" 
//    company="Microsoft Corporation">
//    (c) © 2013 Microsoft Corporation. All rights reserved.
// </copyright>
// <summary></summary>
// ***********************************************************************;

namespace MEC_Mobile.ViewModel
{
    using System;
    using System.Collections.Generic;
    using System.Collections.ObjectModel;
    using System.Diagnostics;
    using System.Linq;
    using System.Windows.Input;
    using MEC_Mobile.Helpers;
    using MEC_Mobile.LocResources;
    using MEC_Mobile.Manager;
    using MEC_Mobile.Manager.ClientManager;
    using MEC_Mobile.Manager.ErrorManager;
    using MEC_Mobile.Model;
    using MEC_Mobile.View.ContentViews;
    using Xamarin.Forms;
    using static MEC_Mobile.Helpers.EnumHelper;

    /// <summary>
    /// Announcements view model to handle the api calls and view interaction
    /// </summary>
    internal class NoticeBoardViewModel : ActivityIndicatorBase, IBaseViewModel
    {
        /// <summary>
        /// Gets the on refresh command.
        /// </summary>
        public ICommand OnRefreshCommand { get; private set; }

        /// <summary>
        /// The is refreshing
        /// </summary>
        private bool isRefreshing;

        /// <summary>
        /// Gets or sets a value indicating whether this instance is refreshing.
        /// </summary>
        public bool IsRefreshing
        {
            get => this.isRefreshing;
            set
            {
                this.isRefreshing = value;
                this.RaisePropertyChanged("IsRefreshing");
            }
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="NoticeBoardViewModel"/> class.
        /// </summary>
        public NoticeBoardViewModel()
        {
            this.IsLoading = true;
            this.OnRefreshCommand = new Command(this.OnAnnouncementListPullToRefresh);
            this.NoticeBoardAnnouncements = new ObservableCollectionExtended<Notification>();
            this.iClientConfigurationManager = ClientAbstractionLayer.Instance().GetDefaultClient();

            MessagingCenter.Subscribe<CoursesViewModel>(this, StringConstants.CoursesFetchComplete, (sender) =>
            {
                MessagingCenter.Unsubscribe<CoursesViewModel>(this, StringConstants.CoursesFetchComplete);
                this.GetAnnouncements();
            });          
        }

        /// <summary>
        /// The OnAnnouncementListPullToRefresh
        /// </summary>
        /// <param name="obj">The obj<see cref="object"/></param>
        private void OnAnnouncementListPullToRefresh(object obj)
        {
            try
            {
                this.IsRefreshing = true;
                this.NoticeBoardAnnouncements.Clear();
                this.ErrorMessageVisible = false;
                this.GetAnnouncements();
            }
            catch (Exception ex)
            {
                this.IsRefreshing = false;
                ExceptionHandler.HandleException("Error in NoticeBoardViewModel.OnAnnouncementListPullToRefresh: ", ex);
            }
        }

        /// <summary>
        /// Gets or sets the un read notifications.
        /// </summary>
        public List<Notification> unReadAnnouncements { get; set; }

        /// <summary>
        /// Defines the noticeBoardAnnouncements
        /// </summary>
        private ObservableCollectionExtended<Notification> noticeBoardAnnouncements;

        /// <summary>
        /// Gets or sets the notice board announcements.
        /// </summary>
        public ObservableCollectionExtended<Notification> NoticeBoardAnnouncements
        {
            get => this.noticeBoardAnnouncements;
            set
            {
                this.noticeBoardAnnouncements = value;
                this.RaisePropertyChanged("NoticeBoardAnnouncements");
            }
        }

        /// <summary>
        /// Gets or sets a value indicating whether [error message visible].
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
        /// Gets or sets the error message.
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
        /// The error message
        /// </summary>
        private string errorMessage;

        /// <summary>
        /// The error message visible
        /// </summary>
        private bool errorMessageVisible;

        /// <summary>
        /// The get more announcements error
        /// </summary>
        private bool GetMoreAnnouncementsError;

        /// <summary>
        /// Gets or sets the i client configuration manager.
        /// </summary>
        private IClientConfigurationManager iClientConfigurationManager { get; set; }

        /// <summary>
        /// Gets the announcements.
        /// </summary>
        public void GetAnnouncements()
        {
            this.iClientConfigurationManager.GetAnnouncements(DateTime.UtcNow, this.OnAnnouncementResult);
        }

        /// <summary>
        /// Called when [announcement result].
        /// </summary>
        /// <param name="sender">The sender.</param>
        /// <param name="viewEventArgs">The <see cref="ViewEventArgs{Notification}"/> instance containing the event data.</param>
        public void OnAnnouncementResult(object sender, ViewEventArgs<Notification> viewEventArgs)
        {
            Xamarin.Forms.Device.BeginInvokeOnMainThread(() =>
            {
                this.IsLoading = false;
                this.IsRefreshing = false;
                if (viewEventArgs.Status == Status.Success)
                {
                    if (viewEventArgs.Result != null && viewEventArgs.Result.Count > 0)
                    {
                        //if Announcements already has DB values then do comparision with server list and check
                        if (this.NoticeBoardAnnouncements.Count != 0)
                        {
                            this.CompareAndUpdateNotificationList(viewEventArgs.Result);
                        }
                        //Announcements is blank so directly add the results from vieweventargs to the list. No need to compare.
                        else
                        {
                            this.NoticeBoardAnnouncements.AddRange(viewEventArgs.Result);
                        }

                        NotificaitonHelper.ParseNotificationDetails(this.NoticeBoardAnnouncements);
                        ObservableCollectionExtended<Notification> sortedNotifications = new ObservableCollectionExtended<Notification>(this.NoticeBoardAnnouncements.OrderByDescending(n => n.CreateDateTime));
                        this.NoticeBoardAnnouncements.Reset(sortedNotifications);
                        this.unReadAnnouncements = this.NoticeBoardAnnouncements.Where(n => n.Status == 0).ToList();
                        this.ErrorMessageVisible = false;
                    }
                    else
                    {
                        if (this.NoticeBoardAnnouncements.Count == 0)
                        {
                            this.ErrorMessageVisible = true;
                            this.ErrorMessage = AppResource.AnnouncementsNotFound;
                        }
                    }
                }
                else
                {
                    this.ErrorMessageVisible = true;
                    this.ErrorMessage = viewEventArgs.ErrorText;
                }
            });
        }

        /// <summary>
        /// Updates the state of the notifications read from unread state.
        /// </summary>
        public void UpdateAnnouncementsReadState()
        {
            this.unReadAnnouncements = this.NoticeBoardAnnouncements.Where(n => n.Status == 0).ToList();
            if (this.unReadAnnouncements != null && this.unReadAnnouncements.Count > 0)
            {
                foreach (Notification notification in this.unReadAnnouncements)
                {
                    notification.Status = 1; // Marking as Read
                    Notification unreadNotification = this.NoticeBoardAnnouncements.FirstOrDefault(n => n.NotificationId == notification.NotificationId);
                    unreadNotification.Status = 1;
                }
                this.iClientConfigurationManager.UpdateNotificationStatus(this.unReadAnnouncements);
            }
        }

        /// <summary>
        /// Updates the state of the action performed.
        /// </summary>
        /// <param name="notification">The notification.</param>
        public void UpdateActionPerformedState(Notification notification)
        {
            notification.Status = 2; // Marking as actionPerformed
            this.iClientConfigurationManager.UpdateNotificationStatus(new List<Notification>() { notification });
        }

        /// <summary>
        /// The ShowMoreAnnouncements
        /// </summary>
        public void ShowMoreAnnouncements()
        {
            if (this.NoticeBoardAnnouncements.Count > 0 && !this.GetMoreAnnouncementsError)
            {
                this.iClientConfigurationManager.UnregisterAnnouncementsListener(this.OnAnnouncementResult);
                DateTime lastNotificationDateTime = this.NoticeBoardAnnouncements.Last().CreateDateTime;
                this.iClientConfigurationManager.GetAnnouncements(lastNotificationDateTime, this.OnShowMoreResult);
            }
        }

        /// <summary>
        /// The OnShowMoreResult
        /// </summary>
        /// <param name="sender">The sender<see cref="object"/></param>
        /// <param name="viewEventArgs">The viewEventArgs<see cref="ViewEventArgs{Notification}"/></param>
        public void OnShowMoreResult(object sender, ViewEventArgs<Notification> viewEventArgs)
        {

            Xamarin.Forms.Device.BeginInvokeOnMainThread(() =>
            {
                this.IsLoading = false;
                if (viewEventArgs.Status == Status.Success)
                {
                    this.ErrorMessageVisible = false;
                    if (viewEventArgs.Result != null && viewEventArgs.Result.Count > 0)
                    {
                        this.CompareAndUpdateNotificationList(viewEventArgs.Result);
                        NotificaitonHelper.ParseNotificationDetails(this.NoticeBoardAnnouncements);
                        ObservableCollectionExtended<Notification> sortedNotifications = new ObservableCollectionExtended<Notification>(this.NoticeBoardAnnouncements.OrderByDescending(n => n.CreateDateTime));
                        this.NoticeBoardAnnouncements.Reset(sortedNotifications);
                        this.unReadAnnouncements = this.NoticeBoardAnnouncements.Where(n => n.Status == 0).ToList();
                    }
                    else
                    {
                        this.GetMoreAnnouncementsError = true;
                        DependencyService.Get<IToastImpl>().ShowToast(AppResource.NoMoreAnnouncementsNotFound);
                    }
                }
                else
                {
                    this.GetMoreAnnouncementsError = true;
                    DependencyService.Get<IToastImpl>().ShowToast(AppResource.NoMoreAnnouncementsNotFound);
                }
            });
        }

        /// <summary>
        /// The CompareAndUpdateNotificationList
        /// </summary>
        /// <param name="ServerNotification">The ServerNotification<see cref="ObservableCollection{Notification}"/></param>
        private void CompareAndUpdateNotificationList(ObservableCollection<Notification> ServerNotification)
        {
            foreach (Notification notification in ServerNotification)
            {
                if (this.NoticeBoardAnnouncements.Any(n => (n.NotificationId == notification.NotificationId)) == false)
                {
                    this.NoticeBoardAnnouncements.Add(notification);
                }
                else
                {
                    Notification localNotification = this.NoticeBoardAnnouncements.Where(n => n.NotificationId == notification.NotificationId).ToList().FirstOrDefault();
                    this.NoticeBoardAnnouncements.Remove(localNotification);
                    this.NoticeBoardAnnouncements.Add(notification);
                }
            }
        }

        /// <summary>
        /// Called when [view disappear].
        /// </summary>
        public void OnViewDisappear()
        {
            this.iClientConfigurationManager.UnregisterAnnouncementsListener(this.OnAnnouncementResult);
            this.iClientConfigurationManager.UnregisterAnnouncementsListener(this.OnShowMoreResult);
        }
    }
}
