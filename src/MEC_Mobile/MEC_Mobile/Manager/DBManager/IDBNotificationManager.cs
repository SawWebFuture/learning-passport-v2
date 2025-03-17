// ***********************************************************************
// <copyright file="IDBNotificationManager.cs" 
//    company="Microsoft Corporation">
//    (c) © 2013 Microsoft Corporation. All rights reserved.
// </copyright>
// <summary></summary>
// ***********************************************************************;

namespace MEC_Mobile.Manager.DBManager
{
    using System;
    using System.Collections.Generic;
    using MEC_Mobile.Model;
    using static MEC_Mobile.Helpers.EnumHelper;

    /// <summary>
    /// Contract for Notification DB Operations
    /// </summary>
    public interface IDBNotificationManager
    {
        /// <summary>
        /// The SetNotifications
        /// </summary>
        /// <param name="notificationInsertList">The notificationInsertList<see cref="List{Notification}"/></param>
        /// <param name="notificationUpdateList">The notificationUpdateList<see cref="List{Notification}"/></param>
        void SetNotifications(List<Notification> notificationInsertList, List<Notification> notificationUpdateList);

        /// <summary>
        /// The DeleteNotifications
        /// </summary>
        /// <param name="notificationDeleteList">The notificationDeleteList<see cref="List{Notification}"/></param>
        void DeleteNotifications(List<Notification> notificationDeleteList);

        /// <summary>
        /// The GetNotifications
        /// </summary>
        /// <param name="createdBefore">The createdBefore<see cref="DateTime"/></param>
        /// <param name="adminOnlyNotifications">The adminOnlyNotifications<see cref="bool"/></param>
        /// <param name="retrieveAnnouncementsOnly">The retrieveAnnouncementsOnly<see cref="bool"/></param>
        /// <param name="limit">The limit<see cref="int"/></param>
        /// <returns>The <see cref="List{Notification}"/></returns>
        List<Notification> GetNotifications(DateTime createdBefore, bool adminOnlyNotifications, bool retrieveAnnouncementsOnly, int limit);

        /// <summary>
        /// The SetNotificationSyncFlag
        /// </summary>
        /// <param name="id">The id<see cref="int"/></param>
        /// <param name="state">The state<see cref="int"/></param>
        void SetNotificationSyncFlag(int id, int state);

        /// <summary>
        /// The ClearNotificationSyncState
        /// </summary>
        /// <param name="syncedNotificationIds">The syncedNotificationIds<see cref="List{int}"/></param>
        void ClearNotificationSyncState(List<int> syncedNotificationIds);

        /// <summary>
        /// The GetAllUnsyncedNotifications
        /// </summary>
        /// <returns>The <see cref="List{NotificationStatusUpdate}"/></returns>
        List<NotificationStatusUpdate> GetAllUnsyncedNotifications();

        /// <summary>
        /// The UpdateNotificationStatus
        /// </summary>
        /// <param name="notifications">The notifications<see cref="List{NotificationStatusUpdate}"/></param>
        /// <param name="syncState">The syncState<see cref="SyncState"/></param>
        void UpdateNotificationStatus(List<NotificationStatusUpdate> notifications, SyncState syncState);

        /// <summary>
        /// The GetUnreadNotificationStatus
        /// </summary>
        /// <param name="adminOnlyNotifications">The adminOnlyNotifications<see cref="bool"/></param>
        /// <param name="retrieveAnnouncementsOnly">The retrieveAnnouncementsOnly<see cref="bool"/></param>
        /// <returns>The <see cref="bool"/></returns>
        bool GetUnreadNotificationStatus(bool adminOnlyNotifications, bool retrieveAnnouncementsOnly);
    }
}
