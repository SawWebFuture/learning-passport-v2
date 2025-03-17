// ***********************************************************************
// <copyright file="ForumNotificationProcessor.cs" company="Microsoft Corporation">
// Copyright (c) Microsoft Corporation. All rights reserved.
// </copyright>
// <summary>Handling notification for Forum scenarios</summary>
// ***********************************************************************

namespace Microsoft.Learning.Mlx.SAL.NotificationLayer.Implementation
{
    using System;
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

    /// <summary>
    /// Handling notification for Forum scenarios
    /// </summary>
    public class ForumNotificationProcessor : INotificationProcessor
    {
        /// <summary>
        /// Instance of IDataAccessFactory class.
        /// </summary>
        private readonly IDataAccessFactory dataAccessFactory;

        /// <summary>
        /// ConfigHelper instance.
        /// </summary>
        private readonly ConfigHelper configHelper;

        /// <summary>
        /// Initializes a new instance of the <see cref="ForumNotificationProcessor"/> class.
        /// </summary>
        /// <param name="dataAccessFactory">Data Access Factory</param>
        /// <param name="configHelper">ConfigHelper instance.</param>
        public ForumNotificationProcessor(IDataAccessFactory dataAccessFactory, ConfigHelper configHelper)
        {
            this.dataAccessFactory = dataAccessFactory;
            this.configHelper = configHelper;
        }

        /// <summary>
        /// Handling notification for forum scenarios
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
                case NotificationDataStructures.Action.ForumReply:
                    {
                        return this.GenerateNotificationForForumReply(json);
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
            throw new NotImplementedException();
        }

        /// <summary>
        /// Generated a notification for Forum Reply scenario
        /// </summary>
        /// <param name="json">JSON containing values</param>
        /// <returns>Returns the notification identifier for the newly created notification</returns>
        private int GenerateNotificationForForumReply(JObject json)
        {
            INotification notification = dataAccessFactory.GetNotificationInstance();

            Notification notificationInstance = new Notification();

            notificationInstance.CreateDateTime = DateTime.UtcNow;

            //// Extract the tokens from the JSON
            JToken createdByToken, messageToken, organizationIdToken, detailsToken;
            if (!json.TryGetValue(NotificationConstants.CreatedByKey, out createdByToken) 
                || !json.TryGetValue(NotificationConstants.MessageKey, out messageToken) 
                || !json.TryGetValue(NotificationConstants.OrganizationIdKey, out organizationIdToken) 
                || !json.TryGetValue(NotificationConstants.OrganizationIdKey, out organizationIdToken) 
                || !json.TryGetValue(NotificationConstants.DetailsJSONKey, out detailsToken))
            {
                throw new SangamException(ErrorResource.ErrorMalformedNotificationDetails, ErrorResourceCode.ErrorMalformedNotificationDetails, System.Net.HttpStatusCode.PreconditionFailed);
            }

            //// TypeCast to appropriate types to fill the notification instance
            notificationInstance.CreatedBy = (int?)createdByToken;
            notificationInstance.Message = (string)messageToken;
            notificationInstance.OrganizationId = (int)organizationIdToken;

            //// Verify if the details JSON has all relevant values for the given scenario.
            JObject details = (JObject)detailsToken;

            JToken courseIdToken, lessonIdToken, userIdToken, threadIdToken;
            if (!details.TryGetValue(NotificationConstants.CourseIdKey, out courseIdToken) 
                || !details.TryGetValue(NotificationConstants.LessonIdKey, out lessonIdToken)
                || !details.TryGetValue(NotificationConstants.ThreadIdKey, out threadIdToken)
                || !json.TryGetValue(NotificationConstants.UserIdKey, out userIdToken))
            {
                throw new SangamException(ErrorResource.ErrorMalformedNotificationDetails, ErrorResourceCode.ErrorMalformedNotificationDetails, System.Net.HttpStatusCode.PreconditionFailed);
            }

            notificationInstance.DetailsJSON = JsonConvert.SerializeObject(details, new JsonSerializerSettings { TypeNameHandling = TypeNameHandling.None });

            int courseId = (int)courseIdToken;
            string lessonId = (string)lessonIdToken;

            int recipientId = (int)userIdToken;

            notificationInstance.ActionLink = string.Format("learner#/course/{0}/item/{1}", courseId, lessonId);

            //// Generate notification object
            int generatedNotificationId = notification.AddNotification(notificationInstance, NotificationDataStructures.Action.ForumReply, NotificationDataStructures.Entity.Forum, NotificationDataStructures.NotificationType.Notification);

            //// Associate all group members to this notification
            notification.AddNotificationRecipient(generatedNotificationId, recipientId, NotificationDataStructures.Status.Unread);

            return generatedNotificationId;
        }
    }
}