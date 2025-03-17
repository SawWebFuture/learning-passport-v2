// <copyright file="ICourseAdmin.cs" company="Microsoft Corporation">
// Copyright (c) Microsoft Corporation. All rights reserved.
// </copyright>
// <summary></summary>
// ***********************************************************************

namespace Microsoft.Learning.Mlx.DAL.Contracts
{
    using System.Collections.Generic;

    using Microsoft.Learning.Mlx.DataAccess.Entities;
    using Microsoft.Learning.Mlx.Models;

    /// <summary>
    /// Interface ICourseAdmin
    /// </summary>
    public interface ICourseAdmin
    {
        /// <summary>
        /// Gets the course names for course admin.
        /// </summary>
        /// <param name="userId">The user identifier.</param>
        /// <returns>List of course names</returns>
        List<string> GetCourseNamesForCourseAdmin(int userId);

        /// <summary>
        /// Check if the user can he perform course operations
        /// </summary>
        /// <param name="courseId">course id</param>
        /// <param name="userId">The user identifier.</param>
        /// <returns>True-if the user can perform course operations or false</returns>
        bool CanAdminCourse(int courseId, int userId);

        /// <summary>
        /// Add admin to a course
        /// </summary>
        /// <param name="adminEmailId">The instructor email identifier.</param>
        /// <param name="courseId">the product id</param>
        /// <param name="currentUserId">The current user identifier.</param>
        void AddCourseAdmin(string adminEmailId, int courseId, int currentUserId);

        /// <summary>
        /// Removes the course admin.
        /// </summary>
        /// <param name="adminEmailId">The admin email identifier.</param>
        /// <param name="courseId">The course identifier.</param>
        /// <param name="currentUserId">The current user identifier.</param>
        void RemoveCourseAdmin(string adminEmailId, int courseId, int currentUserId);

        /// <summary>
        /// Get the course administrators.
        /// </summary>
        /// <param name="courseId">The course identifier.</param>
        /// <param name="skip">Number of rows to skip.</param>
        /// <param name="pageSize">Required page size.</param>
        /// <param name="roleBitMask">Role bit mask.</param>
        /// <returns>Returns user and admin details</returns>
        CourseOfferEntity GetCoursesForAdmin(int courseId, int skip, int pageSize, long roleBitMask);

        /// <summary>
        /// Gets course admin entry by course id and user email address.
        /// </summary>
        /// <param name="courseId">The course identifier.</param>
        /// <param name="emailAddress">User email address.</param>
        CourseInstructors GetCourseAdmin(int courseId, string emailAddress);
    }
}
