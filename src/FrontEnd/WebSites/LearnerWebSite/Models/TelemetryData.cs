// ***********************************************************************
// <copyright file="TelemetryData.cs" company="Microsoft Corporation">
// Copyright (c) Microsoft Corporation. All rights reserved.
// </copyright>
// <summary></summary>
// ***********************************************************************

namespace Microsoft.Learning.Mlx.Models
{
    using System;
    using System.Collections.Generic;

    /// <summary>
    /// Contains all the attributes captured as telemetry
    /// </summary>
    public class TelemetryData
    {
        /// <summary>
        /// Gets or sets the total number of users in the learning site
        /// </summary>
        /// <value>The total number of users in the learning site</value>
        public int TotalUsers { get; set; }

        /// <summary>
        /// Gets or sets the total number of categories in the learning site
        /// </summary>
        /// <value>The total number of courses in the learning site</value>
        public int TotalCategories { get; set; }

        /// <summary>
        /// Gets or sets the total number of courses in the learning site
        /// </summary>
        /// <value>The total number of courses in the learning site</value>
        public int TotalCourses { get; set; }

        /// <summary>
        /// Gets or sets the total number of auto enrolled courses in the learning site
        /// </summary>
        /// <value>The total number of auto enrolled courses in the learning site</value>
        public int TotalAutoEnrolledCourses { get; set; }

        /// <summary>
        /// Gets or sets the total number of self auto enrolled courses in the learning site
        /// </summary>
        /// <value>The total number of self enrolled courses in the learning site</value>
        public int TotalSelfEnrolledCourses { get; set; }

        /// <summary>
        /// Gets or sets the total number of admin enrolled courses in the learning site
        /// </summary>
        /// <value>The total number of admin enrolled courses in the learning site</value>
        public int TotalAdminEnrolledCourses { get; set; }

        /// <summary>
        /// Gets or sets the total number of courses assigned to a group in the learning site
        /// </summary>
        /// <value>The total number of courses in the learning site</value>
        public int TotalCoursesAssignedToGroup { get; set; }

        /// <summary>
        /// Gets or sets the total number of lessons in the learning site
        /// </summary>
        /// <value>The total number of lessons in the learning site</value>
        public int TotalLessons { get; set; }

        /// <summary>
        /// Gets or sets the total number of video lessons in the learning site
        /// </summary>
        /// <value>The total number of video lessons in the learning site</value>
        public int TotalVideoLessons { get; set; }

        /// <summary>
        /// Gets or sets the total number of pdf lessons in the learning site
        /// </summary>
        /// <value>The total number of pdf lessons in the learning site</value>
        public int TotalPdfLessons { get; set; }

        /// <summary>
        /// Gets or sets the total number of office lessons in the learning site
        /// </summary>
        /// <value>The total number of office lessons in the learning site</value>
        public int TotalOfficeLessons { get; set; }

        /// <summary>
        /// Gets or sets the total number of audio lessons in the learning site
        /// </summary>
        /// <value>The total number of audio lessons in the learning site</value>
        public int TotalAudioLessons { get; set; }

        /// <summary>
        /// Gets or sets the total number of practice quizzes in the learning site
        /// </summary>
        /// <value>The total number of quizzes in the learning site</value>
        public int TotalQuizzes { get; set; }

        /// <summary>
        /// Gets or sets the total number of exam quizzes in the learning site
        /// </summary>
        /// <value>The total number of quizzes in the learning site</value>
        public int TotalPracticeQuizzes { get; set; }

        /// <summary>
        /// Gets or sets the total number of exam quizzes in the learning site
        /// </summary>
        /// <value>The total number of quizzes in the learning site</value>
        public int TotalExamQuizzes { get; set; }

        /// <summary>
        /// Gets or sets the total number of questions in the learning site
        /// </summary>
        /// <value>The total number of exams in the learning site</value>
        public int TotalQuestions { get; set; }

        /// <summary>
        /// Gets or sets the average number of questions in a quiz
        /// </summary>
        public double AvgQuestionsInQuiz { get; set; }

        /// <summary>
        /// Gets or sets the maximum number of questions in a quiz
        /// </summary>
        public int MaxQuestionsInQuiz { get; set; }

