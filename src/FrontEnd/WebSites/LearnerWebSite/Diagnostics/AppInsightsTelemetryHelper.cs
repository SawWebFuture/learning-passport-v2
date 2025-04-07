//-------------------------------------------------------------------------------------
// <copyright file="AppInsightsTelemetryHelper.cs" company="Microsoft Corporation">
// Copyright (c) Microsoft Corporation. All rights reserved.
// </copyright>
//-------------------------------------------------------------------------------------

namespace Microsoft.Learning.Mlx.Diagnostics
{
    using System;
    using System.Collections.Generic;
    using Microsoft.ApplicationInsights;
    using Microsoft.ApplicationInsights.Extensibility;
    using Microsoft.Learning.Mlx.Commons;
    using Microsoft.Learning.Mlx.Models;
    using Newtonsoft.Json;

    /// <summary>
    /// Helper to track app insights events
    /// </summary>
    public static class AppInsightsTelemetryHelper
    {
        /// <summary>
        /// Public variable storing the standard Telemtery Client
        /// </summary>
        public static TelemetryClient StandardTelemetryClient { get; private set; }

        /// <summary>
        /// private variable storing telemetry instance
        /// </summary>
        private static TelemetryClient telemetry;

        /// <summary>
        /// Gets singleton telemetry instance
        /// </summary>
        private static TelemetryClient CustomTelemetry
        {
            get
            {
                if (telemetry == null)
                {
                    // TODO: Move to DI
                    TelemetryConfiguration telemetryConfiguration;
                    if (string.IsNullOrWhiteSpace(ConfigHelper.AppInsightsConnectionString))
                    {
                        telemetryConfiguration = TelemetryConfiguration.CreateDefault();
                    }
                    else
                    {
                        telemetryConfiguration = TelemetryConfiguration.CreateDefault();
                        telemetryConfiguration.ConnectionString = ConfigHelper.AppInsightsConnectionString;
                    }

                    telemetry = new TelemetryClient(telemetryConfiguration);
                }

                return telemetry;
            }
        }

        /// <summary>
        /// Set the standard Telemetry Client
        /// </summary>
        /// <param name="telemetryClient">The standard telemetry client</param>
        public static void TelemetryConfigure(TelemetryClient telemetryClient)
        {
            StandardTelemetryClient = telemetryClient;
        }

        /// <summary>
        /// Track Get Course Content Event
        /// </summary>
        /// <param name="courseId">Id of the course</param>
        public static void TrackGetCourseContentEvent(int courseId)
        {
            CustomTelemetry.TrackEvent("GetCourseContent", new Dictionary<string, string>() { { "CourseId", courseId.ToString() } });
        }

        /// <summary>
        /// Track Get Courses event
        /// </summary>
        public static void TrackGetCoursesEvent()
        {
            CustomTelemetry.TrackEvent("GetCourses");
        }

        /// <summary>
        /// Track Course completion
        /// </summary>
        /// <param name="courseId">Id of the course</param>
        /// <param name="userId">Id of the user</param>
        /// <param name="userContact">Contact of the user</param>
        public static void TrackCourseCompletion(int courseId, int userId, string userContact)
        {
            CustomTelemetry.TrackEvent("Course_completion", new Dictionary<string, string>() { { "metadata", JsonConvert.SerializeObject(new Dictionary<string, string>() { { "course_id", courseId.ToString() } }) }, { "userIdHash", string.Concat(userId, "_", EncryptionHelper.GetSHA256Hash(userContact)) }, { "publishedTelemetry", bool.TrueString } });
        }

        /// <summary>
        /// Track Course certificate generation
        /// </summary>
        /// <param name="courseId">Id of the course</param>
        /// <param name="userId">Id of the user</param>
        /// <param name="userContact">Contact of the user</param>
        public static void TrackCourseCertificateGeneration(int courseId, int userId, string userContact)
        {
            CustomTelemetry.TrackEvent("Course_certificate_generation", new Dictionary<string, string>() { { "course_id", courseId.ToString() }, { "userIdHash", string.Concat(userId, "_", EncryptionHelper.GetSHA256Hash(userContact)) }, { "publishedTelemetry", bool.TrueString } });
        }

        /// <summary>
        /// Track Module completion
        /// </summary>
        /// <param name="courseId">Id of the course</param>
        /// <param name="courseItemId">Course item id</param>
        public static void TrackModuleCompletion(int courseId, int courseItemId)
        {
            CustomTelemetry.TrackEvent("ModuleCompletion", new Dictionary<string, string>() { { "CourseId", courseId.ToString() }, { "CourseItemId", courseItemId.ToString() } });
        }

        /// <summary>
        /// Tracks the events.
        /// </summary>
        /// <param name="message">The message.</param>
        public static void TrackEvents(string message)
        {
            CustomTelemetry.TrackEvent("Events", new Dictionary<string, string>() { { "message", message } });
        }

        /// <summary>
        /// Track quiz submit
        /// </summary>
        /// <param name="courseId">course id</param>
        /// <param name="quizId">quiz id</param>
        /// <param name="status">Success or Failed</param>
        public static void TrackSubmitAnswersToKC(int courseId, int quizId, Status status)
        {
            CustomTelemetry.TrackEvent(
                                    "SubmitAnswersToKC",
                                    new Dictionary<string, string>()
                                    {
                                        { "CourseId", courseId.ToString() },
                                        { "QuizId", quizId.ToString() },
                                        { "Status", status.ToString() }
                                    });
        }

        /// <summary>
        /// Track any informational message
        /// </summary>
        /// <param name="message">The informational message to be tracked</param>
        /// <param name="properties">Custom properties to be logged along with the exception</param>
        public static void TrackInfoMessage(string message, IDictionary<string, string> properties = null)
        {
            CustomTelemetry.TrackTrace(message, properties);
        }

        /// <summary>
        /// Track exception
        /// </summary>
        /// <param name="ex">The exception to be tracked</param>
        /// <param name="properties">Custom properties to be logged along with the exception</param>
        internal static void TrackException(Exception ex, IDictionary<string, string> properties = null)
        {
            CustomTelemetry.TrackException(ex, properties);
        }

        /// <summary>
        /// Flushes the application insights telemetry channel
        /// </summary>
        internal static void Flush()
        {
            CustomTelemetry.Flush();
        }
    }
}