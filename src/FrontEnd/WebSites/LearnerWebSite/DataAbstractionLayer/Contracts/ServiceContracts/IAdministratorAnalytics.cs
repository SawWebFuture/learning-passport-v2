//-------------------------------------------------------------------------------------
// <copyright file="IAdministratorAnalytics.cs" company="Microsoft Corporation">
// Copyright (c) Microsoft Corporation. All rights reserved.
// </copyright>
namespace Microsoft.Learning.Mlx.DAL.Contracts
{
    using System.Collections.Generic;
    using Microsoft.Learning.Mlx.DAL.Models;
    using Microsoft.Learning.Mlx.DataAccess.Entities;
    using Microsoft.Learning.Mlx.Models;

    /// <summary>
    /// Interface for Administrator Analytics download related functions
    /// </summary>
    public interface IAdministratorAnalytics
    {
        /// <summary>
        /// Gets the filename.
        /// </summary>
        /// <param name="offerId">The Offer Id.</param>
        /// <param name="courseId">The Course Id.</param>
        /// <param name="isOffer">Whether offer exists or not.</param>
        /// <returns>The file name.</returns>
        string GetFileName(int offerId, int courseId, bool isOffer);

        /// <summary>
        /// Gets the list of Modules Grid in Category Analytics.
        /// </summary>
        /// <param name="offerId">The OfferId Id.</param>
        /// <returns>List of Modules Grid in Category Analytics</returns>
        List<ModulesDetailsAnalytics> GetModuleCategoryAnalyticsList(int offerId);

        /// <summary>
        /// Gets the list of Categories in Overview Analytics.
        /// </summary>
        /// <param name="currentUserId">The current user id.</param>
        /// <returns>List of list of Categories Overview Analytics</returns>
        List<CategoryDetailsAnalytics> GetCategoriesOverviewAnalyticsList(int currentUserId);

        /// <summary>
        /// Gets the list of Lessons in Course Analytics.
        /// </summary>
        /// <param name="courseId">The Course Id.</param>
        /// <returns>List of Lessons Grid in Course Analytics</returns>
        List<LessonAnalytics> GetLessonsCourseAnalyticsList(int courseId);

        /// <summary>
        /// Get Learner in course analytics with optional search.
        /// </summary>
        /// <param name="courseId">The Course Id.</param>
        /// <param name="skipRows">Number of rows to skip.</param>
        /// <param name="takeRows">Number of rows to be part of result.</param>
        /// <param name="searchTerm">Optional search term.</param>
        /// <returns>List of learner along with course analytics data.</returns>
        List<LearnerAnalyticsDTO> GetLearnersInCourseAnalytics(int courseId, int skipRows, int takeRows, string searchTerm);

        /// <summary>
        /// Gets the list of Quizzes in Course Analytics.
        /// </summary>
        /// <param name="courseId">The Course Id.</param>
        /// <returns>List of Quizzes Grid in Course Analytics</returns>
        List<QuizAnalytics> GetQuizCourseAnalyticsList(int courseId);

        /// <summary>
        /// Gets the learners course analytics list.
        /// </summary>
        /// <param name="courseId">The course identifier.</param>
        /// <param name="adminId">The admin identifier.</param>
        /// <param name="firstRowIndex">The first row index.</param>
        /// <param name="pageSize">The page size.</param>
        /// <returns>List of Learners in Course Analytics</returns>
        List<spGetCourseUsersProgressForAdmin_Result> GetLearnersCourseAnalyticsList(int courseId, int adminId, int firstRowIndex, int pageSize);

        /// <summary>
        /// Gets the course progress detail report for user.
        /// </summary>
        /// <param name="courseId">The course identifier.</param>
        /// <param name="userId">The user identifier.</param>
        /// <returns>List of LearnerModulesProgressDetail</returns>
        List<LearnerModulesProgressDetail> GetLearnerCourseProgressDetails(int courseId, int userId);

        /// <summary>
        /// Gets the quiz progress detail report for user.
        /// </summary>
        /// <param name="quizId">The quiz identifier.</param>
        /// <param name="userId">The user identifier.</param>
        /// <param name="course">The course.</param>
        /// <returns>User Quiz Progress Details</returns>
        UserQuizProgressDetails GetLearnerQuizProgressDetails(int quizId, int userId, DataAccess.Entities.Course course);

        /// <summary>
        /// Gets the learner report card data.
        /// </summary>
        /// <param name="userId">The user identifier.</param>
        /// <returns>List of LearnerReportCardModuleDetails</returns>
        List<LearnerReportCardModuleDetails> GetLearnerReportCardData(int userId);

        /// <summary>
        /// Updates number of enrollments and completions for every course
        /// </summary>
        void UpdateCourseTableAnalytics();

        /// <summary>
        /// Populates time series data for course enrollments and completions to display their graphs in analytics view
        /// </summary>
        void PopulateCourseEnrollmentsCompletionsOverTime();

        /// <summary>
        ///  Computes and updates analytics metrics like course enrollments and course completions. 
        ///  (Note: Placing this in DAL Layer instead of SAL Layer to prevent increase of package size)
        /// </summary>
        void ComputeAnalytics();

        /// <summary>
        ///  Get Course Analytics data for Super Admin
        /// </summary>
        CourseAnalyticsDTO GetCourseAnalyticsData();

        /// <summary>
        ///  Get Category Analytics data for Super Admin
        /// </summary>
        /// <param name="userId">The user identifier.</param>
        CategoryAnalyticsDTO GetCategoryAnalyticsData(int userId);

        /// <summary>
        ///  Get learner Analytics data for Super Admin
        /// </summary>
        LearnerAnalyticsOverTimeDTO GetLearnerAnalyticsDataOverTime();

        /// <summary>
        ///  Get course user Analytics data for Super Admin
        /// </summary>
        string GetCourseUserDataOverTime();

        /// <summary>
        ///  Get course user Analytics data for Super Admin
        /// </summary>
        /// <param name="courseId">The course identifier.</param>
        QuizAnalyticsModel GetQuizAnalyticsForCourse(int courseId);

        /// <summary>
        /// Get lesson analytics for course.
        /// </summary>
        /// <param name="courseId">The course identifier.</param>
        /// <returns>Returns lesson analytics model.</returns>
        LessonAnalyticsModel GetLessonAnalyticsForCourse(int courseId);

        /// <summary>
        ///  Get learner enrollment data for Super Admin
        /// </summary>
        /// <param name="courseId">The course identifier.</param>
        public (string, string) GetLearnersEnrollmentDataOverTime(int courseId);

        /// <summary>
        /// Shows the accessible courses.
        /// </summary>
        /// <param name="offerId">The offer identifier.</param>
        /// <returns>Returns view results</returns>
        AccessibleCoursesModel GetCategoryAnalyticsReport(int offerId);
    }
}