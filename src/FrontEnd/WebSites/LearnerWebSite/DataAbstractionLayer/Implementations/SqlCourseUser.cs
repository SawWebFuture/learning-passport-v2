// ***********************************************************************
// <copyright file="SqlCourseUser.cs" company="Microsoft Corporation">
// Copyright (c) Microsoft Corporation. All rights reserved.
// </copyright>
// <summary></summary>
// ***********************************************************************

namespace Microsoft.Learning.Mlx.DAL.Implementations
{
    using System;
    using System.Collections.Generic;
    using System.Data;
    using System.Data.Entity;
    using System.Data.Entity.Core.Objects;
    using System.Data.SqlClient;
    using System.Linq;
    using System.Threading.Tasks;

    using Microsoft.Learning.Mlx.Commons;
    using Microsoft.Learning.Mlx.DAL.Contracts;
    using Microsoft.Learning.Mlx.DAL.Implementations.DatabaseImplementations;
    using Microsoft.Learning.Mlx.DataAccess.Entities;
    using Microsoft.Learning.Mlx.Models;

    /// <summary>
    /// SQL implementation of ICourseUser
    /// </summary>
    public class SqlCourseUser : SqlCommonTask, ICourseUser
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="SqlGroup"/> class.
        /// </summary>
        /// <param name="connectionTimeout">Database connection timeout</param>
        public SqlCourseUser(int? connectionTimeout)
            : this(null, connectionTimeout)
        {
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="SqlCourseUser"/> class.
        /// </summary>
        /// <param name="context">Container object</param>
        /// <param name="connectionTimeout">Database connection timeout</param>
        public SqlCourseUser(MlxContainer context, int? connectionTimeout)
        {
            this.Init(context, connectionTimeout);
        }

        /// <summary>
        /// Checks if a user exists for a course
        /// </summary>
        /// <param name="userId">User Id</param>
        /// <param name="courseId">Course Id</param>
        /// <returns>Returns true if course user exists</returns>
        public bool CheckIfCourseUsersExists(int userId, int courseId)
        {
            return this.DbContext.CourseUsers.Any(cu => cu.UserId == userId && cu.CourseId == courseId);
        }

        /// <summary>
        /// Adds list of course users
        /// </summary>
        /// <param name="courseUsers">List of course users</param>
        public void AddCourseUsers(List<CourseUsers> courseUsers)
        {
            this.DbContext.CourseUsers.AddRange(courseUsers);
            CourseUsers courseUser = courseUsers.FirstOrDefault();
            var learnerCourseActivity = this.DbContext.LearnerCourseActivity.FirstOrDefault(lca => lca.CourseID == courseUser.CourseId && lca.UserID == courseUser.UserId);
            if (learnerCourseActivity != null)
            {
                if (learnerCourseActivity.CompletionStatus == 1)
                {
                    learnerCourseActivity.CourseEndDatetime = DateTime.UtcNow;
                }
                else
                {
                    learnerCourseActivity.CourseEndDatetime = null;
                }

                learnerCourseActivity.CourseStartDatetime = DateTime.UtcNow;
            }

            this.DbContext.SaveChanges();
        }

        /// <inheritdoc/>
        public async Task AssignCourseToUsersAsync(int courseId, List<int> userIds)
        {
            var userIdsStr = string.Join(",", userIds);
            await this.DbContext.Database.ExecuteSqlCommandAsync(
                "EXEC MSLCatalog.spAssignCourseToUsers @courseId, @userIds",
                new SqlParameter("@courseId", courseId)
                {
                    SqlDbType = SqlDbType.Int
                },
                new SqlParameter("@userIds", userIdsStr)
                {
                    SqlDbType = SqlDbType.VarChar
                });
        }

        /// <summary>
        /// Get number of users in the course
        /// </summary>
        /// <param name="courseId">Course Id</param>
        /// <returns>Number of users in the course</returns>
        public int GetUsersCountInCourse(int courseId)
        {
            return this.DbContext.CourseUsers.Where(cu => cu.CourseId == courseId).Count();
        }

        /// <summary>
        /// Adds the users to course.
        /// </summary>
        /// <param name="courseId">The course identifier.</param>
        /// <param name="currentUserId">The current user identifier.</param>
        /// <param name="userListXML">The user list XML.</param>
        public void AddCourseUsers(int courseId, int currentUserId, string userListXML)
        {
            this.DbContext.spImportStudentsIntoCourse(courseId, currentUserId, userListXML);
        }

        /// <summary>
        /// Removes the user from course.
        /// </summary>
        /// <param name="courseId">The course identifier.</param>
        /// <param name="userId">The user identifier.</param>
        /// <param name="currentUserId">The current user identifier.</param>
        /// <returns>The error code.</returns>
        public int RemoveUserFromCourse(int courseId, int userId, int currentUserId)
        {
            ObjectParameter errorCodeParam = new ObjectParameter("errorCode", typeof(int));
            this.DbContext.spRemoveUserCourseAssignment(courseId, userId, currentUserId, ConfigHelper.UserProgressRetentionEnabled, errorCodeParam);
            int errorCode = errorCodeParam != null ? (int)errorCodeParam.Value : ErrorResourceCode.ErrorCourseUserDeletionGeneric;
            return errorCode;
        }

        /// <summary>
        /// Gets a list of course ids for the specified user id
        /// </summary>
        /// <param name="userId">The specified user id</param>
        /// <returns>List of course ids</returns>
        public IEnumerable<int> GetCourseIdsForUser(int userId)
        {
            return this.DbContext.CourseUsers.Where(x => x.UserId == userId).Select(x => x.CourseId);
        }

        /// <inheritdoc/>
        public async Task RemoveCourseEnrollmentsAsync(
            List<int> courseIds,
            int batchSize = 500)
        {
            // for each course
            // delete CourseUser entries in batches of 50000
            // if number of entities to be deleted is 0
            // that means all entities with specified course id are deleted
            // Note: for march'23 release, deleted entities count will be
            // sum of CourseUser deletions and UserCourseEnrollment deletions. This ensures that
            // all enrollments for course can be deleted without failure in both tables
            foreach (var courseId in courseIds)
            {
                int deletedEntities = -1;
                while (deletedEntities != 0)
                {
                    // [todo: scaling] Remove after march'23 release
                    this.DbContext.CourseUsers.RemoveRange(
                        this.DbContext.CourseUsers.Where(cu => cu.CourseId == courseId)
                        .Take(batchSize));

                    this.DbContext.UserCourseEnrollments.RemoveRange(
                        this.DbContext.UserCourseEnrollments.Where(uce => uce.CourseId == courseId)
                        .Take(batchSize));

                    deletedEntities = await this.DbContext.SaveChangesAsync();
                }
            }
        }

        /// <inheritdoc/>
        public int GetCourseUsersCount(int courseId)
        {
            return this.DbContext.CourseUsers.Where(cu => cu.CourseId == courseId).Count();
        }

        /// <inheritdoc/>
        public async Task<List<UserInfo>> GetCourseUsersAsync(int courseId, int skip, int pageSize)
        {
            return await this.DbContext.CourseUsers.Where(cu => cu.CourseId == courseId).
                Join(this.DbContext.MLXUser, cu => cu.UserId, u => u.UserID, (cu, u) => new { u.UserID, u.EmailAddress, u.FirstName, u.LastName }).
                Select(res => new UserInfo
                {
                    Id = res.UserID,
                    ContactInfo = res.EmailAddress,
                    FirstName = res.FirstName,
                    LastName = res.LastName,
                }).OrderByDescending(u => u.Id)
                .Skip(skip)
                .Take(pageSize)
                .ToListAsync();
        }

        /// <summary>
        /// Get number of instances, where Course and user's organization do not match and 
        /// the course is not in default Organization
        /// </summary>
        public Task<int> GetCourseUserOrgMismatchCountAsync()
        {
            return this.DbContext.Course.Where(c => !ConfigHelper.IsGlobalContentEnabled || (ConfigHelper.IsGlobalContentEnabled && c.OrgId != Constants.DefaultOrganizationId))
                .Join(this.DbContext.CourseUsers, c => c.CourseID, cu => cu.CourseId, (c, cu) => new { c.OrgId, cu.UserId })
                .Join(this.DbContext.MLXUser, cuf => cuf.UserId, u => u.UserID, (cuf, u) => new { courseOrgId = cuf.OrgId, userOrgId = u.OrganizationID })
                .Where(entry => entry.courseOrgId != entry.userOrgId)
                .CountAsync();
        }
    }
}
