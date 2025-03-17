//-------------------------------------------------------------------------------------
// <copyright file="INotification.cs" company="Microsoft Corporation">
// Copyright (c) Microsoft Corporation. All rights reserved.
// </copyright>
//-------------------------------------------------------------------------------------

namespace Microsoft.Learning.Mlx.DAL.Contracts
{
    using System;
    using System.Collections.Generic;
    using Microsoft.Learning.Mlx.DataAccess.Entities;
    using Microsoft.Learning.Mlx.Models;

    /// <summary>
    /// Contract for notification related functionality. To be called from Notification Layer and API layer
    /// </summary>
    public interface INotification
    {
        /// <summary>
        /// Get the Notification data for a given notification id.
        /// </summary>
        /// <param name="notificationId">Notification Id</param>
        /// <returns>Returns Notification</returns>
        Notification GetNotification(int notificationId);

        /// <summary>
        /// Get the Notification data for a given notification specific details JSON data.
        /// </summary>
        /// <param name="notificationDetailsJSON">Notification Details JSON to fetch a particular instance of notification</param>
        /// <returns>Returns Notification</returns>
        Notification GetNotification(string notificationDetailsJSON);

        /// <summary>
        /// Create the new Notification.
        /// </summary>
        /// <param name="notificationData">Notification data required for creation. Notification Id will be created</param>
        /// <param name="action">Notification action identifier required for creation.</param>
        /// <param name="entity">Notification entity identifier required for creation.</param>
        /// <param name="type">Notification type identifier required for creation.</param>
        /// <returns>Returns the new Notification id. May raise exception in case the notification data is malformed</returns>
        int AddNotification(Notification notificationData, NotificationDataStructures.Action action, NotificationDataStructures.Entity entity, NotificationDataStructures.NotificationType type);

        /// <summary>
        /// Update the Notification.
        /// </summary>
        /// <param name="notificationData">Notification data</param>
        /// <returns>Returns true if data is updated, else false</returns>
        bool UpdateNotification(Notification notificationData);

        /// <summary>
        /// Deletes an instance of a notification
        /// </summary>
        /// <param name="notificationId">Notifications Id</param>
        /// <returns>Returns true if data is updated, else false</returns>
        bool DeleteNotification(int notificationId);

        /// <summary>
        /// Gets all the Notifications for a given user. Note: Since we need the notification object and the status, returns a custom Notification entity
        /// </summary>
        /// <param name="userId">Current user</param>
        /// <param name="limit">Records to be fetched</param>
        /// <param name="createdBefore">Created before Date</param>
        /// <param name="returnAdminOnlyNotifications">Boolean indicating if only admin only notification are to be retrieved</param>
        /// <param name="retrieveOnlyAnnouncements">Boolean indicating if only announcements are to be retrieved</param>
        /// <returns>Returns all the notifications for a given user</returns>
        List<NotificationEntity> GetAllNotificationsForUser(int userId, int limit, DateTime createdBefore, bool returnAdminOnlyNotifications, bool retrieveOnlyAnnouncements);

        /// <summary>
        /// Gets all the Notifications for a given user which are of the passed status. Note: Since we need the notification object and the status, returns a custom Notification entity
        /// </summary>
        /// <param name="userId">User Id</param>
        /// <param name="status">Recipient Status</param>
        /// <returns>List of all notifications with given status</returns>
        List<NotificationEntity> GetAllNotificationsForUserByRecipientStatus(int userId, NotificationDataStructures.Status status);

        /// <summary>
        /// Gets the Notification Recipient object for a given notificationRecipientId. Note: Will have to fetch notification object using the notification id by the caller. 
        /// </summary>
        /// <param name="notificationRecipientId">NotificationRecipient Unique Identifier</param>
        /// <returns>List of all notifications</returns>
        NotificationRecipient GetNotificationStatus(int notificationRecipientId);

        /// <summary>
        /// Get The Notification Status for a given notification for a given user.
        /// </summary>
        /// <param name="notificationId">Notification Id</param>
        /// <param name="userId">User Id</param>
        /// <returns>Returns the status for a particular notification, user combination</returns>
        NotificationDataStructures.Status GetNotificationStatus(int notificationId, int userId);

