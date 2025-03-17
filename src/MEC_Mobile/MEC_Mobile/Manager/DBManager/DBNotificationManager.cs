// ***********************************************************************
// <copyright file="DBNotificationManager.cs" 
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
    /// Defines the <see cref="DBNotificationManager" />
    /// </summary>
    public class DBNotificationManager : IDBNotificationManager
    {
        /// <summary>
        /// Defines the LazyInstance
        /// </summary>
        private static readonly Lazy<DBNotificationManager> LazyInstance =
            new Lazy<DBNotificationManager>(() => new DBNotificationManager());

        /// <summary>
        /// Gets or sets the dbAccessLayer
        /// </summary>
        public DBAccessLayer dbAccessLayer { get; set; }

        /// <summary>
        /// Prevents a default instance of the <see cref="DBNotificationManager"/> class from being created.
        /// </summary>
        private DBNotificationManager()
        {
            this.dbAccessLayer = DBAccessLayer.Instance;
        }

        /// <summary>
        /// Gets the Instance
        /// </summary>
        public static DBNotificationManager Instance => LazyInstance.Value;

        /// <summary>
        /// The ClearNotificationSyncState
        /// </summary>
        /// <param name="syncedNotificationIds">The syncedNotificationIds<see cref="List{int}"/></param>
        public void ClearNotificationSyncState(List<int> syncedNotificationIds)
        {
            this.dbAccessLayer.ClearNotificationSyncState(syncedNotificationIds);
        }

        /// <summary>
        /// The GetAllUnsyncedNotifications
        /// </summary>
        /// <returns>The <see cref="List{NotificationStatusUpdate}"/></returns>
        public List<NotificationStatusUpdate> GetAllUnsyncedNotifications()
        {
            return this.dbAccessLayer.GetAllUnsyncedNotifications();
        }

        /// <summary>
        /// The GetNotifications
        /// </summary>
        /// <param name="createdBefore">The createdBefore<see cref="DateTime"/></param>
        /// <param name="adminOnlyNotifications">The adminOnlyNotifications<see cref="bool"/></param>
        /// <param name="retrieveAnnouncementsOnly">The retrieveAnnouncementsOnly<see cref="bool"/></param>
        /// <param name="limit">The limit<see cref="int"/></param>
        /// <returns>The <see cref="List{Notification}"/></returns>
        public List<Notification> GetNotifications(DateTime createdBefore, bool adminOnlyNotifications, bool retrieveAnnouncementsOnly, int limit)
        {
            return this.dbAccessLayer.GetNotifications(createdBefore, adminOnlyNotifications, retrieveAnnouncementsOnly, limit);
        }

        /// <summary>
        /// The SetNotificationSyncFlag
        /// </summary>
        /// <param name="id">The id<see cref="int"/></param>
        /// <param name="state">The state<see cref="int"/></param>
        public void SetNotificationSyncFlag(int id, int state)
        {
            this.dbAccessLayer.SetNotificationSyncFlag(id, state);
        }

        /// <summary>
        /// The UpdateNotificationStatus
        /// </summary>
        /// <param name="notifications">The notifications<see cref="List{NotificationStatusUpdate}"/></param>
        /// <param name="syncState">The syncState<see cref="SyncState"/></param>
        public void UpdateNotificationStatus(List<NotificationStatusUpdate> notifications, SyncState syncState)
        {
            this.dbAccessLayer.UpdateNotificationStatus(notifications, syncState);
        }

        /// <summary>
        /// The SetNotifications
        /// </summary>
        /// <param name="notificationInsertList">The notificationInsertList<see cref="List{Notification}"/></param>
        /// <param name="notificationUpdateList">The notificationUpdateList<see cref="List{Notification}"/></param>
        public void SetNotifications(List<Notification> notificationInsertList, List<Notification> notificationUpdateList)
        {
            this.dbAccessLayer.InsertUpdateNotifications(notificationInsertList, notificationUpdateList);
        }

        /// <summary>
        /// The DeleteNotifications
        /// </summary>
        /// <param name="notificationDeleteList">The notificationDeleteList<see cref="List{Notification}"/></param>
        public void DeleteNotifications(List<Notification> notificationDeleteList)
        {
            this.dbAccessLayer.DeleteNotifications(notificationDeleteList);
        }

        /// <summary>
        /// The GetUnreadNotificationStatus
        /// </summary>
        /// <param name="adminOnlyNotifications">The adminOnlyNotifications<see cref="bool"/></param>
        /// <param name="retrieveAnnouncementsOnly">The retrieveAnnouncementsOnly<see cref="bool"/></param>
        /// <returns>The <see cref="bool"/></returns>
        public bool GetUnreadNotificationStatus(bool adminOnlyNotifications, bool retrieveAnnouncementsOnly)
        {
            return this.dbAccessLayer.GetUnreadNotificationStatus(adminOnlyNotifications, retrieveAnnouncementsOnly);
        }
    }
}
