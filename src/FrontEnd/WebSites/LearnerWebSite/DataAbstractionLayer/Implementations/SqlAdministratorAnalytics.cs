//-------------------------------------------------------------------------------------
// <copyright file="SqlAdministratorAnalytics.cs" company="Microsoft Corporation">
// Copyright (c) Microsoft Corporation. All rights reserved.
// </copyright>
//-------------------------------------------------------------------------------------

namespace Microsoft.Learning.Mlx.DAL.Implementations
{
    using System;
    using System.Collections.Generic;
    using System.Globalization;
    using System.Linq;
    using System.Net;
    using System.Threading.Tasks;
    using Microsoft.Extensions.Logging;
    using Microsoft.Learning.Mlx.Commons;
    using Microsoft.Learning.Mlx.DAL.Contracts;
    using Microsoft.Learning.Mlx.DAL.Helpers;
    using Microsoft.Learning.Mlx.DAL.Implementations.DatabaseImplementations;
    using Microsoft.Learning.Mlx.DAL.Models;
    using Microsoft.Learning.Mlx.DataAccess.Entities;
    using Microsoft.Learning.Mlx.Diagnostics;
    using Microsoft.Learning.Mlx.Models;
    using Microsoft.Learning.Mlx.Models.Enums;
    using Newtonsoft.Json;
    using static Microsoft.Learning.Mlx.Diagnostics.LoggingConstants;

    /// <summary>
    /// SQL implementation for Administrator Analytics Reports Download.
    /// </summary>
    /// <seealso cref="IAdministratorAnalytics" />
    public class SqlAdministratorAnalytics : SqlCommonTask, IAdministratorAnalytics
    {
        /// <summary>
        /// Logger.
        /// </summary>
        private static readonly ILogger<SqlAdministratorAnalytics> Logger = LoggerHelper.LoggerFactory.CreateLogger<SqlAdministratorAnalytics>();

