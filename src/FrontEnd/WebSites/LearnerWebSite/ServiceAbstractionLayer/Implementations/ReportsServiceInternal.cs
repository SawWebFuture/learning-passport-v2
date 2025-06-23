// ***********************************************************************
// <copyright file="ReportsServiceInternal.cs" company="Microsoft Corporation">
// Copyright (c) Microsoft Corporation. All rights reserved.
// </copyright>
// <summary></summary>
// ***********************************************************************

namespace Microsoft.Learning.Mlx.SAL.Implementations
{
    using System;
    using System.Collections.Generic;
    using System.Diagnostics.CodeAnalysis;
    using System.Globalization;
    using System.IO;
    using System.IO.Compression;
    using System.Linq;
    using System.Text;
    using System.Text.RegularExpressions;
    using System.Threading.Tasks;

    using CsvHelper;
    using Microsoft.AspNetCore.Http;
    using Microsoft.AspNetCore.Mvc;
    using Microsoft.Learning.Mlx.Auth;
    using Microsoft.Learning.Mlx.Commons;
    using Microsoft.Learning.Mlx.DAL;
    using Microsoft.Learning.Mlx.DAL.Contracts;
    using Microsoft.Learning.Mlx.DAL.Helpers;
    using Microsoft.Learning.Mlx.DataAccess.Entities;
    using Microsoft.Learning.Mlx.Models;
    using Microsoft.Learning.Mlx.Models.Enums;
    using Microsoft.Learning.Mlx.Models.ProfileFields;
    using Microsoft.Learning.Mlx.SAL.Helpers;
    using Microsoft.Learning.Mlx.SAL.Interfaces;

    using Newtonsoft.Json.Linq;

    /// <summary>
    /// Class ReportsServiceInternal
    /// </summary>
    /// <seealso cref="IReportsServiceInternal" />
    public class ReportsServiceInternal : IReportsServiceInternal
    {
        /// <summary>
        /// Page Size for user analytics page in admin view
        /// </summary>
        private const int UserAnalyticsDownloadPageSize = 50000;

        /// <summary>
        /// Page Size for learners in course analytics page in admin view
        /// </summary>
        private const int LearnersInCourseAnalyticsPageSize = 10000;

        /// <summary>
        /// The "text/csv" content type
        /// </summary>
        private const string ContentType = "text/csv";

        /// <summary>
        /// Default file name
        /// </summary>
        private const string DefaultFileName = "Report.csv";

        /// <summary>
        /// The string to display when course is not completed
        /// </summary>
        private const string CourseNotCompleted = "Course Not Completed";

        /// <summary>
        /// Instance of IDataAccessFactory
        /// </summary>
        private readonly IDataAccessFactory dataAccessFactory;

        /// <summary>
        /// AuthorizationManager instance used for authorization.
        /// </summary>
        private readonly AuthorizationManager authorizationManager;

        /// <summary>
        /// AccessCheck instance used for authorization.
        /// </summary>
        private readonly CommonHelper commonHelper;

        /// <summary>
        /// Instance of MaskingHelper
        /// </summary>
        private readonly MaskingHelper maskingHelper;

        /// <summary>
        /// Initializes a new instance of the <see cref="ReportsServiceInternal" /> class.
        /// </summary>
        /// <param name="dataAccessFactory">Instance of IDataAccessFactory.</param>
        /// <param name="authorizationManager">AuthorizationManager instance used for authorization.</param>
        /// <param name="commonHelper">AccessCheck instance used for CommonHelper.</param>
        /// <param name="maskingHelper">The masking helper.</param>
        public ReportsServiceInternal(
            IDataAccessFactory dataAccessFactory,
            AuthorizationManager authorizationManager,
            CommonHelper commonHelper,
            MaskingHelper maskingHelper)
        {
            this.dataAccessFactory = dataAccessFactory;
            this.authorizationManager = authorizationManager;
            this.commonHelper = commonHelper;
            this.maskingHelper = maskingHelper;
        }

        /// <summary>
        /// Downloads the categories in overview analytics.
        /// </summary>
        /// <returns>The FileContentResult.</returns>
        public FileContentResult DownloadCategoriesInOverviewAnalytics(int userId)
        {
            var categoriesData = dataAccessFactory.GetAdministratorAnalyticsInstance().GetCategoriesOverviewAnalyticsList(userId);
            return this.CsvWriterAnalytics(categoriesData, Constants.CategoriesReport);
        }

        /// <summary>
        /// Downloads the courses in category analytics.
        /// </summary>
        /// <param name="categoryId">The category identifier.</param>
        /// <param name="userId">The current user identifier.</param>
        /// <returns>The FileContentResult.</returns>
        public FileContentResult DownloadCoursesInCategoryAnalytics(int categoryId, int userId)
        {
            IAdministratorAnalytics adminAnalytics = dataAccessFactory.GetAdministratorAnalyticsInstance();
            var modulesData = adminAnalytics.GetModuleCategoryAnalyticsList(categoryId);

            var fileName = string.Format(
                            CultureInfo.CurrentCulture,
                            "{0} {1}",
                            adminAnalytics.GetFileName(categoryId, 0, true),
                            Constants.CoursesReport);

            return this.CsvWriterAnalytics(modulesData, fileName);
        }

        /// <summary>
        /// Downloads the lessons in course analytics.
        /// </summary>
        /// <param name="courseId">The course identifier.</param>
        /// <param name="userId">The current user identifier.</param>
        /// <returns>The FileContentResult.</returns>
        public FileContentResult DownloadLessonsInCourseAnalytics(int courseId, int userId)
        {
            IAdministratorAnalytics adminAnalytics = dataAccessFactory.GetAdministratorAnalyticsInstance();
            var lessonsData = adminAnalytics.GetLessonsCourseAnalyticsList(courseId);

            var fileName = string.Format(
                            CultureInfo.CurrentCulture,
                            "{0} {1}",
                            adminAnalytics.GetFileName(0, courseId, false),
                            Constants.LessonsReport);

            return this.CsvWriterAnalytics(lessonsData, fileName);
        }

        /// <summary>
        /// Downloads the quizzes in course analytics.
        /// </summary>
        /// <param name="courseId">The course identifier.</param>
        /// <param name="userId">The current user identifier.</param>
        /// <returns>The FileContentResult.</returns>
        public FileContentResult DownloadQuizzesInCourseAnalytics(int courseId, int userId)
        {
            IAdministratorAnalytics adminAnalytics = dataAccessFactory.GetAdministratorAnalyticsInstance();
            var quizData = adminAnalytics.GetQuizCourseAnalyticsList(courseId);

            var fileName = string.Format(
                            CultureInfo.CurrentCulture,
                            "{0} {1}",
                            adminAnalytics.GetFileName(0, courseId, false),
                            Constants.QuizzesReport);

            return this.CsvWriterAnalytics(quizData, fileName);
        }

