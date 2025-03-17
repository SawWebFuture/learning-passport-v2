// <copyright file="NotificationHelper.cs" company="Microsoft Corporation">
// Copyright (c) Microsoft Corporation. All rights reserved.
// </copyright>
// <summary></summary>
// ***********************************************************************

namespace Microsoft.Learning.Mlx.SAL.Helpers
{
    using System.Collections.Generic;
    using System.Linq;
    using Microsoft.Learning.Mlx.Commons;
    using Microsoft.Learning.Mlx.Commons.Helpers;
    using Microsoft.Learning.Mlx.DAL;
    using Microsoft.Learning.Mlx.DAL.Contracts;
    using Microsoft.Learning.Mlx.DataAccess;
    using Microsoft.Learning.Mlx.Models;
    using Microsoft.Learning.Mlx.SAL.NotificationLayer;
    using Microsoft.Learning.Mlx.SAL.NotificationLayer.Implementation;
    using Microsoft.Learning.Mlx.SAL.NotificationLayer.Interfaces;

    using Newtonsoft.Json.Linq;

    /// <summary>
    /// Class NotificationHelper
    /// </summary>
    public class NotificationHelper
    {
        /// <summary>
        /// Instance of dataAccessFactory to  access data accessors.
        /// </summary>
        private readonly IDataAccessFactory dataAccessFactory;

        /// <summary>
        /// Instance of NotificationProcessorFactory.
        /// </summary>
        private readonly NotificationProcessorFactory notificationProcessorFactory;

        /// <summary>
        /// ConfigHelper instance.
        /// </summary>
        private readonly ConfigHelper configHelper;

        /// <summary>
        /// Initializes a new instance of the <see cref="NotificationHelper"/> class.
        /// </summary>
        /// <param name="dataAccessFactory">Instance of IDataAccessFactory.</param>
        /// <param name="notificationProcessorFactory">Instance of NotificationProcessorFactory.</param>
        /// <param name="configHelper">ConfigHelper instance.</param>
        public NotificationHelper(
            IDataAccessFactory dataAccessFactory, 
            NotificationProcessorFactory notificationProcessorFactory,
            ConfigHelper configHelper)
        {
            this.dataAccessFactory = dataAccessFactory;
            this.notificationProcessorFactory = notificationProcessorFactory;
            this.configHelper = configHelper;
        }

        /// <summary>
        /// Helper method to avoid duplication at client and generate notification for ForumReply scenario
        /// </summary>
        /// <param name="replyEntry">Reply Forum post</param>
        /// <param name="courseId">Course identifier</param>
        /// <param name="currentUserId">User identifier</param>
        public void GenerateForumReplyNotification(ForumPostEntry replyEntry, string courseId, int currentUserId)
        {
            ////Notification creation scenario for Forum Posts
            ////Create a post if and only if its a reply to an existing post and the new post is not created by the same user
            IForumsProvider forumsProvider = new ForumsProvider();

            if (!configHelper.IsNotificationDisabled() && !string.IsNullOrWhiteSpace(replyEntry.ParentPost))
            {
                ////Extract the user who created the parent post
                ForumPostEntry parentPostEntry = forumsProvider.GetForumPostByThreadAndCommentForCourse(courseId, replyEntry.PartitionKey, replyEntry.ParentPost);

                if (!(parentPostEntry.AuthorId == currentUserId))
                {
                    ////1. Forumulate the JSON
                    JObject notificationJson = new JObject
                        {
                            { NotificationConstants.ForumReplyMessage, replyEntry.PostMessage },
                            { NotificationConstants.CreatedByKey, currentUserId },
                            { NotificationConstants.OrganizationIdKey, Constants.DefaultOrganizationId },

                            ////Add parent post author as the notification recipient
                            { NotificationConstants.UserIdKey, parentPostEntry.AuthorId }
                        };

                    JObject details = new JObject
                        {
                            { NotificationConstants.CourseIdKey, courseId },
                            { NotificationConstants.LessonIdKey, replyEntry.PartitionKey.Replace("content", string.Empty) },
                            { NotificationConstants.ThreadIdKey, replyEntry.RowKey }
                        };

                    IUser userDataAccess = dataAccessFactory.GetUserInstance();
                    DataAccess.Entities.MLXUser createrUser = userDataAccess.Get(currentUserId);
                    createrUser.ProfilePicUrl = ContentDeliveryHelper.GetRelativeContentUrl(createrUser.ProfilePicUrl);

                    JObject adminDetails = new JObject
                        {
                            { NotificationConstants.AdminFirstName, createrUser.FirstName },
                            { NotificationConstants.AdminLastName, createrUser.LastName },
                            { NotificationConstants.AdminPicture, createrUser.ProfilePicUrl }
                        };

                    details.Add(NotificationConstants.AdminDetails, adminDetails);

                    notificationJson.Add(NotificationConstants.DetailsJSONKey, details);

                    notificationJson.Add(NotificationConstants.MessageKey, replyEntry.PostMessage);

                    ////2. Call the processor to generate notification for Forum Reply
                    INotificationProcessor processor = notificationProcessorFactory.GetNotificationProcessorInstance(NotificationDataStructures.Entity.Forum);
                    processor.GenerateNotification(NotificationDataStructures.Action.ForumReply, notificationJson);
                }
            }
        }

