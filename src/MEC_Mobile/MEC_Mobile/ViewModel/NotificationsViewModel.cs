// ***********************************************************************
// <copyright file="NotificationsViewModel.cs" 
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
    using System.Linq;
    using System.Threading.Tasks;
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
    /// Notification view model to handle the api calls and view interaction
    /// </summary>
    internal class NotificationsViewModel : ActivityIndicatorBase, IBaseViewModel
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
        /// Initializes a new instance of the <see cref="NotificationsViewModel"/> class.
        /// </summary>
        public NotificationsViewModel()
        {
            this.IsLoading = true;
            this.OnRefreshCommand = new Command(this.OnNotificationListPullToRefresh);
            this.Notifications = new ObservableCollectionExtended<Notification>();
            this.UnReadNotifications = new List<Notification>();
            this.IClientConfigurationManager = ClientAbstractionLayer.Instance().GetDefaultClient();
            Task.Run(async () => await this.Getnotifications());
        }

        /// <summary>
        /// The OnNotificationListPullToRefresh
        /// </summary>
        /// <param name="obj">The obj<see cref="object"/></param>
        private async void OnNotificationListPullToRefresh(object obj)
        {
            try
            {
                this.IsRefreshing = true;
                this.Notifications.Clear();
                this.GetMoreNotificationsError = false;
                await this.Getnotifications();
            }
            catch (Exception ex)
            {
                this.IsRefreshing = false;
                ExceptionHandler.HandleException("Error in NotificationsViewModel.OnNotificationListPullToRefresh: ", ex);
            }
        }

        /// <summary>
        /// The Getnotifications
        /// </summary>
        /// <returns>The <see cref="Task"/></returns>
        private async Task Getnotifications()
        {
            this.IClientConfigurationManager.UnregisterNotificationsListener(this.OnShowMoreResult);
            this.IClientConfigurationManager.GetNotifications(DateTime.UtcNow, this.OnNotificationsResult);
        }

        /// <summary>
        /// Gets or sets the un read notifications.
        /// </summary>
        public List<Notification> UnReadNotifications { get; set; }

        /// <summary>
        /// Defines the notifications
        /// </summary>
        private ObservableCollectionExtended<Notification> notifications;

        /// <summary>
        /// Gets or sets the Notifications
        /// </summary>
        public ObservableCollectionExtended<Notification> Notifications
        {
            get => this.notifications;

            set
            {
                this.notifications = value;
                this.RaisePropertyChanged("Notifications");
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
        /// Gets or sets the i client configuration manager.
        /// </summary>
        private IClientConfigurationManager IClientConfigurationManager { get; set; }

        /// <summary>
        /// The error message visible
        /// </summary>
        private bool errorMessageVisible;

        /// <summary>
        /// The error message
        /// </summary>
        private string errorMessage;

        /// <summary>
        /// The get more notifications error
        /// </summary>
        private bool GetMoreNotificationsError;

        /// <summary>
        /// Called when [announcement result].
        /// </summary>
        /// <param name="sender">The sender.</param>
        /// <param name="viewEventArgs">The <see cref="ViewEventArgs{Notification}"/> instance containing the event data.</param>
        public void OnNotificationsResult(object sender, ViewEventArgs<Notification> viewEventArgs)
        {
            Xamarin.Forms.Device.BeginInvokeOnMainThread(() =>
            {
                this.IsLoading = false;
                this.IsRefreshing = false;
                if (viewEventArgs.Status == Status.Success)
                {
                    if (viewEventArgs.Result != null && viewEventArgs.Result.Count > 0)
                    {

                        //if Notifications already has DB values then do comparision with server list and check
                        if (this.Notifications.Count != 0)
                        {
                            this.CompareAndUpdateNotificationList(viewEventArgs.Result);
                        }
                        //Notifications is blank so directly add the results from vieweventargs to the list. No need to compare.
                        else
                        {
                            this.Notifications.AddRange(viewEventArgs.Result);
                        }

                        NotificaitonHelper.ParseNotificationDetails(this.Notifications);
                        ObservableCollectionExtended<Notification> sortedNotifications = new ObservableCollectionExtended<Notification>(this.Notifications.OrderByDescending(n => n.CreateDateTime));
                        this.Notifications.Reset(sortedNotifications);
                        this.UnReadNotifications = this.Notifications.Where(n => n.Status == 0).ToList();
                        this.ErrorMessageVisible = false;
                    }
                    else
                    {
                        if (this.Notifications.Count == 0)
                        {
                            this.ErrorMessageVisible = true;
                            this.ErrorMessage = AppResource.NotificationsNotFound;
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
        public void UpdateNotificationsReadState()
        {
            this.UnReadNotifications = this.Notifications.Where(n => n.Status == 0).ToList();
            if (this.UnReadNotifications != null && this.UnReadNotifications.Count > 0)
            {
                foreach (Notification notification in this.UnReadNotifications)
                {
                    notification.Status = 1; // Marking as Read

                    Notification unreadNotification = this.Notifications.FirstOrDefault(n => n.NotificationId == notification.NotificationId);
                    unreadNotification.Status = 1;
                }
                this.IClientConfigurationManager.UpdateNotificationStatus(this.UnReadNotifications);
            }
        }

        /// <summary>
        /// Updates the state of the action performed.
        /// </summary>
        /// <param name="notification">The notification.</param>
        public void UpdateActionPerformedState(Notification notification)
        {
            notification.Status = 2; // Marking as actionPerformed
            this.IClientConfigurationManager.UpdateNotificationStatus(new List<Notification>() { notification });
        }

        /// <summary>
        /// The ShowMoreNotifications
        /// </summary>
        public void ShowMoreNotifications()
        {
            if (this.Notifications.Count > 0 && !this.GetMoreNotificationsError)
            {
                this.IClientConfigurationManager.UnregisterNotificationsListener(this.OnNotificationsResult);
                DateTime lastNotificationDateTime = this.Notifications.Last().CreateDateTime;
                this.IClientConfigurationManager.GetNotifications(lastNotificationDateTime, this.OnShowMoreResult);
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
                        NotificaitonHelper.ParseNotificationDetails(this.Notifications);
                        ObservableCollectionExtended<Notification> sortedNotifications = new ObservableCollectionExtended<Notification>(this.Notifications.OrderByDescending(n => n.CreateDateTime));
                        this.Notifications.Reset(sortedNotifications);
                        this.UnReadNotifications = this.Notifications.Where(n => n.Status == 0).ToList();
                    }
                    else
                    {
                        this.GetMoreNotificationsError = true;
                        DependencyService.Get<IToastImpl>().ShowToast(AppResource.NoMoreNotificationsNotFound);
                    }
                }
                else
                {
                    this.GetMoreNotificationsError = true;
                    DependencyService.Get<IToastImpl>().ShowToast(AppResource.NoMoreNotificationsNotFound);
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
                if (this.Notifications.Any(n => (n.NotificationId == notification.NotificationId)) == false)
                {
                    this.Notifications.Add(notification);
                }
                else
                {
                    Notification localNotification = this.Notifications.Where(n => n.NotificationId == notification.NotificationId).ToList().FirstOrDefault();
                    this.Notifications.Remove(localNotification);
                    this.Notifications.Add(notification);
                }
            }
        }

        /// <summary>
        /// Called when [view disappear].
        /// </summary>
        public void OnViewDisappear()
        {
            this.IClientConfigurationManager.UnregisterNotificationsListener(this.OnNotificationsResult);
            this.IClientConfigurationManager.UnregisterNotificationsListener(this.OnShowMoreResult);
        }
    }
}