        /// <summary>
        /// Downloads the learners in course analytics.
        /// </summary>
        /// <param name="courseId">The course identifier.</param>
        /// <param name="userId">The current user identifier.</param>
        /// <returns>The FileContentResult.</returns>
        public FileContentResult DownloadLearnersInCourseAnalytics(int courseId, int userId)
        {
            var selectedInstitutionTypeNames = Constants.InstitutionTypeNames.Split(',').Select(s => s.Trim()).ToArray();
            CourseDTO course = dataAccessFactory.GetCourseInstance().Get(courseId);
            int usersTotal = 0;
            int skip = 0;
            if (course.CourseRegistrationFlow != (byte)CourseRegistrationFlow.OpenToAll)
            {
                usersTotal = dataAccessFactory.GetCourseUserInstance().GetUsersCountInCourse(course.CourseID);
            }
            else if (course.CourseRegistrationFlow == (byte)CourseRegistrationFlow.OpenToAll)
            {
                usersTotal = dataAccessFactory.GetUserInstance().GetUsersCount();
            }

            IAdministratorAnalytics adminAnalytics = dataAccessFactory.GetAdministratorAnalyticsInstance();
            List<spGetCourseUsersProgressForAdmin_Result> usersData = new List<spGetCourseUsersProgressForAdmin_Result>();

            while (skip < usersTotal)
            {
                usersData.AddRange(adminAnalytics.GetLearnersCourseAnalyticsList(courseId, userId, skip, LearnersInCourseAnalyticsPageSize));
                skip += LearnersInCourseAnalyticsPageSize;
            }

            usersData = ProcessUserListForMaximumPerformanceInChildCourses(usersData);

            MemoryStream csvData = new MemoryStream();
            StreamWriter writer = new StreamWriter(csvData, Encoding.UTF8);

            if (usersData.Count > 0)
            {
                writer.Write(
                    string.Format(
                        CultureInfo.CurrentCulture,
                        "{0},{1}",
                        CultureInfo.CurrentCulture.TextInfo.ToTitleCase(selectedInstitutionTypeNames[5].ToLower()),
                        "Contact,Name,Lessons Completed,Quizzes Completed,Course Completion Percentage,Average Score,Course Completed Date Time"));

                if (ConfigHelper.ReportsIncludePiiData)
                {
                    writer.Write(",Phone,SiteRegistrationDate,CertificateDate");
                }

                writer.WriteLine();

                foreach (var data in usersData)
                {
                    if (ConfigHelper.IsProfileFieldsMaskEnabled)
                    {
                        maskingHelper.Mask(data, typeof(spGetCourseUsersProgressForAdmin_Result));
                    }

                    writer.Write(
                        string.Format(
                            CultureInfo.CurrentCulture,
                            "{0},{1},{2},{3},{4},{5},{6},{7}",
                            data.CourseName.Replace(',', ' '),
                            data.EmailAddress,
                            string.Format(CultureInfo.CurrentCulture, "{0} {1}", data.FirstName ?? string.Empty, data.LastName ?? string.Empty).Replace(',', ' '),
                            data.LessonsCompleted,
                            data.AssessmentsCompleted,
                            (data.ModuleCompletion ?? string.Empty).Replace(',', ' '),
                            (data.AverageScore ?? string.Empty).Replace(',', ' '),
                            data.CourseEndDateTime.HasValue ? data.CourseEndDateTime.Value.ToString("yyyy-MM-dd HH:mm:ss") : CourseNotCompleted));

                    if (ConfigHelper.ReportsIncludePiiData)
                    {
                        writer.Write(
                            string.Format(
                            CultureInfo.CurrentCulture,
                            ",{0},{1},{2}",
                            (data.Phone ?? string.Empty).Replace(',', ' '),
                            data.SiteRegistrationDate == default ? string.Empty : data.SiteRegistrationDate.ToString("yyyy-MM-dd"),
                            data.CertificateDate.HasValue ? data.CertificateDate.Value.ToString("yyyy-MM-dd") : "Not Certified"));
                    }

                    writer.WriteLine();
                }
            }

            this.CloseAndFlushStreamWriter(writer, csvData);

            var fileName = string.Format(
                            CultureInfo.CurrentCulture,
                            "{0} {1}",
                            adminAnalytics.GetFileName(0, courseId, false),
                            Constants.LearnersReport);

            return this.PopulateCsvInResponse(csvData, fileName);
        }

