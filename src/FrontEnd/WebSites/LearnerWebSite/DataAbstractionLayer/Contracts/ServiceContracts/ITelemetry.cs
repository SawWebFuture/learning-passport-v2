// ***********************************************************************
// <copyright file="ITelemetry.cs" company="Microsoft Corporation">
// Copyright (c) Microsoft Corporation. All rights reserved.
// </copyright>
// <summary>Tenant interface to create, update and get Tenant(organization) data</summary>
// ***********************************************************************

namespace Microsoft.Learning.Mlx.DAL.Contracts
{
    using System.Collections.Generic;

    /// <summary>
    /// Contract for Telemetry Data collection methods
    /// </summary>
    public interface ITelemetry
    {
        /// <summary>
        /// Utility to retrieve total number of users in the learner system
        /// </summary>
        /// <returns>Returns total number of users in the learner system</returns>
        int GetTotalUsers();

        /// <summary>
        /// Utility to retrieve total number of categories in the learner system
        /// </summary>
        /// <returns>Returns the total number of categories in the learner system</returns>
        int GetTotalCategories();

        /// <summary>
        /// Utility to retrieve total number of courses in the learner system grouped by course registration flow
        /// </summary>
        /// <returns>Returns the total number of courses in the learner system for each registration flow type</returns>
        (int autoEnrolledCourses, int selfEnrolledCourses, int adminEnrolledCourses) GetTotalCourses();

        /// <summary>
        /// Utility to retrieve total number of courses assigned to groups in the learning site
        /// </summary>
        /// <returns>Total number of courses assigned to groups in the learning site</returns>
        int GetTotalCoursesAssignedToGroup();

        /// <summary>
        /// Utility to retrieve the total number of lessons of each type in the learner system
        /// </summary>
        /// <returns>Returns the total number of lessons of each type in the learner system</returns>
        (int totalLessons, int videoLessons, int pdfLessons, int officeLessons, int audioLessons) GetTotalLessons();

        /// <summary>
        /// Utility to retrieve the total number of quizzes in the learner system of each type
        /// </summary>
        /// <returns>Returns the total number of quizzes of each type in the learner system</returns>
        (int practiceQuizzes, int examQuizzes) GetTotalQuizzes();

        /// <summary>
        /// Utility to retrieve the total number of questions in the learning site
        /// </summary>
        /// <returns>The total number of questions in the learning site</returns>
        int GetTotalQuestions();

        /// <summary>
        /// Utility to retrieve the average and maximum number of questions in a quiz
        /// </summary>
        /// <returns>A value tuple containing average and maximum number of questions across all quizzes in the learning site</returns>
        (double avgQuestionsInQuiz, int maxQuestionsInQuiz) GetAvgMaxQuestionsInQuiz();

        /// <summary>
        /// Utility to retrieve the total number of course completions grouped by course registration flow
        /// </summary>
        /// <returns>Returns the total number of course completions for all types of registration flows</returns>
        (long autoEnrolledCourseCompletions, long selfEnrolledCourseCompletions, long adminEnrolledCourseCompletions) GetTotalCourseCompletions();

        /// <summary>
        /// Utility to retrieve the total number of course enrollments grouped by course registration flow
        /// </summary>
        /// <returns>Returns the total number of course enrollments for all types of registration flows</returns>
        (long selfEnrolledCourseEnrollments, long adminEnrolledCourseEnrollments) GetTotalCourseEnrollments();

        /// <summary>
        /// Utility to retrieve the total number of course enrollments for auto enrolled courses
        /// </summary>
        /// <returns>Returns the total number of course enrollments for auto enrolled courses</returns>
        long GetTotalAutoEnrolledCourseEnrollments();

        /// <summary>
        /// Utility to retrieve the number of users who finished or attempted at least one lesson or a quiz in last 7 days.
        /// </summary>
        /// <returns>Number of users who finished at least one lesson or quiz in last 7 days</returns>
        int GetWeeklyTrainedUsers();

        /// <summary>
        /// Utility to retrieve the number of users who finished or attempted at least one lesson or quiz in last 30 days.
        /// </summary>
        /// <returns>Number of users who finished at least one lesson or quiz in last 30 days</returns>
        int GetMonthlyTrainedUsers();

        /// <summary>
        /// Utility to retrieve the number of users who finished or attempted at least one lesson or quiz from the beginning.
        /// </summary>
        /// <returns>Number of users who finished at least one lesson or quiz from the beginning</returns>
        int GetTotalTrainedUsers();

        /// <summary>
        /// Utility to retrieve the number of users that have completed their basic profile fields.
        /// </summary>
        /// <returns>The number of users having complete basic profile fields.</returns>
        int GetRegisteredUsers();

        /// <summary>
        /// Utility to retrieve the number of groups.
        /// </summary>
        /// <returns>The number of groups.</returns>
        int GetTotalGroups();

        /// <summary>
        /// Utility to retrieve the number smart of groups.
        /// </summary>
        /// <returns>The number of smart groups.</returns>
        int GetTotalSmartGroups();

        /// <summary>
        /// Utility to retrieve the number of generated certificates.
        /// </summary>
        /// <returns>The number of generated certificates.</returns>
        int GetTotalCertificates();

        /// <summary>
        /// Utility to retrieve the number of announcements.
        /// </summary>
        /// <returns>The number of announcements.</returns>
        int GetTotalAnnouncements();

        /// <summary>
        /// Utility to retrieve the average and maximum number of course items in a course
        /// </summary>
        /// <returns>A value tuple containing average and maximum number of items across all courses in the learning site</returns>
        (double avgItemsInCourse, int maxItemsInCourse) GetAvgMaxItemsInCourse();

