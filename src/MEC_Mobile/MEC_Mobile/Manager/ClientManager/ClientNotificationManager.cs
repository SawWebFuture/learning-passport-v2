// ***********************************************************************
// <copyright file="ClientNotificationManager.cs" 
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
    using MEC_Mobile.LocResources;
    using MEC_Mobile.Model;
    using static MEC_Mobile.Helpers.EnumHelper;

    /// <summary>
    /// The Class for ClientNotificationManager
    /// </summary>
    public class ClientNotificationManager : IClientNotificationManager
    {
        /// <summary>
        /// The login object
        /// </summary>
        private IClientLoginManager loginObject;

        /// <summary>
        /// Prevents a default instance of the <see cref="ClientNotificationManager"/> class from being created.
        /// </summary>
        private ClientNotificationManager()
        {
        }

        /// <summary>
        /// This listener listens for updates and notifies the ViewModel with any changes from the mobile backend
        /// </summary>
        public event ClientConstants.NotificationDataListener NotificationListener;

        /// <summary>
        /// This listener listens for updates and notifies the ViewModel with any changes from the mobile backend
        /// </summary>
        public event ClientConstants.AnnouncementDataListener AnnouncementListener;

        /// <summary>
        /// This listener listens for updates and notifies the ViewModel with any changes from the mobile backend
        /// </summary>
        public event ClientConstants.NotificationStatusListener NotificationStatusListener;

        /// <summary>
        /// This listener listens for updates and notifies the ViewModel with any changes from the mobile backend
        /// </summary>
        public event ClientConstants.AnnouncementStatusListener AnnouncementStatusListener;

        /// <summary>
        /// Gets the Instance
        /// </summary>
        public static ClientNotificationManager Instance => CNotificationManager.Value;

        /// <summary>
        /// Lazy instance
        /// </summary>
        private static readonly Lazy<ClientNotificationManager> CNotificationManager =
            new Lazy<ClientNotificationManager>(() => new ClientNotificationManager());

        /// <summary>
        /// Gets the notifications.
        /// </summary>
        /// <param name="createdBefore">The created before.</param>
        public void GetNotifications(DateTime createdBefore)
        {
            //// Run on a separate thread and notify the UI thread whenever there is an update
            Task.Run(async () =>
            {
                List<Notification> localNotificationList = null;
                List<ServerNotificationEntity> serverNotificationList = null;
                List<Notification> mergedNotificationList = null;

                if (createdBefore == null)
                {
                    //// Update timestamp to current time if not specified
                    createdBefore = DateTime.UtcNow;
                }

                //// 1. Fetching local notifications from local database and notify UI about these notifications
                try
                {
                    localNotificationList = DBAbstractionLayer.Instance().GetDefaultDB().GetNotifications(createdBefore, false, false, StringConstants.NotificationPageSize);

                    if (localNotificationList != null && localNotificationList.Count > 0)
                    {
                        //// Notify UI with the local notifications
                        this.UpdateNotificationsView(localNotificationList, Status.Success, string.Empty);
                    }
                    else
                    {
                        //// Notify UI with the local notifications
                        this.UpdateNotificationsView(localNotificationList, Status.Failure, AppResource.NotificationsNotFound);
                    }
                }
                catch (ErrorManager.DBManagerError ex)
                {
                    //// Ignore exception since database errors should not be shown to user
                    Debug.WriteLine("Exception: {0}", ex.Message);
                }

                //// 2. Fetching notifications from server
                try
                {
                    NotificationServiceResponseEntity serverResponseEntity = await ServiceAbstractionLayer.Instance().GetDefaultService().GetNotificationsForUser(createdBefore, false, false);

                    if (!string.IsNullOrWhiteSpace(serverResponseEntity.Error))
                    {
                        //// There was some error in retrieving notifications from the service. Do not throw service error 
                        Debug.WriteLine("Exception: {0}", serverResponseEntity.Error);
                        if (localNotificationList != null && localNotificationList.Count == 0)
                        {
                            this.UpdateNotificationsView(mergedNotificationList, Status.Failure, AppResource.NotificationsNotFound);
                        }
                    }
                    else
                    {
                        if (serverResponseEntity.Notifications != null && serverResponseEntity.Notifications.Count > 0)
                        {
                            //// 3. Merge with local notification list iff there are some notifications obtained from the server, else no operation required
                            serverNotificationList = serverResponseEntity.Notifications;

                            //// Since we are passing the reference to the merged List, the merged list will be updated by this method
                            mergedNotificationList = this.MergeNotificationsAndPublishChangesToLocalDatabase(serverNotificationList, localNotificationList, createdBefore, false, false, StringConstants.NotificationPageSize);

                            //// 4. Notify UI with the merged notification list
                            this.UpdateNotificationsView(mergedNotificationList, Status.Success, string.Empty);
                        }
                    }
                }
                catch (ErrorManager.ServiceManagerError ex)
                {
                    if (localNotificationList.Count > 0)
                    {
                        //// Local Forum comments exist, ignoring service exception.
                        return;
                    }
                    else
                    {
                        //// No notifications were present in local database and there was an exception while calling the server. Since nothing is present on the Ui, show error message
                        Tuple<ErrorHelper.EnumRestApi, ErrorHelper.StatusCodes> errorInfo = ex.GetErrorInfo();
                        this.UpdateNotificationsView(mergedNotificationList, Status.Failure, ErrorHelper.GetErrorMessage(errorInfo.Item1, errorInfo.Item2));
                    }
                }
                catch (ErrorManager.DBManagerError ex)
                {
                    if (localNotificationList.Count > 0)
                    {
                        //// Local Notifications exist, ignoring exception in updation of database with new notifications obtained from service call.
                        return;
                    }
                    else
                    {
                        //// No local Notifications exist and there was an exception in updation of database with new notifications obtained from service call. Since nothing is present on the UI, show error message
                        this.UpdateNotificationsView(mergedNotificationList, Status.Failure, ex.getErrorText());
                    }
                }
            });
        }

        /// <summary>
        /// Gets the announcements.
        /// </summary>
        /// <param name="createdBefore">The created before.</param>
        public void GetAnnouncements(DateTime createdBefore)
        {
            //// Run on a separate thread and notify the UI thread whenever there is an update
            Task.Run(async () =>
            {
                List<Notification> localAnnouncementList = null;
                List<ServerNotificationEntity> serverAnnouncementList = null;
                List<Notification> mergedAnnouncementList = null;

                if (createdBefore == null)
                {
                    //// Update timestamp to current time if not specified
                    createdBefore = DateTime.UtcNow;
                }

                //// 1. Fetching local notifications from local database and notify UI about these notifications
                try
                {
                    localAnnouncementList = DBAbstractionLayer.Instance().GetDefaultDB().GetNotifications(createdBefore, false, true, StringConstants.NotificationPageSize);

                    if (localAnnouncementList != null && localAnnouncementList.Count > 0)
                    {
                        //// Notify UI with the local notifications
                        this.UpdateAnnouncementView(localAnnouncementList, Status.Success, string.Empty);
                    }
                    else
                    {
                        //// Notify UI with the local notifications
                        this.UpdateAnnouncementView(localAnnouncementList, Status.Failure, AppResource.AnnouncementsNotFound);
                    }
                }
                catch (ErrorManager.DBManagerError ex)
                {
                    //// Ignore exception since database errors should not be shown to user
                    Debug.WriteLine("Exception: {0}", ex.Message);
                }

                //// 2. Fetching notifications from server
                try
                {
                    NotificationServiceResponseEntity serverResponseEntity = await ServiceAbstractionLayer.Instance().GetDefaultService().GetNotificationsForUser(createdBefore, false, false);

                    if (!string.IsNullOrWhiteSpace(serverResponseEntity.Error))
                    {
                        //// There was some error in retrieving notifications from the service. Do not throw service error 
                        Debug.WriteLine("Exception: {0}", serverResponseEntity.Error);

                        if (localAnnouncementList != null && localAnnouncementList.Count == 0)
                        {
                            this.UpdateAnnouncementView(mergedAnnouncementList, Status.Failure, AppResource.AnnouncementsNotFound);
                        }
                    }
                    else
                    {
                        if (serverResponseEntity.Notifications != null && serverResponseEntity.Notifications.Count > 0)
                        {
                            //// 3. Merge with local notification list iff there are some notifications obtained from the server, else no operation required
                            serverAnnouncementList = serverResponseEntity.Notifications;

                            //// Since we are passing the reference to the merged List, the merged list will be updated by this method
                            mergedAnnouncementList = this.MergeNotificationsAndPublishChangesToLocalDatabase(serverAnnouncementList, localAnnouncementList, createdBefore, false, true, StringConstants.NotificationPageSize);

                            //// 4. Notify UI with the merged notification list
                            this.UpdateAnnouncementView(mergedAnnouncementList, Status.Success, string.Empty);
                        }
                    }
                }
                catch (ErrorManager.ServiceManagerError ex)
                {
                    if (localAnnouncementList.Count > 0)
                    {
                        //// Local Forum comments exist, ignoring service exception.
                        return;
                    }
                    else
                    {
                        //// No notifications were present in local database and there was an exception while calling the server. Since nothing is present on the Ui, show error message
                        Tuple<ErrorHelper.EnumRestApi, ErrorHelper.StatusCodes> errorInfo = ex.GetErrorInfo();
                        this.UpdateAnnouncementView(mergedAnnouncementList, Status.Failure, ErrorHelper.GetErrorMessage(errorInfo.Item1, errorInfo.Item2));
                    }
                }
                catch (ErrorManager.DBManagerError ex)
                {
                    if (localAnnouncementList.Count > 0)
                    {
                        //// Local Notifications exist, ignoring exception in updation of database with new notifications obtained from service call.
                        return;
                    }
                    else
                    {
                        //// No local Notifications exist and there was an exception in updation of database with new notifications obtained from service call. Since nothing is present on the UI, show error message
                        this.UpdateAnnouncementView(mergedAnnouncementList, Status.Failure, ex.getErrorText());
                    }
                }
            });
        }

        /// <summary>
        /// Gets the new announcements.
        /// </summary>
        public void GetNewAnnouncements()
        {
            Task.Run(async () =>
            {
                try
                {
                    //// 1. Fetch all the announcements on the service
                    List<Notification> serviceAnnouncements = await ServiceAbstractionLayer.Instance().GetDefaultService().GetAllNotificationsForUser(false, true);

                    //// 2. Update all the new/updated announcements on the service.
                    DBAbstractionLayer.Instance().GetDefaultDB().SetNotifications(null, serviceAnnouncements);

                    //// 3. Since the announcementsUnread flag might have been updated, get the status
                    bool unreadAnnouncementStatus = DBAbstractionLayer.Instance().GetDefaultDB().GetUnreadNotificationStatus(false, true);

                    //// 4. Update the UI with the latest unread status for the announcements
                    this.UpdateAnnouncementStatus(unreadAnnouncementStatus);
                }
                catch (ErrorManager.ServiceManagerError ex)
                {
                    //// Ignore exception since this is background service call and error should not be shown to user
                    Debug.WriteLine("Exception: {0}", ex.Message);
                }
                catch (ErrorManager.DBManagerError ex)
                {
                    //// Ignore exception since this is background service call and error should not be shown to user
                    Debug.WriteLine("Exception: {0}", ex.Message);
                }
                catch (Exception ex)
                {
                    //// Ignore exception since this is background service call and error should not be shown to user
                    Debug.WriteLine("Exception: {0}", ex.Message);
                }
            });
        }

        /// <summary>
        /// Gets the new notifications.
        /// </summary>
        public void GetNewNotifications()
        {
            Task.Run(async () =>
            {
                try
                {
                    //// 1. Fetch all the notifications on the service
                    List<Notification> serviceNotifications = await ServiceAbstractionLayer.Instance().GetDefaultService().GetAllNotificationsForUser(false, false);

                    //// 2. Update all the new/updated notifications on the service.
                    DBAbstractionLayer.Instance().GetDefaultDB().SetNotifications(null, serviceNotifications);

                    //// 3. Since the notifications unread flag might have been updated, get the status
                    bool unreadNotificationStatus = DBAbstractionLayer.Instance().GetDefaultDB().GetUnreadNotificationStatus(false, false);

                    //// 4. Update the UI with the latest unread status for the notifications
                    this.UpdateNotificationStatus(unreadNotificationStatus);
                }
                catch (ErrorManager.ServiceManagerError ex)
                {
                    //// Ignore exception since this is background service call and error should not be shown to user
                    Debug.WriteLine("Exception: {0}", ex.Message);
                }
                catch (ErrorManager.DBManagerError ex)
                {
                    //// Ignore exception since this is background service call and error should not be shown to user
                    Debug.WriteLine("Exception: {0}", ex.Message);
                }
                catch (Exception ex)
                {
                    //// Ignore exception since this is background service call and error should not be shown to user
                    Debug.WriteLine("Exception: {0}", ex.Message);
                }
            });
        }

        /// <summary>
        /// Gets the unread announcements status.
        /// </summary>
        public void GetUnreadAnnouncementsStatus()
        {
            Task.Run(() =>
            {
                try
                {
                    //// 1. Fetch the announcements unread status to update the UI
                    bool unreadAnnouncementStatus = DBAbstractionLayer.Instance().GetDefaultDB().GetUnreadNotificationStatus(false, true);

                    //// 2. Update the UI with the latest unread status for the announcements
                    this.UpdateAnnouncementStatus(unreadAnnouncementStatus);
                }
                catch (ErrorManager.DBManagerError ex)
                {
                    //// Ignore exception since database errors should not be shown to user
                    Debug.WriteLine("Exception: {0}", ex.Message);
                }
            });
        }

        /// <summary>
        /// Gets the unread notifications status.
        /// </summary>
        public void GetUnreadNotificationsStatus()
        {
            Task.Run(() =>
            {
                try
                {
                    //// 1. Fetch the notifications unread status to update the UI
                    bool unreadNotificationStatus = DBAbstractionLayer.Instance().GetDefaultDB().GetUnreadNotificationStatus(false, false);

                    //// 2. Update the UI with the latest unread status for the notifications
                    this.UpdateNotificationStatus(unreadNotificationStatus);
                }
                catch (ErrorManager.DBManagerError ex)
                {
                    //// Ignore exception since database errors should not be shown to user
                    Debug.WriteLine("Exception: {0}", ex.Message);
                }
            });
        }

        /// <summary>
        /// Sets the type of the login object.
        /// </summary>
        /// <param name="loginObject">The login object.</param>
        public void SetLoginObjectType(IClientLoginManager loginObject)
        {
            this.loginObject = loginObject;
        }

        /// <summary>
        /// Syncs Un synced notifications in local DB with server and marks them synced
        /// </summary>
        /// <returns></returns>
        public async Task<Status> SyncOfflineNotifications()
        {
            return await Task.Run(async () =>
            {
                Status notificationSyncStatus = Status.Failure;
                List<NotificationStatusUpdate> unsyncedNotifications;
                try
                {
                    unsyncedNotifications = DBAbstractionLayer.Instance().GetDefaultDB().GetAllUnsyncedNotifications();
                    if (unsyncedNotifications.Count == 0)
                    {
                        notificationSyncStatus = Status.Success;
                    }
                    else
                    {
                        List<NotificationStatusUpdateResponse> serviceResponse = await ServiceAbstractionLayer.Instance().GetDefaultService().UpdateNotificationStatus(unsyncedNotifications);
                        List<int> succesfulUpdateIds = new List<int>();
                        foreach (NotificationStatusUpdateResponse updateResponse in serviceResponse)
                        {
                            if (updateResponse.Status == true)
                            {
                                succesfulUpdateIds.Add(updateResponse._id);
                            }
                        }

                        DBAbstractionLayer.Instance().GetDefaultDB().ClearNotificationSyncState(succesfulUpdateIds);
                        notificationSyncStatus = Status.Success;
                    }
                }
                catch (ErrorManager.ServiceManagerError ex)
                {
                    // should be ignored
                    Debug.WriteLine("Error updating notification status on server" + ex.Message);
                }
                catch (ErrorManager.DBManagerError ex)
                {
                    // should be ignored
                    Debug.WriteLine("Error reading/updating notification status on local database" + ex.Message);
                }
                catch (Exception ex)
                {
                    Debug.WriteLine("Error syncing notifications" + ex.Message);
                    ErrorManager.ExceptionHandler.HandleException("Error syncing notifications: ", ex);
                }

                return notificationSyncStatus;
            });
        }

        /// <summary>
        /// Called should handle thrown Exceptions
        /// </summary>
        /// <param name="notifications">The notifications.</param>
        public void UpdateNotificationStatus(List<Notification> notifications)
        {
            Task.Run(async () =>
            {
                if (notifications == null || notifications.Count == 0)
                {
                    return;
                }

                List<NotificationStatusUpdate> notificationStatusUpdates = new List<NotificationStatusUpdate>();
                try
                {
                    foreach (Notification notification in notifications)
                    {
                        notificationStatusUpdates.Add(new NotificationStatusUpdate { _id = notification._id, Status = (EnumHelper.NotificationStatus)notification.Status, NotificationId = notification.NotificationId });
                    }
                    DBAbstractionLayer.Instance().GetDefaultDB().UpdateNotificationStatus(notificationStatusUpdates, EnumHelper.SyncState.NotSynced);

                    //// check if UI gets updated, otherwise call updateUI

                    List<NotificationStatusUpdateResponse> serviceResponse = await ServiceAbstractionLayer.Instance().GetDefaultService().UpdateNotificationStatus(notificationStatusUpdates);
                    List<int> succesfullUpdateIds = new List<int>();
                    foreach (NotificationStatusUpdateResponse updateResponse in serviceResponse)
                    {
                        if (updateResponse.Status == true)
                        {
                            succesfullUpdateIds.Add(updateResponse._id);
                        }
                    }

                    DBAbstractionLayer.Instance().GetDefaultDB().ClearNotificationSyncState(succesfullUpdateIds);
                }
                catch (ErrorManager.ServiceManagerError ex)
                {
                    //// should be ignored
                    Debug.WriteLine("Error updating notification status on server" + ex.Message);
                }
                catch (ErrorManager.DBManagerError ex)
                {
                    //// should be ignored
                    Debug.WriteLine("Error updating notification status on local database" + ex.Message);
                }
                catch (Exception ex)
                {
                    Debug.WriteLine("Error updating notification status" + ex.Message);
                    ErrorManager.ExceptionHandler.HandleException("Error updating notification status: ", ex);
                }
            });
        }

        /// <summary>
        /// Updates the notifications view.
        /// </summary>
        /// <param name="notificationList">The notification list.</param>
        /// <param name="CurrentStatus">The current status.</param>
        /// <param name="errorMsg">The error MSG.</param>
        private void UpdateNotificationsView(List<Notification> notificationList, Status CurrentStatus, string errorMsg)
        {
            ViewEventArgs<Notification> viewEventArgs = new ViewEventArgs<Notification>
            {
                Result = null
            };

            if (notificationList != null)
            {
                viewEventArgs.Result = new ObservableCollection<Notification>(notificationList);
            }

            viewEventArgs.Status = CurrentStatus;

            viewEventArgs.ErrorText = errorMsg;

            NotificationListener?.Invoke(this, viewEventArgs);
        }

        /// <summary>
        /// Updates the notification status.
        /// </summary>
        /// <param name="notificationStatus">if set to <c>true</c> [notification status].</param>
        private void UpdateNotificationStatus(bool notificationStatus)
        {
            ViewStatusArgs viewStatusArgs = new ViewStatusArgs
            {
                CurrentStatus = notificationStatus
            };

            NotificationStatusListener?.Invoke(this, viewStatusArgs);
        }

        /// <summary>
        /// Updates the announcements view.
        /// </summary>
        /// <param name="announcementList">The annoucement list.</param>
        /// <param name="CurrentStatus">The current status.</param>
        /// <param name="errorMsg">The error MSG.</param>
        private void UpdateAnnouncementView(List<Notification> announcementList, Status CurrentStatus, string errorMsg)
        {
            ViewEventArgs<Notification> viewEventArgs = new ViewEventArgs<Notification>
            {
                Result = null
            };

            if (announcementList != null)
            {
                viewEventArgs.Result = new ObservableCollection<Notification>(announcementList);
            }

            viewEventArgs.Status = CurrentStatus;

            viewEventArgs.ErrorText = errorMsg;

            this.AnnouncementListener?.Invoke(this, viewEventArgs);
        }

        /// <summary>
        /// Updates the announcements status.
        /// </summary>
        /// <param name="announcementStatus">if set to <c>true</c> [announcements status].</param>
        private void UpdateAnnouncementStatus(bool announcementStatus)
        {
            ViewStatusArgs viewStatusArgs = new ViewStatusArgs
            {
                CurrentStatus = announcementStatus
            };

            this.AnnouncementStatusListener?.Invoke(this, viewStatusArgs);
        }

        /// <summary>
        /// Merges the notifications and publish changes to local database.
        /// </summary>
        /// <param name="serverNotificationList">The server notification list.</param>
        /// <param name="localNotificationList">The local notification list.</param>
        /// <param name="createdBefore">The created before.</param>
        /// <param name="adminOnlyNotifications">if set to <c>true</c> [admin only notifications].</param>
        /// <param name="retrieveAnnouncementsOnly">if set to <c>true</c> [retrieve announcements only].</param>
        /// <param name="limit">The limit.</param>
        /// <returns>The List of <see cref="Notification" /></returns>
        private List<Notification> MergeNotificationsAndPublishChangesToLocalDatabase(List<ServerNotificationEntity> serverNotificationList, List<Notification> localNotificationList, DateTime createdBefore, bool adminOnlyNotifications, bool retrieveAnnouncementsOnly, int limit)
        {
            List<Notification> addedNotificationList = new List<Notification>();
            List<Notification> updatedNotificationsList = new List<Notification>();
            List<Notification> mergedNotificationsList = new List<Notification>();

            try
            {
                //// 1. Find added and updated elements. Easier implementation but O(N^2). Use this for now and below optimized code later. N = page/list size
                foreach (ServerNotificationEntity serverNotification in serverNotificationList)
                {
                    //// Iterating over each server notification element. 

                    ////1. Check if the element is present in local list else element was added
                    if (localNotificationList.Any(notification => notification.NotificationId == serverNotification.NotificationId) == false)
                    {
                        //// Element not present in local list. Must have been added or present on a different local page.
                        addedNotificationList.Add(new Notification(serverNotification));
                    }
                    else
                    {
                        //// Element exists. Check is updated or not. If yes, push to update list.
                        Notification localNotification = localNotificationList.FirstOrDefault(notification => notification.NotificationId == serverNotification.NotificationId);
                        if (!serverNotification.Equals(localNotification))
                        {
                            updatedNotificationsList.Add(localNotification);
                        }
                    }
                }

                //// Push to DB
                DBAbstractionLayer.Instance().GetDefaultDB().SetNotifications(addedNotificationList, updatedNotificationsList);

                //// Update merged list from the local database as local database is now synced with latest pulled notifications
                mergedNotificationsList = DBAbstractionLayer.Instance().GetDefaultDB().GetNotifications(createdBefore, adminOnlyNotifications, retrieveAnnouncementsOnly, limit);
            }
            catch (Exception ex)
            {
                Debug.WriteLine("Exception Inside MergeNotificationsAndPublishChangesToLocalDatabase : {0}", ex.Message);
                ErrorManager.ExceptionHandler.HandleException("MergeNotificationsAndPublishChangesToLocalDatabase: ", ex);
            }

            return mergedNotificationsList;
        }

        /// <summary>
        /// Gets the notification element from updated server element.
        /// </summary>
        /// <param name="serverNotification">The server notification.</param>
        /// <param name="notification">The notification.</param>
        /// <returns>The <see cref="Notification" /></returns>
        private Notification GetNotificationElementFromUpdatedServerElement(ServerNotificationEntity serverNotification, Notification notification)
        {
            Notification updatedNotificationElement = new Notification(serverNotification)
            {
                _id = notification._id
            };
            return updatedNotificationElement;
        }
    }
}
