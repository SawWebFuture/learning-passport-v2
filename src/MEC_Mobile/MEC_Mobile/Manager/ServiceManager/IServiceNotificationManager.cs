// ***********************************************************************
// <copyright file="IServiceNotificationManager.cs" 
//    company="Microsoft Corporation">
//    (c) © 2013 Microsoft Corporation. All rights reserved.
// </copyright>
// <summary></summary>
// ***********************************************************************;

namespace MEC_Mobile.Manager.ServiceManager
{
    using System;
    using System.Collections.Generic;
    using System.Threading.Tasks;
    using MEC_Mobile.Model;

    /// <summary>
    /// Defines the <see cref="IServiceNotificationManager" />
    /// </summary>
    public interface IServiceNotificationManager
    {
        /// <summary>
        /// Retrieves the notifications for the given user before the given timestamp
        /// </summary>
        /// <param name="createdBefore">Fetch notification before this time</param>
        /// <param name="adminOnlyNotifications">The adminOnlyNotifications<see cref="bool"/></param>
        /// <param name="retrieveAnnouncementsOnly">The retrieveAnnouncementsOnly<see cref="bool"/></param>
        /// <returns>Returns the notifications for the given user before the given timestamp</returns>
        Task<NotificationServiceResponseEntity> GetNotificationsForUser(DateTime createdBefore, bool adminOnlyNotifications, bool retrieveAnnouncementsOnly);

        /// <summary>
        /// Updates the notification status for a given list of notifications
        /// </summary>
        /// <param name="notificationStatusUpdates">The notificationStatusUpdates<see cref="List{NotificationStatusUpdate}"/></param>
        /// <returns>Returns true, if successful, else false</returns>
        Task<List<NotificationStatusUpdateResponse>> UpdateNotificationStatus(List<NotificationStatusUpdate> notificationStatusUpdates);

        /// <summary>
        /// Retrieves all the notifications for the given user
        /// </summary>
        /// <param name="adminOnlyNotifications">The adminOnlyNotifications<see cref="bool"/></param>
        /// <param name="retrieveAnnouncementsOnly">The retrieveAnnouncementsOnly<see cref="bool"/></param>
        /// <returns>Returns the notifications for the given user before the given timestamp</returns>
        Task<List<Notification>> GetAllNotificationsForUser(bool adminOnlyNotifications, bool retrieveAnnouncementsOnly);
    }
}