        /// <summary>
        /// Downloads the learner report card data.
        /// </summary>
        /// <param name="userId">The user identifier.</param>
        /// <returns>The FileContentResult.</returns>
        public async Task<FileContentResult> DownloadLearnerReportCardDataAsync(int userId)
        {
            var institutionTypeNames = Constants.InstitutionTypeNames.Split(',').Select(s => s.Trim()).ToArray();

            // This is used at many places in this function, so storing in local variable.
            string institutionType5 = CultureInfo.CurrentCulture.TextInfo.ToTitleCase(institutionTypeNames[5].ToLower());

            var usersData = dataAccessFactory.GetAdministratorAnalyticsInstance().GetLearnerReportCardData(userId);
            HashSet<int> blockedCourseIds = commonHelper.GetBlockedCourses(this.dataAccessFactory.GetCourseInstance().GetCoursesDataForBlockedCoursesList(userId));
            List<CommonModel> courseListWithPriority = CommonHelper.GetUniqueCourseListWithMaxPriority(
                (await this.dataAccessFactory.GetCourseInstance().GetCoursesForUserAsync(userId)).ToList(),
                await this.dataAccessFactory.GetGroupInstance().GetCoursePrioritiesForUserAsync(userId));

            Dictionary<int, CoursePriority> coursePriorityMap = new Dictionary<int, CoursePriority>();
            courseListWithPriority.ForEach(course => coursePriorityMap.Add(course.Id, course.Priority));

            foreach (LearnerReportCardModuleDetails learnerReportCardModuleDetail in usersData)
            {
                if (blockedCourseIds.Contains(learnerReportCardModuleDetail.ModuleId))
                {
                    learnerReportCardModuleDetail.IsBlocked = true;
                }

                learnerReportCardModuleDetail.CoursePriority = coursePriorityMap[learnerReportCardModuleDetail.ModuleId].ToString();
            }

            var user = dataAccessFactory.GetUserInstance().Get(userId);

            MemoryStream csvData = new MemoryStream();
            StreamWriter writer = new StreamWriter(csvData, Encoding.UTF8);

            // Fetch User extended profile field names 
            // List<DBProfileField> storedProfileFields = dataAccessFactory.GetOrganizationConfigInstance().GetProfileFields(ServiceHelper.GetUniqueIdName());
            List<ProfileField> storedProfileFields = await dataAccessFactory.GetOrganizationConfigNewInstance().GetProfileFieldsAsync(1, ServiceHelper.GetUniqueIdName());
            JObject userCustomProfile = null;

            string header = string.Format(
                                    CultureInfo.CurrentCulture,
                                    "{0},{1},{2}",
                                    LocResources.GlobalResource.FirstName,
                                    LocResources.GlobalResource.LastName,
                                    ServiceHelper.GetUniqueIdName());

            string extendedProfileValue = string.Empty;

            // Fetch the extended profile field names and value, if value is null dont display header also
            if (!string.IsNullOrWhiteSpace(user.CustomProfileFields))
            {
                userCustomProfile = JObject.Parse(user.CustomProfileFields);
                foreach (KeyValuePair<string, JToken> customProfileDataField in userCustomProfile)
                {
                    string tempExtendedProfileValue = string.Empty;
                    if (customProfileDataField.Value is JArray)
                    {
                        tempExtendedProfileValue = string.Join(";", customProfileDataField.Value);
                    }
                    else
                    {
                        tempExtendedProfileValue = customProfileDataField.Value.ToObject<string>();
                    }

                    if (!string.IsNullOrWhiteSpace(tempExtendedProfileValue))
                    {
                        bool profileFieldExists = false;
                        foreach (var storedProfileField in storedProfileFields)
                        {
                            if (storedProfileField.MappingId == int.Parse(customProfileDataField.Key))
                            {
                                profileFieldExists = true;
                                header = string.Format(CultureInfo.CurrentCulture, "{0},{1}", header, storedProfileField.Name[0].Value);
                                break;
                            }
                        }
                        //// Write this value only if the corresponding field name exists in the org config in the system
                        if (profileFieldExists)
                        {
                            extendedProfileValue = string.Format(CultureInfo.CurrentCulture, "{0}{1},", extendedProfileValue, tempExtendedProfileValue);
                        }
                    }
                }
            }

            if (ConfigHelper.IsProfileFieldsMaskEnabled)
            {
                maskingHelper.Mask(user, typeof(MLXUser));
            }

            await writer.WriteLineAsync(header);
            await writer.WriteAsync(
                        string.Format(
                            CultureInfo.CurrentCulture,
                            "{0},{1},{2},",
                            (user.FirstName ?? string.Empty).Replace(',', ' '),
                            (user.LastName ?? string.Empty).Replace(',', ' '),
                            (user.EmailAddress ?? string.Empty).Replace(',', ' ')));

            if (!string.IsNullOrWhiteSpace(extendedProfileValue))
            {
                await writer.WriteLineAsync(extendedProfileValue);
            }

            await writer.WriteLineAsync();

            if (usersData.Count > 0)
            {
                await writer.WriteLineAsync();
                await writer.WriteLineAsync(
                    string.Format(
                        CultureInfo.CurrentCulture,
                        LocResources.GlobalResource.ReportCardCoursesProgressDataColumns,
                        institutionType5,
                        institutionType5));

                foreach (var data in usersData)
                {
                    string coursePriority = null;
                    switch ((CoursePriority)Enum.Parse(typeof(CoursePriority), data.CoursePriority))
                    {
                        case CoursePriority.Required:
                            coursePriority = LocResources.GlobalResource.Required;
                            break;

                        case CoursePriority.Recommended:
                            coursePriority = LocResources.GlobalResource.Recommended;
                            break;

                        case CoursePriority.Optional:
                            coursePriority = LocResources.GlobalResource.Optional;
                            break;

                        default:
                            coursePriority = LocResources.GlobalResource.Default;
                            break;
                    }

                    await writer.WriteLineAsync(
                        string.Format(
                            CultureInfo.CurrentCulture,
                            "{0},{1},{2},{3},{4},{5},{6}",
                            (data.IsBlocked ? LocResources.GlobalResource.Locked : LocResources.GlobalResource.Unlocked).Replace(',', ' '),
                            (data.ModuleName ?? string.Empty).Replace(',', ' '),
                            (data.ModuleCompletionPercentage.ToString("F2") ?? string.Empty).Replace(',', ' '),
                            (data.AverageQuizScorePercentage ?? string.Empty).Replace(',', ' '),
                            data.EnrolledOn,
                            data.CompletedOn,
                            (data.NumberOfQuizzesTaken.ToString() ?? string.Empty).Replace(',', ' '),
                            coursePriority.Replace(',', ' ')));
                }
            }

            ILearnerModuleProgress learnerModuleProgress = dataAccessFactory.GetLearnerModuleProgressInstance();

            var lessonData = learnerModuleProgress.GetLessonProgressForUser(userId);
            if (lessonData.Count > 0)
            {
                await writer.WriteLineAsync();
                await writer.WriteLineAsync(
                    string.Format(
                        CultureInfo.CurrentCulture,
                        LocResources.GlobalResource.ReportCardLessonsProgressDataColumns,
                        institutionType5));

                foreach (var data in lessonData)
                {
                    await writer.WriteLineAsync(
                        string.Format(
                            CultureInfo.CurrentCulture,
                            "{0},{1},{2},{3}",
                            (data.CourseName ?? string.Empty).Replace(',', ' '),
                            (data.Title ?? string.Empty).Replace(',', ' '),
                            data.IsCompleted,
                            data.CompletedDate.HasValue ? data.CompletedDate.Value.ToString(Constants.CSVDateFormatter) : Constants.NotApplicableSP));
                }
            }

            var quizData = learnerModuleProgress.GetQuizProgressForUser(userId);
            if (quizData.Count > 0)
            {
                await writer.WriteLineAsync();
                await writer.WriteLineAsync(
                    string.Format(
                        CultureInfo.CurrentCulture,
                        LocResources.GlobalResource.ReportCardQuizzesProgressDataColumns,
                        institutionType5));

                foreach (var data in quizData)
                {
                    await writer.WriteLineAsync(
                        string.Format(
                            CultureInfo.CurrentCulture,
                            "{0},{1},{2},{3},{4}",
                            (data.CourseName ?? string.Empty).Replace(',', ' '),
                            (data.Title ?? string.Empty).Replace(',', ' '),
                            data.Score,
                            data.IsCompleted,
                            data.CompletedDate.HasValue ? data.CompletedDate.Value.ToString(Constants.CSVDateFormatter) : Constants.NotApplicableSP));
                }
            }

            var quizAnswersData = dataAccessFactory.GetLearnerKCAnswersInstance().GetLearnerKCAnswerDetails(userId);
            if (quizAnswersData.Count > 0)
            {
                await writer.WriteLineAsync();
                await writer.WriteLineAsync(
                    string.Format(
                        CultureInfo.CurrentCulture,
                        LocResources.GlobalResource.ReportCardQuizQuestionsProgressDataColumns,
                        institutionType5));

                foreach (var data in quizAnswersData)
                {
                    await writer.WriteLineAsync(
                        string.Format(
                            CultureInfo.CurrentCulture,
                            "{0},{1},{2},{3}",
                            (data.CourseName ?? string.Empty).Replace(',', ' '),
                            (data.QuizTitle ?? string.Empty).Replace(',', ' '),
                            (data.Question ?? string.Empty).Replace(',', ' '),
                            data.IsCorrectAnswer));
                }
            }

            var orgs = dataAccessFactory.GetOrgAdminInstance().GetOrgNamesForOrgAdmin(userId);
            if (orgs.Count > 0)
            {
                await writer.WriteLineAsync();
                await writer.WriteLineAsync(
                    string.Format(
                        CultureInfo.CurrentCulture,
                        LocResources.GlobalResource.ReportCardWhereUserIsAdministrator,
                        CultureInfo.CurrentCulture.TextInfo.ToTitleCase(institutionTypeNames[0].ToLower())));

                foreach (string org in orgs)
                {
                    await writer.WriteLineAsync((org ?? string.Empty).Replace(',', ' '));
                }
            }

            var groups = dataAccessFactory.GetGroupAdminInstance().GetGroupNamesForGroupAdmin(userId);
            if (groups.Count > 0)
            {
                await writer.WriteLineAsync();
                await writer.WriteLineAsync(
                    string.Format(
                        CultureInfo.CurrentCulture,
                        LocResources.GlobalResource.ReportCardWhereUserIsAdministrator,
                        "Groups"));

                foreach (string group in groups)
                {
                    await writer.WriteLineAsync((group ?? string.Empty).Replace(',', ' '));
                }
            }

            var offers = dataAccessFactory.GetOfferAdminInstance().GetOfferNamesForOfferAdmin(userId);
            if (offers.Count > 0)
            {
                await writer.WriteLineAsync();
                await writer.WriteLineAsync(
                    string.Format(
                        CultureInfo.CurrentCulture,
                        LocResources.GlobalResource.ReportCardWhereUserIsAdministrator,
                        CultureInfo.CurrentCulture.TextInfo.ToTitleCase(institutionTypeNames[2].ToLower())));

                foreach (string offer in offers)
                {
                    await writer.WriteLineAsync((offer ?? string.Empty).Replace(',', ' '));
                }
            }

            var courses = dataAccessFactory.GetCourseAdminInstance().GetCourseNamesForCourseAdmin(userId);
            if (courses.Count > 0)
            {
                await writer.WriteLineAsync();
                await writer.WriteLineAsync(
                    string.Format(
                        CultureInfo.CurrentCulture,
                        LocResources.GlobalResource.ReportCardWhereUserIsAdministrator,
                        CultureInfo.CurrentCulture.TextInfo.ToTitleCase(institutionTypeNames[4].ToLower())));

                foreach (string course in courses)
                {
                    await writer.WriteLineAsync((course ?? string.Empty).Replace(',', ' '));
                }
            }

            var audits = dataAccessFactory.GetAuditLogInstance().GetAuditLogForUser(userId);
            if (audits.Count > 0)
            {
                await writer.WriteLineAsync();
                await writer.WriteLineAsync(LocResources.GlobalResource.ReportCardAuditLogDataColumns);

                foreach (var audit in audits)
                {
                    await writer.WriteLineAsync(
                        string.Format(
                            CultureInfo.CurrentCulture,
                            "{0},{1},{2},{3},{4},{5}",
                            (audit.ActionType ?? string.Empty).Replace(',', ' '),
                            (audit.ActionText ?? string.Empty).Replace(',', ' '),
                            (audit.ContextText ?? string.Empty).Replace(',', ' '),
                            audit.IsAccessDenied,
                            (audit.ErrorText ?? string.Empty).Replace(',', ' '),
                            audit.Date.ToString(Constants.CSVDateFormatter)));
                }
            }

            var lessons = dataAccessFactory.GetLessonInstance().GetLessonsCreatedByAdmin(userId);
            if (lessons.Count > 0)
            {
                await writer.WriteLineAsync();
                await writer.WriteLineAsync(LocResources.GlobalResource.ReportCardLessonCreatedHeader);
                await writer.WriteLineAsync(LocResources.GlobalResource.ReportCardLessonCreatedColumns);

                foreach (var lesson in lessons)
                {
                    await writer.WriteLineAsync(
                        string.Format(
                            CultureInfo.CurrentCulture,
                            "{0},{1}",
                            (lesson.Title ?? string.Empty).Replace(',', ' '),
                            (lesson.Description ?? string.Empty).Replace(',', ' ')));
                }
            }

            var quizzes = dataAccessFactory.GetKCInstance().GetQuizzesCreatedByAdmin(userId);
            if (quizzes.Count > 0)
            {
                await writer.WriteLineAsync();
                await writer.WriteLineAsync(LocResources.GlobalResource.ReportCardQuizCreatedHeader);
                await writer.WriteLineAsync(LocResources.GlobalResource.ReportCardQuizCreatedColumns);

                foreach (var quiz in quizzes)
                {
                    await writer.WriteLineAsync(
                        string.Format(
                            CultureInfo.CurrentCulture,
                            "{0},{1},{2},{3}",
                            (quiz.Title ?? string.Empty).Replace(',', ' '),
                            (quiz.Description ?? string.Empty).Replace(',', ' '),
                            quiz.TotalQuestions,
                            quiz.TotalScore));
                }
            }

            var questions = dataAccessFactory.GetQuestionInstance().GetQuestionsCreatedByAdmin(userId);
            if (questions.Count > 0)
            {
                await writer.WriteLineAsync();
                await writer.WriteLineAsync(LocResources.GlobalResource.ReportCardQuestionCreatedHeader);
                await writer.WriteLineAsync(LocResources.GlobalResource.ReportCardQuestionCreatedColumns);

                foreach (var question in questions)
                {
                    await writer.WriteLineAsync(
                        string.Format(
                            CultureInfo.CurrentCulture,
                            "{0},{1},{2},{3}",
                            (question.QuestionContent ?? string.Empty).Replace(',', ' '),
                            (question.Answer ?? string.Empty).Replace(',', ' '),
                            (question.AnswerOptions ?? string.Empty).Replace(',', ' '),
                            question.Weightage));
                }
            }

            IGroup groupIns = dataAccessFactory.GetGroupInstance();

            var groupsCreated = groupIns.GetGroupsCreatedByUser(userId);
            if (groupsCreated.Count > 0)
            {
                await writer.WriteLineAsync();
                await writer.WriteLineAsync(LocResources.GlobalResource.ReportCardGroupCreatedHeader);
                await writer.WriteLineAsync(LocResources.GlobalResource.ReportCardGroupCreatedColumns);

                foreach (var group in groupsCreated)
                {
                    await writer.WriteLineAsync(
                        string.Format(
                            CultureInfo.CurrentCulture,
                            "{0},{1}",
                            (group.GroupName ?? string.Empty).Replace(',', ' '),
                            (group.GroupDescription ?? string.Empty).Replace(',', ' ')));
                }
            }

            var groupUsers = groupIns.GetGroupUsersAddedByThisUser(userId);
            if (groupUsers.Count > 0)
            {
                await writer.WriteLineAsync();
                await writer.WriteLineAsync(LocResources.GlobalResource.ReportCardUsersAddedToGroupHeader);
                await writer.WriteLineAsync(LocResources.GlobalResource.ReportCardUsersAddedToGroupColumns);

                foreach (var groupUser in groupUsers)
                {
                    await writer.WriteLineAsync(
                        string.Format(
                            CultureInfo.CurrentCulture,
                            "{0},{1}",
                            (groupUser.GroupName ?? string.Empty).Replace(',', ' '),
                            groupUser.NumberOfUsers));
                }
            }

            this.CloseAndFlushStreamWriter(writer, csvData);

            var fileName = string.Format(
                            CultureInfo.CurrentCulture,
                            "{0} {1} {2}",
                            user.FirstName,
                            user.LastName,
                            Constants.LearnerReportCard);

            return this.PopulateCsvInResponse(csvData, fileName);
        }

