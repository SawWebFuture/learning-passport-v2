// ***********************************************************************
// <copyright file="SqlTelemetry.cs" company="Microsoft Corporation">
// Copyright (c) Microsoft Corporation. All rights reserved.
// </copyright>
// <summary>Implemenation of ITenantConfig data</summary>
// ***********************************************************************

namespace Microsoft.Learning.Mlx.DAL.Implementations
{
    using System;
    using System.Collections.Generic;
    using System.Data;
    using System.Data.SqlClient;
    using System.Linq;
    using Microsoft.Extensions.Logging;
    using Microsoft.Learning.Mlx.DAL.Contracts;
    using Microsoft.Learning.Mlx.DAL.Implementations.DatabaseImplementations;
    using Microsoft.Learning.Mlx.DataAccess.Entities;
    using Microsoft.Learning.Mlx.Diagnostics;
    using Microsoft.Learning.Mlx.Models;
    using Microsoft.Learning.Mlx.Models.ProfileFields;

    using Newtonsoft.Json;

    using static Microsoft.Learning.Mlx.Diagnostics.LoggingConstants;

    /// <summary>
    /// SQL implementation for telemetry metrics data capture
    /// </summary>
    public class SqlTelemetry : SqlCommonTask, ITelemetry
    {
        /// <summary>
        /// Logger.
        /// </summary>
        private readonly ILogger<DataAccessFactory> logger;

        /// <summary>
        /// An unordered hash set of office document file types
        /// </summary>
        private readonly HashSet<string> officeLessonTypes;

        /// <summary>
        /// Instance of IDataAccessFactory
        /// </summary>
        private readonly IDataAccessFactory dataAccessFactory;

        /// <summary>
        /// None string value to be used for empty data logging
        /// </summary>
        private readonly string noneStringValue = "none";

