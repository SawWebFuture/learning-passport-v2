// ***********************************************************************
// <copyright file="TelemetryHelpers.cs" company="Microsoft Corporation">
// Copyright (c) Microsoft Corporation. All rights reserved.
// </copyright>
// <summary></summary>
// ***********************************************************************

namespace TaskAutomationFunction.Helpers
{
    using System;
    using Microsoft.ApplicationInsights.Extensibility;
    using Microsoft.Extensions.Logging;
    using Microsoft.Learning.Mlx.DAL;
    using Microsoft.Learning.Mlx.DAL.Contracts;
    using Microsoft.Learning.Mlx.Models;
    using TaskAutomationFunction.Contracts;
    using TaskAutomationFunction.Services;

    /// <summary>
    /// Helpers for Capturing Telemetry data
    /// </summary>
    public class TelemetryHelpers
    {
        /// <summary>
        /// Logger.
        /// </summary>
        private readonly ILogger<TelemetryHelpers> logger;

        /// <summary>
        /// Private instance of the injected DataAccessFactory
        /// </summary>
        private readonly IDataAccessFactory dataAccessFactory;

        /// <summary>
        /// Instance of Telemetry Configuration.
        /// </summary>
        private readonly TelemetryConfiguration telemetryConfiguration;

        /// <summary>
        /// Initializes a new instance of the <see cref="TelemetryHelpers"/> class.
        /// Creates instance of <see cref="TelemetryHelpers"/> class.
        /// </summary>
        /// <param name="logger">Logger.</param>
        /// <param name="dataAccessFactory">Instance of IDataAccessFactory</param>
        /// <param name="telemetryConfiguration">Instance of TelemetryConfiguration</param>
        public TelemetryHelpers(ILogger<TelemetryHelpers> logger, IDataAccessFactory dataAccessFactory, TelemetryConfiguration telemetryConfiguration)
        {
            this.logger = logger;
            this.dataAccessFactory = dataAccessFactory;
            this.telemetryConfiguration = telemetryConfiguration;
        }

