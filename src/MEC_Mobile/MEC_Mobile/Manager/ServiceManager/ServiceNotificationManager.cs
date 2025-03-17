// ***********************************************************************
// <copyright file="ServiceNotificationManager.cs" 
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
    /// Service Manager for notification service calls
    /// </summary>
    public class ServiceNotificationManager : IServiceNotificationManager
    {
        /// <summary>
        /// The singleton instance for the Service Manager
        /// </summary>
        private static readonly Lazy<ServiceNotificationManager> LazyInstance =
            new Lazy<ServiceNotificationManager>(() => new ServiceNotificationManager());

        /// <summary>
        /// Instance of rest service
        /// </summary>
        private IRestService irest;

        /// <summary>
        /// Prevents a default instance of the <see cref="ServiceNotificationManager"/> class from being created.
        /// </summary>
        private ServiceNotificationManager()
        {
        }

        /// <summary>
        /// Gets the singleton instance for the Notifications Service
        /// </summary>
        public static ServiceNotificationManager Instance => LazyInstance.Value;

        /// <summary>
        /// The GetAllNotificationsForUser
        /// </summary>
        /// <param name="adminOnlyNotifications">The adminOnlyNotifications<see cref="bool"/></param>
        /// <param name="retrieveAnnouncementsOnly">The retrieveAnnouncementsOnly<see cref="bool"/></param>
        /// <returns>The <see cref="Task{List{Notification}}"/></returns>
        public async Task<List<Notification>> GetAllNotificationsForUser(bool adminOnlyNotifications, bool retrieveAnnouncementsOnly)
        {
            try
            {
                this.irest = IRestService.Instance;
                return await this.irest.GetAllNotificationsForUser(adminOnlyNotifications, retrieveAnnouncementsOnly);
            }
            catch (Exception)
            {
                throw;
            }
        }

        /// <summary>
        /// Gets page limit number of notifications for the user that were created before the given date and time
        /// </summary>
        /// <param name="createdBefore">Created before time and date</param>
        /// <param name="adminOnlyNotifications">The adminOnlyNotifications<see cref="bool"/></param>
        /// <param name="retrieveAnnouncementsOnly">The retrieveAnnouncementsOnly<see cref="bool"/></param>
        /// <returns>Returns the notifications for the user that were created before the given date and time</returns>
        public async Task<NotificationServiceResponseEntity> GetNotificationsForUser(DateTime createdBefore, bool adminOnlyNotifications, bool retrieveAnnouncementsOnly)
        {
            try
            {
                this.irest = IRestService.Instance;
                return await this.irest.GetNotificationsForUser(createdBefore, adminOnlyNotifications, retrieveAnnouncementsOnly);
            }
            catch (Exception)
            {
                throw;
            }
        }

        /// <summary>
        /// Updates the notification status for the notification list with the given status
        /// </summary>
        /// <param name="notificationStatusUpdates">The notificationStatusUpdates<see cref="List{NotificationStatusUpdate}"/></param>
        /// <returns>Returns the status of the notification update service operation</returns>
        public async Task<List<NotificationStatusUpdateResponse>> UpdateNotificationStatus(List<NotificationStatusUpdate> notificationStatusUpdates)
        {
            try
            {
                this.irest = IRestService.Instance;
                return await this.irest.UpdateNotificationStatus(notificationStatusUpdates);
            }
            catch (Exception)
            {
                throw;
            }
        }
    }
}
