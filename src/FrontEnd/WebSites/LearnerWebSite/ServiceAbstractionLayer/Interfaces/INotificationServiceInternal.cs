// <copyright file="INotificationServiceInternal.cs" company="Microsoft Corporation">
// Copyright (c) Microsoft Corporation. All rights reserved.
// </copyright>
// <summary></summary>
// ***********************************************************************

namespace Microsoft.Learning.Mlx.SAL.Interfaces
{
    using System.Collections.Generic;
    using System.Net.Http;
    using System.Threading.Tasks;
    using Microsoft.Learning.Mlx.DataAccess.Entities;
    using Microsoft.Learning.Mlx.Models;
    using Microsoft.Learning.Mlx.SAL.Models;

    /// <summary>
    /// Interface INotificationServiceInternal
    /// </summary>
    public interface INotificationServiceInternal
    {
        /// <summary>
        /// Gets notifications for a given user
        /// </summary>
        /// <param name="userId">User identifier for whom notification is to be retrieved</param>
        /// <param name="createdBefore">Created Before timestamp</param>
        /// <param name="adminNotificationOnly">Only admin notifications or all</param>
        /// <param name="limit">Limit of the page</param>
        /// <param name="retrieveAnnouncementOnly">Only announcements or all</param>
        /// <returns>Returns the notifications for a given user</returns>
        NotificationResponseEntity GetNotificationsForUser(int userId, string createdBefore, bool adminNotificationOnly, int limit, bool retrieveAnnouncementOnly);

        /// <summary>
        /// Updates the notification status for a given user
        /// </summary>
        /// <param name="userId">Current User identifier</param>
        /// <param name="notificationUpdate">The notification update.</param>
        /// <returns>Response message</returns>
        List<UpdateNotificationResponseEntity> UpdateNotificationStatus(int userId, UpdateNotificationEntityList notificationUpdate);

        /// <summary>
        /// Gets the group announcements.
        /// </summary>
        /// <param name="groupId">The group identifier.</param>
        /// <param name="createdBefore">The created before.</param>
        /// <returns>Notification Response Entity</returns>
        NotificationResponseEntity GetGroupAnnouncements(int groupId, string createdBefore);

        /// <summary>
        /// Creates Group announcement.
        /// </summary>
        /// <param name="groupId">The group identifier.</param>
        /// <param name="adminUser">The admin user.</param>
        /// <param name="groupAnnouncementData">The group announcement data.</param>
        void SendGroupAnnouncement(int groupId, MlxUser adminUser, GroupAnnouncementModel groupAnnouncementData);

        /// <summary>
        /// Get async job statuses by a list of tracking IDs
        /// </summary>
        /// <param name="trackingIds">List of tracking IDs of the jobs</param>
        /// <returns> List of updated job progress statuses filtered by the trackingId </returns>
        Task<List<AsyncJobProgressNotificationDto>> GetAsyncJobStatusesForTrackingIdsAsync(List<string> trackingIds);
    }
}