// ***********************************************************************
// <copyright file="SqlNotification.cs" company="Microsoft Corporation">
// Copyright (c) Microsoft Corporation. All rights reserved.
// </copyright>
// <summary>Implemenation of INotification</summary>
// ***********************************************************************

namespace Microsoft.Learning.Mlx.DAL.Implementations
{
    using System;
    using System.Collections.Generic;
    using System.Data.Entity;
    using System.Linq;

    using Microsoft.Extensions.Logging;
    using Microsoft.Learning.Mlx.Commons;
    using Microsoft.Learning.Mlx.Commons.Helpers;
    using Microsoft.Learning.Mlx.DAL.Contracts;
    using Microsoft.Learning.Mlx.DAL.Helpers;
    using Microsoft.Learning.Mlx.DAL.Implementations.DatabaseImplementations;
    using Microsoft.Learning.Mlx.DataAccess.Entities;
    using Microsoft.Learning.Mlx.Diagnostics;
    using Microsoft.Learning.Mlx.Models;

    using static Microsoft.Learning.Mlx.Diagnostics.LoggingConstants;

    /// <summary>
    /// SQL Implementation of Notifications Database operations
    /// </summary>
    public class SqlNotification : SqlCommonTask, INotification
    {
        /// <summary>
        /// Logger.
        /// </summary>
        private readonly ILogger<DataAccessFactory> logger;

        /// <summary>
        /// Instance of IDataAccessFactory
        /// </summary>
        private readonly IDataAccessFactory dataAccessFactory;