        /// <summary>
        /// Assigns a particular notification to a given user. Default will mark the status as Unread.
        /// </summary>
        /// <param name="notificationId">Notification Unique Identifier</param>
        /// <param name="userId">User unique identifier</param>
        /// <param name="status">Notification Status. Default - Unread</param>
        /// <returns>Returns the new Notification Recipient object</returns>
        NotificationRecipient AddNotificationRecipient(int notificationId, int userId, NotificationDataStructures.Status status = NotificationDataStructures.Status.Unread);

        /// <summary>
        /// Assigns a particular notification to list of given users. Default will mark the status as Unread.
        /// </summary>
        /// <param name="notificationId">Notification Unique Identifier</param>
        /// <param name="userIds">List of User unique identifier's</param>
        /// <param name="status">Notification Status. Default - Unread</param>
        /// <returns>Returns the list of new Notification Recipient object</returns>
        List<NotificationRecipientEntity> AddNotificationRecipient(int notificationId, List<int> userIds, NotificationDataStructures.Status status = NotificationDataStructures.Status.Unread);

        /// <summary>
        /// Assigns notifications to list of given users. Default will mark the status as Unread.
        /// </summary>
        /// <param name="notificationIdList">Notification Unique Identifier List</param>
        /// <param name="userIds">List of User unique identifier's</param>
        /// <param name="status">Notification Status. Default - Unread</param>
        /// <returns>Returns the list of new Notification Recipient object</returns>
        List<NotificationRecipientEntity> AddBulkNotificationRecipient(List<int> notificationIdList, List<int> userIds, NotificationDataStructures.Status status = NotificationDataStructures.Status.Unread);

        /// <summary>
        /// Update the Notification status for a given notification, user combination.
        /// </summary>
        /// <param name="notificationId">Notification Unique Identifier</param>
        /// <param name="userId">User unique identifier</param>
        /// <param name="status">Notification Status.</param>
        /// <returns>Returns true if data is updated, else false</returns>
        bool UpdateNotificationStatus(int notificationId, int userId, NotificationDataStructures.Status status);

        /// <summary>
        /// Update the Notification status for a given notification for a given list of users.
        /// </summary>
        /// <param name="notificationId">Notification Unique Identifier</param>
        /// <param name="userIds">List of User unique identifier's</param>
        /// <param name="status">Notification Status.</param>
        /// <returns>Returns true if data is updated, else false</returns>
        List<NotificationRecipient> UpdateNotificationStatus(int notificationId, List<int> userIds, NotificationDataStructures.Status status);

        /// <summary>
        /// De-associates a notification for a user.
        /// </summary>
        /// <param name="notificationId">Notification unique identifier</param>
        /// <param name="userId">User unique identifier</param>
        /// <returns>Returns true if data is updated, else false</returns>
        bool DeleteNotificationForUser(int notificationId, int userId);

        /// <summary>
        /// Gets the previous notifications
        /// </summary>
        /// <param name="entity">Entity enumerator</param>
        /// <param name="action">Action enumerator</param>
        /// <param name="type">Notification type enumerator</param>
        /// <param name="createdBefore">Created Before timestamp</param>
        /// <returns>Returns the previous notifications for the given entity, action and type</returns>
        List<NotificationEntity> GetPreviousNotifications(NotificationDataStructures.Entity entity, NotificationDataStructures.Action action, NotificationDataStructures.NotificationType type, DateTime createdBefore);

        /// <summary>
        /// Gets total number of unread Notifications for a given user.
        /// </summary>
        /// <param name="userId">Current user</param>
        /// <param name="returnAdminOnlyNotifications">Boolean indicating if only admin only notification are to be retrieved</param>
        /// <param name="retrieveOnlyAnnouncements">Boolean indicating if only announcements are to be retrieved</param>
        /// <returns>Returns total number of unread Notifications for a given user</returns>
        int GetTotalUnreadNotificationsCount(int userId, bool returnAdminOnlyNotifications, bool retrieveOnlyAnnouncements);
    }
}
