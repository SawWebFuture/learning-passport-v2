// <copyright file="SqlCourseAdmin.cs" company="Microsoft Corporation">
// Copyright (c) Microsoft Corporation. All rights reserved.
// </copyright>
// <summary></summary>
// ***********************************************************************

namespace Microsoft.Learning.Mlx.DAL.Implementations
{
    using System;
    using System.Collections.Generic;
    using System.Data.Entity.Core.Objects;
    using System.Linq;
    using Microsoft.Extensions.Logging;
    using Microsoft.Learning.Mlx.Commons;
    using Microsoft.Learning.Mlx.DAL.Cache;
    using Microsoft.Learning.Mlx.DAL.Contracts;
    using Microsoft.Learning.Mlx.DAL.Contracts.CacheContracts;
    using Microsoft.Learning.Mlx.DAL.Implementations.CacheImplementations;
    using Microsoft.Learning.Mlx.DAL.Implementations.DatabaseImplementations;
    using Microsoft.Learning.Mlx.DataAccess.Entities;
    using Microsoft.Learning.Mlx.Models;

    /// <summary>
    /// SQL implementation for CourseInstructor schema
    /// </summary>
    public class SqlCourseAdmin : SqlCommonTask, ICourseAdmin
    {
        /// <summary>
        /// Private instance of user data cache
        /// </summary>
        private readonly ICUser cacheUser;

