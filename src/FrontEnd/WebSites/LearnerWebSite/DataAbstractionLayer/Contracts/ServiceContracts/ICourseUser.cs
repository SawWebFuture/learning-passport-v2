// ***********************************************************************
// <copyright file="ICourseUser.cs" company="Microsoft Corporation">
// Copyright (c) Microsoft Corporation. All rights reserved.
// </copyright>
// <summary></summary>
// ***********************************************************************

namespace Microsoft.Learning.Mlx.DAL.Contracts
{
    using System.Collections.Generic;
    using System.Threading.Tasks;

    using Microsoft.Learning.Mlx.DataAccess.Entities;
    using Microsoft.Learning.Mlx.Models;

    /// <summary>
    /// Interface ICourseUser
    /// </summary>
    public interface ICourseUser
    {
        /// <summary>
        /// Checks if a user exists for a course
        /// </summary>
        /// <param name="userId">User Id</param>
        /// <param name="courseId">Course Id</param>
        /// <returns>Returns true if course user exists</returns>
        bool CheckIfCourseUsersExists(int userId, int courseId);

        /// <summary>
        /// Adds list of course users
        /// </summary>
        /// <param name="courseUsers">List of course users</param>
        void AddCourseUsers(List<CourseUsers> courseUsers);

        /// <summary>
        /// Assign courses to users.
        /// </summary>
        /// <param name="courseId">Course identifier.</param>
        /// <param name="userIds">List of user ids.</param>
        Task AssignCourseToUsersAsync(int courseId, List<int> userIds);

        /// <summary>
        /// Get number of users in the course
        /// </summary>
        /// <param name="courseId">Course Id</param>
        /// <returns>Number of users in the course</returns>
        int GetUsersCountInCourse(int courseId);

        /// <summary>
        /// Adds the users to course.
        /// </summary>
        /// <param name="courseId">The course identifier.</param>
        /// <param name="currentUserId">The current user identifier.</param>
        /// <param name="userListXML">The user list XML.</param>
        void AddCourseUsers(int courseId, int currentUserId, string userListXML);

        /// <summary>
        /// Removes the user from course.
        /// </summary>
        /// <param name="courseId">The course identifier.</param>
        /// <param name="userId">The user identifier.</param>
        /// <param name="currentUserId">The current user identifier.</param>
        /// <returns>The error code.</returns>
        int RemoveUserFromCourse(int courseId, int userId, int currentUserId);

        /// <summary>
        /// Gets a list of course ids for the specified user id
        /// </summary>
        /// <param name="userId">The specified user id</param>
        /// <returns>List of course ids</returns>
        IEnumerable<int> GetCourseIdsForUser(int userId);

        /// <summary>
        /// Remove the course enrollments for the specified course identifiers
        /// 
        /// NOTE: This method only removes the course enrollments while still
        /// maintaining the users' progress.
        /// 
        /// WARNING: This may be a long running operation. Use with discretion
        /// in synchronous HTTP requests.
        /// </summary>
        /// <param name="courseIds">
        ///     The list of course identifiers for which enrollments need
        ///     to be removed.
        /// </param>
        /// <param name="batchSize">
        ///     The size of batches to process in a single transaction
        /// </param>
        Task RemoveCourseEnrollmentsAsync(List<int> courseIds, int batchSize = 500);

        /// <summary>
        /// Return number of users in a course.
        /// </summary>
        /// <param name="courseId">The course identifier.</param>
        int GetCourseUsersCount(int courseId);

        /// <summary>
        /// List course users.
        /// </summary>
        /// <param name="courseId">The course identifier.</param>
        /// <param name="skip">Pick users from.</param>
        /// <param name="pageSize">Number of users to be returned.</param>
        /// <returns>List of course users.</returns>
        Task<List<UserInfo>> GetCourseUsersAsync(int courseId, int skip, int pageSize);

        /// <summary>
        /// Get number of instances, where Course and user's organization do not match and 
        /// the course is not in default Organization
        /// </summary>
        Task<int> GetCourseUserOrgMismatchCountAsync();
    }
}