        /// <summary>
        /// Helper method to avoid duplication at client and generate notification for Bulk Course Assignment scenario
        /// </summary>
        /// <param name="courseList">Course List</param>
        /// <param name="currentUserId">User identifier</param>
        /// <param name="userIdList">List of user Ids</param>
        /// <param name="message">Notification Message.</param>
        /// <param name="courseRegFlow">Course registration Flow.</param>
        /// <param name="dbConnectionTimeout">Database connection timeout</param>
        public virtual void GenerateCourseNotification(List<Mlx.Models.CourseInfo> courseList, int currentUserId, List<int> userIdList, string message, byte courseRegFlow, int? dbConnectionTimeout = null)
        {
            ////Notification creation scenario for Course Assignment
            ////Generate a notification if and only if userIdList is not empty or null
            if (!configHelper.IsNotificationDisabled() && userIdList != null && userIdList.Count() > 0)
            {
                IUser userDataAccess = dataAccessFactory.GetUserInstance(dbConnectionTimeout);
                DataAccess.Entities.MLXUser createrUser = userDataAccess.Get(currentUserId);
                createrUser.ProfilePicUrl = ContentDeliveryHelper.GetRelativeContentUrl(createrUser.ProfilePicUrl);

                ////1. Forumulate the JSON
                JObject notificationJson = new JObject();
                int orgId = Constants.DefaultOrganizationId;

                notificationJson.Add(NotificationConstants.AssignedByKey, currentUserId);
                notificationJson.Add(NotificationConstants.OrganizationIdKey, orgId);
                notificationJson.Add(NotificationConstants.UsersAddedKey, JToken.FromObject(userIdList));

                JObject adminDetails = new JObject();
                NotificationDataStructures.Action notificationAction;

                if (courseRegFlow == (byte)CourseRegistrationFlow.OpenToAll)
                {
                    //// In case of auto enroll courses, populating with appTitle and logoUrl
                    IOrganization orgDataAccess = dataAccessFactory.GetOrganizationInstance();
                    OrganizationSetting orgSetting = orgDataAccess.GetOrganizationSettings(Constants.DefaultOrganizationId);
                    if (orgSetting != null && !string.IsNullOrWhiteSpace(orgSetting.AppTitle))
                    {
                        adminDetails.Add(NotificationConstants.AdminFirstName, orgSetting.AppTitle);
                    }
                    else
                    {
                        adminDetails.Add(NotificationConstants.AdminFirstName, LocResources.GlobalResource.Admin);
                    }

                    adminDetails.Add(NotificationConstants.AdminLastName, string.Empty);

                    if (orgSetting != null && !string.IsNullOrWhiteSpace(orgSetting.LogoUrl))
                    {
                        adminDetails.Add(NotificationConstants.AdminPicture, orgSetting.LogoUrl);
                    }
                    else
                    {
                        adminDetails.Add(NotificationConstants.AdminPicture, string.Empty);
                    }

                    notificationAction = NotificationDataStructures.Action.CourseEnrollment;
                }
                else
                {
                    adminDetails.Add(NotificationConstants.AdminFirstName, createrUser.FirstName);
                    adminDetails.Add(NotificationConstants.AdminLastName, createrUser.LastName);
                    adminDetails.Add(NotificationConstants.AdminPicture, createrUser.ProfilePicUrl);

                    notificationAction = NotificationDataStructures.Action.CourseAssignment;
                }

                JObject details = new JObject
                {
                    { NotificationConstants.AdminDetails, adminDetails },
                    { NotificationConstants.CourseDetailsKey, JToken.FromObject(courseList) }
                };

                notificationJson.Add(NotificationConstants.DetailsJSONKey, details);
                notificationJson.Add(NotificationConstants.MessageKey, message);

                ////2. Call the processor to generate notification for Course Assignment
                INotificationProcessor processor = notificationProcessorFactory.GetNotificationProcessorInstance(NotificationDataStructures.Entity.Course);
                //// TODO Mayukh: Pass DB Timeout during notification scaling
                processor.GenerateNotification(notificationAction, notificationJson);
            }
        }
    }
}