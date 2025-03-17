// ***********************************************************************
// <copyright file="GroupNotificationProcessor.cs" company="Microsoft Corporation">
// Copyright (c) Microsoft Corporation. All rights reserved.
// </copyright>
// <summary>Handling notification for group scenarios</summary>
// ***********************************************************************

namespace Microsoft.Learning.Mlx.SAL.NotificationLayer.Implementation
{
    using System;
    using System.Collections.Generic;
    using System.Globalization;
    using System.Linq;
    using Microsoft.Extensions.Logging;
    using Microsoft.Learning.Mlx.Commons;
    using Microsoft.Learning.Mlx.DAL;
    using Microsoft.Learning.Mlx.DAL.Contracts;
    using Microsoft.Learning.Mlx.DataAccess.Entities;
    using Microsoft.Learning.Mlx.Diagnostics;
    using Microsoft.Learning.Mlx.Models;
    using Microsoft.Learning.Mlx.SAL.Models;
    using Microsoft.Learning.Mlx.SAL.NotificationLayer.Interfaces;
    using Newtonsoft.Json;
    using Newtonsoft.Json.Linq;
    using static Microsoft.Learning.Mlx.Diagnostics.LoggingConstants;

    /// <summary>
    /// Handling notification for group scenarios
    /// </summary>
    public class GroupNotificationProcessor : INotificationProcessor
    {
        /// <summary>
        /// Page Size for All Users page in admin view
        /// </summary>
        private const int NotificationBatchSize = 1000;

        /// <summary>
        /// Logger.
        /// </summary>
        private readonly ILogger logger;

        /// <summary>
        /// Private instance of the injected DataAccessFactory
        /// </summary>
        private readonly IDataAccessFactory dataAccessFactory;

        /// <summary>
        /// ConfigHelper instance.
        /// </summary>
        private readonly ConfigHelper configHelper;

        /// <summary>
        /// Initializes a new instance of the <see cref="GroupNotificationProcessor"/> class.
        /// </summary>
        /// <param name="logger">Logger.</param>
        /// <param name="dataAccessFactory">Instance of Data Access Factory injected via Dependency Injection</param>
        /// <param name="configHelper">ConfigHelper instance.</param>
        public GroupNotificationProcessor(ILogger logger, IDataAccessFactory dataAccessFactory, ConfigHelper configHelper)
        {
            this.logger = logger;
            this.dataAccessFactory = dataAccessFactory;
            this.configHelper = configHelper;
        }

        /// <summary>
        /// Handling notification for group scenarios
        /// </summary>
        /// <param name="action">Action enumerator to generated notification per scenario</param>
        /// <param name="json">Specific details required for generating the notification for the given scenario</param>
        /// <returns>Returns the notification identifier for the generated notification</returns>
        public int GenerateNotification(NotificationDataStructures.Action action, JObject json)
        {
            // If notification is disabled, return here directly
            if (configHelper.IsNotificationDisabled())
            {
                return 1;
            }

            switch (action)
            {
                case NotificationDataStructures.Action.GroupAdminAdded:
                    {
                        return this.GenerateNotificationForGroupAdminAdded(json);
                    }

                case NotificationDataStructures.Action.GroupAnnouncement:
                    {
                        return this.GenerateNotificationForGroupAnnouncement(json);
                    }

                case NotificationDataStructures.Action.GroupCourseAdded:
                    {
                        return this.GenerateNotificationForGroupCourseAdded(json);
                    }

                default:
                    {
                        throw new SangamException(ErrorResource.ErrorActionNotSupported, ErrorResourceCode.ErrorActionNotSupported, System.Net.HttpStatusCode.MethodNotAllowed);
                    }
            }
        }

        /// <summary>
        /// Gets the past notifications for the given action
        /// </summary>
        /// <param name="action">Action enumerator</param>
        /// <param name="json">JSON containing values for filtering the past notifications</param>
        /// <returns>Returns the past notifications for the given action</returns>
        public NotificationResponseEntity GetPreviousNotifications(NotificationDataStructures.Action action, JObject json)
        {
            switch (action)
            {
                case NotificationDataStructures.Action.GroupAnnouncement:
                    {
                        return this.PastGroupAnnouncements(json);
                    }

                default:
                    {
                        throw new SangamException(ErrorResource.ErrorActionNotSupported, ErrorResourceCode.ErrorActionNotSupported, System.Net.HttpStatusCode.MethodNotAllowed);
                    }
            }
        }