        /// <summary>
        /// Gets or sets the total number of auto enrolled course completions in the learning site
        /// </summary>
        /// <value>The total number of auto enrolled course completions in the learning site</value>
        public long TotalAutoEnrolledCourseCompletions { get; set; }

        /// <summary>
        /// Gets or sets the total number of self enrolled course completions in the learning site
        /// </summary>
        /// <value>The total number of self enrolled course completions in the learning site</value>
        public long TotalSelfEnrolledCourseCompletions { get; set; }

        /// <summary>
        /// Gets or sets the total number of admin enrolled course completions in the learning site
        /// </summary>
        /// <value>The total number of admin enrolled course completions in the learning site</value>
        public long TotalAdminEnrolledCourseCompletions { get; set; }

        /// <summary>
        /// Gets or sets the total number of auto enrolled course completions in the learning site
        /// </summary>
        /// <value>The total number of auto enrolled course completions in the learning site</value>
        public long TotalAutoEnrolledCourseEnrollments { get; set; }

        /// <summary>
        /// Gets or sets the total number of self enrolled course completions in the learning site
        /// </summary>
        /// <value>The total number of self enrolled course completions in the learning site</value>
        public long TotalSelfEnrolledCourseEnrollments { get; set; }

        /// <summary>
        /// Gets or sets the total number of admin enrolled course completions in the learning site
        /// </summary>
        /// <value>The total number of admin enrolled course completions in the learning site</value>
        public long TotalAdminEnrolledCourseEnrollments { get; set; }

        /// <summary>
        /// Gets or sets the timestamp of metric capture.
        /// </summary>
        /// <value>The timestamp when the telemetry data was captured.</value>
        public DateTime CaptureTimestamp { get; set; }

        /// <summary>
        /// Gets or sets the number of users who finished or attempted at least one lesson or a quiz in last 7 days.
        /// </summary>
        /// <value>The number of users who finished or attempted at least one lesson or a quiz in last 7 days.</value>
        public int TotalWeeklyTrainedUsers { get; set; }

        /// <summary>
        /// Gets or sets the number of users who finished or attempted at least one lesson or quiz in last 30 days.
        /// </summary>
        /// <value>The number of users who finished or attempted at least one lesson or quiz in last 30 days.</value>
        public int TotalMonthlyTrainedUsers { get; set; }

        /// <summary>
        /// Gets or sets the number of users who finished or attempted at least one lesson or quiz from the beginning.
        /// </summary>
        /// <value>The number of users who finished or attempted at least one lesson or quiz from the beginning.</value>
        public int TotalTrainedUsers { get; set; }

        /// <summary>
        /// Gets or sets the number of users that have completed their profile.
        /// </summary>
        /// <value>The number of users having a complete profile.</value>
        public int TotalRegisteredUsers { get; set; }

        /// <summary>
        /// Gets or sets the number of groups.
        /// </summary>
        /// <value>The number of groups.</value>
        public int TotalGroups { get; set; }

        /// <summary>
        /// Gets or sets the number of smart groups.
        /// </summary>
        /// <value>The number of groups.</value>
        public int TotalSmartGroups { get; set; }

        /// <summary>
        /// Gets or sets the number of certificates offered.
        /// </summary>
        /// <value>The number of certificates.</value>
        public int TotalCertificates { get; set; }

        /// <summary>
        /// Gets or sets the number of announcements.
        /// </summary>
        /// <returns>The number of certificates.</returns>
        public int TotalAnnouncements { get; set; }

        /// <summary>
        /// Gets or sets the average number of course items in a course
        /// </summary>
        public double AvgItemsInCourse { get; set; }

        /// <summary>
        /// Gets or sets the maximum number of course items in a course
        /// </summary>
        public int MaxItemsInCourse { get; set; }

        /// <summary>
        /// Gets or sets the average number of courses in a category
        /// </summary>
        public double AvgCoursesInCategory { get; set; }

        /// <summary>
        /// Gets or sets the maximum number of courses in a category
        /// </summary>
        public int MaxCoursesInCategory { get; set; }

        /// <summary>
        /// Gets or sets the number of custom profile fields
        /// </summary>
        public int TotalCustomProfileFields { get; set; }