        /// <summary>
        /// Initializes a new instance of the <see cref="SqlTelemetry"/> class.
        /// </summary>
        /// <param name="logger">Logger.</param>
        /// <param name="dataAccessFactory">Instance of IDataAccessFactory</param>
        public SqlTelemetry(ILogger<DataAccessFactory> logger, IDataAccessFactory dataAccessFactory)
            : this(logger, null, dataAccessFactory)
        {
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="SqlTelemetry"/> class.
        /// </summary>
        /// <param name="logger">Logger.</param>
        /// <param name="context">The context.</param>
        /// <param name="dataAccessFactory">Instance of IDataAccessFactory</param>
        public SqlTelemetry(ILogger<DataAccessFactory> logger, MlxContainer context, IDataAccessFactory dataAccessFactory)
        {
            this.logger = logger;
            this.dataAccessFactory = dataAccessFactory;
            this.Init(context);
            this.officeLessonTypes = new HashSet<string>
            {
                LessonType.Doc.ToString(),
                LessonType.Docx.ToString(),
                LessonType.Ppt.ToString(),
                LessonType.Pptx.ToString(),
                LessonType.Xls.ToString(),
                LessonType.Xlsx.ToString()
            };
        }

        /// <summary>
        /// Utility to retrieve total number of users in the learner system
        /// </summary>
        /// <returns>Returns total number of users in the learner system</returns>
        public int GetTotalUsers()
        {
            try
            {
                return this.DbContext.MLXUser.Count();
            }
            catch (Exception ex)
            {
                logger.LogError(ex, LoggerHelper.PrepareLogMessage(ex, null, ScenarioTags.TelemetryAndErrorTrace));
                return -1;
            }
        }

        /// <summary>
        /// Utility to retrieve total number of categories in the learner system
        /// </summary>
        /// <returns>Returns the total number of categories in the learner system</returns>
        public int GetTotalCategories()
        {
            try
            {
                return this.DbContext.Offer.Count();
            }
            catch (Exception ex)
            {
                logger.LogError(ex, LoggerHelper.PrepareLogMessage(ex, null, ScenarioTags.TelemetryAndErrorTrace));
                return -1;
            }
        }

        /// <summary>
        /// Utility to retrieve total number of courses in the learner system grouped by course registration flow
        /// </summary>
        /// <returns>Returns the total number of courses in the learner system for each registration flow type</returns>
        public (int autoEnrolledCourses, int selfEnrolledCourses, int adminEnrolledCourses) GetTotalCourses()
        {
            try
            {
                var totalCoursesByRegistrationFlow = this.DbContext.Course.Select(x => x.CourseRegistrationFlow)
                                                                          .GroupBy(x => x)
                                                                          .ToDictionary(x => x.Key, y => y.Count());

                return (totalCoursesByRegistrationFlow.GetValueOrDefault((byte)CourseRegistrationFlow.OpenToAll),
                        totalCoursesByRegistrationFlow.GetValueOrDefault((byte)CourseRegistrationFlow.SelfSignup),
                        totalCoursesByRegistrationFlow.GetValueOrDefault((byte)CourseRegistrationFlow.AdminManaged));
            }
            catch (Exception ex)
            {
                logger.LogError(ex, LoggerHelper.PrepareLogMessage(ex, null, ScenarioTags.TelemetryAndErrorTrace));
                return (-1, -1, -1);
            }
        }

        /// <summary>
        /// Utility to retrieve total number of courses assigned to groups in the learning site
        /// </summary>
        /// <returns>Total number of courses assigned to groups in the learning site</returns>
        public int GetTotalCoursesAssignedToGroup()
        {
            try
            {
                return this.DbContext.CourseGroup.Count();
            }
            catch (Exception ex)
            {
                logger.LogError(ex, LoggerHelper.PrepareLogMessage(ex, null, ScenarioTags.TelemetryAndErrorTrace));
                return -1;
            }
        }

        /// <summary>
        /// Utility to retrieve the total number of lessons of each type in the learner system
        /// </summary>
        /// <returns>Returns the total number of lessons of each type in the learner system</returns>
        public (int totalLessons, int videoLessons, int pdfLessons, int officeLessons, int audioLessons) GetTotalLessons()
        {
            try
            {
                var totalLessonsByFileType = this.DbContext.Lesson.Select(x => ((LessonType)x.LessonType).ToString())
                                                                  .GroupBy(x => x)
                                                                  .ToDictionary(x => x.Key, y => y.Count());

                return (totalLessonsByFileType.Sum(x => x.Value),
                        totalLessonsByFileType.GetValueOrDefault(LessonType.Video.ToString()),
                        totalLessonsByFileType.GetValueOrDefault(LessonType.Pdf.ToString()),
                        totalLessonsByFileType.Where(x => this.officeLessonTypes.Any(y => x.Key.Equals(y))).Sum(x => x.Value),
                        totalLessonsByFileType.GetValueOrDefault(LessonType.Audio.ToString()));
            }
            catch (Exception ex)
            {
                logger.LogError(ex, LoggerHelper.PrepareLogMessage(ex, null, ScenarioTags.TelemetryAndErrorTrace));
                return (-1, -1, -1, -1, -1);
            }
        }

        /// <summary>
        /// Utility to retrieve the total number of quizzes in the learner system of each type
        /// </summary>
        /// <returns>Returns the total number of quizzes of each type in the learner system</returns>
        public (int practiceQuizzes, int examQuizzes) GetTotalQuizzes()
        {
            try
            {
                var totalQuizzesByType = this.DbContext.KC.Select(x => x.QuizType)
                                                          .GroupBy(x => x)
                                                          .ToDictionary(x => x.Key, y => y.Count());

                return (totalQuizzesByType.GetValueOrDefault((byte)QuizType.Practice),
                        totalQuizzesByType.GetValueOrDefault((byte)QuizType.Exam));
            }
            catch (Exception ex)
            {
                logger.LogError(ex, LoggerHelper.PrepareLogMessage(ex, null, ScenarioTags.TelemetryAndErrorTrace));
                return (-1, -1);
            }
        }

        /// <summary>
        /// Utility to retrieve the total number of questions in the learning site
        /// </summary>
        /// <returns>The total number of questions in the learning site</returns>
        public int GetTotalQuestions()
        {
            try
            {
                return this.DbContext.Question.Count();
            }
            catch (Exception ex)
            {
                logger.LogError(ex, LoggerHelper.PrepareLogMessage(ex, null, ScenarioTags.TelemetryAndErrorTrace));
                return -1;
            }
        }

        /// <summary>
        /// Utility to retrieve the average and maximum number of questions in a quiz
        /// </summary>
        /// <returns>A value tuple containing average and maximum number of questions across all quizzes in the learning site</returns>
        public (double avgQuestionsInQuiz, int maxQuestionsInQuiz) GetAvgMaxQuestionsInQuiz()
        {
            try
            {
                var questionsInQuiz = this.DbContext.KCQuestion.Select(x => x.KC.KCId)
                                                               .GroupBy(x => x)
                                                               .Select(x => x.Count())
                                                               .DefaultIfEmpty();

                return (questionsInQuiz.Average(), questionsInQuiz.Max());
            }
            catch (Exception ex)
            {
                logger.LogError(ex, LoggerHelper.PrepareLogMessage(ex, null, ScenarioTags.TelemetryAndErrorTrace));
                return (-1, -1);
            }
        }

        /// <summary>
        /// Utility to retrieve the total number of course completions grouped by course registration flow
        /// </summary>
        /// <returns>Returns the total number of course completions for all types of registration flows</returns>
        public (long autoEnrolledCourseCompletions, long selfEnrolledCourseCompletions, long adminEnrolledCourseCompletions) GetTotalCourseCompletions()
        {
            try
            {
                var courseCompletionsByRegistrationFlow = this.DbContext.LearnerCourseActivity
                        .Where(x => x.CompletionStatus == (byte)CourseCompletionStatus.Completed)
                        .Join(this.DbContext.Course, x => x.CourseID, y => y.CourseID, (lca, c) => new { c.CourseRegistrationFlow })
                        .GroupBy(x => x.CourseRegistrationFlow)
                        .ToDictionary(x => x.Key, y => y.LongCount());

                return (courseCompletionsByRegistrationFlow.GetValueOrDefault((byte)CourseRegistrationFlow.OpenToAll),
                        courseCompletionsByRegistrationFlow.GetValueOrDefault((byte)CourseRegistrationFlow.SelfSignup),
                        courseCompletionsByRegistrationFlow.GetValueOrDefault((byte)CourseRegistrationFlow.AdminManaged));
            }
            catch (Exception ex)
            {
                logger.LogError(ex, LoggerHelper.PrepareLogMessage(ex, null, ScenarioTags.TelemetryAndErrorTrace));
                return (-1, -1, -1);
            }
        }

        /// <summary>
        /// Utility to retrieve the total number of course enrollments grouped by course registration flow
        /// </summary>
        /// <returns>Returns the total number of course enrollments for all types of registration flows</returns>
        public (long selfEnrolledCourseEnrollments, long adminEnrolledCourseEnrollments) GetTotalCourseEnrollments()
        {
            try
            {
                Dictionary<byte, long> courseEnrollmentsByFlow = this.DbContext.Database.SqlQuery<EnrollmentsByRegistrationFlow>(
                    string.Concat(
                        "SELECT C.CourseRegistrationFlow, COUNT_BIG(CU.UserId) AS Enrollments FROM MSLCatalog.CourseUsers CU ",
                        "INNER JOIN MSLCatalog.Course C ON C.CourseID = CU.CourseId AND C.CourseRegistrationFlow > 1 ",
                        "GROUP BY C.CourseRegistrationFlow"))
                    .ToDictionary(x => x.CourseRegistrationFlow, y => y.Enrollments);

                return (courseEnrollmentsByFlow.GetValueOrDefault((byte)CourseRegistrationFlow.SelfSignup),
                        courseEnrollmentsByFlow.GetValueOrDefault((byte)CourseRegistrationFlow.AdminManaged));
            }
            catch (Exception ex)
            {
                logger.LogError(ex, LoggerHelper.PrepareLogMessage(ex, null, ScenarioTags.TelemetryAndErrorTrace));
                return (-1, -1);
            }
        }

        /// <summary>
        /// Utility to retrieve the total number of course enrollments for auto enrolled courses
        /// </summary>
        /// <returns>Returns the total number of course enrollments for auto enrolled courses</returns>
        public long GetTotalAutoEnrolledCourseEnrollments()
        {
            try
            {
                long publishedAutoEnrolledCourses = this.DbContext.Course.Where(x => x.CourseRegistrationFlow == (byte)CourseRegistrationFlow.OpenToAll)
                                     .Join(this.DbContext.CourseItems.Where(x => x.IsPublished), x => x.CourseID, y => y.CourseId, (c, ci) => new { c.CourseID })
                                     .Distinct()
                                     .Count();

                return this.DbContext.MLXUser.Count() * publishedAutoEnrolledCourses;
            }
            catch (Exception ex)
            {
                logger.LogError(ex, LoggerHelper.PrepareLogMessage(ex, null, ScenarioTags.TelemetryAndErrorTrace));
                return -1;
            }
        }

        /// <summary>
        /// Utility to retrieve the number of users who finished or attempted at least one lesson or a quiz in last 7 days.
        /// </summary>
        /// <returns>Number of users who finished at least one lesson or quiz in last 7 days</returns>
        public int GetWeeklyTrainedUsers()
        {
            try
            {
                DateTime weekStartDate = DateTime.Today.AddDays(-7);

                return this.DbContext.LearnerModuleProgress
                               .Where(lmp => lmp.CompletedDate > weekStartDate || lmp.AddedDate > weekStartDate)
                               .Select(lmp => lmp.UserId).Distinct().Count();
            }
            catch (Exception ex)
            {
                logger.LogError(ex, LoggerHelper.PrepareLogMessage(ex, null, ScenarioTags.TelemetryAndErrorTrace));
                return -1;
            }
        }

        /// <summary>
        /// Utility to retrieve the number of users who finished or attempted at least one lesson or quiz in last 30 days.
        /// </summary>
        /// <returns>Number of users who finished at least one lesson or quiz in last 30 days</returns>
        public int GetMonthlyTrainedUsers()
        {
            try
            {
                DateTime monthStartDate = DateTime.Today.AddDays(-30);

                return this.DbContext.LearnerModuleProgress
                             .Where(lmp => lmp.CompletedDate > monthStartDate || lmp.AddedDate > monthStartDate)
                             .Select(lmp => lmp.UserId).Distinct().Count();
            }
            catch (Exception ex)
            {
                logger.LogError(ex, LoggerHelper.PrepareLogMessage(ex, null, ScenarioTags.TelemetryAndErrorTrace));
                return -1;
            }
        }

        /// <summary>
        /// Utility to retrieve the number of users who finished or attempted at least one lesson or quiz from the beginning of time.
        /// </summary>
        /// <returns>Number of users who finished at least one lesson or quiz from the beginning of time</returns>
        public int GetTotalTrainedUsers()
        {
            try
            {
                return this.DbContext.LearnerModuleProgress
                             .Select(lmp => lmp.UserId).Distinct().Count();
            }
            catch (Exception ex)
            {
                logger.LogError(ex, LoggerHelper.PrepareLogMessage(ex, null, ScenarioTags.TelemetryAndErrorTrace));
                return -1;
            }
        }

        /// <summary>
        /// Utility to retrieve the number of users that have completed their basic profile fields.
        /// </summary>
        /// <returns>The number of users having complete basic profile fields.</returns>
        public int GetRegisteredUsers()
        {
            try
            {
                return this.DbContext.MLXUser.Count(x => (x.FirstName ?? string.Empty) != string.Empty || (x.LastName ?? string.Empty) != string.Empty);
            }
            catch (Exception ex)
            {
                logger.LogError(ex, LoggerHelper.PrepareLogMessage(ex, null, ScenarioTags.TelemetryAndErrorTrace));
                return -1;
            }
        }

        /// <summary>
        /// Utility to retrieve the number of groups.
        /// </summary>
        /// <returns>The number of groups.</returns>
        public int GetTotalGroups()
        {
            try
            {
                return this.DbContext.Group.Count();
            }
            catch (Exception ex)
            {
                logger.LogError(ex, LoggerHelper.PrepareLogMessage(ex, null, ScenarioTags.TelemetryAndErrorTrace));
                return -1;
            }
        }

        /// <summary>
        /// Utility to retrieve the number smart of groups.
        /// </summary>
        /// <returns>The number of smart groups.</returns>
        public int GetTotalSmartGroups()
        {
            try
            {
                return this.DbContext.Group.Count(x => (x.Rules ?? string.Empty) != string.Empty);
            }
            catch (Exception ex)
            {
                logger.LogError(ex, LoggerHelper.PrepareLogMessage(ex, null, ScenarioTags.TelemetryAndErrorTrace));
                return -1;
            }
        }

        /// <summary>
        /// Utility to retrieve the number of generated certificates.
        /// </summary>
        /// <returns>The number of generated certificates.</returns>
        public int GetTotalCertificates()
        {
            try
            {
                return this.DbContext.LearnerCourseActivity.Count(x => (x.CertificateUrl ?? string.Empty) != string.Empty);
            }
            catch (Exception ex)
            {
                logger.LogError(ex, LoggerHelper.PrepareLogMessage(ex, null, ScenarioTags.TelemetryAndErrorTrace));
                return -1;
            }
        }

        /// <summary>
        /// Utility to retrieve the number of announcements.
        /// </summary>
        /// <returns>The number of announcements.</returns>
        public int GetTotalAnnouncements()
        {
            try
            {
                // Get Taxonomy for notification type annoucement
                ITaxonomy taxonomy = dataAccessFactory.GetTaxonomyInstance();
                Taxonomy notificationType = taxonomy.GetTaxonomyElement(typeof(NotificationDataStructures.NotificationType).Name, Enum.GetName(typeof(NotificationDataStructures.NotificationType), NotificationDataStructures.NotificationType.Announcement));

                return this.DbContext.Notification.Count(x => x.Type == notificationType.TaxonomyId);
            }
            catch (Exception ex)
            {
                logger.LogError(ex, LoggerHelper.PrepareLogMessage(ex, null, ScenarioTags.TelemetryAndErrorTrace));
                return -1;
            }
        }

        /// <summary>
        /// Utility to retrieve the average and maximum number of course items in a course
        /// </summary>
        /// <returns>A value tuple containing average and maximum number of items across all courses in the learning site</returns>
        public (double avgItemsInCourse, int maxItemsInCourse) GetAvgMaxItemsInCourse()
        {
            try
            {
                var itemsInCourse = this.DbContext.CourseItems.Select(x => x.CourseId)
                                                              .GroupBy(x => x)
                                                              .Select(x => x.Count())
                                                              .DefaultIfEmpty();

                return (itemsInCourse.Average(), itemsInCourse.Max());
            }
            catch (Exception ex)
            {
                logger.LogError(ex, LoggerHelper.PrepareLogMessage(ex, null, ScenarioTags.TelemetryAndErrorTrace));
                return (-1, -1);
            }
        }

        /// <summary>
        /// Utility to retrieve the average and maximum number of courses in a category
        /// </summary>
        /// <returns>A value tuple containing average and maximum number of courses across all categories in the learning site</returns>
        public (double avgCoursesInCategory, int maxCoursesInCategory) GetAvgMaxCoursesInCategory()
        {
            try
            {
                var coursesInCategory = this.DbContext.OfferProduct
                                                      .Select(x => x.OfferID)
                                                      .GroupBy(x => x)
                                                      .Select(x => x.Count())
                                                      .DefaultIfEmpty();

                return (coursesInCategory.Average(), coursesInCategory.Max());
            }
            catch (Exception ex)
            {
                logger.LogError(ex, LoggerHelper.PrepareLogMessage(ex, null, ScenarioTags.TelemetryAndErrorTrace));
                return (-1, -1);
            }
        }

        /// <summary>
        /// Utility to retrieve the number of custom profile fields.
        /// </summary>
        /// <returns>The number of custom profile fields.</returns>
        public int GetTotalCustomProfileFields()
        {
            try
            {
                string customProfileFields = this.DbContext.OrganizationConfigNew.FirstOrDefault().CustomProfileFields;
                return string.IsNullOrWhiteSpace(customProfileFields) ? 0 : JsonConvert.DeserializeObject<List<ProfileField>>(customProfileFields).Count;
            }
            catch (Exception ex)
            {
                logger.LogError(ex, LoggerHelper.PrepareLogMessage(ex, null, ScenarioTags.TelemetryAndErrorTrace));
                return -1;
            }
        }

        /// <summary>
        /// Utility to retrieve the total number of administrators of each type
        /// </summary>
        /// <returns>A value tuple containing counts of all different types of administrators</returns>
        public (int orgAdmins, int groupAdmins, int categoryAdmins, int courseAdmins, int learningPathAdmins) GetTotalAdministrators()
        {
            try
            {
                var userRoles = this.DbContext.MLXUser.Select(x => x.RoleTypeBitMaskList);
                return (userRoles.Count(x => (x & 64) != 0),
                        userRoles.Count(x => (x & 16) != 0),
                        userRoles.Count(x => (x & 32) != 0),
                        userRoles.Count(x => (x & 4) != 0),
                        userRoles.Count(x => (x & 8) != 0));
            }
            catch (Exception ex)
            {
                logger.LogError(ex, LoggerHelper.PrepareLogMessage(ex, null, ScenarioTags.TelemetryAndErrorTrace));
                return (-1, -1, -1, -1, -1);
            }
        }

        /// <summary>
        /// Utility to retrieve the number of published course items and courses
        /// </summary>
        /// <returns>The number of published course items and courses</returns>
        public (int publishedCourseItems, int publishedCourses) GetTotalPublishedItems()
        {
            try
            {
                var publishedItems = this.DbContext.CourseItems.Where(x => x.IsPublished).Select(x => x.CourseId);
                return (publishedItems.Count(), publishedItems.Distinct().Count());
            }
            catch (Exception ex)
            {
                logger.LogError(ex, LoggerHelper.PrepareLogMessage(ex, null, ScenarioTags.TelemetryAndErrorTrace));
                return (-1, -1);
            }
        }

        /// <summary>
        /// Utility to retrieve the number of certificate enabled courses
        /// </summary>
        /// <returns>The number of certificate enabled courses</returns>
        public int GetTotalCertificateEnabledCourses()
        {
            try
            {
                return this.DbContext.Course.Count(x => x.CertificateStatus != (byte)CertificateStatus.NotApplicable);
            }
            catch (Exception ex)
            {
                logger.LogError(ex, LoggerHelper.PrepareLogMessage(ex, null, ScenarioTags.TelemetryAndErrorTrace));
                return -1;
            }
        }

        /// <summary>
        /// Utility to retrieve the number of force ordering enabled courses
        /// </summary>
        /// <returns>The number of force ordering enabled courses</returns>
        public int GetTotalForceOrderingEnabledCourses()
        {
            try
            {
                return this.DbContext.Course.Count(x => x.LearningFlowType == (byte)LearningFlowType.LearningFlowOrderedType);
            }
            catch (Exception ex)
            {
                logger.LogError(ex, LoggerHelper.PrepareLogMessage(ex, null, ScenarioTags.TelemetryAndErrorTrace));
                return -1;
            }
        }

        /// <summary>
        /// Utility to retrieve languages enabled in the deployment
        /// </summary>
        /// <returns>The languages enabled in the deployment</returns>
        public string GetEnabledLanguages()
        {
            try
            {
                var orgConfig = this.DbContext.OrganizationConfig.FirstOrDefault();
                OrganizationSetting settings = JsonConvert.DeserializeObject<OrganizationSetting>(orgConfig.Settings, new JsonSerializerSettings { TypeNameHandling = TypeNameHandling.None });
                return settings.LanguagesEnabled;
            }
            catch (Exception ex)
            {
                logger.LogError(ex, LoggerHelper.PrepareLogMessage(ex, null, ScenarioTags.TelemetryAndErrorTrace));
                return string.Empty;
            }
        }

        /// <summary>
        /// Utility to retrieve total number of Learning path in the learner system
        /// </summary>
        /// <returns>Returns the total number of Learning path in the learner system</returns>
        public int GetTotalLearningPaths()
        {
            try
            {
                return this.DbContext.LearningPath.Count();
            }
            catch (Exception ex)
            {
                logger.LogError(ex, LoggerHelper.PrepareLogMessage(ex, null, ScenarioTags.TelemetryAndErrorTrace));
                return -1;
            }
        }

        /// <summary>
        /// Utility to retrieve total number of courses referenced in Learning paths.
        /// </summary>
        /// <returns>Returns the total number of Lcourses referenced in Learning paths.</returns>
        public int GetTotalLearningPathReferencedCourses()
        {
            try
            {
                return this.DbContext.LearningPathCourseMap.Count();
            }
            catch (Exception ex)
            {
                logger.LogError(ex, LoggerHelper.PrepareLogMessage(ex, null, ScenarioTags.TelemetryAndErrorTrace));
                return -1;
            }
        }

        /// <summary>
        /// Utility to retrieve total number of courses referenced in multiple Learning paths.
        /// </summary>
        /// <returns>Returns the total number of Lcourses referenced in multiple Learning paths.</returns>
        public int GetTotalCoursesReferencedInMultipleLearningPaths()
        {
            try
            {
                return this.DbContext.LearningPathCourseMap
                                        .GroupBy(lpc => lpc.CourseID)
                                        .Where(group => group.Count() > 1)
                                        .Count();
            }
            catch (Exception ex)
            {
                logger.LogError(ex, LoggerHelper.PrepareLogMessage(ex, null, ScenarioTags.TelemetryAndErrorTrace));
                return -1;
            }
        }

        /// <summary>
        /// Utility to retrieve total number of courses for which priority has been assigned.
        /// </summary>
        /// <returns>Returns the total number of courses for which priority has been assigned.</returns>
        public int GetTotalCoursesWithPriorityAssigned()
        {
            try
            {
                return this.DbContext.CourseGroup
                                        .Where(cg => cg.Priority != 0)
                                        .GroupBy(cg => cg.CourseId)
                                        .Count();
            }
            catch (Exception ex)
            {
                logger.LogError(ex, LoggerHelper.PrepareLogMessage(ex, null, ScenarioTags.TelemetryAndErrorTrace));
                return -1;
            }
        }

        /// <summary>
        /// Utility to retrieve total number of enrollments in Learning paths.
        /// </summary>
        /// <returns>Returns the total number of enrollments in Learning paths.</returns>
        public int GetTotalLearningPathEnrollments()
        {
            try
            {
                return this.DbContext.LearningPathUserActivity.Count();
            }
            catch (Exception ex)
            {
                logger.LogError(ex, LoggerHelper.PrepareLogMessage(ex, null, ScenarioTags.TelemetryAndErrorTrace));
                return -1;
            }
        }

        /// <summary>
        /// Utility to retrieve total number of completions in Learning paths.
        /// </summary>
        /// <returns>Returns the total number of completions in Learning paths.</returns>
        public int GetTotalLearningPathCompletions()
        {
            try
            {
                return this.DbContext.LearningPathUserActivity.Where(lpua => lpua.CompletionStatus == 1).Count();
            }
            catch (Exception ex)
            {
                logger.LogError(ex, LoggerHelper.PrepareLogMessage(ex, null, ScenarioTags.TelemetryAndErrorTrace));
                return -1;
            }
        }

        /// <summary>
        /// Utility to retrieve the courses grouped by import content type
        /// </summary>
        /// <returns>Returns the total number of courses for all types of content</returns>
        public Dictionary<string, long> GetTotalContentMarketPlaceCourses()
        {
            Dictionary<string, long> totalCourses = GetContentMarketPlaceDictionary();

            try
            {
                var coursesByContentType = this.DbContext.Course
                        .Where(c => c.CourseRegistrationFlow > 0)
                        .GroupBy(x => x.ImportContentType)
                        .ToDictionary(x => x.Key, x => x.LongCount());

                foreach (ImportContentType type in Enum.GetValues(typeof(ImportContentType)))
                {
                    totalCourses[type.ToString()] = coursesByContentType.GetValueOrDefault((byte)type);
                }

                return totalCourses;
            }
            catch (Exception ex)
            {
                logger.LogError(ex, LoggerHelper.PrepareLogMessage(ex, null, ScenarioTags.TelemetryAndErrorTrace));
                return totalCourses;
            }
        }

        /// <inheritdoc/>
        public Dictionary<string, long> GetContentMarketplaceCoursesImportCount()
        {
            Dictionary<string, long> coursesImportCountByImportContentType = new Dictionary<string, long>();

            try
            {
                coursesImportCountByImportContentType = this.DbContext.Database.SqlQuery<ContentProviderCourseImportCountResult>(
                    string.Concat(
                        "SELECT CourseName, ImportContentType, COUNT_BIG(CourseId) AS ImportCount ",
                        "FROM [MSLCatalog].[Course] ",
                        "WHERE ImportContentType <> @selfCuratedCourseType ",
                        "GROUP BY CourseName, ImportContentType"),
                    new SqlParameter("@selfCuratedCourseType", (int)ImportContentType.UploadCoursesByFile)
                    {
                        SqlDbType = SqlDbType.Int
                    }).ToDictionary(
                        x => JsonConvert.SerializeObject(new
                        {
                            x.CourseName,
                            ImportContentType = ((ImportContentType)x.ImportContentType).ToString()
                        }),
                        y => y.ImportCount);

                // If there are no imported courses in the database, return -1 entry
                if (!coursesImportCountByImportContentType.Any())
                {
                    coursesImportCountByImportContentType[noneStringValue] = -1;
                }

                return coursesImportCountByImportContentType;
            }
            catch (Exception ex)
            {
                logger.LogError(ex, LoggerHelper.PrepareLogMessage(ex, null, ScenarioTags.TelemetryAndErrorTrace));
                return coursesImportCountByImportContentType;
            }
        }

        /// <inheritdoc/>
        public Dictionary<string, long> GetContentMarketplaceCoursesEnrolledUsersCount()
        {
            Dictionary<string, long> coursesEnrolledUsersCountByImportContentType = new Dictionary<string, long>();

            try
            {
                coursesEnrolledUsersCountByImportContentType = this.DbContext.Database.SqlQuery<ContentProviderCourseEnrollmentCountResult>(
                    string.Concat(
                        "SELECT C.CourseName, C.ImportContentType, COUNT_BIG(CU.UserId) AS EnrollmentCount ",
                        "FROM [MSLCatalog].[CourseUsers] CU ",
                        "INNER JOIN [MSLCatalog].[Course] C ON C.CourseId = CU.CourseId ",
                        "WHERE C.ImportContentType <> @selfCuratedCourseType ",
                        "GROUP BY C.CourseName, C.ImportContentType "),
                    new SqlParameter("@selfCuratedCourseType", (int)ImportContentType.UploadCoursesByFile)
                    {
                        SqlDbType = SqlDbType.Int
                    }).ToDictionary(
                        x => JsonConvert.SerializeObject(new
                        {
                            x.CourseName,
                            ImportContentType = ((ImportContentType)x.ImportContentType).ToString()
                        }),
                        y => y.EnrollmentCount);

                // If there are no imported courses in the database, return -1 entry
                if (!coursesEnrolledUsersCountByImportContentType.Any())
                {
                    coursesEnrolledUsersCountByImportContentType[noneStringValue] = -1;
                }

                return coursesEnrolledUsersCountByImportContentType;
            }
            catch (Exception ex)
            {
                logger.LogError(ex, LoggerHelper.PrepareLogMessage(ex, null, ScenarioTags.TelemetryAndErrorTrace));
                return coursesEnrolledUsersCountByImportContentType;
            }
        }

        /// <summary>
        /// Utility to retrieve the total enrolled users grouped by import content type
        /// </summary>
        /// <returns>Returns the total number of enrolled users for all types of content</returns>
        public Dictionary<string, long> GetTotalContentMarketPlaceUsers()
        {
            Dictionary<string, long> totalUsers = GetContentMarketPlaceDictionary();

            try
            {
                var courseUserByContentType = this.DbContext.CourseUsers
                        .Join(this.DbContext.Course, x => x.CourseId, y => y.CourseID, (cu, c) => new { c.ImportContentType })
                        .GroupBy(x => x.ImportContentType)
                        .ToDictionary(x => x.Key, y => y.LongCount());

                foreach (ImportContentType type in Enum.GetValues(typeof(ImportContentType)))
                {
                    totalUsers[type.ToString()] = courseUserByContentType.GetValueOrDefault((byte)type);

                    if (type == ImportContentType.UploadCoursesByFile)
                    {
                        totalUsers[type.ToString()] += GetTotalAutoEnrolledCourseEnrollments();
                    }
                }

                return totalUsers;
            }
            catch (Exception ex)
            {
                logger.LogError(ex, LoggerHelper.PrepareLogMessage(ex, null, ScenarioTags.TelemetryAndErrorTrace));
                return totalUsers;
            }
        }

        /// <summary>
        /// Utility to retrieve the total number of course completions grouped by import content type
        /// </summary>
        /// <returns>Returns the total number of course completions for all types of content</returns>
        public Dictionary<string, long> GetTotalContentMarketPlaceCourseCompletions()
        {
            Dictionary<string, long> totalCourseCompletions = GetContentMarketPlaceDictionary();

            try
            {
                var courseCompletionsByContentType = this.DbContext.LearnerCourseActivity
                        .Where(x => x.CompletionStatus == (byte)CourseCompletionStatus.Completed)
                        .Join(this.DbContext.Course, x => x.CourseID, y => y.CourseID, (lca, c) => new { c.ImportContentType })
                        .GroupBy(x => x.ImportContentType)
                        .ToDictionary(x => x.Key, y => y.LongCount());

                foreach (ImportContentType type in Enum.GetValues(typeof(ImportContentType)))
                {
                    totalCourseCompletions[type.ToString()] = courseCompletionsByContentType.GetValueOrDefault((byte)type);
                }

                return totalCourseCompletions;
            }
            catch (Exception ex)
            {
                logger.LogError(ex, LoggerHelper.PrepareLogMessage(ex, null, ScenarioTags.TelemetryAndErrorTrace));
                return totalCourseCompletions;
            }
        }

        /// <summary>
        /// Utility to retrieve total number of Organizations.
        /// </summary>
        /// <returns>Returns the total number of Organizations.</returns>
        public int GetTotalOrganizations()
        {
            try
            {
                return this.DbContext.Organization.Count();
            }
            catch (Exception ex)
            {
                logger.LogError(ex, LoggerHelper.PrepareLogMessage(ex, null, ScenarioTags.TelemetryAndErrorTrace));
                return -1;
            }
        }

        /// <summary>
        /// Utility to retrieve flag value for restricting courses into group.
        /// </summary>
        /// <returns>Returns the flag value for restricting courses into group.</returns>
        public int IsRestrictCourseEnabled()
        {
            try
            {
                OrganizationConfig currentConfig = this.DbContext.OrganizationConfig.Where(org => org.OrganizationID == 1).FirstOrDefault();
                OrganizationSetting orgSettings = JsonConvert.DeserializeObject<OrganizationSetting>(currentConfig.Settings, new JsonSerializerSettings { TypeNameHandling = TypeNameHandling.None });
                return orgSettings.RestrictedGroup == true ? 1 : 0;
            }
            catch (Exception ex)
            {
                logger.LogError(ex, LoggerHelper.PrepareLogMessage(ex, null, ScenarioTags.TelemetryAndErrorTrace));
                return -1;
            }
        }

        /// <inheritdoc/>
        public int GetTotalSummariesGenerated()
        {
            return this.DbContext.Course.Count(c => c.SummaryGenerationStatus == (int)SummaryGenerationStatus.Generated);
        }

        /// <summary>
        /// Utility to retrieve the media lessons count grouped by their format types
        /// </summary>
        /// <returns>Returns the total number of lessons for all types of media formats</returns>
        public Dictionary<string, long> GetMediaLessonsFormatTypeCount()
        {
            Dictionary<string, long> mediaLessonsFormatCount = new Dictionary<string, long>();

            try
            {
                mediaLessonsFormatCount = this.DbContext.Lesson
                                            .Where(x => x.LessonType == (int)LessonType.Audio || x.LessonType == (int)LessonType.Video)
                                            .Select(x => x.FileExtension)
                                            .GroupBy(x => x)
                                            .ToDictionary(x => x.Key, y => y.LongCount());

                return mediaLessonsFormatCount;
            }
            catch (Exception ex)
            {
                logger.LogError(ex, LoggerHelper.PrepareLogMessage(ex, null, ScenarioTags.TelemetryAndErrorTrace));
                return mediaLessonsFormatCount;
            }
        }

        /// <summary>
        /// Utility to retrieve the media assets count based on their migration status
        /// </summary>
        /// <returns>Returns the total number of media assets grouped by their migration status</returns>
        public Dictionary<string, long> GetMediaAssetsMigrationCount()
        {
            Dictionary<string, long> mediaAssetsMigrationCount = new Dictionary<string, long>();
            
            try
            {
                long migratedAssetsCount = this.DbContext.Lesson
                    .AsNoTracking()
                    .Where(x => (x.LessonType == (int)LessonType.Audio || x.LessonType == (int)LessonType.Video)
                                && !(x.PlaybackUrl == null || x.PlaybackUrl.Trim() == string.Empty))
                    .Count();

                long nonMigratedAssetsCount = this.DbContext.Lesson
                    .AsNoTracking()
                    .Where(x => (x.LessonType == (int)LessonType.Audio || x.LessonType == (int)LessonType.Video)
                                && (x.PlaybackUrl == null || x.PlaybackUrl.Trim() == string.Empty))
                    .Count();

                mediaAssetsMigrationCount["MigratedMediaAssets"] = migratedAssetsCount;
                mediaAssetsMigrationCount["NonMigratedMediaAssets"] = nonMigratedAssetsCount;

                return mediaAssetsMigrationCount;
            }
            catch (Exception ex)
            {
                logger.LogError(ex, LoggerHelper.PrepareLogMessage(ex, null, ScenarioTags.TelemetryAndErrorTrace));
                return mediaAssetsMigrationCount;
            }
        }

        /// <summary>
        /// Utility to get an initialised dictionary for Content Market Place Telemetry
        /// </summary>
        /// <returns>Returns an intialised dictionary for all types of content</returns>
        private Dictionary<string, long> GetContentMarketPlaceDictionary()
        {
            Dictionary<string, long> contentMarketPlaceDictionary = new Dictionary<string, long>();

            foreach (ImportContentType type in Enum.GetValues(typeof(ImportContentType)))
            {
                contentMarketPlaceDictionary.Add(type.ToString(), -1);
            }

            return contentMarketPlaceDictionary;
        }
    }
}