        /// <summary>
        /// Downloads the user information for admin.
        /// </summary>
        /// <param name="courseId">The course identifier.</param>
        /// <param name="groupId">The group identifier.</param>
        /// <param name="userContact">The current user contact.</param>
        /// <param name="userRoleBitMask">The current user role bitmask.</param>
        /// <param name="skip">Starting index for database pagination</param>
        /// <param name="usersAnalyticsReportPageSize">Limiting count for database pagination</param>
        /// <returns>The FileContentResult.</returns>
        public async Task<MemoryStream> DownloadUserInfoForAdminAsync(int courseId, int groupId, string userContact, long userRoleBitMask, int skip, int usersAnalyticsReportPageSize)
        {
            MemoryStream csvData = new MemoryStream();
            StreamWriter writer = new StreamWriter(csvData, Encoding.UTF8);

            List<CommonProfileField> profileFieldList = (await dataAccessFactory
                                                        .GetOrganizationConfigNewInstance()
                                                        .GetCustomProfileFieldsAsync(Constants.DefaultOrganizationId))
                                                        .Select(x => new CommonProfileField() { Name = x.Name.FirstOrDefault().Value, MappingId = x.MappingId }).ToList();

            List<int> mappingIdList = profileFieldList.Select(x => x.MappingId).ToList();
            Dictionary<int, bool> dictCustomFields = new Dictionary<int, bool>();
            Dictionary<int, string> dictProfileFieldNames = new Dictionary<int, string>();
            dictCustomFields.Add(0, false);
            foreach (var elem in profileFieldList)
            {
                dictCustomFields.Add(elem.MappingId, true);
                dictProfileFieldNames.Add(elem.MappingId, elem.Name);
            }

            List<UserInfo> usersData = new List<UserInfo>();
            if (groupId == 0)
            {
                bool isOrgAdmin = dataAccessFactory.GetOrgAdminInstance().IsUserOrganizationAdmin(userContact);

                // Only when user is org Admin and not super admin and request corresponds to All Users i.e. CourseId = 0, groupid = 0
                // filter based on admin contact
                string adminContact = (courseId == 0 && isOrgAdmin && !authorizationManager.IsUserInRole(userRoleBitMask, Roles.SuperAdministrator)) ? userContact : null;

                usersData = dataAccessFactory.GetUserInstance().GetUsersReport(courseId, skip, usersAnalyticsReportPageSize, adminContact);
            }
            else
            {
                IGroup groupInstance = dataAccessFactory.GetGroupInstance();
                if (courseId == 0)
                {
                    usersData = groupInstance.GetGroupLearnerPerformanceGrid(groupId, skip, usersAnalyticsReportPageSize);
                }
                else
                {
                    usersData = groupInstance.GetGroupLearnerPerformanceGridInCourse(groupId, courseId, skip, usersAnalyticsReportPageSize).UserList;
                }
            }

            for (int i = 0; i < usersData.Count(); i++)
            {
                // dictColumnFields is a dictionary which contains mapping id as key and boolean value true if atleast one user has a value for custom field mapped to this mappind id. 
                // It contains value as false otherwise.
                // This logic is no longer valid. Because we have broken user download into batches.
                // One batch of users can have certain fields which can be missing in other batch.
                // For now assuming all the profile fields are present.
                dictCustomFields[0] = (usersData[i].State != null) ? true : false;
            }

            // Only write custom profile field names in case we are executing first btach.
            if (skip == 0)
            {
                foreach (var mappingId in mappingIdList)
                {
                    if (dictCustomFields[mappingId])
                    {
                        await writer.WriteAsync(
                           string.Format(
                           CultureInfo.CurrentCulture,
                           ",{0}",
                           dictProfileFieldNames[mappingId]));
                    }
                }
            }

            await writer.WriteLineAsync();

            foreach (var data in usersData)
            {
                // dictUserCustomFields is a dictionary which contains mapping id as key and the user's custom profile field value for that mapping id as the value. 
                // An entry is made in this only for those mapping ids which exist in the user's custom profile
                Dictionary<int, string> dictUserCustomFields = new Dictionary<int, string>();
                if (!string.IsNullOrWhiteSpace(data.CustomProfileFields))
                {
                    JObject userCustomProfile = JObject.Parse(data.CustomProfileFields);
                    foreach (KeyValuePair<string, JToken> customProfileDataField in userCustomProfile)
                    {
                        if (customProfileDataField.Value != null && customProfileDataField.Value.Type == JTokenType.Array)
                        {
                            JArray userMultiSelectValues = customProfileDataField.Value as JArray;
                            string multiValues = string.Join<string>(Constants.CSVMultivalueDelimeter.ToString(), userMultiSelectValues.ToObject<List<string>>());
                            dictUserCustomFields.Add(int.Parse(customProfileDataField.Key), multiValues);
                        }
                        else
                        {
                            dictUserCustomFields.Add(int.Parse(customProfileDataField.Key), customProfileDataField.Value.ToObject<string>());
                        }
                    }
                }

                if (ConfigHelper.IsProfileFieldsMaskEnabled)
                {
                    maskingHelper.Mask(data, typeof(UserInfo));
                }

                await writer.WriteAsync(
                string.Format(
                    CultureInfo.CurrentCulture,
                    "{0},{1},{2},",
                    (data.ContactInfo ?? string.Empty).Replace(',', ' '),
                    (data.FirstName ?? string.Empty).Replace(',', ' '),
                    (data.LastName ?? string.Empty).Replace(',', ' ')));

                if (groupId == 0)
                {
                    /*
                     MyGroups column is needed for all users list download inside all users/course tab
                     while inside a group, showing list of all groups the user is member of is not needed
                    */
                    await writer.WriteAsync(
                        string.Format(
                        CultureInfo.CurrentCulture,
                        "{0}",
                        data.UserGroups));

                    if (dictCustomFields[0])
                    {
                        await writer.WriteAsync(
                            string.Format(
                                CultureInfo.CurrentCulture,
                                ",{0}",
                                (data.State ?? string.Empty).Replace(',', ' ')));
                    }
                }
                else if (courseId == 0)
                {
                    await writer.WriteAsync(
                    string.Format(
                       CultureInfo.CurrentCulture,
                       "{0},{1},{2},{3},{4}",
                       (data.CourseCompletionPercentage.ToString() ?? string.Empty).Replace(',', ' '),
                       (data.CoursesCompleted.ToString() ?? string.Empty).Replace(',', ' '),
                       (data.AverageQuizScore.ToString() ?? string.Empty).Replace(',', ' '),
                       (data.CoursesEnrolled.ToString() ?? string.Empty).Replace(',', ' '),
                       (data.CertificatesReceived.ToString() ?? string.Empty).Replace(',', ' ')));
                }
                else
                {
                    await writer.WriteAsync(
                    string.Format(
                       CultureInfo.CurrentCulture,
                       "{0},{1},{2},{3},{4}",
                       (data.CourseCompletionPercentage.ToString() ?? string.Empty).Replace(',', ' '),
                       (data.CourseModuleCompleted.ToString() ?? string.Empty).Replace(',', ' '),
                       (data.TotalCourseItem.ToString() ?? string.Empty).Replace(',', ' '),
                       (data.AverageQuizScore.ToString() ?? string.Empty).Replace(',', ' '),
                       (data.CourseEndDate.ToString() ?? string.Empty).Replace(',', ' ')));
                }

                foreach (var mappingId in mappingIdList)
                {
                    if (dictCustomFields[mappingId])
                    {
                        if (dictUserCustomFields.ContainsKey(mappingId))
                        {
                            await writer.WriteAsync(
                                string.Format(
                                    CultureInfo.CurrentCulture,
                                    ",{0}",
                                    StringToCSVCell(dictUserCustomFields[mappingId] ?? string.Empty)));
                        }
                        else
                        {
                            await writer.WriteAsync(
                            string.Format(
                            CultureInfo.CurrentCulture,
                            ",{0}",
                            string.Empty.Replace(',', ' ')));
                        }
                    }
                }

                await writer.WriteLineAsync();
            }

            this.CloseAndFlushStreamWriter(writer, csvData);

            return csvData;
        }