        /// <summary>
        /// Gets or sets the number of organization administrators
        /// </summary>
        public int TotalOrgAdmins { get; set; }

        /// <summary>
        /// Gets or sets the number of group administrators
        /// </summary>
        public int TotalGroupAdmins { get; set; }

        /// <summary>
        /// Gets or sets the number of category administrators
        /// </summary>
        public int TotalCategoryAdmins { get; set; }

        /// <summary>
        /// Gets or sets the number of course administrators
        /// </summary>
        public int TotalCourseAdmins { get; set; }

        /// <summary>
        /// Gets or sets the number of published course items
        /// </summary>
        public int TotalPublishedCourseItems { get; set; }

        /// <summary>
        /// Gets or sets the number of published courses
        /// </summary>
        public int TotalPublishedCourses { get; set; }

        /// <summary>
        /// Gets or sets the number of certificate enabled courses
        /// </summary>
        public int TotalCertificateEnabledCourses { get; set; }

        /// <summary>
        /// Gets or sets the number of force ordering enabled courses
        /// </summary>
        public int TotalForceOrderingEnabledCourses { get; set; }

        /// <summary>
        /// Gets or sets the enabled languages
        /// </summary>
        public string EnabledLanguages { get; set; }

        /// <summary>
        /// Gets or sets the number of Learning paths
        /// </summary>
        public int TotalLearningPaths { get; set; }

        /// <summary>
        /// Gets or sets the number of courses referenced in Learning paths
        /// </summary>
        public int TotalLearningPathReferencedCourses { get; set; }

        /// <summary>
        /// Gets or sets the number of courses referenced in more than one Learning paths
        /// </summary>
        public int TotalCoursesReferencedInMultipleLearningPaths { get; set; }

        /// <summary>
        /// Gets or sets the number of courses, for which priority has been assigned
        /// </summary>
        public int TotalCoursesWithPriorityAssigned { get; set; }

        /// <summary>
        /// Gets or sets the number of enrollments for learning Path
        /// </summary>
        public int TotalLearningPathEnrollments { get; set; }

        /// <summary>
        /// Gets or sets the number of completions for learning Path
        /// </summary>
        public int TotalLearningPathCompletions { get; set; }

        /// <summary>
        /// Gets or sets the number of Learning path administrators
        /// </summary>
        public int TotalLearningPathAdmins { get; set; }

        /// <summary>
        /// Gets or sets the number of Content Market Place Courses
        /// </summary>
        public Dictionary<string, long> TotalContentMarketPlaceCourses { get; set; }

        /// <summary>
        /// Gets or sets the number of Content Market Place Users
        /// </summary>
        public Dictionary<string, long> TotalContentMarketPlaceUsers { get; set; }

        /// <summary>
        /// Gets or sets the number of Content Market Place Course Completions
        /// </summary>
        public Dictionary<string, long> TotalContentMarketPlaceCourseCompletions { get; set; }

        /// <summary>
        /// Gets or sets the list of courses from an external content provider with its import count
        /// </summary>
        public Dictionary<string, long> CoursesImportCountByImportContentType { get; set; }

        /// <summary>
        /// Gets or sets the list of courses from an external content provider with respective enrolled users count
        /// </summary>
        public Dictionary<string, long> CoursesEnrolledUsersCountByImportContentType { get; set; }

        /// <summary>
        /// Gets or sets the number of Organizations created
        /// </summary>
        public int TotalOrganizations { get; set; }

        /// <summary>
        /// Gets or sets the flag to know whether restrict course flag is enabled or not.
        /// </summary>
        public int IsRestrictCourseEnabled { get; set; }

        /// <summary>
        /// Gets or sets the total # of summaries generated
        /// </summary>
        public int TotalSummariesGenerated { get; set; }

        /// <summary>
        /// Gets or sets the media lessons count grouped by their format types
        /// </summary>
        public Dictionary<string, long> MediaLessonsFormatTypeCount { get; set; }

        /// <summary>
        /// Gets or sets the media assets count based on their migration status
        /// </summary>
        public Dictionary<string, long> MediaAssetsMigrationCount { get; set; }
    }
}