// ***********************************************************************
// <copyright file="EditCourseHelper.cs" company="Microsoft Corporation">
// Copyright (c) Microsoft Corporation. All rights reserved.
// </copyright>
// <summary></summary>
// ***********************************************************************

namespace Microsoft.Learning.Mlx.SAL.Helpers
{
    using System.Collections.Generic;
    using System.Linq;
    using System.Threading.Tasks;
    using LocResources;
    using Microsoft.Learning.Mlx.DAL;
    using Microsoft.Learning.Mlx.DAL.Helpers;
    using Microsoft.Learning.Mlx.Models;
    using Microsoft.Azure.Storage.Queue;
    using Newtonsoft.Json;
    using Microsoft.Azure.Storage;
    using Microsoft.Learning.Mlx.SAL.Models;
    using Microsoft.Learning.Mlx.Commons;
    using Microsoft.Learning.Mlx.DAL.Queues;
    using Microsoft.Learning.Mlx.Models.QueueContract;
    using Microsoft.Learning.Mlx.SAL.Async;

    /// <summary>
    /// Class EditCourseHelper.
    /// </summary>
    public class EditCourseHelper
    {
        /// <summary>
        /// Instance of dataAccessFactory to  access data accessors.
        /// </summary>
        private readonly IDataAccessFactory dataAccessFactory;

        /// <summary>
        /// Instance of UserDataImportHelper class.
        /// </summary>
        private readonly UserDataImportHelper userDataImportHelper;

        /// <summary>
        /// Notification helper instance used to publish notifications.
        /// </summary>
        private readonly NotificationHelper notificationHelper;

        /// <summary>
        /// Initializes a new instance of the <see cref="EditCourseHelper" /> class from being created.
        /// </summary>
        /// <param name="dataAccessFactory"> Instance of dataAccessorFactory </param>
        /// <param name="userDataImportHelper"> Instance of user data import helper.</param>
        /// <param name="notificationHelper">Instance of notification helper to publish notifications.</param>
        /// <param name="queueServiceProvider">Instance of queue service provider.</param>
        public EditCourseHelper(
            IDataAccessFactory dataAccessFactory,
            UserDataImportHelper userDataImportHelper,
            NotificationHelper notificationHelper)
        {
            this.dataAccessFactory = dataAccessFactory;
            this.userDataImportHelper = userDataImportHelper;
            this.notificationHelper = notificationHelper;
        }

        /// <summary>
        /// Generates a summary response blob name from the given arguments.
        /// </summary>
        /// <param name="courseId">Id of the course</param>
        /// <param name="lessonId">Id of the lesson</param>
        /// <param name="lessonName">Name of the lesson</param>
        public virtual string GetSummaryBlobNameFromArgs(int courseId, int lessonId, string lessonName)
        {
            return $"{courseId}_{lessonId}_{lessonName}_SummaryResponse.blob";
        }

        /// <summary>
        /// Adds the users to course.
        /// </summary>
        /// <param name="courseId">The course identifier.</param>
        /// <param name="usersToAdd">The users to add.</param>
        /// <param name="currentUserId">The current user identifier.</param>
        /// <param name="dbConnectionTimeout">Database connection timeout</param>
        public virtual void AddUsersToCourse(int courseId, string usersToAdd, int currentUserId, int? dbConnectionTimeout = null)
        {
            List<CsvUserData> userList = new List<CsvUserData>();
            userList.AddRange(userDataImportHelper.GetCsvUserData(usersToAdd));
            this.ImportUsersIntoCourse(courseId, currentUserId, userList, dbConnectionTimeout);
        }

        /// <summary>
        /// Imports list of users into course.
        /// </summary>
        /// <param name="courseId">The course Id.</param>
        /// <param name="currentUserId">The current user Id.</param>
        /// <param name="userList">The list of users.</param>
        /// <param name="dbConnectionTimeout">Database connection timeout</param>
        internal void ImportUsersIntoCourse(int courseId, int currentUserId, List<CsvUserData> userList, int? dbConnectionTimeout = null)
        {
            CourseDTO course = dataAccessFactory.GetCourseInstance(dbConnectionTimeout).Get(courseId);

            // This boolean variable is set to true once users are imported to the course. Notifications are generated if this is true.
            bool usersImported = false;
            if (userList.Count() > 0 && course.CourseRegistrationFlow != 1)
            {
                string userListXML = CommonHelper.GetXMLFromObject(userList);
                if (!string.IsNullOrWhiteSpace(userListXML))
                {
                    dataAccessFactory.GetCourseUserInstance(dbConnectionTimeout).AddCourseUsers(courseId, currentUserId, userListXML);
                    usersImported = true;
                }
            }

            // Generate the notification only if the course is published
            if (usersImported && course.IsPublished)
            {
                List<string> userContactList = new List<string>();
                if (userList != null && userList.Any())
                {
                    userContactList.AddRange(userList.Select(x => x.Contact).ToList());
                }

                // Get the list of user Ids corresponding to user contacts
                List<int> userIdList = dataAccessFactory.GetUserInstance(dbConnectionTimeout).GetUsersList(userContactList).Select(x => x.UserID).ToList();

                List<Mlx.Models.CourseInfo> courseList = new List<Mlx.Models.CourseInfo>
                {
                    new Mlx.Models.CourseInfo { CourseIdKey = course.CourseID, CourseName = course.CourseName }
                };

                _ = Task.Run(() => notificationHelper.GenerateCourseNotification(courseList, currentUserId, userIdList, GlobalResource.NotificationMessage2, (byte)CourseRegistrationFlow.AdminManaged));
            }
        }
    }
}