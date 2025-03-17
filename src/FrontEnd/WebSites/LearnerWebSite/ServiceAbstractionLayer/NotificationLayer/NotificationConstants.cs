// ***********************************************************************
// <copyright file="NotificationConstants.cs" company="Microsoft Corporation">
// Copyright (c) Microsoft Corporation. All rights reserved.
// </copyright>
// <summary>Handling notification for quiz scenarios</summary>
// ***********************************************************************

namespace Microsoft.Learning.Mlx.SAL.NotificationLayer
{
    using System;
    using System.Collections.Generic;
    using System.Linq;
    using System.Web;

    /// <summary>
    /// Constants for Notifications and Announcements Feature
    /// </summary>
    public class NotificationConstants
    {
        /// <summary>
        /// Gets or sets the Entity JSON Key
        /// </summary>
        public const int NotificationRecipientBatchSize = 10000;

        /// <summary>
        /// Gets or sets the Entity JSON Key
        /// </summary>
        public const string EntityKey = "entity";

        /// <summary>
        /// Gets or sets the Action JSON Key
        /// </summary>
        public const string ActionKey = "action";

        /// <summary>
        /// Gets or sets the Type JSON Key
        /// </summary>
        public const string TypeKey = "type";

        /// <summary>
        /// Gets or sets the Message JSON Key
        /// </summary>
        public const string MessageKey = "message";

        /// <summary>
        /// Gets or sets the Created By JSON Key
        /// </summary>
        public const string CreatedByKey = "createdBy";

        /// <summary>
        /// Gets or sets the Organization Identifier JSON Key
        /// </summary>
        public const string OrganizationIdKey = "organizationId";

        /// <summary>
        /// Gets or sets the Details JSON Key
        /// </summary>
        public const string DetailsJSONKey = "detailsJSON";

        /// <summary>
        /// Gets or sets the Group Identifier JSON Key
        /// </summary>
        public const string GroupIdKey = "groupId";

        /// <summary>
        /// Gets or sets the Group Identifier JSON Key
        /// </summary>
        public const string UserIdList = "userIdList";

        /// <summary>
        /// Gets or sets the Admin Details Identifier
        /// </summary>
        public const string AdminDetails = "adminDetails";
        
        /// <summary>
        /// Gets or sets the Admin Name 
        /// </summary>
        public const string AdminFirstName = "adminFirstName";

        /// <summary>
        /// Gets or sets the Admin Name 
        /// </summary>
        public const string AdminLastName = "adminLastName";

        /// <summary>
        /// Gets or sets the Admin Picture
        /// </summary>
        public const string AdminPicture = "adminPicture";

        /// <summary>
        /// Gets or sets the Admin Phone
        /// </summary>
        public const string AdminPhone = "adminPhone";

        /// <summary>
        /// Gets or sets the Admin Email
        /// </summary>
        public const string AdminEmail = "adminEmail";

        /// <summary>
        /// Gets or sets the Admin Contact
        /// </summary>
        public const string AdminContact = "adminContact";

        /// <summary>
        /// Gets or sets the Page Limit
        /// </summary>
        public const string PageLimit = "pageLimit";

        /// <summary>
        /// Gets or sets the Created Before Timestamp
        /// </summary>
        public const string CreateBeforeTimestamp = "createdBeforeTimestamp";

        /// <summary>
        /// Gets or sets the Forum Reply Text Message
        /// </summary>
        public const string ForumReplyMessage = "ForumReplyMessage";

        /// <summary>
        /// Gets or sets the course identifier
        /// </summary>
        public const string CourseIdKey = "CourseId";

        /// <summary>
        /// Gets or sets the lesson identifier
        /// </summary>
        public const string LessonIdKey = "LessonId";

        /// <summary>
        /// Gets or sets the comment thread identifier
        /// </summary>
        public const string ThreadIdKey = "ThreadId";

        /// <summary>
        /// Gets or sets the user identifier
        /// </summary>
        public const string UserIdKey = "UserId";

        /// <summary>
        /// Gets or sets the user list identifier
        /// </summary>
        public const string UserIdListKey = "UserIdList";

        /// <summary>
        /// Gets or sets the Assigned By JSON Key
        /// </summary>
        public const string AssignedByKey = "AssignedBy";

        /// <summary>
        /// Gets or sets the CourseName JSON Key
        /// </summary>
        public const string CourseNameKey = "CourseName";

        /// <summary>
        /// Gets or sets the CourseDetails JSON Key
        /// </summary>
        public const string CourseDetailsKey = "CourseDetails";

        /// <summary>
        /// Gets or sets the UsersAdded JSON Key
        /// </summary>
        public const string UsersAddedKey = "UsersAdded";

        /// <summary>
        /// Gets or sets the Notification Action Link
        /// </summary>
        public const string ActionLink = "learner#/course/{0}/item/null";

        /// <summary>
        /// Gets or sets the Date Format For Notifications
        /// </summary>
        public const string DateFormatForNotifications = "yyyy-MM-dd HH:mm:ss.fff";
    }
}