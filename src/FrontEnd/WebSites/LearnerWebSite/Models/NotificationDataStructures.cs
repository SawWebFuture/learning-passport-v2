//-------------------------------------------------------------------------------------
// <copyright file="NotificationDataStructures.cs" company="Microsoft Corporation">
// Copyright (c) Microsoft Corporation. All rights reserved.
// </copyright>
//-------------------------------------------------------------------------------------

namespace Microsoft.Learning.Mlx.Models
{
    using System;
    using System.Collections.Generic;
    using System.Linq;
    using System.Web;

    /// <summary>
    /// This class will keep track of all the in-memory data structures required Notifications/Announcements.
    /// </summary>
    public class NotificationDataStructures
    {
        /// <summary>
        /// Enumeration for Action Types. A particular action will always be related to a particular entity. This list will evolve over time.
        /// </summary>
        public enum Action
        {
            /// <summary>
            /// Course Enrolled
            /// </summary>
            CourseEnrollment = 0,

            /// <summary>
            /// Course Assigned
            /// </summary>
            CourseAssignment = 1,

            /// <summary>
            /// Course Completed
            /// </summary>
            CourseCompleted = 2,

            /// <summary>
            /// Reply on Forum Post
            /// </summary>
            ForumReply = 3,

            /// <summary>
            /// Forum Post
            /// </summary>
            ForumPost = 4,

            /// <summary>
            /// Course has been added
            /// </summary>
            CourseAdded = 5,

            /// <summary>
            /// Course has been updated
            /// </summary>
            CourseUpdated = 6,

            /// <summary>
            /// Quiz unlocked for attempting
            /// </summary>
            QuizUnlocked = 7,

            /// <summary>
            /// Deadline for course is approaching
            /// </summary>
            CourseDeadlineApproaching = 8,

            /// <summary>
            /// Deadline for lesson is approaching
            /// </summary>
            LessonDeadlineApproaching = 9,

            /// <summary>
            /// Deadline for Quiz is approaching
            /// </summary>
            QuizDeadlineApproaching = 10,

            /// <summary>
            /// Course Recommendation available
            /// </summary>
            CourseRecommendation = 11,

            /// <summary>
            /// Admin for Course has been added
            /// </summary>
            CourseAdminAdded = 12,

            /// <summary>
            /// Admin for Group has been added
            /// </summary>
            GroupAdminAdded = 13,

            /// <summary>
            /// Announcement added for a course
            /// </summary>
            CourseAnnouncement = 14,

            /// <summary>
            /// Announcement added for a group
            /// </summary>
            GroupAnnouncement = 15,

            /// <summary>
            /// Course added for a group
            /// </summary>
            GroupCourseAdded = 16
        }

        /// <summary>
        /// Enumeration for entity types in the system for which notification or announcement can be generated
        /// </summary>
        public enum Entity
        {
            /// <summary>
            /// Group entity
            /// </summary>
            Group = 0,

            /// <summary>
            /// Course entity
            /// </summary>
            Course = 1,

            /// <summary>
            /// Lesson entity
            /// </summary>
            Lesson = 2,

            /// <summary>
            /// Quiz entity
            /// </summary>
            Quiz = 3,

            /// <summary>
            /// Analytics entity
            /// </summary>
            Analytics = 4,

            /// <summary>
            /// Forum entity
            /// </summary>
            Forum = 5,

            /// <summary>
            /// Jobs entity
            /// </summary>
            Jobs = 6
        }

        /// <summary>
        /// Enumeration for Notification Types. This list will evolve over time
        /// </summary>
        public enum NotificationType
        {
            /// <summary>
            /// Announcement type
            /// </summary>
            Announcement = 0,

            /// <summary>
            /// Notification type
            /// </summary>
            Notification = 1
        }

        /// <summary>
        /// Enumeration for user status on a particular notification
        /// </summary>
        public enum Status
        {
            /// <summary>
            /// Notification has not been read by user
            /// </summary>
            Unread = 0,

            /// <summary>
            /// Notification has been read but not acted upon by the user
            /// </summary>
            Read = 1,

            /// <summary>
            /// Notification has been read and acted upon by the user
            /// </summary>
            ActionPerformed = 2
        }
    }
}