        /// <summary>
        /// Initializes a new instance of the <see cref="SqlAdministratorAnalytics"/> class.
        /// </summary>
        public SqlAdministratorAnalytics()
             : this(null)
        {
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="SqlAdministratorAnalytics"/> class.
        /// </summary>
        /// <param name="context">Container object</param>
        public SqlAdministratorAnalytics(MlxContainer context)
        {
            this.Init(context);
        }

        /// <summary>
        /// Gets the filename.
        /// </summary>
        /// <param name="offerId">The Offer Id.</param>
        /// <param name="courseId">The Course Id.</param>
        /// <param name="isOffer">Whether is offer or course.</param>
        /// <returns>The file name.</returns>
        public string GetFileName(int offerId, int courseId, bool isOffer)
        {
            string name = string.Empty;
            if (isOffer)
            {
                name = this.DbContext.Offer.Where(x => x.OfferID == offerId).Select(x => x.OfferName).FirstOrDefault();
            }
            else
            {
                name = this.DbContext.Course.Where(x => x.CourseID == courseId).Select(x => x.CourseName).FirstOrDefault();
            }

            if (!string.IsNullOrWhiteSpace(name) && !string.IsNullOrEmpty(name))
            {
                name = name.Replace(" ", "_");
            }

            return name;
        }

        /// <summary>
        /// Gets the list of Modules in Category Analytics.
        /// </summary>
        /// <param name="offerId">The OfferId Id.</param>
        /// <returns>List of Modules Grid in Category Analytics</returns>
        public List<ModulesDetailsAnalytics> GetModuleCategoryAnalyticsList(int offerId)
        {
            // Increasing the timeout as part of the patch for performance issue with analytics. Need to revisit once analytics perf improvement changes are done.
            this.DbContext.Database.CommandTimeout = 90;
            var offer = this.DbContext.Offer.Where(x => x.OfferID == offerId).FirstOrDefault();
            if (offer == null)
            {
                throw new SangamException(ErrorResource.ErrorItemDoesNotExist, ErrorResourceCode.ErrorItemDoesNotExist, HttpStatusCode.NotFound, Severity.Minor);
            }

            var modulesData = this.DbContext.spGetModuleAnalytics(offerId).Select(data => new ModulesDetailsAnalytics()
            {
                CourseName = data.ModuleName ?? string.Empty,
                NumberOfLessons = data.Lessons,
                NumberOfQuizzes = data.Quizzes,
                CourseEnrolment = data.LearnersEnrolled,
                CourseCompletion = data.LearnersCompleted,
                CourseCompletionPercentage = data.ModuleCompletion == null ? 0.0 : Math.Round((double)data.ModuleCompletion, 2)
            }).ToList();
            return modulesData;
        }

        /// <summary>
        /// Gets the list of Categories in Overview Analytics.
        /// </summary>
        /// <param name="currentUserId">The current user id.</param>
        /// <returns>List of list of Categories Overview Analytics</returns>
        public List<CategoryDetailsAnalytics> GetCategoriesOverviewAnalyticsList(int currentUserId)
        {
            var categories = this.DbContext.spGetCategoriesDetailsReport(currentUserId).ToList();
            var categoriesData = categories.Select(data => new CategoryDetailsAnalytics()
            {
                CategoryName = data.OfferName ?? string.Empty,
                NumberOfCourses = data.TotalModules == null ? 0 : (int)data.TotalModules,
                CourseEnrolment = data.CourseEnrollments == null ? 0 : (int)data.CourseEnrollments,
                CourseCompletion = data.CourseCompletions == null ? 0 : (int)data.CourseCompletions,
                CourseCompletionPercentage = data.CourseCompletionPercentage == null ? 0.0 : Math.Round((double)data.CourseCompletionPercentage, 2)
            }).ToList();
            return categoriesData;
        }

        /// <summary>
        /// Gets the list of Lessons in Course Analytics.
        /// </summary>
        /// <param name="courseId">The Course Id.</param>
        /// <returns>List of Lessons Grid in Course Analytics</returns>
        public List<LessonAnalytics> GetLessonsCourseAnalyticsList(int courseId)
        {
            var course = this.DbContext.Course.Where(x => x.CourseID == courseId).FirstOrDefault();
            if (course == null)
            {
                throw new SangamException(ErrorResource.ErrorItemDoesNotExist, ErrorResourceCode.ErrorItemDoesNotExist, HttpStatusCode.NotFound, Severity.Minor);
            }

            var lessonsData = this.DbContext.spGetLessonAnalytics(courseId).Select(data => new LessonAnalytics()
            {
                LessonName = data.LessonName ?? string.Empty,
                LessonCompletions = data.NumberOfLearnersWhoCompletedLesson == null ? 0 : (int)data.NumberOfLearnersWhoCompletedLesson,
            }).ToList();
            return lessonsData;
        }

        /// <summary>
        /// Get Learner in course analytics with optional search.
        /// </summary>
        /// <param name="courseId">The Course Id.</param>
        /// <param name="skipRows">Number of rows to skip.</param>
        /// <param name="takeRows">Number of rows to be part of result.</param>
        /// <param name="searchTerm">Optional search term.</param>
        /// <returns>List of learner along with course analytics data.</returns>
        public List<LearnerAnalyticsDTO> GetLearnersInCourseAnalytics(int courseId, int skipRows, int takeRows, string searchTerm)
        {
            var learnersInCourseAnalytics = this.DbContext.spGetLearnersInCourseAnalytics(courseId, skipRows, takeRows, searchTerm).ToArray();
            List<LearnerAnalyticsDTO> learnerAnalyticsDTOList = learnersInCourseAnalytics.Select(learner => new LearnerAnalyticsDTO
            {
                ModuleId = learner.ModuleId,
                ModuleName = learner.ModuleName,
                ParentCourseId = learner.ParentCourseId,
                ContentLanguage = ((ContentLanguage)learner.ContentLanguage).ToString().Replace("_", "-"),
                UserID = learner.UserID,
                UserImage = learner.UserImage,
                Contact = learner.UserEmail,
                CourseCompletionPercentage = learner.CourseCompletionPercentage,
                LessonsCompleted = learner.LessonsCompleted.GetValueOrDefault(),
                QuizzesCompleted = learner.QuizzesCompleted.GetValueOrDefault(),
                AverageScore = learner.AverageScore,
                CourseCompleted = learner.CourseCompleted,
                LearnerName = learner.LearnerName
            }).ToList();

            return learnerAnalyticsDTOList;
        }

        /// <summary>
        /// Gets the list of Quizzes in Course Analytics.
        /// </summary>
        /// <param name="courseId">The Course Id.</param>
        /// <returns>List of Quizzes Grid in Course Analytics</returns>
        public List<QuizAnalytics> GetQuizCourseAnalyticsList(int courseId)
        {
            var course = this.DbContext.Course.Where(x => x.CourseID == courseId).FirstOrDefault();
            if (course == null)
            {
                throw new SangamException(ErrorResource.ErrorItemDoesNotExist, ErrorResourceCode.ErrorItemDoesNotExist, HttpStatusCode.NotFound, Severity.Minor);
            }

            var quizzesData = this.DbContext.spGetQuizAnalytics(courseId).Select(data => new QuizAnalytics()
            {
                QuizName = data.QuizName ?? string.Empty,
                NumberOfQuestions = data.TotalQuestions,
                NumberOfAttempts = data.Attempts == null ? 0 : (int)data.Attempts,
                AverageQuizScorePercentage = data.AverageScore ?? string.Empty,
                QuizDifficulty = data.QuizDifficulty ?? string.Empty
            }).ToList();
            return quizzesData;
        }

        /// <summary>
        /// Gets the learners course analytics list.
        /// </summary>
        /// <param name="courseId">The course identifier.</param>
        /// <param name="adminId">The admin identifier.</param>
        /// <param name="firstRowIndex">The first row index.</param>
        /// <param name="pageSize">The page size.</param>
        /// <returns>List of Learners in Course Analytics</returns>
        public List<spGetCourseUsersProgressForAdmin_Result> GetLearnersCourseAnalyticsList(int courseId, int adminId, int firstRowIndex, int pageSize)
        {
            return this.DbContext.spGetCourseUsersProgressForAdmin(courseId, adminId, firstRowIndex, pageSize).ToList();
        }

        /// <summary>
        /// Gets the course progress detail report for user.
        /// </summary>
        /// <param name="courseId">The course identifier.</param>
        /// <param name="userId">The user identifier.</param>
        /// <returns>List of LearnerModulesProgressDetail</returns>
        public List<LearnerModulesProgressDetail> GetLearnerCourseProgressDetails(int courseId, int userId)
        {
            return this.DbContext.spGetCourseProgressDetailReportForUser(courseId, userId)
                    .Select(data => new LearnerModulesProgressDetail()
                    {
                        Title = data.Title,
                        ModuleId = data.ItemId,
                        IsKC = data.IsKC,
                        IsCompleted = data.IsComplete == true ? "Yes" : "No",
                        Score = data.Score == null ? 0.0f : (float)data.Score.Value
                    }).ToList();
        }

        /// <summary>
        /// Gets the quiz progress detail report for user.
        /// </summary>
        /// <param name="quizId">The quiz identifier.</param>
        /// <param name="userId">The user identifier.</param>
        /// <param name="course">The course.</param>
        /// <returns>User Quiz Progress Details</returns>
        public UserQuizProgressDetails GetLearnerQuizProgressDetails(int quizId, int userId, DataAccess.Entities.Course course)
        {
            var courseItem = (from ci in this.DbContext.CourseItems
                                join kc in this.DbContext.KC
                                on ci.CourseItemId equals kc.CourseItemId
                                where kc.KCId == quizId
                                select ci).FirstOrDefault();

            if (courseItem == null)
            {
                throw new SangamException(ErrorResource.ErrorItemDoesNotExist, ErrorResourceCode.ErrorItemDoesNotExist, HttpStatusCode.NotFound, Severity.Minor);
            }

            var userQuizProgress = new UserQuizProgressDetails
            {
                QuizId = quizId,
                CourseId = course.CourseID,
                UserId = userId
            };

            var progress = this.DbContext.LearnerModuleProgress.FirstOrDefault(p => p.UserId == userId && p.CourseItemId == courseItem.CourseItemId);
            userQuizProgress.Score = (progress != null) ? progress.Score : 0.0F;

            List<DataAccess.Entities.Question> allQuestions = courseItem.KC
                                                                    .Where(x => x != null)
                                                                    .FirstOrDefault()
                                                                    .KCQuestion.Select(x => x.Question)
                                                                    .ToList();

            var learnerKCAnswers = this.DbContext.LearnerAssessmentResponses
                                                                      .Where(l => l.CourseId == course.CourseID && l.UserId == userId && l.ModuleId == quizId)
                                                                      .Select(y => y.Answer)
                                                                      .FirstOrDefault();

            List<LearnerKCAnswerModel> learnerKCAnswerDetails = JsonConvert.DeserializeObject<List<LearnerKCAnswerModel>>(learnerKCAnswers);

            //// TO DO: Change strings to boolean for IsCorrect
            userQuizProgress.ResultItems = learnerKCAnswerDetails.Join(allQuestions, arg => arg.QuestionId, arg => arg.QuestionId, (first, second) => new QuizResultItem()
            {
                QuestionId = first.QuestionId,
                QuestionText = second.QuestionContent,
                QuestionWeightage = second.Weightage,
                Answer = second.Answer,
                IsCorrect = first.IsCorrect ? "Yes" : "No",
                UserAnswer = first.Answer
            })
            .OrderBy(x => x.QuestionId)
            .ToArray();

            return userQuizProgress;
        }

        /// <summary>
        /// Gets the learner report card data.
        /// </summary>
        /// <param name="userId">The user identifier.</param>
        /// <returns>List of LearnerReportCardModuleDetails</returns>
        public List<LearnerReportCardModuleDetails> GetLearnerReportCardData(int userId)
        {
            return ProcessCourseListForMaximumPerformanceInChildCourses(this.DbContext.spGetLearnerReportCardModuleDetails(userId).Select(data => new LearnerReportCardModuleDetails()
            {
                ModuleId = data.CourseId,
                ModuleName = data.ModuleName,
                ParentCourseId = data.ParentCourseId,
                NumberOfQuizzesInModule = data.NumberQuizzesInModule == null ? 0 : (int)data.NumberQuizzesInModule,
                ModuleCompletionPercentage = data.ModuleCompletionPercentage == null ? 0.0f : (float)data.ModuleCompletionPercentage,
                AvgQuizScoreStr = data.AvgQuizScore == null ? 0.0f : (float)data.AvgQuizScore,
                EnrolledOn = data.EnrolledOn.HasValue ? data.EnrolledOn.Value.ToString(Constants.CSVDateTimeFormatter) : Constants.NotApplicableSP,
                NumberOfQuizzesTaken = data.NumberOfQuizzesTaken == null ? 0 : (int)data.NumberOfQuizzesTaken,
                AverageQuizScorePercentage = data.NumberQuizzesInModule == 0 ? Constants.NotApplicableSP : (data.NumberOfQuizzesTaken == 0 ? Constants.NotAttemptedSP : (data.AvgQuizScore == null ? Constants.NotApplicableSP : data.AvgQuizScore.Value.ToString())),
                CompletedOn = data.CompletionDateTime.HasValue ? data.CompletionDateTime.Value.ToString(Constants.CSVDateTimeFormatter) : Constants.NotApplicableSP
            }).ToList());
        }

        /// <summary>
        /// Updates number of enrollments and completions for every course
        /// </summary>
        public void UpdateCourseTableAnalytics()
        {
            this.DbContext.Database.CommandTimeout = 1800;
            this.DbContext.spUpdateCourseTableAnalytics();
        }

        /// <summary>
        /// Populates time series data for course enrollments and completions to display their graphs in analytics view
        /// </summary>
        public void PopulateCourseEnrollmentsCompletionsOverTime()
        {
            this.DbContext.Database.CommandTimeout = 180;
            Dictionary<int, CourseEnrollmentsAndCompletionsOverTimeData> courseEnrollmentAndCompletionsData = this.DbContext.Course
                .Where(x => x.IsPublished == true && x.ParentCourseId == x.CourseID)
                .ToDictionary(x => x.CourseID, y => new CourseEnrollmentsAndCompletionsOverTimeData
                {
                    Enrollments = y.NumCourseEnrollments,
                    Completions = y.NumCourseCompletions
                });

            this.UpdateCourseEnrollmentsAndCompletions(courseEnrollmentAndCompletionsData);
        }

        /// <summary>
        ///  Computes and updates analytics metrics like course enrollments and course completions. 
        ///  (Note: Placing this in DAL Layer instead of SAL Layer to prevent increase of package size)
        /// </summary>
        public void ComputeAnalytics()
        {
            try
            {
                Logger.LogDebug("Computing analytics...");
                UpdateCourseTableAnalytics();
                PopulateCourseEnrollmentsCompletionsOverTime();
                Logger.LogDebug("Analytics computed!");
            }
            catch (Exception ex)
            {
                Logger.LogError(ex, LoggerHelper.PrepareLogMessage(ex, null, ScenarioTags.CourseAnalytics));
            }
        }

        /// <summary>
        ///  Get Course Analytics data for Super Admin
        /// </summary>
        public CourseAnalyticsDTO GetCourseAnalyticsData()
        {
            var model = new AdminViewAnalyticsModel();

            var courses = this.DbContext.Course.Where(x => x.IsPublished == true && x.ParentCourseId == x.CourseID);
            var coursesCount = courses.Count();
            int topModulesCount = Math.Min(Constants.NumberOfTopModules, coursesCount);

            List<TopModulesByEnrollment> topModulesByEnrollmentList = courses.OrderByDescending(c => c.NumCourseEnrollments).Take(topModulesCount)
                                                                                .Select(data => new TopModulesByEnrollment()
                                                                                {
                                                                                    ModuleName = data.CourseName,
                                                                                    TotalLearners = data.NumCourseEnrollments
                                                                                }).ToList();
            List<TopModulesByCompletion> topModuleListByCompletion = courses.OrderByDescending(c => c.NumCourseCompletions).Take(topModulesCount)
                                                                            .Select(data => new TopModulesByCompletion()
                                                                            {
                                                                                ModuleName = data.CourseName,
                                                                                TotalLearnersCompleted = data.NumCourseCompletions
                                                                            }).ToList();

            var lessonsCount = courses.Sum(c => (short?)c.NumPublishedLessons) ?? 0;
            var quizzesCount = courses.Sum(c => (short?)c.NumPublishedKCs) ?? 0;

            string topModulesByCompletion = JsonConvert.SerializeObject(topModuleListByCompletion, new JsonSerializerSettings { TypeNameHandling = TypeNameHandling.None });
            string topModulesByEnrollment = JsonConvert.SerializeObject(topModulesByEnrollmentList, new JsonSerializerSettings { TypeNameHandling = TypeNameHandling.None });
            string modulesNotCompletedList = JsonConvert.SerializeObject(courses.Where(c => c.NumCourseCompletions == 0).Select(data => new { data.CourseName }).ToList(), new JsonSerializerSettings { TypeNameHandling = TypeNameHandling.None });
            string modulesWithNoEnrollmentsList = JsonConvert.SerializeObject(courses.Where(c => c.NumCourseEnrollments == 0).Select(data => new { data.CourseName }).ToList(), new JsonSerializerSettings { TypeNameHandling = TypeNameHandling.None });
        
            return new CourseAnalyticsDTO 
            { 
                CoursesCount = coursesCount, 
                LessonsCount = lessonsCount, 
                QuizzesCount = quizzesCount, 
                TopModulesByCompletion = topModulesByCompletion, 
                TopModulesByEnrollment = topModulesByEnrollment, 
                ModulesNotCompletedList = modulesNotCompletedList, 
                ModulesWithNoEnrollmentsList = modulesWithNoEnrollmentsList
            };
        }

        /// <summary>
        ///  Get Category Analytics data for Super Admin
        /// </summary>
        /// <param name="userId">The user identifier.</param>
        public CategoryAnalyticsDTO GetCategoryAnalyticsData(int userId) 
        {
            var categories = this.DbContext.spGetCategoriesDetailsReport(userId).ToList();
            var categoriesCount = categories.Count();
            var courseCompletions = categories.Sum(u => u.CourseCompletions);
            return new CategoryAnalyticsDTO
            {
                CategoriesCount = categoriesCount,
                CourseCompletions = courseCompletions,
                CategoryData = JsonConvert.SerializeObject(
                categories.Select(data => new
                {
                    data.OfferId,
                    data.OfferName,
                    data.TotalModules,
                    data.CourseEnrollments,
                    CourseCompletion = string.Format(CultureInfo.CurrentCulture, "{0} ({1}%)", data.CourseCompletions, data.CourseCompletionPercentage)
                }),
                new JsonSerializerSettings { TypeNameHandling = TypeNameHandling.None })
            };
        }

        /// <summary>
        ///  Get learner Analytics data for Super Admin
        /// </summary>
        public LearnerAnalyticsOverTimeDTO GetLearnerAnalyticsDataOverTime()
        {
            var learnersEnrolledOverTimeDict = this.DbContext.spGetLearnerEnrollmentsOverTimeForSuperAdmin().ToDictionary(x => x.EnrollmentDate, x => x.NoOfLearnersEnrolled);
            DateTime start = learnersEnrolledOverTimeDict.Min(x => x.Key).Value;
            DateTime end = learnersEnrolledOverTimeDict.Max(x => x.Key).Value;
            var fullDates = Enumerable.Range(0, 1 + end.Subtract(start).Days).Select(offset => start.AddDays(offset)).ToList();
            int sum = 0;
            var learnersEnrolledOverTime = fullDates.Select(x =>
            {
                sum += learnersEnrolledOverTimeDict.ContainsKey(x) ? learnersEnrolledOverTimeDict[x].Value : 0;
                var result = new
                {
                    NoOfLearnersEnrolled = sum,
                    EnrollmentDate = x.Date
                };
                return result;
            }).ToList();
            var learnersEnrolled = learnersEnrolledOverTime.Select(x => x.NoOfLearnersEnrolled).LastOrDefault();
            return new LearnerAnalyticsOverTimeDTO
            {
                LearnersEnrolled = learnersEnrolled,
                LearnersEnrolledOverTimeData = JsonConvert.SerializeObject(learnersEnrolledOverTime, new JsonSerializerSettings { TypeNameHandling = TypeNameHandling.None })
            };
        }

        /// <summary>
        ///  Get course user Analytics data for Super Admin
        /// </summary>
        public string GetCourseUserDataOverTime()
        {
            var courseEnrollmentsAndCompletionsOverTime = this.DbContext.CourseEnrollmentsCompletionsOverTime.GroupBy(c => c.DateValue)
                              .Select(data => new OverTimeCourseData
                              {
                                  DateValue = data.Key,
                                  NoOfCourseEnrollments = data.Sum(c => c.NumOfCourseEnrollments),
                                  NoOfLearnersCompleted = data.Sum(x => x.NumOfCourseCompletions)
                              }).OrderBy(x => x.DateValue).ToList();
            return JsonConvert.SerializeObject(courseEnrollmentsAndCompletionsOverTime, new JsonSerializerSettings { TypeNameHandling = TypeNameHandling.None });
        }

        /// <summary>
        ///  Get course user Analytics data for Super Admin
        /// </summary>
        /// <param name="courseId">The course identifier.</param>
        public QuizAnalyticsModel GetQuizAnalyticsForCourse(int courseId)
        {
            QuizAnalyticsModel quizAnalyticsModel = new QuizAnalyticsModel();
            var quizAnalytics = this.DbContext.spGetQuizAnalytics(courseId).ToArray();
            quizAnalyticsModel.QuizzesInCourseAnalytics = JsonConvert.SerializeObject(quizAnalytics, new JsonSerializerSettings { TypeNameHandling = TypeNameHandling.None });
            quizAnalyticsModel.QuizzesCount = quizAnalytics.Count();
            return quizAnalyticsModel;
        }

        /// <summary>
        /// Get lesson analytics for course.
        /// </summary>
        /// <param name="courseId">The course identifier.</param>
        /// <returns>Returns lesson analytics model.</returns>
        public LessonAnalyticsModel GetLessonAnalyticsForCourse(int courseId)
        {
            LessonAnalyticsModel lessonAnalyticsModel = new LessonAnalyticsModel();
            var lessonAnalytics = this.DbContext.spGetLessonAnalytics(courseId).ToArray();
            lessonAnalyticsModel.LessonsInCourseAnalytics = JsonConvert.SerializeObject(lessonAnalytics, new JsonSerializerSettings { TypeNameHandling = TypeNameHandling.None });
            lessonAnalyticsModel.LessonsCount = lessonAnalytics.Count();
            return lessonAnalyticsModel;
        }

        /// <summary>
        ///  Get learner enrollment data for Super Admin
        /// </summary>
        /// <param name="courseId">The course identifier.</param>
        public (string, string) GetLearnersEnrollmentDataOverTime(int courseId)
        {
            var courseEnrollmentsAndCompletionsOverTime = this.DbContext.CourseEnrollmentsCompletionsOverTime.Where(s => s.CourseId == courseId)
                .Select(u => new OverTimeCourseData
                {
                    DateValue = u.DateValue,
                    NoOfCourseEnrollments = u.NumOfCourseEnrollments,
                    NoOfLearnersCompleted = u.NumOfCourseCompletions
                }).OrderBy(x => x.DateValue).ToList();

            string learnersEnrolledOverTime = JsonConvert.SerializeObject(
                    courseEnrollmentsAndCompletionsOverTime.Select(data => new
                    {
                        NoOfLearnersEnrolled = data.NoOfCourseEnrollments,
                        EnrollmentDate = data.DateValue
                    }).ToList(),
                    new JsonSerializerSettings { TypeNameHandling = TypeNameHandling.None });

            string courseEnrollmentsAndCompletionsOverTimedData = JsonConvert.SerializeObject(courseEnrollmentsAndCompletionsOverTime, new JsonSerializerSettings { TypeNameHandling = TypeNameHandling.None });

            return (learnersEnrolledOverTime, courseEnrollmentsAndCompletionsOverTimedData);
        }

        /// <summary>
        /// Shows the accessible courses.
        /// </summary>
        /// <param name="offerId">The offer identifier.</param>
        /// <returns>Returns view results</returns>
        public AccessibleCoursesModel GetCategoryAnalyticsReport(int offerId)
        {
            int modulesCount, topModulesCount = Constants.NumberOfTopModules;
            var model = new CategoryAnalyticsModel();
            var modules = this.DbContext.spGetModuleAnalytics(offerId).ToArray();
            List<int> courseId = modules.Select(u => u.ModuleId).Cast<int>().ToList();
            string courseIds = string.Join(",", courseId);

            // Over time metrics
            var courseEnrollmentsAndCompletionsOverTime = this.DbContext.CourseEnrollmentsCompletionsOverTime.Where(s => courseId.Contains(s.CourseId)).GroupBy(c => c.DateValue)
            .Select(data => new OverTimeCourseData
            {
                DateValue = data.Key,
                NoOfCourseEnrollments = data.Sum(c => c.NumOfCourseEnrollments),
                NoOfLearnersCompleted = data.Sum(x => x.NumOfCourseCompletions)
            }).OrderBy(x => x.DateValue).ToList();

            int courseCompletions = modules.Sum(u => u.LearnersCompleted);
            int learnersEnrolled = modules.Sum(u => u.LearnersEnrolled);
            int coursesCount = modulesCount = modules.Count();
            int lessonsCount = modules.Sum(u => u.Lessons);
            int quizzesCount = modules.Sum(u => u.Quizzes);
            if (modulesCount < Constants.NumberOfTopModules)
            {
                topModulesCount = modulesCount;
            }

            model.ModulesInCategoryAnalytics = JsonConvert.SerializeObject(
                modules.Select(data => new
                {
                    data.ModuleId,
                    data.ModuleName,
                    data.Lessons,
                    data.Quizzes,
                    data.LearnersEnrolled,
                    data.ImportContentType,
                    CourseCompletion = string.Format(CultureInfo.CurrentCulture, "{0} ({1}%)", data.LearnersCompleted, data.ModuleCompletion)
                }),
                new JsonSerializerSettings { TypeNameHandling = TypeNameHandling.None });

            var learnersEnrolledOverTime = courseEnrollmentsAndCompletionsOverTime.Select(data => new
            {
                EnrollmentDate = data.DateValue,
                NoOfLearnersEnrolled = data.NoOfCourseEnrollments
            }).ToList();
            model.LearnersEnrolledOverTime = JsonConvert.SerializeObject(learnersEnrolledOverTime, new JsonSerializerSettings { TypeNameHandling = TypeNameHandling.None });

            model.CourseEnrollmentsAndCompletionsOverTime = JsonConvert.SerializeObject(courseEnrollmentsAndCompletionsOverTime, new JsonSerializerSettings { TypeNameHandling = TypeNameHandling.None });
            model.TopModulesByCompletion = JsonConvert.SerializeObject(modules.OrderByDescending(u => u.LearnersCompleted).Take(topModulesCount).Select(data => new { data.ModuleName, data.LearnersCompleted }).ToList(), new JsonSerializerSettings { TypeNameHandling = TypeNameHandling.None });
            model.TopModulesByEnrollment = JsonConvert.SerializeObject(modules.OrderByDescending(u => u.LearnersEnrolled).Take(topModulesCount).Select(data => new { data.ModuleName, data.LearnersEnrolled }).ToList(), new JsonSerializerSettings { TypeNameHandling = TypeNameHandling.None });
            model.ModulesNotCompletedList = JsonConvert.SerializeObject(modules.Where(u => u.ModuleCompletion == 0).Select(data => new { data.ModuleName }).ToList(), new JsonSerializerSettings { TypeNameHandling = TypeNameHandling.None });
            model.ModulesWithNoEnrollmentsList = JsonConvert.SerializeObject(modules.Where(u => u.LearnersEnrolled == 0).Select(data => new { data.ModuleName }).ToList(), new JsonSerializerSettings { TypeNameHandling = TypeNameHandling.None });

            return new AccessibleCoursesModel
            {
                Model = model,
                OfferId = offerId,
                CoursesCount = coursesCount,
                LessonsCount = lessonsCount,
                QuizzesCount = quizzesCount,
                LearnersEnrolled = learnersEnrolled,
                CourseCompletions = courseCompletions
            };
        }

        /// <summary>
        /// Updates the course enrollments and completions.
        /// </summary>
        /// <param name="newCourseEnrollmentsCompletions">New course enrollment data mappings.</param>
        private void UpdateCourseEnrollmentsAndCompletions(Dictionary<int, CourseEnrollmentsAndCompletionsOverTimeData> newCourseEnrollmentsCompletions)
        {
            DateTime currentDate = DateTime.UtcNow.Date;
            List<CourseEnrollmentsCompletionsOverTime> removedCourseEnrollmentsCompletions = new List<CourseEnrollmentsCompletionsOverTime>();
            List<CourseEnrollmentsCompletionsOverTime> existingCourseEnrollmentsCompletions = this.DbContext.CourseEnrollmentsCompletionsOverTime
                                                 .Where(x => x.DateValue == currentDate)
                                                 .ToList();

            foreach (CourseEnrollmentsCompletionsOverTime courseEnrollmentsCompletions in existingCourseEnrollmentsCompletions)
            {
                if (newCourseEnrollmentsCompletions.ContainsKey(courseEnrollmentsCompletions.CourseId))
                {
                    courseEnrollmentsCompletions.NumOfCourseEnrollments = newCourseEnrollmentsCompletions[courseEnrollmentsCompletions.CourseId].Enrollments;
                    courseEnrollmentsCompletions.NumOfCourseCompletions = newCourseEnrollmentsCompletions[courseEnrollmentsCompletions.CourseId].Completions;
                    newCourseEnrollmentsCompletions.Remove(courseEnrollmentsCompletions.CourseId);
                }
                else
                {
                    removedCourseEnrollmentsCompletions.Add(courseEnrollmentsCompletions);
                }
            }

            // Save updated rows
            this.DbContext.SaveChanges();

            // Remove old rows and save changes
            this.DbContext.CourseEnrollmentsCompletionsOverTime.RemoveRange(removedCourseEnrollmentsCompletions);
            this.DbContext.SaveChanges();

            this.DbContext.CourseEnrollmentsCompletionsOverTime.AddRange(newCourseEnrollmentsCompletions.Select(x => new CourseEnrollmentsCompletionsOverTime
            {
                CourseId = x.Key,
                NumOfCourseEnrollments = x.Value.Enrollments,
                NumOfCourseCompletions = x.Value.Completions,
                DateValue = currentDate
            }));

            // Add new rows and save changes
            this.DbContext.SaveChanges();
        }

        /// <summary>
        /// Process learner report card course list for maximum performance in child courses.
        /// </summary>
        /// <param name="courseList">Course list which contain performance for parent and child courses.</param>
        // <returns>List of LearnerReportCardModuleDetails after processing for the maximum performance in child courses.</returns>
        private List<LearnerReportCardModuleDetails> ProcessCourseListForMaximumPerformanceInChildCourses(List<LearnerReportCardModuleDetails> courseList)
        {
            Dictionary<int, LearnerReportCardModuleDetails> finalResultsMap = new Dictionary<int, LearnerReportCardModuleDetails>();
            courseList.ForEach(data =>
            {
                // When course is parent course.
                if (data.ParentCourseId == data.ModuleId)
                {
                    if (finalResultsMap.ContainsKey(data.ModuleId))
                    {
                        if (data.ModuleCompletionPercentage > finalResultsMap[data.ModuleId].ModuleCompletionPercentage)
                        {
                            finalResultsMap[data.ModuleId] = data;
                        }
                    }
                    else
                    {
                        finalResultsMap.Add(data.ModuleId, data);
                    }
                }

                // When course is child course.
                else
                {
                    if (finalResultsMap.ContainsKey(data.ParentCourseId))
                    {
                        if (data.ModuleCompletionPercentage > finalResultsMap[data.ParentCourseId].ModuleCompletionPercentage)
                        {
                            string moduleName = finalResultsMap[data.ParentCourseId].ModuleName;
                            int moduleId = finalResultsMap[data.ParentCourseId].ModuleId;
                            finalResultsMap[data.ParentCourseId] = data;
                            finalResultsMap[data.ParentCourseId].ModuleId = moduleId;
                            finalResultsMap[data.ParentCourseId].ModuleName = moduleName;
                        }
                    }
                    else
                    {
                        finalResultsMap.Add(data.ParentCourseId, data);
                    }
                }
            });

            return new List<LearnerReportCardModuleDetails>(finalResultsMap.Values);
        }

        /// <summary>
        /// Course Enrollments And Completions OverTime Data
        /// </summary>
        private class CourseEnrollmentsAndCompletionsOverTimeData
        {
            /// <summary>
            /// Gets or sets the enrollments.
            /// </summary>
            /// <value>
            /// The enrollments.
            /// </value>
            public int Enrollments { get; set; }

            /// <summary>
            /// Gets or sets the completions.
            /// </summary>
            /// <value>
            /// The completions.
            /// </value>
            public int Completions { get; set; }
        }
    }
}