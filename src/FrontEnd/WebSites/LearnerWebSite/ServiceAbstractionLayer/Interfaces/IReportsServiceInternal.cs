// ***********************************************************************
// <copyright file="IReportsServiceInternal.cs" company="Microsoft Corporation">
// Copyright (c) Microsoft Corporation. All rights reserved.
// </copyright>
// <summary></summary>
// ***********************************************************************

namespace Microsoft.Learning.Mlx.SAL.Interfaces
{
    using System.Collections.Generic;
    using System.IO;
    using System.Threading.Tasks;
    using Microsoft.AspNetCore.Http;
    using Microsoft.AspNetCore.Mvc;
    using Microsoft.Learning.Mlx.Models;

    /// <summary>
    /// Interface for Reports service
    /// </summary>
    public interface IReportsServiceInternal
    {
        /// <summary>
        /// Downloads the categories in overview analytics.
        /// </summary>
        /// <param name="userId">The current user identifier.</param>
        /// <returns>FileContentResult.</returns>
        FileContentResult DownloadCategoriesInOverviewAnalytics(int userId);

        /// <summary>
        /// Downloads the courses in category analytics.
        /// </summary>
        /// <param name="categoryId">The category identifier.</param>
        /// <param name="userId">The current user identifier.</param>
        /// <returns>FileContentResult.</returns>
        FileContentResult DownloadCoursesInCategoryAnalytics(int categoryId, int userId);

        /// <summary>
        /// Downloads the lessons in course analytics.
        /// </summary>
        /// <param name="courseId">The course identifier.</param>
        /// <param name="userId">The current user identifier.</param>
        /// <returns>The FileContentResult.</returns>
        FileContentResult DownloadLessonsInCourseAnalytics(int courseId, int userId);

        /// <summary>
        /// Downloads the quizzes in course analytics.
        /// </summary>
        /// <param name="courseId">The course identifier.</param>
        /// <param name="userId">The current user identifier.</param>
        /// <returns>The FileContentResult.</returns>
        FileContentResult DownloadQuizzesInCourseAnalytics(int courseId, int userId);

        /// <summary>
        /// Downloads the learners in course analytics.
        /// </summary>
        /// <param name="courseId">The course identifier.</param>
        /// <param name="userId">The current user identifier.</param>
        /// <returns>The FileContentResult.</returns>
        FileContentResult DownloadLearnersInCourseAnalytics(int courseId, int userId);

        /// <summary>
        /// Downloads the learner report card data.
        /// </summary>
        /// <param name="userId">The user identifier.</param>
        /// <returns>The FileContentResult.</returns>
        Task<FileContentResult> DownloadLearnerReportCardDataAsync(int userId);

        /// <summary>
        /// Downloads the user information for admin.
        /// </summary>
        /// <param name="courseId">The course identifier.</param>
        /// <param name="groupId">The group identifier.</param>
        /// <param name="userContact">The current user contact.</param>
        /// <param name="userRoleBitMask">The current user role bitmask.</param>
        /// <param name="skip">Starting index for database pagination</param>
        /// <param name="userAnalyticsDownloadPageSize">Limiting count for database pagination</param>
        /// <returns>The FileContentResult.</returns>
        Task<MemoryStream> DownloadUserInfoForAdminAsync(int courseId, int groupId, string userContact, long userRoleBitMask, int skip, int userAnalyticsDownloadPageSize);

        /// <summary>
        /// Downloads all the users which have been assigned a course.
        /// </summary>
        /// <param name="courseId">The course identifier.</param>
        Task<FileDto> GetCourseUsersCsvAsync(int courseId);

        /// <summary>
        /// Downloads all the users which are part of a group.
        /// </summary>
        /// <param name="groupId">The group identifier.</param>
        Task<FileDto> GetGroupUsersCsvAsync(int groupId);

        /// <summary>
        /// Downloads all the users which are part of a group along with course details.
        /// </summary>
        /// <param name="groupId">The group identifier.</param>
        /// <param name="courseId">The course identifier.</param>
        Task<FileDto> GetGroupCourseUsersCsvAsync(int groupId, int courseId);

        /// <summary>
        /// Downloads users in an organization.
        /// </summary>
        /// <param name="orgId">The organization identifier.</param>
        Task<FileDto> GetOrganizationUsersCsvAsync(int orgId);

        /// <summary>
        /// Downloads all the users from relevant organizations.
        /// </summary>
        Task<FileDto> GetUsersZipAsync();

        /// <summary>
        /// Downloads selected users across organizations.
        /// </summary>
        Task<FileDto> GetSelectedUsersCsvAsync(List<string> contacts);

        /// <summary>
        /// Downloads selected users in an organization.
        /// </summary>
        /// <param name="orgId">The organization identifier.</param>
        /// <param name="contacts">The list of user contacts.</param>
        Task<FileDto> GetOrganizationSelectedUsersCsvAsync(int orgId, List<string> contacts);

        /// <summary>
        /// Downloads the user information for admin asynchronous helper.
        /// </summary>
        /// <param name="response">The context.</param>
        /// <param name="groupId">The group identifier.</param>
        /// <param name="courseId">The course identifier.</param>
        /// <param name="userContact">The current user contact.</param>
        /// <param name="userRoleBitMask">The current user role bitmask.</param>
        Task DownloadUserInfoForAdminHelperAsync(HttpResponse response, int groupId, int courseId, string userContact, long userRoleBitMask);
    }
}