        /// <summary>
        /// Utility to retrieve the average and maximum number of courses in a category
        /// </summary>
        /// <returns>A value tuple containing average and maximum number of courses across all categories in the learning site</returns>
        (double avgCoursesInCategory, int maxCoursesInCategory) GetAvgMaxCoursesInCategory();

        /// <summary>
        /// Utility to retrieve the number of custom profile fields.
        /// </summary>
        /// <returns>The number of custom profile fields.</returns>
        int GetTotalCustomProfileFields();

        /// <summary>
        /// Utility to retrieve the total number of administrators of each type
        /// </summary>
        /// <returns>A value tuple containing counts of all different types of administrators</returns>
        (int orgAdmins, int groupAdmins, int categoryAdmins, int courseAdmins, int learningPathAdmins) GetTotalAdministrators();

        /// <summary>
        /// Utility to retrieve the number of published course items and courses
        /// </summary>
        /// <returns>The number of published course items and courses</returns>
        (int publishedCourseItems, int publishedCourses) GetTotalPublishedItems();

        /// <summary>
        /// Utility to retrieve the number of certificate enabled courses
        /// </summary>
        /// <returns>The number of certificate enabled courses</returns>
        int GetTotalCertificateEnabledCourses();

        /// <summary>
        /// Utility to retrieve the number of force ordering enabled courses
        /// </summary>
        /// <returns>The number of force ordering enabled courses</returns>
        int GetTotalForceOrderingEnabledCourses();

        /// <summary>
        /// Utility to retrieve the languages enabled
        /// </summary>
        /// <returns>Languages enabled in the deployment</returns>
        string GetEnabledLanguages();

        /// <summary>
        /// Utility to retrieve total number of Learning path in the learner system
        /// </summary>
        /// <returns>Returns the total number of Learning path in the learner system</returns>
        int GetTotalLearningPaths();

        /// <summary>
        /// Utility to retrieve total number of courses referenced in Learning paths.
        /// </summary>
        /// <returns>Returns the total number of courses referenced in Learning paths.</returns>
        int GetTotalLearningPathReferencedCourses();

        /// <summary>
        /// Utility to retrieve total number of courses referenced in multiple Learning paths.
        /// </summary>
        /// <returns>Returns the total number of courses referenced in multiple Learning paths.</returns>
        int GetTotalCoursesReferencedInMultipleLearningPaths();

        /// <summary>
        /// Utility to retrieve total number of courses for which priority has been assigned.
        /// </summary>
        /// <returns>Returns the total number of courses for which priority has been assigned.</returns>
        int GetTotalCoursesWithPriorityAssigned();

        /// <summary>
        /// Utility to retrieve total number of enrollments in Learning paths.
        /// </summary>
        /// <returns>Returns the total number of enrollments in Learning paths.</returns>
        int GetTotalLearningPathEnrollments();

        /// <summary>
        /// Utility to retrieve total number of completions in Learning paths.
        /// </summary>
        /// <returns>Returns the total number of completions in Learning paths.</returns>
        int GetTotalLearningPathCompletions();

        /// <summary>
        /// Utility to retrieve the courses grouped by import content type
        /// </summary>
        /// <returns>Returns the total number of courses for all types of content</returns>
        public Dictionary<string, long> GetTotalContentMarketPlaceCourses();

        /// <summary>
        /// Utility to retrieve the total enrolled users grouped by import content type
        /// </summary>
        /// <returns>Returns the total number of enrolled users for all types of content</returns>
        public Dictionary<string, long> GetTotalContentMarketPlaceUsers();

        /// <summary>
        /// Utility to retrieve the total number of course completions grouped by import content type
        /// </summary>
        /// <returns>Returns the total number of course completions for all types of content</returns>
        public Dictionary<string, long> GetTotalContentMarketPlaceCourseCompletions();

        /// <summary>
        /// Retrieve all courses from a content provider and their import count, grouped by ImportContentType />
        /// </summary>
        /// <returns>Returns every course from a content provider with its import content type and import count</returns>
        public Dictionary<string, long> GetContentMarketplaceCoursesImportCount();

        /// <summary>
        /// Retrieve all courses from a content provider and their enrolled user count, grouped by ImportContentType
        /// </summary>
        /// <returns>Returns all courses from a content provider with respective import content type and enrolled users count</returns>
        public Dictionary<string, long> GetContentMarketplaceCoursesEnrolledUsersCount();

        /// <summary>
        /// Utility to retrieve total number of Organizations.
        /// </summary>
        /// <returns>Returns the total number of Organizations.</returns>
        int GetTotalOrganizations();

        /// <summary>
        /// Utility to retrieve flag value for restricting courses into group.
        /// </summary>
        /// <returns>Returns the flag value for restricting courses into group.
        /// 0 -> flag is set to false
        /// 1 -> flag is set to true
        /// -1 -> got error while retrieving the flag</returns>
        int IsRestrictCourseEnabled();

        /// <summary>
        /// Utility to get the total # of summaries generated
        /// </summary>
        /// <returns>The total # of summaries generated</returns>
        int GetTotalSummariesGenerated();

        /// <summary>
        /// Utility to retrieve the media lessons count grouped by their format types
        /// </summary>
        /// <returns>Returns the total number of lessons for all types of media formats</returns>
        public Dictionary<string, long> GetMediaLessonsFormatTypeCount();

        /// <summary>
        /// Utility to retrieve the media assets count based on their migration status
        /// </summary>
        /// <returns>Returns the total number of media assets based on their migration status</returns>
        public Dictionary<string, long> GetMediaAssetsMigrationCount();
    }
}