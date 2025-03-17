// ***********************************************************************
// <copyright file="IClientNotificationManager.cs" 
//    company="Microsoft Corporation">
//    (c) © 2013 Microsoft Corporation. All rights reserved.
// </copyright>
// <summary></summary>
// ***********************************************************************;

namespace MEC_Mobile.Manager.ClientManager
{
    using System;
    using System.Collections.Generic;
    using System.Threading.Tasks;
    using MEC_Mobile.Model;
    using static MEC_Mobile.Helpers.EnumHelper;

    /// <summary>
    /// Defines the <see cref="IClientNotificationManager" />
    /// </summary>
    public interface IClientNotificationManager
    {
        /// <summary>
        /// This listener listens for updates and notifies the ViewModel with any changes from the mobile backend
        /// </summary>
        event ClientConstants.NotificationDataListener NotificationListener;

        /// <summary>
        /// This listener listens for updates and notifies the ViewModel with any changes from the mobile backend
        /// </summary>
        event ClientConstants.AnnouncementDataListener AnnouncementListener;

        /// <summary>
        /// This listener listens for updates and notifies the ViewModel with any changes from the mobile backend
        /// </summary>
        event ClientConstants.NotificationStatusListener NotificationStatusListener;

        /// <summary>
        /// This listener listens for updates and notifies the ViewModel with any changes from the mobile backend
        /// </summary>
        event ClientConstants.AnnouncementStatusListener AnnouncementStatusListener;

        /// <summary>
        /// The UpdateNotificationStatus
        /// </summary>
        /// <param name="notificationIds">The notificationIds<see cref="List{Notification}"/></param>
        void UpdateNotificationStatus(List<Notification> notificationIds);

        /// <summary>
        /// The GetNotifications
        /// </summary>
        /// <param name="createdBefore">The createdBefore<see cref="DateTime"/></param>
        void GetNotifications(DateTime createdBefore);

        /// <summary>
        /// The GetAnnouncements
        /// </summary>
        /// <param name="createdBefore">The createdBefore<see cref="DateTime"/></param>
        void GetAnnouncements(DateTime createdBefore);

        /// <summary>
        /// The SyncOfflineNotifications
        /// </summary>
        /// <returns>The <see cref="Task{Status}"/></returns>
        Task<Status> SyncOfflineNotifications();

        /// <summary>
        /// The SetLoginObjectType
        /// </summary>
        /// <param name="loginObject">The loginObject<see cref="IClientLoginManager"/></param>
        void SetLoginObjectType(IClientLoginManager loginObject);

        /// <summary>
        /// The GetUnreadNotificationsStatus
        /// </summary>
        void GetUnreadNotificationsStatus();

        /// <summary>
        /// The GetUnreadAnnouncementsStatus
        /// </summary>
        void GetUnreadAnnouncementsStatus();

        /// <summary>
        /// The GetNewNotifications
        /// </summary>
        void GetNewNotifications();

        /// <summary>
        /// The GetNewAnnouncements
        /// </summary>
        void GetNewAnnouncements();
    }
}