        /// <summary>
        /// Initializes a new instance of the <see cref="SqlNotification"/> class.
        /// </summary>
        /// <param name="logger">Logger.</param>
        /// <param name="dataAccessFactory">Instance of IDataAccessFactory.</param>
        public SqlNotification(ILogger<DataAccessFactory> logger, IDataAccessFactory dataAccessFactory)
            : this(logger, null, dataAccessFactory)
        {
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="SqlNotification"/> class.
        /// </summary>
        /// <param name="logger">Logger.</param>
        /// <param name="context">Container object</param>
        /// <param name="dataAccessFactory">Instance of IDataAccessFactory</param>
        public SqlNotification(ILogger<DataAccessFactory> logger, MlxContainer context, IDataAccessFactory dataAccessFactory)
        {
            this.logger = logger;
            this.dataAccessFactory = dataAccessFactory;
            this.Init(context);
        }

        /// <summary>
        /// Adds a new notification 
        /// </summary>
        /// <param name="notificationData">Notification Data Object partially filled up with relevant details</param>
        /// <param name="action">The action for which notification is being generated</param>
        /// <param name="entity">The entity for which notification is being generated</param>
        /// <param name="type">The notification type of the notification being generated</param>
        /// <returns>Returns the notification </returns>
        public int AddNotification(Notification notificationData, NotificationDataStructures.Action action, NotificationDataStructures.Entity entity, NotificationDataStructures.NotificationType type)
        {
            ITaxonomy taxonomy = dataAccessFactory.GetTaxonomyInstance();

            Taxonomy actionElement = taxonomy.GetTaxonomyElement("Action", Enum.GetName(typeof(NotificationDataStructures.Action), action));
            Taxonomy entityElement = taxonomy.GetTaxonomyElement("Entity", Enum.GetName(typeof(NotificationDataStructures.Entity), entity));
            Taxonomy typeElement = taxonomy.GetTaxonomyElement("NotificationType", Enum.GetName(typeof(NotificationDataStructures.NotificationType), type));

            notificationData.Action = (byte)actionElement.TaxonomyId;
            notificationData.Entity = (byte)entityElement.TaxonomyId;
            notificationData.Type = (byte)typeElement.TaxonomyId;

            Notification addedNotification = this.DbContext.Notification.Add(notificationData);
            this.DbContext.SaveChanges();

            return addedNotification.NotificationId;
        }

        /// <summary>
        /// Adds a New Notification for a given list of recipients
        /// </summary>
        /// <param name="notificationId">Notification identifier</param>
        /// <param name="userIds">List of users</param>
        /// <param name="status">The current notification status for each of the recipients</param>
        /// <returns>Returns the notification recipient objects for each of the recipient</returns>
        public List<NotificationRecipientEntity> AddNotificationRecipient(int notificationId, List<int> userIds, NotificationDataStructures.Status status = NotificationDataStructures.Status.Unread)
        {
            List<NotificationRecipientEntity> recipientStatusList = new List<NotificationRecipientEntity>();

            ITaxonomy taxonomy = dataAccessFactory.GetTaxonomyInstance();

            Taxonomy statusElement = taxonomy.GetTaxonomyElement("Status", Enum.GetName(typeof(NotificationDataStructures.Status), status));

            foreach (int userId in userIds)
            {
                NotificationRecipientEntity recipientNotificationObject = new NotificationRecipientEntity
                {
                    NotificationId = notificationId,
                    UserId = userId,
                    Status = (byte)statusElement.TaxonomyId,
                    CreateDateTime = DateTime.UtcNow
                };

                recipientStatusList.Add(recipientNotificationObject);
            }

            string xmlObject = CommonHelper.GetXMLFromObject(recipientStatusList);
            this.DbContext.spImportNotificationRecipients(xmlObject);

            return recipientStatusList;
        }

        /// <summary>
        /// Assigns notifications to list of given users. Default will mark the status as Unread.
        /// </summary>
        /// <param name="notificationIdList">Notification Unique Identifier List</param>
        /// <param name="userIds">List of User unique identifier's</param>
        /// <param name="status">Notification Status. Default - Unread</param>
        /// <returns>Returns the list of new Notification Recipient object</returns>
        public List<NotificationRecipientEntity> AddBulkNotificationRecipient(List<int> notificationIdList, List<int> userIds, NotificationDataStructures.Status status = NotificationDataStructures.Status.Unread)
        {
            List<NotificationRecipientEntity> recipientStatusResultList = new List<NotificationRecipientEntity>();

            ITaxonomy taxonomy = dataAccessFactory.GetTaxonomyInstance();

            Taxonomy statusElement = taxonomy.GetTaxonomyElement("Status", Enum.GetName(typeof(NotificationDataStructures.Status), status));

            foreach (int notificationId in notificationIdList)
            {
                List<NotificationRecipientEntity> recipientStatusList = new List<NotificationRecipientEntity>();

                foreach (int userId in userIds)
                {
                    NotificationRecipientEntity recipientNotificationObject = new NotificationRecipientEntity
                    {
                        NotificationId = notificationId,
                        UserId = userId,
                        Status = (byte)statusElement.TaxonomyId,
                        CreateDateTime = DateTime.UtcNow
                    };

                    recipientStatusList.Add(recipientNotificationObject);
                }

                string xmlObject = CommonHelper.GetXMLFromObject(recipientStatusList);
                this.DbContext.spImportNotificationRecipients(xmlObject);
                recipientStatusResultList.AddRange(recipientStatusList);
            }

            return recipientStatusResultList;
        }

        /// <summary>
        /// Adds a New Notification for a given recipient
        /// </summary>
        /// <param name="notificationId">Notification identifier</param>
        /// <param name="userId">User identifier for whom the notification is meant</param>
        /// <param name="status">The status of the notification for the given user</param>
        /// <returns>Returns the notification recipient object for the given user</returns>
        public NotificationRecipient AddNotificationRecipient(int notificationId, int userId, NotificationDataStructures.Status status = NotificationDataStructures.Status.Unread)
        {
            ITaxonomy taxonomy = dataAccessFactory.GetTaxonomyInstance();

            Taxonomy statusElement = taxonomy.GetTaxonomyElement("Status", Enum.GetName(typeof(NotificationDataStructures.Status), status));

            NotificationRecipient recipientNotificationObject = new NotificationRecipient
            {
                NotificationId = notificationId,
                UserId = userId,
                Status = (byte)statusElement.TaxonomyId,
                CreateDateTime = DateTime.UtcNow
            };

            using (MlxContainer context = this.DbContext)
            {
                if (context.MLXUser.Where(u => u.UserID == userId).FirstOrDefault() != null)
                {
                    NotificationRecipient addedRecipient = context.NotificationRecipient.Add(recipientNotificationObject);
                    context.SaveChanges();
                    return addedRecipient;
                }
            }

            return default(NotificationRecipient);
        }

        /// <summary>
        /// Deletes a notification with the given notification identifier
        /// </summary>
        /// <param name="notificationId">Notification identifier</param>
        /// <returns>Returns true if delete is successful, else false</returns>
        public bool DeleteNotification(int notificationId)
        {
            try
            {
                Notification deleteNotification = this.DbContext.Notification.SingleOrDefault(notification => notification.NotificationId == notificationId);
                this.DbContext.Notification.Remove(deleteNotification);
                this.DbContext.SaveChanges();
                return true;
            }
            catch (Exception ex)
            {
                logger.LogError(ex, LoggerHelper.PrepareLogMessage(ex, null, ScenarioTags.NotificationDeletion));
                return false;
            }
        }

        /// <summary>
        /// Deletes the notification for a given user. Does not delete the notification, but de-associates the notification from the user
        /// </summary>
        /// <param name="notificationId">Notification identifier</param>
        /// <param name="userId">User identifier</param>
        /// <returns>Returns true if success, else false</returns>
        public bool DeleteNotificationForUser(int notificationId, int userId)
        {
            try
            {
                NotificationRecipient deleteNotificationRecipient = this.DbContext.NotificationRecipient.SingleOrDefault(notificationRecipient => notificationRecipient.NotificationId == notificationId && notificationRecipient.UserId == userId);
                this.DbContext.NotificationRecipient.Remove(deleteNotificationRecipient);
                this.DbContext.SaveChanges();
                return true;
            }
            catch (Exception ex)
            {
                logger.LogError(ex, LoggerHelper.PrepareLogMessage(ex, null, ScenarioTags.NotificationDeletion));
                return false;
            }
        }

        /// <summary>
        /// Gets all the notification for a given user
        /// </summary>
        /// <param name="userId">Current user</param>
        /// <param name="limit">Number of records to be fetched</param>
        /// <param name="createdBefore">Created Before Time</param>
        /// <param name="returnAdminOnlyNotifications">Boolean indicating if only admin only notifications are to be returned</param>
        /// <param name="retrieveOnlyAnnouncements">Boolean indicating if only admin only announcements are to be returned</param>
        /// <returns>Returns all the notification for a given user</returns>
        public List<NotificationEntity> GetAllNotificationsForUser(int userId, int limit, DateTime createdBefore, bool returnAdminOnlyNotifications = false, bool retrieveOnlyAnnouncements = false)
        {
            ITaxonomy taxonomy = dataAccessFactory.GetTaxonomyInstance();

            Taxonomy announcementEnum = taxonomy.GetTaxonomyElement(nameof(NotificationDataStructures.NotificationType), NotificationDataStructures.NotificationType.Announcement.ToString());

            List<NotificationEntity> userNotificaitons =
                   (from notificationRecipient in this.DbContext.NotificationRecipient.Where(notification => notification.UserId == userId && DateTime.Compare(notification.CreateDateTime, createdBefore) < 0).OrderByDescending(notificationRecipient => notificationRecipient.CreateDateTime)
                    join notification in this.DbContext.Notification on notificationRecipient.NotificationId equals notification.NotificationId
                    where (!returnAdminOnlyNotifications || notification.CreatedBy != -1) && (!retrieveOnlyAnnouncements || notification.Type == announcementEnum.TaxonomyId)
                    orderby notificationRecipient.CreateDateTime descending
                    select new NotificationEntity()
                    {
                        NotificationId = notification.NotificationId,
                        Action = this.DbContext.Taxonomy.Where(taxonomyEntity => taxonomyEntity.TaxonomyId == notification.Action).FirstOrDefault().EnumValue,
                        Entity = this.DbContext.Taxonomy.Where(taxonomyEntity => taxonomyEntity.TaxonomyId == notification.Entity).FirstOrDefault().EnumValue,
                        ActionLink = notification.ActionLink,
                        CreateDateTime = notification.CreateDateTime,
                        DetailsJSON = notification.DetailsJSON,
                        CreatedBy = notification.CreatedBy,
                        Message = notification.Message,
                        OrganizationId = notification.OrganizationId,
                        Status = this.DbContext.Taxonomy.Where(taxonomyEntity => taxonomyEntity.TaxonomyId == notificationRecipient.Status).FirstOrDefault().EnumValue,
                        Type = this.DbContext.Taxonomy.Where(taxonomyEntity => taxonomyEntity.TaxonomyId == notification.Type).FirstOrDefault().EnumValue,
                        UserId = notificationRecipient.UserId
                    }).Take(limit).ToList();

            userNotificaitons.ForEach(x => x.DetailsJSON = ContentDeliveryHelper.GetAbsoluteContentUrl(x.DetailsJSON));
            return userNotificaitons;
        }

        /// <summary>
        /// Gets all the notification for a given user with a particular status
        /// </summary>
        /// <param name="userId">User identifier</param>
        /// <param name="status">Current status</param>
        /// <returns>Returns the notification for a given user with a particular status</returns>
        public List<NotificationEntity> GetAllNotificationsForUserByRecipientStatus(int userId, NotificationDataStructures.Status status)
        {
            ITaxonomy taxonomy = dataAccessFactory.GetTaxonomyInstance();

            Taxonomy statusElement = taxonomy.GetTaxonomyElement("Status", Enum.GetName(typeof(NotificationDataStructures.Status), status));

            return (from notificationRecipient in this.DbContext.NotificationRecipient.Where(notification => notification.UserId == userId && notification.Status == (byte)statusElement.TaxonomyId)
                    join notification in this.DbContext.Notification on notificationRecipient.NotificationId equals notification.NotificationId
                    orderby notificationRecipient.CreateDateTime
                    select new NotificationEntity()
                    {
                        NotificationId = notification.NotificationId,
                        Action = this.DbContext.Taxonomy.Where(taxonomyElement => taxonomyElement.TaxonomyId == notification.Action).FirstOrDefault().EnumValue,
                        Entity = this.DbContext.Taxonomy.Where(taxonomyElement => taxonomyElement.TaxonomyId == notification.Entity).FirstOrDefault().EnumValue,
                        ActionLink = notification.ActionLink,
                        CreateDateTime = notification.CreateDateTime,
                        DetailsJSON = notification.DetailsJSON,
                        CreatedBy = notification.CreatedBy,
                        Message = notification.Message,
                        OrganizationId = notification.OrganizationId,
                        Status = this.DbContext.Taxonomy.Where(taxonomyElement => taxonomyElement.TaxonomyId == notificationRecipient.Status).FirstOrDefault().EnumValue,
                        Type = this.DbContext.Taxonomy.Where(taxonomyElement => taxonomyElement.TaxonomyId == notification.Type).FirstOrDefault().EnumValue,
                        UserId = notificationRecipient.UserId
                    }).ToList();
        }

        /// <summary>
        /// Gets the notification object with given details
        /// </summary>
        /// <param name="notificationDetailsJSON">Notifications Details JSON object</param>
        /// <returns>Returns the notification object with the given details</returns>
        public Notification GetNotification(string notificationDetailsJSON)
        {
            return this.DbContext.Notification.Where(notification => notification.DetailsJSON == notificationDetailsJSON).First();
        }

        /// <summary>
        /// Gets the notification object with given notification identifier
        /// </summary>
        /// <param name="notificationId">Notification identifier</param>
        /// <returns>Returns the notification object with the given notification identifier</returns>
        public Notification GetNotification(int notificationId)
        {
            return this.DbContext.Notification.Where(notification => notification.NotificationId == notificationId).First();
        }

        /// <summary>
        /// Gets the notification recipient object with given notification recipient identifier
        /// </summary>
        /// <param name="notificationRecipientId">Notification recipient identifier</param>
        /// <returns>Returns the notification recipient object with the given notification recipient identifier</returns>
        public NotificationRecipient GetNotificationStatus(int notificationRecipientId)
        {
            return this.DbContext.NotificationRecipient.Where(recipient => recipient.NotificationRecipientId == notificationRecipientId).First();
        }

        /// <summary>
        /// Gets the status for a notification for a given user
        /// </summary>
        /// <param name="notificationId">Notification identifier</param>
        /// <param name="userId">User identifier</param>
        /// <returns>Returns the notification status for the given notification and user combination</returns>
        public NotificationDataStructures.Status GetNotificationStatus(int notificationId, int userId)
        {
            return (NotificationDataStructures.Status)this.DbContext.NotificationRecipient.Where(notification => notification.NotificationId == notificationId && notification.UserId == userId).First().Status;
        }

        /// <summary>
        /// Gets the previous notifications
        /// </summary>
        /// <param name="entity">Entity enumerator</param>
        /// <param name="action">Action enumerator</param>
        /// <param name="type">Notification type enumerator</param>
        /// <param name="createdBefore">Created Before timestamp</param>
        /// <returns>Returns the previous notifications for the given entity, action and type</returns>
        public List<NotificationEntity> GetPreviousNotifications(NotificationDataStructures.Entity entity, NotificationDataStructures.Action action, NotificationDataStructures.NotificationType type, DateTime createdBefore)
        {
            ITaxonomy taxonomy = dataAccessFactory.GetTaxonomyInstance();

            Taxonomy actionElement = taxonomy.GetTaxonomyElement("Action", Enum.GetName(typeof(NotificationDataStructures.Action), action));
            Taxonomy entityElement = taxonomy.GetTaxonomyElement("Entity", Enum.GetName(typeof(NotificationDataStructures.Entity), entity));
            Taxonomy typeElement = taxonomy.GetTaxonomyElement("NotificationType", Enum.GetName(typeof(NotificationDataStructures.NotificationType), type));

            return (from notification in this.DbContext.Notification
                    where notification.Action == (byte)actionElement.TaxonomyId
                    && notification.Entity == (byte)entityElement.TaxonomyId
                    && notification.Type == (byte)typeElement.TaxonomyId
                    && notification.CreateDateTime < createdBefore
                    orderby notification.CreateDateTime descending
                    select new NotificationEntity()
                    {
                        NotificationId = notification.NotificationId,
                        Action = this.DbContext.Taxonomy.Where(taxonomyElement => taxonomyElement.TaxonomyId == notification.Action).FirstOrDefault().EnumValue,
                        Entity = this.DbContext.Taxonomy.Where(taxonomyElement => taxonomyElement.TaxonomyId == notification.Entity).FirstOrDefault().EnumValue,
                        ActionLink = notification.ActionLink,
                        CreateDateTime = notification.CreateDateTime,
                        DetailsJSON = notification.DetailsJSON,
                        CreatedBy = notification.CreatedBy,
                        Message = notification.Message,
                        OrganizationId = notification.OrganizationId,
                        Status = this.DbContext.Taxonomy.Where(taxonomyElement => taxonomyElement.EnumType == "Status" && taxonomyElement.EnumValue == NotificationDataStructures.Status.Unread.ToString()).FirstOrDefault().EnumValue,
                        Type = this.DbContext.Taxonomy.Where(taxonomyElement => taxonomyElement.TaxonomyId == notification.Type).FirstOrDefault().EnumValue,
                        UserId = -1
                    }).ToList();
        }

        /// <summary>
        /// Updates an existing notification given the new notification data. Action, Entity and Type cannot be changed.
        /// </summary>
        /// <param name="notificationData">New notification data with the notification id</param>
        /// <returns>Returns true if updated, else false</returns>
        public bool UpdateNotification(Notification notificationData)
        {
            try
            {
                Notification notificationElement = this.DbContext.Notification.Where(notification => notification.NotificationId == notificationData.NotificationId).FirstOrDefault();
                notificationElement.ActionLink = notificationData.ActionLink;
                notificationElement.CreateDateTime = notificationData.CreateDateTime;
                notificationElement.CreatedBy = notificationData.CreatedBy;
                notificationElement.DetailsJSON = notificationData.DetailsJSON;
                notificationElement.Message = notificationData.Message;
                notificationElement.OrganizationId = notificationData.OrganizationId;

                this.DbContext.SaveChanges();
                return true;
            }
            catch (Exception ex)
            {
                logger.LogError(ex, LoggerHelper.PrepareLogMessage(ex, null, ScenarioTags.UpdateNotification));
                return false;
            }
        }

        /// <summary>
        /// Updates the notification status for a given notification id for a list of users
        /// </summary>
        /// <param name="notificationId">Notification identifier</param>
        /// <param name="userIds">List of user identifiers for which the status is to be updated</param>
        /// <param name="status">The status of the notification</param>
        /// <returns>Returns the updated notification recipient object for each user</returns>
        public List<NotificationRecipient> UpdateNotificationStatus(int notificationId, List<int> userIds, NotificationDataStructures.Status status)
        {
            List<NotificationRecipient> recipientList = new List<NotificationRecipient>();

            try
            {
                ITaxonomy taxonomy = dataAccessFactory.GetTaxonomyInstance();

                Taxonomy statusElement = taxonomy.GetTaxonomyElement("Status", Enum.GetName(typeof(NotificationDataStructures.Status), status));

                byte statusId = (byte)statusElement.TaxonomyId;

                foreach (int userId in userIds)
                {
                    NotificationRecipient notificationRecipientElement = this.DbContext.NotificationRecipient.Where(notificationRecipient => notificationRecipient.NotificationId == notificationId).FirstOrDefault();

                    notificationRecipientElement.Status = statusId;

                    recipientList.Add(notificationRecipientElement);
                }

                this.DbContext.SaveChanges();
            }
            catch (Exception ex)
            {
                logger.LogError(ex, LoggerHelper.PrepareLogMessage(ex, null, ScenarioTags.UpdateNotification));
            }

            return recipientList;
        }

        /// <summary>
        /// Updates the notification status for a given notification id for a user
        /// </summary>
        /// <param name="notificationId">Notification identifier</param>
        /// <param name="userId">User identifier</param>
        /// <param name="status">Current status</param>
        /// <returns>Returns the notification status for a given notification and user identifier</returns>
        public bool UpdateNotificationStatus(int notificationId, int userId, NotificationDataStructures.Status status)
        {
            try
            {
                ITaxonomy taxonomy = dataAccessFactory.GetTaxonomyInstance();

                Taxonomy statusElement = taxonomy.GetTaxonomyElement("Status", Enum.GetName(typeof(NotificationDataStructures.Status), status));

                byte statusId = (byte)statusElement.TaxonomyId;

                NotificationRecipient notificationRecipientElement = this.DbContext.NotificationRecipient.Where(notificationRecipient => notificationRecipient.NotificationId == notificationId && notificationRecipient.UserId == userId).FirstOrDefault();

                if (notificationRecipientElement == null)
                {
                    return false;
                }

                Taxonomy databaseStatusId = taxonomy.GetTaxonomyElement(notificationRecipientElement.Status);

                //// Update the notification status if and only if the notification status in the database is lesser than the current updates status
                if (NotificationUtilityHelper.NotificationStatusComparator(status, (NotificationDataStructures.Status)Enum.Parse(typeof(NotificationDataStructures.Status), databaseStatusId.EnumValue)) > 0)
                {
                    notificationRecipientElement.Status = statusId;

                    this.DbContext.SaveChanges();
                }

                return true;
            }
            catch (Exception ex)
            {
                logger.LogError(ex, LoggerHelper.PrepareLogMessage(ex, null, ScenarioTags.UpdateNotification));

                return false;
            }
        }

        /// <summary>
        /// Gets total number of unread Notifications for a given user.
        /// </summary>
        /// <param name="userId">Current user</param>
        /// <param name="returnAdminOnlyNotifications">Boolean indicating if only admin only notification are to be retrieved</param>
        /// <param name="retrieveOnlyAnnouncements">Boolean indicating if only announcements are to be retrieved</param>
        /// <returns>Returns total number of unread Notifications for a given user</returns>
        public int GetTotalUnreadNotificationsCount(int userId, bool returnAdminOnlyNotifications, bool retrieveOnlyAnnouncements)
        {
            ITaxonomy taxonomy = dataAccessFactory.GetTaxonomyInstance();

            Taxonomy announcementEnum = taxonomy.GetTaxonomyElement(nameof(NotificationDataStructures.NotificationType), NotificationDataStructures.NotificationType.Announcement.ToString());
            Taxonomy unreadEnum = taxonomy.GetTaxonomyElement(nameof(NotificationDataStructures.Status), NotificationDataStructures.Status.Unread.ToString());

            var totalUnread = (from notificationRecipient in this.DbContext.NotificationRecipient.Where(notificationRecipient => notificationRecipient.UserId == userId && notificationRecipient.Status == unreadEnum.TaxonomyId)
                               join notification in this.DbContext.Notification on notificationRecipient.NotificationId equals notification.NotificationId
                               where (!returnAdminOnlyNotifications || notification.CreatedBy != -1) && (!retrieveOnlyAnnouncements || notification.Type == announcementEnum.TaxonomyId)
                               select notificationRecipient).Count();

            return totalUnread;
        }
    }
}