        /// <summary>
        /// Downloads the user information for admin asynchronous helper.
        /// </summary>
        /// <param name="response">The context.</param>
        /// <param name="groupId">The group identifier.</param>
        /// <param name="courseId">The course identifier.</param>
        /// <param name="userContact">The current user contact.</param>
        /// <param name="userRoleBitMask">The current user role bitmask.</param>
        public async Task DownloadUserInfoForAdminHelperAsync(HttpResponse response, int groupId, int courseId, string userContact, long userRoleBitMask)
        {
            var fileName = string.Format(
                CultureInfo.CurrentCulture,
                "{0}_{1}_{2}_{3}{4}",
                Constants.UsersReport,
                DateTime.UtcNow.Year,
                DateTime.UtcNow.Month,
                DateTime.UtcNow.Day,
                ".csv");
            response.Clear();
            response.ContentType = "text/csv";
            response.Headers["Content-Disposition"] = "attachment; filename=" + fileName;
            response.StatusCode = StatusCodes.Status200OK;
            IUser userDAO = dataAccessFactory.GetUserInstance();
            IGroup groupInstance = dataAccessFactory.GetGroupInstance();

            using MemoryStream csvData = new MemoryStream();
            using StreamWriter writer = new StreamWriter(csvData, Encoding.UTF8);

            int totalUsers;
            if (groupId == 0)
            {
                totalUsers = userDAO.GetMLXUserTableSize();
                await writer.WriteAsync(
                    string.Format(
                        CultureInfo.InvariantCulture,
                        "{0}, {1}, {2}, {3}",
                        ServiceHelper.GetUniqueIdName(),
                        LocResources.GlobalResource.FirstName,
                        LocResources.GlobalResource.LastName,
                        LocResources.GlobalResource.MyGroups));
            }
            else
            {
                totalUsers = groupInstance.GetTotalUsersInGroup(groupId);

                if (courseId == 0)
                {
                    await writer.WriteAsync(
                        string.Format(
                            CultureInfo.InvariantCulture,
                            "{0}, {1}, {2}, {3}, {4}, {5}, {6}, {7}",
                            ServiceHelper.GetUniqueIdName(),
                            LocResources.GlobalResource.FirstName,
                            LocResources.GlobalResource.LastName,
                            LocResources.GlobalResource.CourseCompletionPercentageLearnerPerfGridHeader,
                            LocResources.GlobalResource.CoursesCompletedLearnerPerfGridHeader,
                            LocResources.GlobalResource.AverageQuizScoreLearnerPerfGridHeader,
                            LocResources.GlobalResource.CoursesEnrolledLearnerPerfGridHeader,
                            LocResources.GlobalResource.CertificatesReceivedLearnerPerfGridHeader));
                }
                else
                {
                    await writer.WriteAsync(
                        string.Format(
                            CultureInfo.InvariantCulture,
                            "{0}, {1}, {2}, {3}, {4}, {5}, {6}, {7}",
                            ServiceHelper.GetUniqueIdName(),
                            LocResources.GlobalResource.FirstName,
                            LocResources.GlobalResource.LastName,
                            LocResources.GlobalResource.CourseCompletionPercentageLearnerPerfGridHeader,
                            LocResources.GlobalResource.CourseItemsCompleted,
                            LocResources.GlobalResource.TotalCourseItems,
                            LocResources.GlobalResource.AverageQuizScoreLearnerPerfGridHeader,
                            LocResources.GlobalResource.CourseEndDate));
                }
            }

            await writer.FlushAsync();

            // Placing BOM at the beginning to file.
            byte[] byteArray = Encoding.UTF8.GetPreamble().Concat(csvData.ToArray()).ToArray();
            await response.BodyWriter.WriteAsync(byteArray);
            await response.BodyWriter.FlushAsync();

            int skip = 0;
            while (skip < totalUsers)
            {
                var memoryStream = await this.DownloadUserInfoForAdminAsync(
                    courseId,
                    groupId,
                    userContact,
                    userRoleBitMask,
                    skip,
                    UserAnalyticsDownloadPageSize);

                skip += UserAnalyticsDownloadPageSize;
                await response.BodyWriter.WriteAsync(memoryStream.ToArray());
                await response.BodyWriter.FlushAsync();
            }

            await response.CompleteAsync();
        }

        #region Download users csv from course page

        /// <inheritdoc/>
        public async Task<FileDto> GetCourseUsersCsvAsync(int courseId)
        {
            // Batch size to process at once.
            const int pageSize = 50000;
            CourseDTO course = await dataAccessFactory.GetCourseInstance().GetAsync(courseId);

            using var memoryStream = new MemoryStream();
            using var streamWriter = new StreamWriter(memoryStream, Encoding.UTF8);
            using var csvWriter = new CsvWriter(streamWriter, CultureInfo.InvariantCulture);

            // Write standard column header to the csv file.
            // Contact/Phone Number(Based in identity provider), First Name, Last Name.
            CsvWriteStandardHeaders(csvWriter);

            // Done writing header. Move to next record.
            await csvWriter.NextRecordAsync();

            // Fetch users from db in batches.
            int skip = 0;
            int totalUsers = dataAccessFactory.GetCourseUserInstance().GetCourseUsersCount(courseId);
            List<UserInfo> userInfos = new List<UserInfo>();
            while (skip < totalUsers)
            {
                userInfos.AddRange(await dataAccessFactory.GetCourseUserInstance().GetCourseUsersAsync(courseId, skip, pageSize));
                skip += pageSize;
            }

            await WriteCoursePageCsvAsync(csvWriter, userInfos);

            // Flush written content to memory stream.
            await csvWriter.FlushAsync();

            return new FileDto()
            {
                Bytes = memoryStream.ToArray(),
                FileName = $"{course.CourseName.Replace(" ", "_")}_{DateTime.UtcNow:yyyy_MM_dd}.csv"
            };
        }

        #endregion

        #region Download users csv from group page

        /// <inheritdoc/>
        public async Task<FileDto> GetGroupUsersCsvAsync(int groupId)
        {
            // Batch size to process at once.
            const int pageSize = 50000;
            GroupInfo group = this.dataAccessFactory.GetGroupInstance().Get(groupId);

            using var memoryStream = new MemoryStream();
            using var streamWriter = new StreamWriter(memoryStream, Encoding.UTF8);
            using var csvWriter = new CsvWriter(streamWriter, CultureInfo.InvariantCulture);

            // In case deployment has custom profile fields.
            List<ProfileField> cpfs =
                await dataAccessFactory.GetOrganizationConfigNewInstance().
                GetCustomProfileFieldsAsync(Constants.DefaultOrganizationId);

            await WriteGroupPageCsvHeadersAsync(csvWriter, cpfs);

            // Fetch users from db in batches.
            int skip = 0;
            int totalUsers = dataAccessFactory.GetGroupInstance().GetTotalUsersInGroup(groupId);
            List<UserInfo> userInfos = new List<UserInfo>();
            while (skip < totalUsers)
            {
                userInfos.AddRange(dataAccessFactory.GetGroupInstance().GetGroupLearnerPerformanceGrid(groupId, skip, pageSize));
                skip += pageSize;
            }

            await WriteGroupPageCsvAsync(csvWriter, userInfos, cpfs);

            // Flush written content to memory stream.
            await csvWriter.FlushAsync();

            return new FileDto()
            {
                Bytes = memoryStream.ToArray(),
                FileName = $"{group.GroupName.Replace(" ", "_")}_{DateTime.UtcNow:yyyy_MM_dd}.csv"
            };
        }