        /// <summary>
        /// Utility to collect the telemetry
        /// </summary>
        /// <returns>Returns the telemetry data object</returns>
        public TelemetryData CollectTelemetry()
        {
            ITelemetry telemetryDataProvider = dataAccessFactory.GetTelemetryInstance();
            (int autoEnrolledCourses, int selfEnrolledCourses, int adminEnrolledCourses) = telemetryDataProvider.GetTotalCourses();
            (int totalLessons, int videoLessons, int pdfLessons, int officeLessons, int audioLessons) = telemetryDataProvider.GetTotalLessons();
            (int practiceQuizzes, int examQuizzes) = telemetryDataProvider.GetTotalQuizzes();
            (double avgQuestionsInQuiz, int maxQuestionsInQuiz) = telemetryDataProvider.GetAvgMaxQuestionsInQuiz();
            (long autoEnrolledCourseCompletions, long selfEnrolledCourseCompletions, long adminEnrolledCourseCompletions) = telemetryDataProvider.GetTotalCourseCompletions();
            (long selfEnrolledCourseEnrollments, long adminEnrolledCourseEnrollments) = telemetryDataProvider.GetTotalCourseEnrollments();
            (double avgItemsInCourse, int maxItemsInCourse) = telemetryDataProvider.GetAvgMaxItemsInCourse();
            (double avgCoursesInCategory, int maxCoursesInCategory) = telemetryDataProvider.GetAvgMaxCoursesInCategory();
            (int orgAdmins, int groupAdmins, int categoryAdmins, int courseAdmins, int learningPathAdmins) = telemetryDataProvider.GetTotalAdministrators();
            (int publishedCourseItems, int publishedCourses) = telemetryDataProvider.GetTotalPublishedItems();

            return new TelemetryData
            {
                TotalUsers = telemetryDataProvider.GetTotalUsers(),
                TotalCategories = telemetryDataProvider.GetTotalCategories(),

                TotalCourses = autoEnrolledCourses + selfEnrolledCourses + adminEnrolledCourses,
                TotalAutoEnrolledCourses = autoEnrolledCourses,
                TotalSelfEnrolledCourses = selfEnrolledCourses,
                TotalAdminEnrolledCourses = adminEnrolledCourses,

                TotalCoursesAssignedToGroup = telemetryDataProvider.GetTotalCoursesAssignedToGroup(),

                TotalLessons = totalLessons,
                TotalVideoLessons = videoLessons,
                TotalPdfLessons = pdfLessons,
                TotalOfficeLessons = officeLessons,
                TotalAudioLessons = audioLessons,

                TotalQuizzes = practiceQuizzes + examQuizzes,
                TotalPracticeQuizzes = practiceQuizzes,
                TotalExamQuizzes = examQuizzes,

                TotalQuestions = telemetryDataProvider.GetTotalQuestions(),

                AvgQuestionsInQuiz = avgQuestionsInQuiz,
                MaxQuestionsInQuiz = maxQuestionsInQuiz,

                TotalAutoEnrolledCourseCompletions = autoEnrolledCourseCompletions,
                TotalSelfEnrolledCourseCompletions = selfEnrolledCourseCompletions,
                TotalAdminEnrolledCourseCompletions = adminEnrolledCourseCompletions,

                TotalAutoEnrolledCourseEnrollments = telemetryDataProvider.GetTotalAutoEnrolledCourseEnrollments(),
                TotalSelfEnrolledCourseEnrollments = selfEnrolledCourseEnrollments,
                TotalAdminEnrolledCourseEnrollments = adminEnrolledCourseEnrollments,

                CaptureTimestamp = DateTime.UtcNow,
                TotalWeeklyTrainedUsers = telemetryDataProvider.GetWeeklyTrainedUsers(),
                TotalMonthlyTrainedUsers = telemetryDataProvider.GetMonthlyTrainedUsers(),
                TotalTrainedUsers = telemetryDataProvider.GetTotalTrainedUsers(),

                TotalRegisteredUsers = telemetryDataProvider.GetRegisteredUsers(),
                TotalGroups = telemetryDataProvider.GetTotalGroups(),
                TotalSmartGroups = telemetryDataProvider.GetTotalSmartGroups(),
                TotalCertificates = telemetryDataProvider.GetTotalCertificates(),
                TotalAnnouncements = telemetryDataProvider.GetTotalAnnouncements(),

                AvgItemsInCourse = avgItemsInCourse,
                MaxItemsInCourse = maxItemsInCourse,

                AvgCoursesInCategory = avgCoursesInCategory,
                MaxCoursesInCategory = maxCoursesInCategory,

                TotalCustomProfileFields = telemetryDataProvider.GetTotalCustomProfileFields(),

                TotalOrgAdmins = orgAdmins,
                TotalGroupAdmins = groupAdmins,
                TotalCategoryAdmins = categoryAdmins,
                TotalCourseAdmins = courseAdmins,
                TotalLearningPathAdmins = learningPathAdmins,

                TotalPublishedCourseItems = publishedCourseItems,
                TotalPublishedCourses = publishedCourses,

                TotalCertificateEnabledCourses = telemetryDataProvider.GetTotalCertificateEnabledCourses(),
                TotalForceOrderingEnabledCourses = telemetryDataProvider.GetTotalForceOrderingEnabledCourses(),

                EnabledLanguages = telemetryDataProvider.GetEnabledLanguages(),
                TotalLearningPaths = telemetryDataProvider.GetTotalLearningPaths(),
                TotalLearningPathReferencedCourses = telemetryDataProvider.GetTotalLearningPathReferencedCourses(),
                TotalCoursesReferencedInMultipleLearningPaths = telemetryDataProvider.GetTotalCoursesReferencedInMultipleLearningPaths(),
                TotalCoursesWithPriorityAssigned = telemetryDataProvider.GetTotalCoursesWithPriorityAssigned(),
                TotalLearningPathEnrollments = telemetryDataProvider.GetTotalLearningPathEnrollments(),
                TotalLearningPathCompletions = telemetryDataProvider.GetTotalLearningPathCompletions(),
                TotalContentMarketPlaceCourses = telemetryDataProvider.GetTotalContentMarketPlaceCourses(),
                TotalContentMarketPlaceUsers = telemetryDataProvider.GetTotalContentMarketPlaceUsers(),
                TotalContentMarketPlaceCourseCompletions = telemetryDataProvider.GetTotalContentMarketPlaceCourseCompletions(),
                CoursesImportCountByImportContentType = telemetryDataProvider.GetContentMarketplaceCoursesImportCount(),
                CoursesEnrolledUsersCountByImportContentType = telemetryDataProvider.GetContentMarketplaceCoursesEnrolledUsersCount(),

                TotalOrganizations = telemetryDataProvider.GetTotalOrganizations(),
                IsRestrictCourseEnabled = telemetryDataProvider.IsRestrictCourseEnabled(),
                TotalSummariesGenerated = telemetryDataProvider.GetTotalSummariesGenerated(),
                MediaLessonsFormatTypeCount = telemetryDataProvider.GetMediaLessonsFormatTypeCount(),
                MediaAssetsMigrationCount = telemetryDataProvider.GetMediaAssetsMigrationCount(),
            };
        }

        /// <summary>
        /// Utility to publish the telemetry
        /// </summary>
        /// <param name="telemetryData">Telemetry data</param>
        public void PublishTelemetry(TelemetryData telemetryData)
        {
            IPublishData dataPublisherInstance = TelemetryPublishFactory.GetTelemetryPublishInstance(logger, this.telemetryConfiguration);
            dataPublisherInstance.PublishTelemetryData(telemetryData);
        }
    }
}