        /// <summary>
        /// Initializes a new instance of the <see cref="SqlCourseAdmin"/> class.
        /// </summary>
        /// <param name="logger">Logger.</param>
        public SqlCourseAdmin(ILogger logger)
             : this(logger, null)
        {
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="SqlCourseAdmin"/> class.
        /// </summary>
        /// <param name="logger">Logger.</param>
        /// <param name="context">The context.</param>
        public SqlCourseAdmin(ILogger logger, MlxContainer context)
        {
            this.cacheUser = new CacheUser(logger, CacheFactory.GetCacheInstance());
            this.Init(context);
        }

        /// <summary>
        /// Gets the course names for course admin.
        /// </summary>
        /// <param name="userId">The user identifier.</param>
        /// <returns>List of course names</returns>
        public List<string> GetCourseNamesForCourseAdmin(int userId)
        {
            return (from user in this.DbContext.MLXUser.Where(u => u.UserID == userId)
                    join courseAdmin in this.DbContext.CourseInstructors on user.EmailAddress equals courseAdmin.InstructorEmailId
                    join course in this.DbContext.Course on courseAdmin.CourseId equals course.CourseID
                    select course.CourseName).ToList();
        }

        /// <summary>
        /// Check if the user can perform course operations
        /// </summary>
        /// <param name="courseId">course id</param>
        /// <param name="userId">The user identifier.</param>
        /// <returns>True-if the user can perform course operations or false</returns>
        public bool CanAdminCourse(int courseId, int userId)
        {
            var canAdmin = new ObjectParameter("canAdmin", false);
            this.DbContext.spCanAdminCourse(userId, courseId, canAdmin);
            return (bool)canAdmin.Value;
        }

        /// <summary>
        /// Add admin to a course
        /// </summary>
        /// <param name="adminEmailId">The instructor email identifier.</param>
        /// <param name="courseId">the product id</param>
        /// <param name="currentUserId">The current user identifier.</param>
        public void AddCourseAdmin(string adminEmailId, int courseId, int currentUserId)
        {
            this.DbContext.spAddCourseInstructor(adminEmailId, courseId, currentUserId);

            // TODO: Find a way to avoid this explicit call. Need to see why user cache object with ObjectID as key is being created in offline.
            if (ConfigHelper.HubDevice)
            {
                MLXUser user = this.DbContext.MLXUser.Where(u => u.EmailAddress == adminEmailId).FirstOrDefault();
                this.cacheUser.RemoveUserBasedOnContact(user.ObjectID);
            }

            this.cacheUser.RemoveUserBasedOnContact(adminEmailId);
        }

        /// <summary>
        /// Removes the course admin.
        /// </summary>
        /// <param name="adminEmailId">The admin email identifier.</param>
        /// <param name="courseId">The course identifier.</param>
        /// <param name="currentUserId">The current user identifier.</param>
        public void RemoveCourseAdmin(string adminEmailId, int courseId, int currentUserId)
        {
            this.DbContext.spRemoveCourseInstructor(adminEmailId, courseId, currentUserId);
            
            // TODO: Find a way to avoid this explicit call. Need to see why user cache object with ObjectID as key is being created in offline.
            if (ConfigHelper.HubDevice)
            {
                MLXUser user = this.DbContext.MLXUser.Where(u => u.EmailAddress == adminEmailId).FirstOrDefault();
                this.cacheUser.RemoveUserBasedOnContact(user.ObjectID);
            }

            this.cacheUser.RemoveUserBasedOnContact(adminEmailId);
        }

        /// <summary>
        /// Get the course administrators.
        /// </summary>
        /// <param name="courseId">The course identifier.</param>
        /// <param name="skip">Number of rows to skip.</param>
        /// <param name="pageSize">Required page size.</param>
        /// <param name="roleBitMask">Role bit mask.</param>
        /// <returns>Returns user and admin details</returns>
        public CourseOfferEntity GetCoursesForAdmin(int courseId, int skip, int pageSize, long roleBitMask)
        {
            var currentUserRole = string.Empty;
            var model = new CourseUsersModel
            {
                Admins = this.DbContext.CourseInstructors.Where(ci => ci.CourseId == courseId)
                                                    .Join(this.DbContext.MLXUser, ci => ci.InstructorEmailId, u => u.EmailAddress, (ci, u) => new { ci, u })
                                                    .Where(uci => uci.u.IsActive)
                                                    .Join(this.DbContext.Course, uci => uci.ci.CourseId, c => c.CourseID, (uci, c) => new { uci.ci, uci.u, c.OrgId })
                                                    .GroupJoin(
                                                                this.DbContext.OrganizationAdmins,
                                                                uoci => new { contact = uoci.ci.InstructorEmailId, orgId = uoci.OrgId },
                                                                oa => new { contact = oa.AdminEmailId, orgId = oa.OrganizationId },
                                                                (uoci, oa) => new { addDate = uoci.ci.CreatedDate, user = uoci.u, orga = oa })
                                                    .SelectMany(
                                                                join => join.orga.DefaultIfEmpty(),
                                                                (u, oa) => new { addDate = u.addDate, u.user, oa })
                                                    .Where(el => el.oa == null)
                                                    .Select(res => new Admin
                                                    {
                                                        Id = res.user.UserID,
                                                        AdminEmailId = res.user.EmailAddress,
                                                        RoleType = res.user.RoleTypeBitMaskList.ToString(),
                                                        AddedDate = res.addDate
                                                    })
                                                    .ToList()
            };

            model.TotalAdmins = model.Admins.Count();
            var userRoles = Roles.GetRolesForBitmask(roleBitMask).ToList();
            currentUserRole = userRoles[userRoles.Count - 1];

            foreach (var item in model.Admins)
            {
                var roles = Roles.GetRolesForBitmask(Convert.ToInt64(item.RoleType)).ToList();
                item.RoleName = roles[roles.Count - 1];
            }

            model.Users = this.DbContext.spGetCourseUsers(courseId, pageSize, skip)
                           .Select(x => new User
                           {
                               Id = x.UserId,
                               FirstName = x.FirstName,
                               LastName = x.LastName,
                               EmailAddress = x.EmailAddress,
                               CreatedDateTime = x.CreatedDate
                           });

            model.TotalUsers = this.DbContext.CourseUsers.Where(cu => cu.CourseId == courseId).Count();
          
            if (skip + pageSize < model.TotalUsers || skip + pageSize < model.TotalAdmins)
            {
                model.NextPageLink = string.Concat("?courseId=", courseId, "&skip=", skip + pageSize, "&pageSize=", pageSize);
            }

            return new CourseOfferEntity
            {
                AdminModel = model,
                CurrentUserRole = currentUserRole
            };
        }

        /// <inheritdoc/>
        public CourseInstructors GetCourseAdmin(int courseId, string emailAddress)
        {
            return this.DbContext.CourseInstructors.Where(ci => ci.CourseId == courseId && ci.InstructorEmailId == emailAddress).FirstOrDefault();
        }
    }
}