        #endregion

        #region Download users csv from group course page

        /// <inheritdoc/>
        public async Task<FileDto> GetGroupCourseUsersCsvAsync(int groupId, int courseId)
        {
            // Batch size to process at once.
            const int pageSize = 50000;
            GroupInfo group = this.dataAccessFactory.GetGroupInstance().Get(groupId);
            CourseDTO course = await dataAccessFactory.GetCourseInstance().GetAsync(courseId);

            using var memoryStream = new MemoryStream();
            using var streamWriter = new StreamWriter(memoryStream, Encoding.UTF8);
            using var csvWriter = new CsvWriter(streamWriter, CultureInfo.InvariantCulture);

            // In case deployment has custom profile fields.
            List<ProfileField> cpfs =
                await dataAccessFactory.GetOrganizationConfigNewInstance().
                GetCustomProfileFieldsAsync(Constants.DefaultOrganizationId);

            await WriteGroupCoursePageCsvHeadersAsync(csvWriter, cpfs);

            // Fetch users from db in batches.
            int skip = 0;
            IGroup groupDao = dataAccessFactory.GetGroupInstance();
            int totalUsers = groupDao.GetTotalUsersInGroup(groupId);
            List<UserInfo> userInfos = new List<UserInfo>();
            while (skip < totalUsers)
            {
                userInfos.AddRange(groupDao.GetGroupLearnerPerformanceGridInCourse(
                    groupId,
                    courseId,
                    skip,
                    pageSize).UserList);
                skip += pageSize;
            }

            await WriteGroupCoursePageCsvAsync(csvWriter, userInfos, cpfs);

            // Flush written content to memory stream.
            await csvWriter.FlushAsync();

            return new FileDto()
            {
                Bytes = memoryStream.ToArray(),
                FileName = $"{group.GroupName.Replace(" ", "_")}_{course.CourseName.Replace(" ", "_")}_{DateTime.UtcNow:yyyy_MM_dd}.csv"
            };
        }

        #endregion

        #region Download users csv all user page

        /// <inheritdoc/>
        public async Task<FileDto> GetOrganizationUsersCsvAsync(int orgId)
        {
            // Batch size to process at once.
            const int pageSize = 50000;
            OrganizationDTO org = this.dataAccessFactory.GetOrganizationInstance().GetOrganizationByIdNew(orgId);

            using var memoryStream = new MemoryStream();
            using var streamWriter = new StreamWriter(memoryStream, Encoding.UTF8);
            using var csvWriter = new CsvWriter(streamWriter, CultureInfo.InvariantCulture);

            // In case deployment has custom profile fields.
            List<ProfileField> cpfs =
                await dataAccessFactory.GetOrganizationConfigNewInstance().
                GetCustomProfileFieldsAsync(Constants.DefaultOrganizationId);

            // Write csv headers.
            await WriteAllUsersPageCsvHeadersAsync(csvWriter, cpfs);

            // Fetch users from db in batches.
            int skip = 0;
            int totalUsers = dataAccessFactory.GetUserInstance().GetOrganizationTotalUsers(orgId);
            List<UserInfo> userInfos = new List<UserInfo>();
            while (skip < totalUsers)
            {
                userInfos.AddRange(dataAccessFactory.GetUserInstance().GetOrganizationUsersInfo(orgId, skip, pageSize));
                skip += pageSize;
            }

            // Write user info details to csv.
            await WriteAllUsersPageCsvAsync(csvWriter, userInfos, cpfs);

            // Flush written content to memory stream.
            await csvWriter.FlushAsync();

            return new FileDto()
            {
                Bytes = memoryStream.ToArray(),
                FileName = $"{org.Name.Replace(" ", "_")}_{DateTime.UtcNow:yyyy_MM_dd}.csv"
            };
        }

        /// <inheritdoc/>
        public async Task<FileDto> GetUsersZipAsync()
        {
            var zipFileMemoryStream = new MemoryStream();
            using var zipArchive = new ZipArchive(zipFileMemoryStream, ZipArchiveMode.Create, leaveOpen: true);
            List<OrganizationDTO> orgs = this.dataAccessFactory.GetOrganizationInstance().ListOrganizations().ToList();

            // For each organization in current deployment.
            // Fetch csv file.
            // Add a new file in zip.
            // Copy the content of the csv file onto the new file added to the zip. 
            foreach (var org in orgs)
            {
                var file = await GetOrganizationUsersCsvAsync(org.Id);
                var zipEntry = zipArchive.CreateEntry(file.FileName);

                using var csvFileStream = new MemoryStream(file.Bytes);
                using var zipEntryStream = zipEntry.Open();
                await csvFileStream.CopyToAsync(zipEntryStream);
            }

            // Flush written content to memory stream.
            zipArchive.Dispose();

            return new FileDto()
            {
                Bytes = zipFileMemoryStream.ToArray(),
                FileName = $"UserDetails_{DateTime.UtcNow:yyyy_MM_dd}.zip"
            };
        }

        /// <inheritdoc/>
        public async Task<FileDto> GetSelectedUsersCsvAsync(List<string> contacts)
        {
            using var memoryStream = new MemoryStream();
            using var streamWriter = new StreamWriter(memoryStream, Encoding.UTF8);
            using var csvWriter = new CsvWriter(streamWriter, CultureInfo.InvariantCulture);

            // In case deployment has custom profile fields.
            List<ProfileField> cpfs =
                await dataAccessFactory.GetOrganizationConfigNewInstance().
                GetCustomProfileFieldsAsync(Constants.DefaultOrganizationId);

            // Write csv headers.
            await WriteAllUsersPageCsvHeadersAsync(csvWriter, cpfs);

            // Fetch users from db.
            List<UserInfo> userInfos = dataAccessFactory.GetUserInstance().GetSelectedUsersInfo(contacts);

            // Write user info details to csv.
            await WriteAllUsersPageCsvAsync(csvWriter, userInfos, cpfs);

            // Flush written content to memory stream.
            await csvWriter.FlushAsync();

            return new FileDto()
            {
                Bytes = memoryStream.ToArray(),
                FileName = $"UserDetails_{DateTime.UtcNow:yyyy_MM_dd}.csv"
            };
        }

        /// <inheritdoc/>
        public async Task<FileDto> GetOrganizationSelectedUsersCsvAsync(int orgId, List<string> contacts)
        {
            using var memoryStream = new MemoryStream();
            using var streamWriter = new StreamWriter(memoryStream, Encoding.UTF8);
            using var csvWriter = new CsvWriter(streamWriter, CultureInfo.InvariantCulture);
            OrganizationDTO org = this.dataAccessFactory.GetOrganizationInstance().GetOrganizationByIdNew(orgId);

            // In case deployment has custom profile fields.
            List<ProfileField> cpfs =
                await dataAccessFactory.GetOrganizationConfigNewInstance().
                GetCustomProfileFieldsAsync(Constants.DefaultOrganizationId);

            // Write csv headers.
            await WriteAllUsersPageCsvHeadersAsync(csvWriter, cpfs);

            // Fetch users from db.
            List<UserInfo> userInfos = dataAccessFactory.GetUserInstance().GetOrganizationSelectedUsersInfo(org.Id, contacts);

            // Write user info details to csv.
            await WriteAllUsersPageCsvAsync(csvWriter, userInfos, cpfs);

            // Flush written content to memory stream.
            await csvWriter.FlushAsync();

            return new FileDto()
            {
                Bytes = memoryStream.ToArray(),
                FileName = $"{org.Name.Replace(" ", "_")}_{DateTime.UtcNow:yyyy_MM_dd}.csv"
            };
        }

        #endregion

        #region Download user csv from course page: Internal

        /// <summary>
        /// Write user details to all users page csv.
        /// </summary>
        internal async Task WriteCoursePageCsvAsync(
            CsvWriter csvWriter,
            List<UserInfo> userInfos)
        {
            // Check if any user was returned.
            if (userInfos.Count > 0)
            {
                // For all the returned users.
                // Write standard fields.
                // User - Contact / Phone Number(Based in identity provider), First Name, Last Name.
                foreach (var userInfo in userInfos)
                {
                    CsvWriteStandardFields(csvWriter, userInfo, ConfigHelper.IsProfileFieldsMaskEnabled);

                    // Done writing current row. Move to next record.
                    await csvWriter.NextRecordAsync();
                }
            }
        }