        /// <summary>
        /// Gets the past group announcements for the given action
        /// </summary>
        /// <param name="json">JSON containing values for filtering the past notifications</param>
        /// <returns>Returns the past group announcements for the given action</returns>
        private NotificationResponseEntity PastGroupAnnouncements(JObject json)
        {
            try
            {
                INotification notification = dataAccessFactory.GetNotificationInstance();

                JToken createdBeforeToken, limitToken, groupIdToken;

                if (!json.TryGetValue(NotificationConstants.GroupIdKey, out groupIdToken) || !json.TryGetValue(NotificationConstants.PageLimit, out limitToken) || !json.TryGetValue(NotificationConstants.CreateBeforeTimestamp, out createdBeforeToken))
                {
                    throw new SangamException(ErrorResource.ErrorMalformedNotificationDetails, ErrorResourceCode.ErrorMalformedNotificationDetails, System.Net.HttpStatusCode.PreconditionFailed);
                }

                string createdBefore = (string)createdBeforeToken;
                DateTime createdBeforeTimestamp = DateTime.UtcNow;

                if (!string.IsNullOrWhiteSpace(createdBefore))
                {
                    createdBeforeTimestamp = DateTime.Parse(createdBefore, CultureInfo.InvariantCulture);
                }
                
                List<NotificationEntity> entityList = notification.GetPreviousNotifications(NotificationDataStructures.Entity.Group, NotificationDataStructures.Action.GroupAnnouncement, NotificationDataStructures.NotificationType.Announcement, createdBeforeTimestamp);

                List<NotificationEntity> pastAnnouncements = new List<NotificationEntity>();
                
                for (int i = 0; pastAnnouncements.Count < (int)limitToken && i < entityList.Count; i++)
                {
                    JObject detailsJSON = JsonConvert.DeserializeObject<JObject>(entityList[i].DetailsJSON, new JsonSerializerSettings { TypeNameHandling = TypeNameHandling.None });
                    JToken notificationGroupToken;
                    if (detailsJSON.TryGetValue(NotificationConstants.GroupIdKey, out notificationGroupToken))
                    {
                        if ((int)notificationGroupToken == (int)groupIdToken)
                        {
                            int currentLength = pastAnnouncements.Count;
                            pastAnnouncements.Insert(currentLength, entityList[i]);
                        }
                    }
                }

                NotificationResponseEntity notificationResponse = new NotificationResponseEntity();
                notificationResponse.Notifications = pastAnnouncements;

                string lastReturnedNotificationTime;
                if (notificationResponse.Notifications != null && notificationResponse.Notifications.Count() > 0 && notificationResponse.Notifications.Last() != null)
                {
                    lastReturnedNotificationTime = notificationResponse.Notifications.Last().CreateDateTime.ToString(NotificationConstants.DateFormatForNotifications, CultureInfo.InvariantCulture);
                }
                else
                {
                    lastReturnedNotificationTime = DateTime.UtcNow.ToString();
                }

                notificationResponse.NextPageEntity = new PaginationEntity();
                notificationResponse.NextPageEntity.NextPageLink = "?groupId=" + (int)groupIdToken + "&createdBefore=" + lastReturnedNotificationTime;
                
                return notificationResponse;
            }
            catch (Exception)
            {
                throw;
            }
        }

        /// <summary>
        /// Generates notification for Group Course Added scenario
        /// </summary>
        /// <param name="json">Specific details required for generating the notification for the given scenario</param>
        /// <returns>Returns the notification identifier for the newly created notification</returns>
        private int GenerateNotificationForGroupCourseAdded(JObject json)
        {
            throw new NotImplementedException();
        }

