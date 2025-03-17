// ***********************************************************************
// <copyright file="IAdminServiceInternal.cs" company="Microsoft Corporation">
// Copyright (c) Microsoft Corporation. All rights reserved.
// </copyright>
// <summary></summary>
// ***********************************************************************

namespace Microsoft.Learning.Mlx.SAL.Interfaces
{
    using System.Threading.Tasks;
    using Microsoft.Learning.Mlx.DataAccess.Entities;
    using Microsoft.Learning.Mlx.Models;
    using Microsoft.Learning.Mlx.SAL.Models;
    using Microsoft.Learning.Mlx.SAL.Models.DataHolder;

    /// <summary>
    /// Interface for Analytics Service
    /// </summary>
    public interface IAdminServiceInternal
    {
        /// <summary>
        /// Gets the categories and modules.
        /// </summary>
        /// <param name="currentUser">The current user.</param>
        /// <param name="fetchPublishedCourses">If flag is set, only published courses are fetched.</param>
        /// <returns>
        /// Model containing Categories and modules
        /// </returns>
        Task<HomeModel> GetCategoriesAndCoursesForAdminAsync(MlxUser currentUser, bool fetchPublishedCourses = false);

        /// <summary>
        /// Manages the super administrators.
        /// </summary>
        /// <returns>Returns list of Super administrators</returns>
        SuperAdminsModel GetSuperAdmins();

        /// <summary>
        /// Shows all users in an organization.
        /// </summary>
        /// <param name="orgId">Organization id.</param>
        /// <param name="orgName">The organization name.</param>
        /// <param name="skip">Number of rows to skip.</param>
        /// <param name="pageSize">Required page size.</param>
        /// <returns>Returns JSON results</returns>
        AllUsersModel GetOrganizationUsers(int? orgId, string orgName, int skip, int pageSize);

        /// <summary>
        /// Shows all users.
        /// </summary>
        /// <param name="skip">Number of rows to skip.</param>
        /// <param name="pageSize">Required page size.</param>
        /// <returns>Returns JSON results</returns>
        AllUsersModel GetAll(int skip, int pageSize);

        /// <summary>
        /// Shows the accessible offers.
        /// </summary>
        /// <param name="userId">User Identifier.</param>
        /// <returns>Returns view results</returns>
        Task<AccessibleCategoriesAndCoursesModel> GetAccessibleOffersAndCoursesAsync(int userId);

        /// <summary>
        /// Shows the accessible courses.
        /// </summary>
        /// <param name="offerId">The offer identifier.</param>
        /// <returns>Returns view results</returns>
        AccessibleCoursesModel GetAccessibleCourses(int offerId);

        /// <summary>
        /// Get learner analytics for course.
        /// </summary>
        /// <param name="courseId">The course identifier.</param>
        /// <param name="searchTerm">The optional search term.</param>
        /// <returns>Returns string of users with analytics.</returns>
        string GetLearnerAnalyticsForCourse(int courseId, string searchTerm);

        /// <summary>
        /// Get lesson analytics for course.
        /// </summary>
        /// <param name="courseId">The course identifier.</param>
        /// <returns>Returns lesson analytics model.</returns>
        LessonAnalyticsModel GetLessonAnalyticsForCourse(int courseId);

        /// <summary>
        /// Get quiz analytics for course.
        /// </summary>
        /// <param name="courseId">The course identifier.</param>
        /// <returns>Returns quiz analytics model.</returns>
        QuizAnalyticsModel GetQuizAnalyticsForCourse(int courseId);

        /// <summary>
        /// Get course user graph analytics and course data.
        /// </summary>
        /// <param name="courseId">The course identifier.</param>
        /// <param name="offerId">The offerId identifier</param>
        /// <returns>Returns course user graph analytics model.</returns>
        Task<CourseUserGraphAnalyticsAndMetaModel> GetCourseUsersGraphAndCourseDataAsync(int courseId, int offerId);

        /// <summary>
        /// Get job's current progress
        /// </summary>
        /// <param name="jobId">Job id</param>
        /// <returns>Job progress</returns>
        Task<AsyncJobProgress> GetAsyncJobProgressAsync(string jobId);

        /// <summary>
        /// Adds super admins.
        /// </summary>
        /// <param name="adminContacts">The administrator to add.</param>
        /// <param name="userId">The user identifier.</param>
        Task AddGlobalAdminsAsync(ContactsDataHolder adminContacts, int userId);

        /// <summary>
        /// Deletes super admins.
        /// </summary>
        /// <param name="adminContacts">The admins to remove.</param>
        /// <param name="userId">The user identifier.</param>
        Task DeleteGlobalAdminsAsync(ContactsDataHolder adminContacts, int userId);
    }
}