        #endregion

        #region Download users csv from group page: Internal

        /// <summary>
        /// Write csv header. Group page.
        /// </summary>
        internal async Task WriteGroupPageCsvHeadersAsync(CsvWriter csvWriter, List<ProfileField> cpfs)
        {
            // Write standard column header to the csv file.
            // Contact/Phone Number(Based in identity provider), First Name, Last Name.
            CsvWriteStandardHeaders(csvWriter);

            // Add the "default" names of custom profile fields to csv header.
            if (cpfs.Count > 0)
            {
                cpfs = cpfs.OrderBy(cpf => cpf.DisplayOrder).ToList();
                CsvWriteCustomProfileFieldHeaders(csvWriter, cpfs);
            }

            // Write group csv column headers.
            //  1. CourseCompletionPercentage
            //  2. CoursesCompleted
            //  3. AverageAssessmentScore
            //  4. CoursesRegistered
            //  5. CertificatesReceived
            CsvWriteGroupHeaders(csvWriter);

            // Done writing header. Move to next record.
            await csvWriter.NextRecordAsync();
        }

        /// <summary>
        /// Write user details to group page csv.
        /// </summary>
        internal async Task WriteGroupPageCsvAsync(
            CsvWriter csvWriter,
            List<UserInfo> userInfos,
            List<ProfileField> cpfs)
        {
            // Check if any user was returned.
            if (userInfos.Count > 0)
            {
                // For all the returned users.
                // 1. Write standard fields.
                //    User - Contact / Phone Number(Based in identity provider), First Name, Last Name.
                // 2. Write user custom profile fields.
                // 3. Write group fields.
                foreach (var users in userInfos)
                {
                    CsvWriteStandardFields(csvWriter, users, ConfigHelper.IsProfileFieldsMaskEnabled);
                    CsvWriteCustomProfileFields(csvWriter, cpfs, users.CustomProfileFields);
                    CsvWriteGroupDetails(csvWriter, users);

                    // Done writing current row. Move to next record.
                    await csvWriter.NextRecordAsync();
                }
            }
        }

        #endregion

        #region Download users csv from group course page: Internal

        /// <summary>
        /// Write csv header. Group page.
        /// </summary>
        internal async Task WriteGroupCoursePageCsvHeadersAsync(CsvWriter csvWriter, List<ProfileField> cpfs)
        {
            // Write standard column header to the csv file.
            // Contact/Phone Number(Based in identity provider), First Name, Last Name.
            CsvWriteStandardHeaders(csvWriter);

            // Add the "default" names of custom profile fields to csv header.
            if (cpfs.Count > 0)
            {
                cpfs = cpfs.OrderBy(cpf => cpf.DisplayOrder).ToList();
                CsvWriteCustomProfileFieldHeaders(csvWriter, cpfs);
            }

            // Write group course csv column headers.
            //  1. CourseCompletionPercentage
            //  2. CourseItemsCompleted
            //  3. TotalCourseItems
            //  4. AverageAssessmentScore
            //  5. Completion Date
            CsvWriteGroupCourseHeaders(csvWriter);

            // Done writing header. Move to next record.
            await csvWriter.NextRecordAsync();
        }

        /// <summary>
        /// Write user details to group page csv.
        /// </summary>
        internal async Task WriteGroupCoursePageCsvAsync(
            CsvWriter csvWriter,
            List<UserInfo> userInfos,
            List<ProfileField> cpfs)
        {
            // Check if any user was returned.
            if (userInfos.Count > 0)
            {
                // For all the returned users.
                // 1. Write standard fields.
                //    User - Contact / Phone Number(Based in identity provider), First Name, Last Name.
                // 2. Write user custom profile fields.
                // 3. Write group course fields.
                foreach (var users in userInfos)
                {
                    CsvWriteStandardFields(csvWriter, users, ConfigHelper.IsProfileFieldsMaskEnabled);
                    CsvWriteCustomProfileFields(csvWriter, cpfs, users.CustomProfileFields);
                    CsvWriteGroupCourseDetails(csvWriter, users);

                    // Done writing current row. Move to next record.
                    await csvWriter.NextRecordAsync();
                }
            }
        }

        #endregion

        #region Download users csv all user page: Internal

        /// <summary>
        /// Write csv header. All users page.
        /// </summary>
        internal async Task WriteAllUsersPageCsvHeadersAsync(CsvWriter csvWriter, List<ProfileField> cpfs)
        {
            // Write standard column headers to the csv file.
            // Contact/Phone Number(Based in identity provider), First Name, Last Name.
            CsvWriteStandardHeaders(csvWriter);

            // Write group names header to the csv file.
            CsvWriteGroupNamesHeaders(csvWriter);

            // Add the "default" names of custom profile fields as csv column headers.
            if (cpfs.Count > 0)
            {
                cpfs = cpfs.OrderBy(cpf => cpf.DisplayOrder).ToList();
                CsvWriteCustomProfileFieldHeaders(csvWriter, cpfs);
            }

            // Done writing header. Move to next record.
            await csvWriter.NextRecordAsync();
        }

        /// <summary>
        /// Write user details to all users page csv.
        /// </summary>
        internal async Task WriteAllUsersPageCsvAsync(
            CsvWriter csvWriter,
            List<UserInfo> userInfos,
            List<ProfileField> cpfs)
        {
            // Check if any user was returned.
            if (userInfos.Count > 0)
            {
                // For all the returned users.
                // 1. Write standard fields.
                //    User - Contact / Phone Number(Based in identity provider), First Name, Last Name.
                // 2. User group names.
                // 3. Write user custom profile fields.
                foreach (var userInfo in userInfos)
                {
                    CsvWriteStandardFields(csvWriter, userInfo, ConfigHelper.IsProfileFieldsMaskEnabled);
                    CsvWriteGroupNamesFields(csvWriter, userInfo);
                    CsvWriteCustomProfileFields(csvWriter, cpfs, userInfo.CustomProfileFields);

                    // Done writing current row. Move to next record.
                    await csvWriter.NextRecordAsync();
                }
            }
        }

        #endregion

        /// <summary>
        /// Generic file writer.
        /// </summary>
        /// <typeparam name="T">Type of the value to be returned</typeparam>
        /// <param name="list">The Generic List of Objects to be written to the file.</param>
        /// <param name="fileName">The file name.</param>
        [ExcludeFromCodeCoverage]
        internal FileContentResult CsvWriterAnalytics<T>(List<T> list, string fileName)
        {
            MemoryStream csvData = new MemoryStream();
            StreamWriter writer = new StreamWriter(csvData, Encoding.UTF8);
            if (list.Count > 0)
            {
                foreach (var prop in list[0].GetType().GetProperties())
                {
                    writer.Write(string.Format(
                        CultureInfo.CurrentCulture,
                        "{0},",
                        Regex.Replace(prop.Name, "(\\B[A-Z])", " $1")));
                }

                writer.WriteLine();
                foreach (var data in list)
                {
                    foreach (var prop in data.GetType().GetProperties())
                    {
                        writer.Write(string.Format(
                            CultureInfo.CurrentCulture,
                            "{0},",
                            prop.GetValue(data, null).ToString()));
                    }

                    writer.WriteLine();
                }
            }

            this.CloseAndFlushStreamWriter(writer, csvData);

            return this.PopulateCsvInResponse(csvData, fileName);
        }

        /// <summary>
        /// Closes And Flushes StreamWrite.
        /// </summary>
        /// <param name="writer">The Stream Writer.</param>
        /// <param name="csvData">The Memory Stream.</param>
        [ExcludeFromCodeCoverage]
        internal void CloseAndFlushStreamWriter(StreamWriter writer, MemoryStream csvData)
        {
            writer.Flush();
            csvData.Position = 0;
        }

        /// <summary>
        /// Populates the CSV in response.
        /// </summary>
        /// <param name="csvData">The CSV data.</param>
        /// <param name="fileName">Name of the file.</param>
        /// <returns>The FileContentResult.</returns>
        [ExcludeFromCodeCoverage]
        internal FileContentResult PopulateCsvInResponse(MemoryStream csvData, string fileName)
        {
            byte[] byteArray = Encoding.UTF8.GetPreamble().Concat(csvData.ToArray()).ToArray();
            return new FileContentResult(byteArray, ContentType)
            {
                FileDownloadName = fileName ?? DefaultFileName,
            };
        }