        /// <summary>
        /// Generates notification for Group Announcement scenario
        /// </summary>
        /// <param name="json">Specific details required for generating the notification for the given scenario</param>
        /// <returns>Returns the notification identifier for the newly created notification</returns>
        private int GenerateNotificationForGroupAnnouncement(JObject json)
        {
            try
            {
                INotification notification = dataAccessFactory.GetNotificationInstance();

                Notification notificationInstance = new Notification();

                notificationInstance.ActionLink = string.Empty;
                notificationInstance.CreateDateTime = DateTime.UtcNow;

                //// Extract the tokens from the JSON
                JToken createdByToken, messageToken, organizationIdToken, detailsToken;
                if (!json.TryGetValue(NotificationConstants.CreatedByKey, out createdByToken) || !json.TryGetValue(NotificationConstants.MessageKey, out messageToken) || !json.TryGetValue(NotificationConstants.OrganizationIdKey, out organizationIdToken) || !json.TryGetValue(NotificationConstants.OrganizationIdKey, out organizationIdToken) || !json.TryGetValue(NotificationConstants.DetailsJSONKey, out detailsToken))
                {
                    throw new SangamException(ErrorResource.ErrorMalformedNotificationDetails, ErrorResourceCode.ErrorMalformedNotificationDetails, System.Net.HttpStatusCode.PreconditionFailed);
                }

                //// TypeCast to appropriate types to fill the notificaitonInstance
                notificationInstance.CreatedBy = (int?)createdByToken;
                notificationInstance.Message = (string)messageToken;
                notificationInstance.OrganizationId = (int)organizationIdToken;

                //// Verify if the details JSON has all relevant values for the given scenario.
                JObject details = (JObject)detailsToken;

                JToken groupIdToken;
                if (!details.TryGetValue(NotificationConstants.GroupIdKey, out groupIdToken))
                {
                    throw new SangamException(ErrorResource.ErrorMalformedNotificationDetails, ErrorResourceCode.ErrorMalformedNotificationDetails, System.Net.HttpStatusCode.PreconditionFailed);
                }

                notificationInstance.DetailsJSON = JsonConvert.SerializeObject(details, new JsonSerializerSettings { TypeNameHandling = TypeNameHandling.None });

                int groupId = (int)groupIdToken;

                //// Fetch all the users belonging to the group.
                IGroup group = dataAccessFactory.GetGroupInstance();

                //// Generate notification object
                int generatedNotificationId = notification.AddNotification(notificationInstance, NotificationDataStructures.Action.GroupAnnouncement, NotificationDataStructures.Entity.Group, NotificationDataStructures.NotificationType.Announcement);

                List<int> userIds;

                JToken userIdsString;
                if (details.TryGetValue(NotificationConstants.UserIdList, out userIdsString))
                {
                    try
                    {
                        string userIdConcatenatedString = (string)userIdsString;
                        userIds = userIdConcatenatedString.Split(',').ToList().ConvertAll(userId => int.Parse(userId.Trim()));
                    }
                    catch (Exception ex)
                    {
                        throw new SangamException(ErrorResource.ErrorInvalidUserIdListFormat, ErrorResourceCode.ErrorInvalidUserIdListFormat, System.Net.HttpStatusCode.PreconditionFailed, Severity.Significant, ex);
                    }

                    int usersTotal = userIds.Count;
                    int skip = 0;

                    if (usersTotal > 0)
                    {
                        while (skip < usersTotal)
                        {
                            notification = dataAccessFactory.GetNotificationInstance();
                            var userIdSublist = userIds.Skip(skip).Take(NotificationConstants.NotificationRecipientBatchSize).ToList();
                            skip += NotificationConstants.NotificationRecipientBatchSize;

                            //// Associate all group members to this notification
                            notification.AddNotificationRecipient(generatedNotificationId, userIdSublist, NotificationDataStructures.Status.Unread);
                        }
                    }              
                }
                else
                {
                    //// userIds not present, broadcast to entire group
                    int usersTotal = group.GetTotalUsersInGroup(groupId);

                    if (usersTotal > 0)
                    {
                        List<int> userIdList = group.GetUsersInGroup(groupId);
                        int skip = 0;

                        if (userIdList != null && userIdList.Count > 0)
                        {
                            while (skip < usersTotal)
                            {
                                notification = dataAccessFactory.GetNotificationInstance();
                                var userIdSublist = userIdList.Skip(skip).Take(NotificationConstants.NotificationRecipientBatchSize).ToList();
                                skip += NotificationBatchSize;

                                //// Associate all group members to this notification
                                notification.AddNotificationRecipient(generatedNotificationId, userIdSublist, NotificationDataStructures.Status.Unread);
                            }
                        }                      
                    }                
                }
               
                return generatedNotificationId;
            }
            catch (Exception ex)
            {
                logger.LogError(ex, LoggerHelper.PrepareLogMessage(ex, null, ScenarioTags.GroupAnnouncement));
                throw;
            }
        }

        /// <summary>
        /// Generates notification for Group Admin Added scenario
        /// </summary>
        /// <param name="json">Specific details required for generating the notification for the given scenario</param>
        /// <returns>Returns the notification identifier for the newly created notification</returns>
        private int GenerateNotificationForGroupAdminAdded(JObject json)
        {
            throw new NotImplementedException();
        }
    }
}