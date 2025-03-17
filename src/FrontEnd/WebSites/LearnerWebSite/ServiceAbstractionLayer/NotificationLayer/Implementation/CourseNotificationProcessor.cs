// ***********************************************************************
// <copyright file="CourseNotificationProcessor.cs" company="Microsoft Corporation">
// Copyright (c) Microsoft Corporation. All rights reserved.
// </copyright>
// <summary>Handling notification for Course scenarios</summary>
// ***********************************************************************

namespace Microsoft.Learning.Mlx.SAL.NotificationLayer.Implementation
{
    using System;
    using System.Collections.Generic;
    using System.Diagnostics;
    using System.Globalization;
    using System.Linq;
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
    /// Handling notification for Course scenarios
    /// </summary>
    public class CourseNotificationProcessor : INotificationProcessor
    {
        /// <summary>
        /// Private instance of the injected DataAccessFactory.
        /// </summary>
        private readonly IDataAccessFactory dataAccessFactory;

        /// <summary>
        /// ConfigHelper instance.
        /// </summary>
        private readonly ConfigHelper configHelper;

        /// <summary>
        /// Initializes a new instance of the <see cref="CourseNotificationProcessor"/> class.
        /// </summary>
        /// <param name="dataAccessFactory">Instance of IDataAccessFactory.</param>
        /// <param name="configHelper">ConfigHelper instance.</param>
        public CourseNotificationProcessor(IDataAccessFactory dataAccessFactory, ConfigHelper configHelper)
        {
            this.dataAccessFactory = dataAccessFactory;
            this.configHelper = configHelper;
        }

        /// <summary>
        /// Handling notification for course scenarios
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
                case NotificationDataStructures.Action.CourseEnrollment:
                    {
                        return this.GenerateNotificationForCourseAssignment(json, action);
                    }

                case NotificationDataStructures.Action.CourseAssignment:
                    {
                        return this.GenerateNotificationForCourseAssignment(json, action);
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
        /// Generates notification for Course Assignment scenario
        /// </summary>
        /// <param name="json">Specific details required for generating the notification for the given scenario</param>
        /// <param name="notificationAction">The notification action.</param>
        /// <returns>Returns the notification identifier for the newly created notification</returns>
        private int GenerateNotificationForCourseAssignment(JObject json, NotificationDataStructures.Action notificationAction)
        {
            INotification notification = dataAccessFactory.GetNotificationInstance();

            //// Extract the tokens from the JSON
            if (!json.TryGetValue(NotificationConstants.AssignedByKey, out JToken createdByToken)
                || !json.TryGetValue(NotificationConstants.MessageKey, out JToken messageToken)
                || !json.TryGetValue(NotificationConstants.OrganizationIdKey, out JToken organizationIdToken)
                || !json.TryGetValue(NotificationConstants.UsersAddedKey, out JToken userIdListToken)
                || !json.TryGetValue(NotificationConstants.DetailsJSONKey, out JToken detailsToken))
            {
                throw new SangamException(ErrorResource.ErrorMalformedNotificationDetails, ErrorResourceCode.ErrorNotificationNotGenerated, System.Net.HttpStatusCode.PreconditionFailed);
            }

            //// Verify if the details JSON has all relevant values for the given scenario.
            JObject details = (JObject)detailsToken;

            if (!details.TryGetValue(NotificationConstants.AdminDetails, out JToken adminDetailsToken) || !details.TryGetValue(NotificationConstants.CourseDetailsKey, out JToken courseDetailsToken))
            {
                throw new SangamException(ErrorResource.ErrorMalformedNotificationDetails, ErrorResourceCode.ErrorNotificationNotGenerated, System.Net.HttpStatusCode.PreconditionFailed);
            }

            List<int> recepientIds = userIdListToken.Values<int>().ToArray().ToList();

            JArray courseDetails = (JArray)courseDetailsToken;

            List<JToken> courseList = courseDetails.ToList();

            List<int> generatedNotifications = new List<int>();

            foreach (JToken courseToken in courseList)
            {
                Notification notificationInstance = new Notification
                {
                    CreateDateTime = DateTime.UtcNow,

                    //// TypeCast to appropriate types to fill the notification instance
                    CreatedBy = (int?)createdByToken,
                    OrganizationId = (int)organizationIdToken
                };

                CourseInfo course = courseToken.ToObject<CourseInfo>();

                notificationInstance.Message = string.Format(CultureInfo.CurrentCulture, "{0}{1}", (string)messageToken, course.CourseName);

                JObject detailsJSON = new JObject
                {
                    { NotificationConstants.CourseIdKey, course.CourseIdKey },
                    { NotificationConstants.CourseNameKey, course.CourseName },
                    { NotificationConstants.AdminDetails, adminDetailsToken }
                };

                notificationInstance.DetailsJSON = JsonConvert.SerializeObject(detailsJSON, new JsonSerializerSettings { TypeNameHandling = TypeNameHandling.None });

                notificationInstance.ActionLink = string.Format(NotificationConstants.ActionLink, course.CourseIdKey);

                //// Generate notification object
                int generatedNotificationId = notification.AddNotification(notificationInstance, notificationAction, NotificationDataStructures.Entity.Course, NotificationDataStructures.NotificationType.Notification);

                generatedNotifications.Add(generatedNotificationId);
            }

            int totalUsers = recepientIds.Count;
            int skip = 0;

            while (skip < totalUsers)
            {
                notification = dataAccessFactory.GetNotificationInstance();
                var recipientSublist = recepientIds.Skip(skip).Take(NotificationConstants.NotificationRecipientBatchSize).ToList();
                notification.AddBulkNotificationRecipient(generatedNotifications, recipientSublist, NotificationDataStructures.Status.Unread);
                skip += NotificationConstants.NotificationRecipientBatchSize;            
            }

            return 1;
        }
    }
}