        /// <summary>Process child course list for fetching maximum performance for each learner in list.
        /// [Important] function can be merged with another function once we merge the SP slow as well.
        /// </summary>
        /// <param name="learnerListWithCourseAnalytics">The model entity.</param>
        /// <returns>Processed list of user which contain maximum performance among all the child courses.</returns>
        internal List<spGetCourseUsersProgressForAdmin_Result> ProcessUserListForMaximumPerformanceInChildCourses(List<spGetCourseUsersProgressForAdmin_Result> learnerListWithCourseAnalytics)
        {
            Dictionary<int, spGetCourseUsersProgressForAdmin_Result> finalResultsMap = new Dictionary<int, spGetCourseUsersProgressForAdmin_Result>();
            learnerListWithCourseAnalytics.ForEach(data =>
            {
                if (finalResultsMap.ContainsKey(data.UserID))
                {
                    if (Convert.ToDouble(data.ModuleCompletion.Equals(Constants.NotApplicableSP) ? Constants.ZeroString : data.ModuleCompletion) >
                            Convert.ToDouble(finalResultsMap[data.UserID].ModuleCompletion.Equals(Constants.NotApplicableSP) ? Constants.ZeroString : finalResultsMap[data.UserID].ModuleCompletion))
                    {
                        finalResultsMap[data.UserID].ModuleCompletion = data.ModuleCompletion;
                        finalResultsMap[data.UserID].LessonsCompleted = data.LessonsCompleted;
                        finalResultsMap[data.UserID].AverageScore = data.AverageScore;

                        finalResultsMap[data.UserID].ContentLanguage = data.ContentLanguage;
                        finalResultsMap[data.UserID].AssessmentsCompleted = data.AssessmentsCompleted;
                        finalResultsMap[data.UserID].CourseEndDateTime = data.CourseEndDateTime;
                    }

                    if (data.ParentCourseId == data.CourseID)
                    {
                        finalResultsMap[data.UserID].CourseName = data.CourseName;
                    }
                }
                else
                {
                    finalResultsMap.Add(data.UserID, data);
                }
            });

            return new List<spGetCourseUsersProgressForAdmin_Result>(finalResultsMap.Values);
        }

        /// <summary>
        /// Escaping special character.
        /// </summary>
        private static string StringToCSVCell(string str)
        {
            bool mustQuote = str.Contains(",") || str.Contains("\"") || str.Contains("\r") || str.Contains("\n");
            if (mustQuote)
            {
                StringBuilder sb = new StringBuilder();
                sb.Append("\"");
                foreach (char nextChar in str)
                {
                    sb.Append(nextChar);
                    if (nextChar == '"')
                    {
                        sb.Append("\"");
                    }
                }

                sb.Append("\"");
                return sb.ToString();
            }

            return str;
        }

        /// <summary>
        /// Write standard csv headers.
        /// Contact, First Name, Last Name.
        /// </summary>
        private void CsvWriteStandardHeaders(CsvWriter csvWriter)
        {
            csvWriter.WriteField(ServiceHelper.GetUniqueIdName());
            csvWriter.WriteField(LocResources.GlobalResource.FirstName);
            csvWriter.WriteField(LocResources.GlobalResource.LastName);
        }

        /// <summary>
        /// Write group names csv headers.
        /// Contact, First Name, Last Name.
        /// </summary>
        private void CsvWriteGroupNamesHeaders(CsvWriter csvWriter)
        {
            csvWriter.WriteField(LocResources.GlobalResource.MyGroups);
        }

        /// <summary>
        /// Write custom profile field csv headers. Default names if each custom profile field.
        /// </summary>
        private void CsvWriteCustomProfileFieldHeaders(CsvWriter csvWriter, List<ProfileField> cpfs)
        {
            foreach (var cpf in cpfs)
            {
                csvWriter.WriteField(cpf.GetDefaultName());
            }
        }

        /// <summary>
        /// Write group csv headers.
        ///  1. CourseCompletionPercentage
        ///  2. CoursesCompleted
        ///  3. AverageAssessmentScore
        ///  4. CoursesRegistered
        ///  5. CertificatesReceived
        /// </summary>
        private void CsvWriteGroupHeaders(CsvWriter csvWriter)
        {
            csvWriter.WriteField(LocResources.GlobalResource.CourseCompletionPercentageLearnerPerfGridHeader);
            csvWriter.WriteField(LocResources.GlobalResource.CoursesCompletedLearnerPerfGridHeader);
            csvWriter.WriteField(LocResources.GlobalResource.AverageQuizScoreLearnerPerfGridHeader);
            csvWriter.WriteField(LocResources.GlobalResource.CoursesEnrolledLearnerPerfGridHeader);
            csvWriter.WriteField(LocResources.GlobalResource.CertificatesReceivedLearnerPerfGridHeader);
        }

        /// <summary>
        /// Write group course csv column headers.
        ///  1. CourseCompletionPercentage
        ///  2. CourseItemsCompleted
        ///  3. TotalCourseItems
        ///  4. AverageAssessmentScore
        ///  5. Completion Date
        /// </summary>
        private void CsvWriteGroupCourseHeaders(CsvWriter csvWriter)
        {
            csvWriter.WriteField(LocResources.GlobalResource.CourseCompletionPercentageLearnerPerfGridHeader);
            csvWriter.WriteField(LocResources.GlobalResource.CourseItemsCompleted);
            csvWriter.WriteField(LocResources.GlobalResource.TotalCourseItems);
            csvWriter.WriteField(LocResources.GlobalResource.AverageQuizScoreLearnerPerfGridHeader);
            csvWriter.WriteField(LocResources.GlobalResource.CourseEndDate);
        }

        /// <summary>
        /// Write standard csv fields.
        /// Contact, First Name, Last Name.
        /// </summary>
        private void CsvWriteStandardFields(CsvWriter csvWriter, UserInfo user, bool isMasked)
        {
            if (isMasked)
            {
                maskingHelper.Mask(user, typeof(UserInfo));
            }

            csvWriter.WriteField(user.ContactInfo);
            csvWriter.WriteField(user.FirstName);
            csvWriter.WriteField(user.LastName);
        }

        /// <summary>
        /// Write user groups names to csv.
        /// </summary>
        private void CsvWriteGroupNamesFields(CsvWriter csvWriter, UserInfo user)
        {
            csvWriter.WriteField(user.UserGroups);
        }

        /// <summary>
        /// Writes user custom profile fields to user csv.
        /// </summary>
        private void CsvWriteCustomProfileFields(CsvWriter csvWriter, List<ProfileField> cpfs, string userCpfs)
        {
            // Check if user has custom profile fields.
            // Make empty entries in the csv file for each custom profile field.
            if (!string.IsNullOrWhiteSpace(userCpfs))
            {
                JObject userCpfsJson = JObject.Parse(userCpfs);

                // For each custom profile field.
                // Write its value.
                // In case it is not populated, make an empty column entry in the csv file.
                foreach (var cpf in cpfs)
                {
                    userCpfsJson.TryGetValue(cpf.MappingId.ToString(), out JToken value);
                    if (value != null && value.Type != JTokenType.Null)
                    {
                        if (cpf.Type == ProfileFieldTypes.MultiselectType)
                        {
                            var multiSelectStr = string.Join(";", JArray.Parse(value.ToString()));
                            csvWriter.WriteField(multiSelectStr);
                        }
                        else
                        {
                            csvWriter.WriteField(value.ToString());
                        }
                    }
                    else
                    {
                        csvWriter.WriteField(string.Empty);
                    }
                }
            }
            else
            {
                foreach (var _ in cpfs)
                {
                    csvWriter.WriteField(string.Empty);
                }
            }
        }

        /// <summary>
        /// Writes user's group specific data to user csv.
        /// </summary>
        private void CsvWriteGroupDetails(CsvWriter csvWriter, UserInfo user)
        {
            csvWriter.WriteField(user.CourseCompletionPercentage);
            csvWriter.WriteField(user.CoursesCompleted);
            csvWriter.WriteField(user.AverageQuizScore);
            csvWriter.WriteField(user.CoursesEnrolled);
            csvWriter.WriteField(user.CertificatesReceived);
        }

        /// <summary>
        /// Writes user's group course specific data to user csv.
        /// </summary>
        private void CsvWriteGroupCourseDetails(CsvWriter csvWriter, UserInfo user)
        {
            csvWriter.WriteField(user.CourseCompletionPercentage);
            csvWriter.WriteField(user.CourseModuleCompleted);
            csvWriter.WriteField(user.TotalCourseItem);
            csvWriter.WriteField(user.AverageQuizScore);
            csvWriter.WriteField(user.CourseEndDate);
        }
    }
}
