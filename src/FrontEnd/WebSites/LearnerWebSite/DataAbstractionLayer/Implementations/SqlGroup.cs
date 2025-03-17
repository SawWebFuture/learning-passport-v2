//-------------------------------------------------------------------------------------
// <copyright file="SqlGroup.cs" company="Microsoft Corporation">
// Copyright (c) Microsoft Corporation. All rights reserved.
// </copyright>
//-------------------------------------------------------------------------------------

namespace Microsoft.Learning.Mlx.DAL.Implementations
{
    using System;
    using System.Collections.Generic;
    using System.Data;
    using System.Data.Entity;
    using System.Data.Entity.Core.Objects;
    using System.Data.Entity.SqlServer;
    using System.Data.SqlClient;
    using System.Globalization;
    using System.Linq;
    using System.Net;
    using System.Threading.Tasks;
    using Microsoft.Extensions.Logging;
    using Microsoft.Learning.Mlx.Commons;
    using Microsoft.Learning.Mlx.Commons.Helpers;
    using Microsoft.Learning.Mlx.DAL.Cache;
    using Microsoft.Learning.Mlx.DAL.Contracts;
    using Microsoft.Learning.Mlx.DAL.Contracts.CacheContracts;
    using Microsoft.Learning.Mlx.DAL.Implementations.CacheImplementations;
    using Microsoft.Learning.Mlx.DAL.Implementations.DatabaseImplementations;
    using Microsoft.Learning.Mlx.DataAccess.Entities;
    using Microsoft.Learning.Mlx.Diagnostics;
    using Microsoft.Learning.Mlx.Models;
    using Microsoft.Learning.Mlx.Models.Enums;

    using static Microsoft.Learning.Mlx.Diagnostics.LoggingConstants;

    /// <summary>
    /// SQL implementation for Group schema.
    /// </summary>
    /// <seealso cref="IGroup" />
    public class SqlGroup : SqlCommonTask, IGroup
    {
        /// <summary>
        /// The SQL command timeout of 3 minutes for user report download in seconds
        /// </summary>
        private const int GroupUsersReportDownloadTimeout = 180;

        /// <summary>
        /// Gets or sets the availability of name
        /// </summary>
        /// <value>The availability of name.</value>
        private static string notavailable = "Not Available";

        /// <summary>
        /// Logger.
        /// </summary>
        private readonly ILogger<DataAccessFactory> logger;

        /// <summary>
        /// Instance of IDataAccessFactory
        /// </summary>
        private readonly IDataAccessFactory dataAccessFactory;

        /// <summary>
        /// Private instance of user data cache
        /// </summary>
        private readonly ICUser cacheUser;

        /// <summary>
        /// Initializes a new instance of the <see cref="SqlGroup"/> class.
        /// </summary>
        /// <param name="logger">Logger.</param>
        /// <param name="dataAccessFactory">Instance of IDataAccessFactory</param>
        /// <param name="connectionTimeout">Database connection timeout</param>
        public SqlGroup(ILogger<DataAccessFactory> logger, IDataAccessFactory dataAccessFactory, int? connectionTimeout)
            : this(logger, null, dataAccessFactory, connectionTimeout)
        {
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="SqlGroup"/> class.
        /// </summary>
        /// <param name="logger">Logger.</param>
        /// <param name="context">Container object</param>
        /// <param name="dataAccessFactory">Instance of IDataAccessFactory</param>
        /// <param name="connectionTimeout">Database connection timeout</param>
        public SqlGroup(ILogger<DataAccessFactory> logger, MlxContainer context, IDataAccessFactory dataAccessFactory, int? connectionTimeout)
        {
            this.logger = logger;
            this.dataAccessFactory = dataAccessFactory;
            this.cacheUser = new CacheUser(logger, CacheFactory.GetCacheInstance());
            this.Init(context, connectionTimeout);
        }

        /// <inheritdoc/>
        public GroupInfo Get(int groupId)
        {
            return this.DbContext.Group
                .Where(g => g.GroupID == groupId)
                .Select(res => new GroupInfo
                {
                    GroupId = res.GroupID,
                    GroupName = res.GroupName,
                    OrganizationId = res.OrgId
                }).FirstOrDefault();
        }

        /// <inheritdoc/>
        public bool IsGroupAdmin(int groupId, int userId)
        {
            return this.DbContext.GroupAdmin.Any(g => g.GroupId == groupId && g.AdminId == userId);
        }

        /// <summary>
        /// Gets group corresponding to group Id.
        /// </summary>
        /// <param name="groupId">The group Id.</param>
        /// <returns>True, if group exists in the database.</returns>
        public async Task<bool> IsValidGroupAsync(int groupId)
        {
            return await this.DbContext.Group.AnyAsync(g => g.GroupID == groupId);
        }

        /// <summary>
        /// Gets groups that the user is enrolled in.
        /// </summary>
        /// <param name="userId">The user identifier.</param>
        /// <returns>Groups that the user is enrolled in.</returns>
        public List<GroupInfo> GetGroupsForUser(int userId)
        {
            var group = this.DbContext.Group
                        .Join(this.DbContext.GroupUser.Where(gu => gu.UserId == userId), g => g.GroupID, gu => gu.GroupID, (g, gu) => new { g, gu })
                        .Select(res => new GroupInfo
                        {
                            GroupId = res.g.GroupID,
                            Rules = res.g.Rules
                        })
                        .ToList();

            return group;
        }

        /// <summary>
        /// Gets smart groups that the user is enrolled in.
        /// </summary>
        /// <param name="userId">The user identifier.</param>
        /// <returns>SmartGroups that the user is enrolled in.</returns>
        public List<GroupInfo> GetSmartGroupsForUser(int userId)
        {
            var group = this.DbContext.Group.Where(g => !string.IsNullOrEmpty(g.Rules))
                        .Join(this.DbContext.GroupUser.Where(gu => gu.UserId == userId), g => g.GroupID, gu => gu.GroupID, (g, gu) => new { g, gu })
                        .Select(res => new GroupInfo
                        {
                            GroupId = res.g.GroupID,
                            Rules = res.g.Rules
                        })
                        .ToList();

            return group;
        }

        /// <summary>
        /// Gets admin managed and self sign up courses assigned to specified Groups.
        /// </summary>
        /// <param name="groupIds">The group identifier hashset.</param>
        /// <returns>Hashset of courses in specified group</returns>
        public HashSet<int> GetAdminEnrollSelfEnrollCoursesAssignedToGroups(HashSet<int> groupIds)
        {
            var courseIdList = this.DbContext.CourseGroup
                               .Join(this.DbContext.Course.Where(c => c.CourseRegistrationFlow == (byte)CourseRegistrationFlow.SelfSignup || c.CourseRegistrationFlow == (byte)CourseRegistrationFlow.AdminManaged), cg => cg.CourseId, c => c.CourseID, (cg, c) => new { c.CourseID, c, cg })
                               .Where(fl => groupIds.Contains(fl.cg.GroupID))
                               .Select(res => res.c.CourseID)
                               .Distinct()
                               .ToHashSet();

            return courseIdList;
        }

        /// <summary>
        /// Gets admin managed and self sign up courses assigned to specified Groups.
        /// </summary>
        /// <param name="groupIds">The group identifier hashset.</param>
        /// <returns>Dictionary of course Ids by groups</returns>
        public Dictionary<int, List<int>> GetNonAutoEnrollCoursesAssignedToGroups(HashSet<int> groupIds)
        {
            Dictionary<int, List<int>> courseIdsByGroup = new Dictionary<int, List<int>>();
            var res = this.DbContext.CourseGroup.Where(cg => groupIds.Contains(cg.GroupID))
                               .Join(this.DbContext.Course.Where(c => c.CourseRegistrationFlow == (byte)CourseRegistrationFlow.SelfSignup || c.CourseRegistrationFlow == (byte)CourseRegistrationFlow.AdminManaged), cg => cg.CourseId, c => c.CourseID, (cg, c) => new { cg.GroupID, c.CourseID })
                               .GroupBy(g => g.GroupID);

            foreach (var group in res)
            {
                foreach (var cg in group)
                {
                    if (!courseIdsByGroup.ContainsKey(cg.GroupID))
                    {
                        courseIdsByGroup[cg.GroupID] = new List<int>() { cg.CourseID };
                    }
                    else
                    {
                        courseIdsByGroup[cg.GroupID].Add(cg.CourseID);
                    }
                }
            }

            return courseIdsByGroup;
        }

        /// <summary>
        /// Deletes specified user from specified groups.
        /// </summary>
        /// <param name="groupIds">The group identifier hashset.</param>
        /// <param name="userId">The user identifier.</param>
        public void DeleteUserFromGroups(HashSet<int> groupIds, int userId)
        {
            var groupusersremove = this.DbContext.GroupUser
                                   .Where(gu => gu.UserId == userId && groupIds.Contains(gu.GroupID));
            this.DbContext.GroupUser.RemoveRange(groupusersremove.AsEnumerable());
            this.DbContext.SaveChanges();
        }

        /// <summary>
        /// Get organization identifier of group.
        /// </summary>
        /// <param name="groupId">The group identifier.</param>
        /// <returns>The organization identifier of the group.</returns>
        public int GetGroupOrganizationId(int groupId)
        {
            return this.DbContext.Group.FirstOrDefault(g => g.GroupID == groupId).OrgId;
        }

        /// <summary>
        /// Gets group corresponding to group Id.
        /// </summary>
        /// <param name="groupId">The group Id.</param>
        /// <returns>The group rules string.</returns>
        public string GetGroupRules(int groupId)
        {
            var group = (from g in this.DbContext.Group
                         where g.GroupID == groupId
                         select g).FirstOrDefault();

            if (group != null)
            {
                return group.Rules;
            }

            return null;
        }

        /// <summary>
        /// Associates rules with a group.
        /// </summary>
        /// <param name="groupId">The group Id.</param>
        /// <param name="rules">Rules JSON string.</param>
        public void UpdateRulesInGroup(int groupId, string rules)
        {
            var group = (from g in this.DbContext.Group
                         where g.GroupID == groupId
                         select g).FirstOrDefault();

            group.Rules = rules;
            this.DbContext.SaveChanges();
        }

        /// <summary>
        /// Gets list of rule based groups in the system.
        /// </summary>
        /// <param name="orgId">The organization identifier.</param>
        /// <returns>Returns list of rule based groups in the system.</returns>
        public List<GroupInfo> GetAllRuleBasedGroups(int orgId)
        {
            List<GroupInfo> groupList = this.DbContext.Group.Where(x => !string.IsNullOrEmpty(x.Rules) && x.OrgId == orgId)
                                            .Select(x => new GroupInfo()
                                            {
                                                GroupId = x.GroupID,
                                                Rules = x.Rules
                                            }).ToList();
            return groupList;
        }

        /// <summary>
        /// Adds a Group.
        /// </summary>
        /// <param name="name">The group name.</param>
        /// /// <param name="adminEmail">Admin email address.</param>
        /// <param name="description">The group description.</param>
        /// <param name="creatorId">The id of group creator.</param>
        /// <param name="orgId">The org Id.</param>
        /// <returns>Group Added.</returns>
        public GroupInfo AddGroup(string name, string adminEmail, string description, int creatorId, int orgId)
        {
            if (!this.DbContext.Organization.Any(o => o.OrganizationID == orgId))
            {
                throw new SangamException(ErrorResource.ErrorOrganizationNotFound, ErrorResourceCode.ErrorOrganizationNotFound, HttpStatusCode.NotFound, Severity.Minor);
            }

            var newgroup = new Group
            {
                GroupName = name,
                Description = description,
                CreatedBy = creatorId,
                OrgId = orgId,
                CreateDateTime = DateTime.UtcNow,
                Rules = null,
            };

            SqlAzureExecutionStrategy sqlAzureRetryPolicy = new SqlAzureExecutionStrategy(
                Constants.SqlDatabaseMaxRetryCount,
                TimeSpan.FromSeconds(Constants.SqlDatabaseMaxRetryDelayInSeconds));

            try
            {
                sqlAzureRetryPolicy.Execute(
                    () =>
                    {
                        // Create new transaction to allow multiple SaveChanges() calls in a single transaction
                        using DbContextTransaction transaction = this.DbContext.Database.BeginTransaction();
                        this.DbContext.Group.Add(newgroup);
                        this.DbContext.SaveChanges();

                        // Collect all org admins corresponding to the group's orgId
                        IEnumerable<int> organizationAdminContactList = this.dataAccessFactory.GetOrgAdminInstance().GetOrganizationAdminIds(newgroup.OrgId);

                        // create a unique collection of all ids to add to group admin mapping
                        // add current user id to collection as well
                        HashSet<int> adminIds = new HashSet<int>(organizationAdminContactList)
                        {
                            creatorId
                        };

                        this.DbContext.GroupAdmin.AddRange(adminIds.Select(
                                                                            u => new GroupAdmin
                                                                            {
                                                                                AdminId = u,
                                                                                GroupId = newgroup.GroupID,
                                                                                CreateDateTime = DateTime.UtcNow
                                                                            }));
                        this.DbContext.SaveChanges();

                        transaction.Commit();
                    });
            }
            catch (Exception ex)
            {
                logger.LogError(ex, LoggerHelper.PrepareLogMessage(ex, null, ScenarioTags.AddGroup));
                throw new SangamException(ErrorResource.ErrorGenericAddGroup, ErrorResourceCode.ErrorGenericAddGroup, HttpStatusCode.InternalServerError, Severity.Significant);
            }

            GroupInfo group = new GroupInfo()
            {
                GroupId = newgroup.GroupID,
                GroupName = newgroup.GroupName
            };

            return group;
        }

        /// <summary>
        /// Adds users to group.
        /// </summary>
        /// <param name="loggedInId">The Id of currently logged in user.</param>
        /// <param name="userIds">The string of concatenated user Ids.</param>
        /// <param name="groupId">The Group Id.</param>
        public void AddUsersToGroup(int loggedInId, string userIds, int groupId)
        {
            this.DbContext.spAddUsersToGroup(loggedInId, userIds, groupId);
        }

        /// <summary>
        /// Imports users into system and group.
        /// </summary>
        /// <param name="loggedInId">The Id of currently logged in user.</param>
        /// <param name="input">The XML user string.</param>
        /// <param name="groupId">The Group Id.</param>
        /// <param name="orgId">The Organization Id.</param>
        public void ImportUsersIntoGroup(int loggedInId, string input, int groupId, int orgId = 1)
        {
            this.DbContext.spImportUsersIntoGroup(groupId, input, loggedInId, orgId);
        }

        /// <summary>
        /// Imports a single user into multiple group(s).
        /// </summary>
        /// <param name="loggedInId">The Id of currently logged in user.</param>
        /// <param name="groupIds">The concatenated string of user ids.</param>
        /// <param name="userId">The User Id.</param>
        public void ImportUserIntoGroups(int loggedInId, string groupIds, int userId)
        {
            this.DbContext.spAddUserToGroups(loggedInId, groupIds, userId);
        }

        /// <summary>
        /// Adds courses to group.
        /// </summary>
        /// <param name="loggedInId">The Id of currently logged in user.</param>
        /// <param name="coursePriorities">The XML string of course Id and priority mapping.</param>
        /// <param name="groupId">The Group Id.</param>
        public void AddCourseGroupMapping(int loggedInId, string coursePriorities, int groupId)
        {
            this.DbContext.spAddCourseGroupMapping(loggedInId, coursePriorities, groupId);
        }

        /// <summary>
        /// Assign courses to group's users.
        /// </summary>
        /// <param name="loggedInId">The Id of currently logged in user.</param>
        /// <param name="courseIds">The string of concatenated course Ids.</param>
        /// <param name="groupId">The Group Id.</param>
        public void AssignCoursesToGroupUsers(int loggedInId, string courseIds, int groupId)
        {
            this.DbContext.Configuration.EnsureTransactionsForFunctionsAndCommands = false;
            this.DbContext.spAssignCoursesToGroupUsers(loggedInId, courseIds, groupId);
        }

        /// <summary>
        /// Adds the courses to restrictedCourseGroup.
        /// </summary>
        /// <param name="loggedInId">The Id of currently logged in user.</param>
        /// <param name="courseIds">The list of course Ids.</param>
        /// <param name="groupId">The Group Id.</param>
        public void AddCoursesToRestrictedCourseGroup(int loggedInId, List<int> courseIds, int groupId)
        {
            string courseIdsStr = string.Join(",", courseIds);
            this.DbContext.spAddCoursesToRestrictedCourseGroup(loggedInId, courseIdsStr, groupId);
        }

        /// <summary>
        /// Adds group admin.
        /// </summary>
        /// <param name="adminEmail">The Admin's Email Id.</param>           
        /// <param name="groupId">The Group Id.</param>
        /// <param name="loggedInId">The Id of currently logged in user.</param>
        public void AddGroupAdmin(string adminEmail, int groupId, int loggedInId)
        {
            this.DbContext.spAddGroupAdmin(adminEmail, groupId, loggedInId);
            
            // TODO: Find a way to avoid this explicit call. Need to see why user cache object with ObjectID as key is being created in offline.
            if (ConfigHelper.HubDevice)
            {
                MLXUser user = this.DbContext.MLXUser.Where(u => u.EmailAddress == adminEmail).FirstOrDefault();
                this.cacheUser.RemoveUserBasedOnContact(user.ObjectID);
            }

            this.cacheUser.RemoveUserBasedOnContact(adminEmail);
        }

        /// <summary>
        /// Gets total number of users in group.
        /// </summary>
        /// <param name="groupId">The group Id.</param>
        /// <returns>The total number of users in group.</returns>
        public int GetTotalUsersInGroup(int groupId)
        {
            return this.DbContext.GroupUser.Where(x => x.GroupID == groupId).Count();
        }

        /// <summary>
        /// Gets Learner Performance Grid of specified Group in batches.
        /// </summary>
        /// <param name="groupId">The group Id.</param>
        /// <param name="firstRowIndex">The first row index.</param>
        /// <param name="pageSize">The page size.</param>
        /// <param name="searchTerm">The Search Query.</param>
        /// <returns>Learner Performance Grid of specified group in batches.</returns>
        public List<UserInfo> GetGroupLearnerPerformanceGrid(int groupId, int firstRowIndex, int pageSize, string searchTerm = null)
        {
            this.DbContext.Database.CommandTimeout = GroupUsersReportDownloadTimeout;
            var groupUsersDetails = this.DbContext.spGetLearnerPerformanceGridForGroupWithSearch(groupId, firstRowIndex, pageSize, searchTerm).ToList();
            if (groupUsersDetails != null && groupUsersDetails.Any())
            {
                return groupUsersDetails
                .Select(x => new UserInfo()
                {
                    Id = x.UserId,
                    Name = !string.IsNullOrEmpty(x.FirstName + x.LastName) ? x.FirstName + " " + x.LastName : notavailable,
                    FirstName = !string.IsNullOrEmpty(x.FirstName) ? x.FirstName : notavailable,
                    LastName = !string.IsNullOrEmpty(x.LastName) ? x.LastName : notavailable,
                    ProfilePicUrl = string.IsNullOrEmpty(x.ProfilePicUrl) ? notavailable : ContentDeliveryHelper.GetAbsoluteContentUrl(x.ProfilePicUrl),
                    ContactInfo = x.EmailAddress,
                    CustomProfileFields = x.CustomProfileFields,
                    CoursesCompleted = x.CoursesCompleted ?? 0,
                    CoursesEnrolled = x.CoursesEnrolled ?? 0,
                    AverageQuizScore = x.AvgQuizScore ?? 0,
                    CertificatesReceived = x.NumberOfCertificatesReceived ?? 0,
                    CourseCompletionPercentage = x.CourseCompletionPercentage ?? 0
                }).ToList();
            }

            return new List<UserInfo>();
        }

        /// <summary>
        /// Gets Learner Performance Grid of specified Group and Course in batches.
        /// </summary>
        /// <param name="groupId">The group Id.</param>
        /// <param name="courseId">The course Id.</param>
        /// <param name="firstRowIndex">The first row index.</param>
        /// <param name="pageSize">The page size.</param>
        /// <param name="searchTerm">The Search Query.</param>
        /// <returns>Learner Performance Grid of specified group in batches.</returns>
        public GroupCourseUserAnalytics GetGroupLearnerPerformanceGridInCourse(int groupId, int courseId, int firstRowIndex, int pageSize, string searchTerm = null)
        {
            this.DbContext.Database.CommandTimeout = GroupUsersReportDownloadTimeout;
            GroupCourseUserAnalytics groupCourseUserAnalytics = new GroupCourseUserAnalytics();
            var averageGroupCompletion = new ObjectParameter("AverageGroupCompletion", typeof(double?));
            var groupUsersDetails = this.DbContext.spGetLearnerPerformanceGridForGroupInCourseWithSearch(groupId, courseId, firstRowIndex, pageSize, searchTerm).ToList();
            this.DbContext.spGetAverageGroupCompletionPercentageForCourse(groupId, courseId, averageGroupCompletion);
            groupCourseUserAnalytics.UserList = new List<UserInfo>();
            if (groupUsersDetails != null && groupUsersDetails.Any())
            {
                List<UserInfo> userInfoList = groupUsersDetails
                .Select(x => new UserInfo()
                {
                    Id = x.UserId,
                    Name = !string.IsNullOrEmpty(x.FirstName + x.LastName) ? x.FirstName + " " + x.LastName : notavailable,
                    FirstName = !string.IsNullOrEmpty(x.FirstName) ? x.FirstName : notavailable,
                    LastName = !string.IsNullOrEmpty(x.LastName) ? x.LastName : notavailable,
                    ProfilePicUrl = string.IsNullOrEmpty(x.ProfilePicUrl) ? notavailable : ContentDeliveryHelper.GetAbsoluteContentUrl(x.ProfilePicUrl),
                    ContactInfo = x.EmailAddress,
                    CustomProfileFields = x.CustomProfileFields,
                    AverageQuizScore = x.AvgQuizScore ?? 0,
                    CourseCompletionPercentage = x.CourseCompletionPercentage ?? 0,
                    CourseModuleCompleted = x.CourseModuleCompleted ?? 0,
                    TotalCourseItem = x.TotalCourseItemInCourse ?? 0,
                    CourseEndDate = x.CourseEndDatetime
                }).ToList();
                groupCourseUserAnalytics.UserList = userInfoList;
            }

            groupCourseUserAnalytics.AverageGroupCompletionPercentage = (double)averageGroupCompletion.Value;
            return groupCourseUserAnalytics;
        }

        /// <summary>
        /// Gets batch of users in specified Group.
        /// </summary>
        /// <param name="groupId">The group Id.</param>
        /// <returns>List of batch of users in specified group</returns>
        public List<int> GetUsersInGroup(int groupId)
        {
            return this.DbContext.GroupUser.Where(x => x.GroupID == groupId).Select(x => x.UserId).ToList();
        }

        /// <summary>
        /// Gets batch of users in specified Group.
        /// </summary>
        /// <param name="groupId">The group Id.</param>
        /// <param name="skip">Number of elements skipped.</param>
        /// <param name="take">Number of elements taken.</param>
        /// <returns>List of batch of users in specified group</returns>
        public List<int> GetUsersInGroup(int groupId, int skip, int take)
        {
            return this.DbContext.spGetGroupUsers(groupId, take, skip).Where(x => x.HasValue).Select(x => x.Value).ToList();
        }

        /// <summary>
        /// Gets batch of users in specified Group.
        /// </summary>
        /// <param name="groupId">The group Id.</param>
        /// <param name="firstUserID">First User ID.</param>
        /// <param name="lastUserID">Last User ID.</param>
        /// <returns>List of batch of users in specified group</returns>
        public List<int> GetUsersBatchInGroup(int groupId, int firstUserID, int lastUserID)
        {
            return this.DbContext.spGetGroupUsersInBatch(groupId, firstUserID, lastUserID).Where(x => x.HasValue).Select(x => x.Value).ToList();
        }

        /// <summary>
        /// Gets all categories in group.
        /// </summary>
        /// <param name="groupId">The Group Id.</param>
        /// <returns>List of CategoryInfo</returns>
        public List<CategoryLocalizedInfo> GetCategoriesInGroup(int groupId)
        {
            var categoryList = (from courseGroup in this.DbContext.CourseGroup
                                join course in this.DbContext.Course on courseGroup.CourseId equals course.CourseID
                                join offerProduct in this.DbContext.OfferProduct on course.CourseID equals offerProduct.CourseID
                                join offer in this.DbContext.Offer
                                on offerProduct.OfferID equals offer.OfferID
                                where courseGroup.GroupID == groupId
                                select new CategoryLocalizedInfo()
                                {
                                    CategoryIdKey = offer.OfferID,
                                    CategoryName = offer.OfferName,
                                    CategoryNames = offer.LocalizedOfferNames,
                                    DefaultLanguageCode = offer.DefaultLanguageCode
                                }).ToList().GroupBy(x => x.CategoryIdKey).Select(grp => grp.First()).ToList();
            return categoryList;
        }

        /// <summary>
        /// Gets courses in specified Group.
        /// </summary>
        /// <param name="groupId">The group Id.</param>
        /// <returns>List of courses in specified group</returns>
        public List<CourseInfo> GetCoursesInGroup(int groupId)
        {
            var courseList = (from courseGroup in this.DbContext.CourseGroup
                              join course in this.DbContext.Course on courseGroup.CourseId equals course.CourseID
                              join offerProduct in this.DbContext.OfferProduct on course.CourseID equals offerProduct.CourseID
                              join offer in this.DbContext.Offer on offerProduct.OfferID equals offer.OfferID
                              where courseGroup.GroupID == groupId
                              select new CourseInfo()
                              {
                                  CourseIdKey = course.CourseID,
                                  CourseName = course.CourseName,
                                  ParentId = offer.OfferID,
                                  CoursePriority = ((CoursePriority)courseGroup.Priority).ToString()
                              }).ToList();
            return courseList;
        }

        /// <summary>
        /// Get admins of a Group.
        /// </summary>
        /// <param name="groupId">The group Id.</param>
        /// <returns>List of Admins Of group</returns>
        public List<GroupAdminInfo> GetAdminsOfGroup(int groupId)
        {
            var adminList = this.DbContext.GroupAdmin.Where(ga => ga.GroupId == groupId)
                                                    .Join(this.DbContext.MLXUser, ga => ga.AdminId, u => u.UserID, (ga, u) => new { ga, u })
                                                    .Join(this.DbContext.Group, uga => uga.ga.GroupId, g => g.GroupID, (uga, g) => new { uga.ga, uga.u, g.OrgId })
                                                    .GroupJoin(
                                                                this.DbContext.OrganizationAdmins,
                                                                uoga => new { contact = uoga.u.EmailAddress, orgId = uoga.OrgId },
                                                                oa => new { contact = oa.AdminEmailId, orgId = oa.OrganizationId },
                                                                (uoga, oa) => new { user = uoga.u, orga = oa })
                                                    .SelectMany(
                                                                join => join.orga.DefaultIfEmpty(),
                                                                (u, oa) => new { u.user, oa })
                                                    .Where(el => el.oa == null)
                                                    .Select(res => new GroupAdminInfo
                                                    {
                                                        Id = res.user.UserID,
                                                        Name = !string.IsNullOrEmpty(res.user.FirstName + " " + res.user.LastName) ? res.user.FirstName + " " + res.user.LastName : notavailable,
                                                        ContactInfo = res.user.EmailAddress
                                                    })
                                                    .ToList();
            return adminList;
        }

        /// <summary>
        /// Gets list of groups for an admin.
        /// </summary>
        /// <param name="adminId">The admin Id.</param>
        /// <param name="isSuperAdministrator">Boolean value defining whether the user is Super Administrator</param>
        /// <returns>List of Groups associated to the admin</returns>
        public List<GroupInfo> GetGroupsBelongingToAdmin(int adminId, bool isSuperAdministrator)
        {
            List<GroupInfo> groups = this.GetGroupsForAdmin(adminId, isSuperAdministrator);
            foreach (GroupInfo group in groups)
            {
                group.GroupType = ((GroupType)Enum.ToObject(typeof(GroupType), Convert.ToByte(group.GroupType, CultureInfo.InvariantCulture))).ToString();
            }

            return groups;
        }

        /// <summary>
        /// Gets list of groups for an admin based on search term.
        /// </summary>
        /// <param name="adminId">The admin Id.</param>
        /// <param name="isSuperAdministrator">Boolean value defining whether the user is Super Administrator</param>
        /// <param name="searchTerm">The Search Query.</param>
        /// <returns>List of Groups associated to the admin</returns>
        public Task<List<spSearchGroups_Result>> SearchGroupsAsync(int adminId, bool isSuperAdministrator, string searchTerm)
        {
            return this.DbContext.Database.SqlQuery<spSearchGroups_Result>(
           "EXEC [MSLCatalog].[spSearchGroups] @adminId, @isSuperAdministrator, @searchTerm",
           new SqlParameter("@adminId", adminId)
           {
               SqlDbType = SqlDbType.Int
           },
           new SqlParameter("@isSuperAdministrator", isSuperAdministrator)
           {
               SqlDbType = SqlDbType.Bit
           },
           new SqlParameter("@searchTerm", searchTerm)
           {
               SqlDbType = SqlDbType.NVarChar
           }).ToListAsync();
        }

        /// <summary>
        /// Edits Group Details.
        /// </summary>
        /// <param name="name">The group name.</param>
        /// <param name="description">The description.</param>
        /// <param name="groupId">The id of group.</param>
        /// <param name="orgId">The org identifier.</param>
        public void EditGroupDetails(string name, string description, int groupId, int orgId)
        {
            var group = (from g in this.DbContext.Group
                         where g.GroupID == groupId
                         select g).FirstOrDefault();

            group.GroupName = name;

            // If the passed OrgId is not same as org of the group, then we update it.
            if (group.OrgId != orgId)
            {
                group.OrgId = orgId;

                // Collect all org admins corresponding to the orgId
                IEnumerable<int> organizationAdminContactList = this.dataAccessFactory.GetOrgAdminInstance().GetOrganizationAdminIds(orgId);

                // Collect existing group admins
                IEnumerable<int> existinGroupAdminContactList = this.DbContext.GroupAdmin.Where(ga => ga.GroupId == groupId).Select(ga => ga.AdminId);

                // Filter the new admin to be added
                organizationAdminContactList = organizationAdminContactList.Except(existinGroupAdminContactList);

                // create a unique collection of all ids to add to group admin mapping
                HashSet<int> adminIds = new HashSet<int>(organizationAdminContactList);

                // Add org admins to group admin mapping
                this.DbContext.GroupAdmin.AddRange(adminIds.Select(
                                                                    u => new GroupAdmin
                                                                    {
                                                                        AdminId = u,
                                                                        GroupId = groupId,
                                                                        CreateDateTime = DateTime.UtcNow
                                                                    }));
            }

            if (!string.IsNullOrWhiteSpace(description))
            {
                group.Description = description;
            }

            this.DbContext.SaveChanges();
        }

        /// <summary>
        /// Deletes specified group.
        /// </summary>
        /// <param name="groupId">The Group Id.</param>
        /// <param name="isSuperAdministrator">Boolean value defining whether the user is Super Administrator</param>
        public async Task DeleteGroupAsync(int groupId, bool isSuperAdministrator)
        {
            var groupremove = this.DbContext.Group.SingleOrDefault(g => g.GroupID == groupId);

            ////Find the admins who are admins of only this group
            List<GroupAdminInfo> adminsOfGroup = this.GetAdminsOfGroup(groupId);

            ////Remove group
            this.DbContext.Group.Remove(groupremove);

            ////Remove roletype of admin and revert to user only if he was no longer an admin of any group
            foreach (GroupAdminInfo admin in adminsOfGroup)
            {
                List<GroupInfo> groupsBelongingToAdmin = this.GetGroupsBelongingToAdmin(admin.Id, isSuperAdministrator);

                if (groupsBelongingToAdmin != null && groupsBelongingToAdmin.Count == 1)
                {
                    IUser userDataAccess = dataAccessFactory.GetUserInstance();
                    await userDataAccess.RevokeSpecificRolePermissionsAsync(admin.Id, Roles.GroupAdministrator);
                }
            }

            await this.DbContext.SaveChangesAsync();
        }

        /// <summary>
        /// Deletes users from specified group.
        /// </summary>
        /// <param name="userIdList">The List of GroupIds.</param>
        /// <param name="groupId">The Group Id.</param>
        public void DeleteUsersInGroup(List<int> userIdList, int groupId)
        {
            var groupusersremove = from groupuser in this.DbContext.GroupUser
                                   where userIdList.Contains(groupuser.UserId)
                                   where groupuser.GroupID == groupId
                                   select groupuser;
            this.DbContext.GroupUser.RemoveRange(groupusersremove.AsEnumerable());
            this.DbContext.SaveChanges();
        }

        /// <summary>
        /// Deletes courses from specified group.
        /// </summary>
        /// <param name="courseIdList">The List of CourseIds.</param>
        /// <param name="groupId">The Group Id.</param>
        public void DeleteCoursesInGroup(List<int> courseIdList, int groupId)
        {
            var coursegroupremove = from coursegroup in this.DbContext.CourseGroup
                                    where courseIdList.Contains(coursegroup.CourseId)
                                    where coursegroup.GroupID == groupId
                                    select coursegroup;
            this.DbContext.CourseGroup.RemoveRange(coursegroupremove.AsEnumerable());
            this.DbContext.SaveChanges();
        }

        /// <summary>
        /// Deletes courses from restricted course group.
        /// </summary>
        /// <param name="courseIdList">The List of CourseIds.</param>
        /// <param name="groupId">The Group Id.</param>
        public void DeleteCoursesFromRestrictedCourseGroup(List<int> courseIdList, int groupId)
        {
            var restrictedcoursegroupremove = from restrictedcoursegroup in this.DbContext.RestrictedCourseGroup
                                              where courseIdList.Contains(restrictedcoursegroup.CourseID)
                                              where restrictedcoursegroup.GroupID == groupId
                                              select restrictedcoursegroup;
            this.DbContext.RestrictedCourseGroup.RemoveRange(restrictedcoursegroupremove.AsEnumerable());
            this.DbContext.SaveChanges();
        }

        /// <summary>
        /// Deletes group admin.
        /// </summary>
        /// <param name="adminId">The Admin's User Id.</param>
        /// <param name="groupId">The Group Id.</param>
        /// <returns> True, if the admin is mapped to another existing group, false otherwise.</returns>
        public bool DeleteGroupAdmin(int adminId, int groupId)
        {
            var admingroupremove = from groupadmin in this.DbContext.GroupAdmin
                                   where groupadmin.AdminId == adminId
                                   where groupadmin.GroupId == groupId
                                   select groupadmin;
            this.DbContext.GroupAdmin.RemoveRange(admingroupremove.AsEnumerable());
            this.DbContext.SaveChanges();

            //// Remove roletype of group admin only if he in no longer an admin of any group
            var adminExists = this.DbContext.GroupAdmin.Where(x => x.AdminId == adminId).FirstOrDefault();
            if (adminExists == null)
            {
                return false;
            }

            return true;
        }

        /// <summary>
        /// Gets the groups created by user.
        /// </summary>
        /// <param name="userId">The user identifier.</param>
        /// <returns>List of group names</returns>
        public List<GroupInfo> GetGroupsCreatedByUser(int userId)
        {
            return this.DbContext.Group.Where(g => g.CreatedBy == userId).Select(
                g => new GroupInfo()
                {
                    GroupName = g.GroupName,
                    GroupDescription = g.Description
                }).ToList();
        }

        /// <summary>
        /// Gets the group users added by this user.
        /// </summary>
        /// <param name="userId">The user identifier.</param>
        /// <returns>List of GroupInfo</returns>
        public List<GroupInfo> GetGroupUsersAddedByThisUser(int userId)
        {
            return (from grpUser in this.DbContext.GroupUser.Where(gu => gu.CreatedBy == userId)
                    join grp in this.DbContext.Group on grpUser.GroupID equals grp.GroupID
                    group grpUser by new { grp.GroupID, grp.GroupName } into grouped
                    select new GroupInfo()
                    {
                        GroupName = grouped.Key.GroupName,
                        NumberOfUsers = grouped.Count()
                    }).ToList();
        }

        /// <summary>
        /// If the restrictedGroupCourse flag is enabled, then select only those courses from <paramref name="courseIds" />
        /// which are present in restrictedCourseGroup table and the courses for which the user is added as an admin. This is
        /// done to block assignment of unauthorized courses by the Admin.
        /// Else return the same <paramref name="courseIds" /></summary>
        /// <param name="courseIds">The course ids.</param>
        /// <param name="groupId">The group identifier.</param>
        /// <param name="userId">The user identifier.</param>
        /// <param name="roles">The role of the user.</param>
        /// <returns>The list of course ids.</returns>
        public List<int> FilterCoursesInCourseIds(List<int> courseIds, int groupId, string userId, HashSet<string> roles)
        {
            RestrictedGroupType restrictedGroupType = dataAccessFactory.GetGlobalConfigInstance().IsRestrictGroupCourseFlagEnabled();

            if (groupId != 0 && RestrictedGroupType.Enabled.Equals(restrictedGroupType))
            {
                HashSet<int> filteredCourseId = new HashSet<int>();

                // filter course in restricted courses
                filteredCourseId.UnionWith(this.FilterCoursesFromRestrictedCourseGroup(courseIds, groupId));

                // filter courses for which the user is the adminstrator (i.e category Admin)
                if (roles.Contains(Roles.Administrator))
                {
                    filteredCourseId.UnionWith(this.FilterCoursesForWhichUserIsCategoryAdmin(courseIds, userId));
                }

                // filter courses for which user is the course admin
                if (roles.Contains(Roles.Instructor))
                {
                    filteredCourseId.UnionWith(this.FilterCoursesForWhichUserIsCourseAdmin(courseIds, userId));
                }

                return filteredCourseId.ToList();
            }

            return courseIds;
        }

        /// <summary>
        /// Copy Group course information from CourseGroup table to RestrictedCourseGroup table
        /// This method is in place to maintain consistency.
        /// When the "Restricted Course Assignment Access" is enabled from UI, 
        /// we also want to copy courses from CourseGroup to RestrictedCourseGroup, 
        /// so that at least the courses that are initially allowed, remains enabled.
        /// </summary>
        /// <param name="userId">User id to log who enables the flag to restrict course flag</param>
        public void CopyCourseFromCourseGroupToRestrictedCourseGroup(int userId)
        {
            this.DbContext.spCopyCourseGroupToRestrictedCourseGroup(userId);
        }

        /// <summary>
        /// Given group identifier and a list of course identifiers, return the list of courses, which are assigned to the group
        /// </summary>
        /// <param name="groupId">Group identifier.</param>
        /// <param name="courseIds">List of Course identifiers.</param>
        /// <returns>The list of course identifiers.</returns>
        public IEnumerable<int> GetAssignedCourses(int groupId, List<int> courseIds)
        {
            return this.DbContext.CourseGroup
                                .Where(cg => cg.GroupID == groupId && courseIds.Contains(cg.CourseId))
                                .Select(cg => cg.CourseId);
        }

        /// <summary>
        /// Gets max priorities of courses assigned to the specified user via groups
        /// </summary>
        /// <param name="userId">The users identifier</param>
        public Task<Dictionary<int, int>> GetCoursePrioritiesForUserAsync(int userId)
        {
            return this.DbContext.GroupUser.Where(gu => gu.UserId == userId)
                                           .Join(this.DbContext.CourseGroup.Where(cg => cg.Priority > 0), gu => gu.GroupID, cg => cg.GroupID, (gu, cg) => new { cg.CourseId, cg.Priority })
                                           .GroupBy(cg => cg.CourseId)
                                           .Select(cg => new
                                           {
                                               CourseId = cg.Key,
                                               Priority = cg.Max(g => g.Priority)
                                           })
                                           .ToDictionaryAsync(cg => cg.CourseId, cg => cg.Priority);
        }

        /// <inheritdoc/>
        public async Task DeleteAsync(List<int> courseIds)
        {
            // Remove entries of the selected courses from CourseGroup.
            this.DbContext.CourseGroup.RemoveRange(this.DbContext.CourseGroup.Where(cg => courseIds.Contains(cg.CourseId)));

            await this.DbContext.SaveChangesAsync();
        }

        /// <summary>
        /// Get number of instances, where course and group's organization do not match and 
        /// neither the group is not in default Organization nor the course is in default Organization
        /// </summary>
        public Task<int> GetGroupCourseOrgMismatchCountAsync()
        {
            return this.DbContext.Group.Where(g => g.OrgId != Constants.DefaultOrganizationId)
                .Join(this.DbContext.CourseGroup, g => g.GroupID, cg => cg.GroupID, (g, cg) => new { g.OrgId, g.GroupID, cg.CourseId })
                .Join(this.DbContext.Course.Where(c => !ConfigHelper.IsGlobalContentEnabled || (ConfigHelper.IsGlobalContentEnabled && c.OrgId != Constants.DefaultOrganizationId)), cgf => cgf.CourseId, c => c.CourseID, (cgf, c) => new { groupOrgId = cgf.OrgId, courseOrgId = c.OrgId })
                .Where(entry => entry.courseOrgId != entry.groupOrgId)
                .CountAsync();
        }

        /// <summary>
        /// Get number of instances, where user and group's organization do not match and 
        /// the group is not in default Organization
        /// </summary>
        public Task<int> GetGroupUserOrgMismatchCountAsync()
        {
            return this.DbContext.Group.Where(g => g.OrgId != Constants.DefaultOrganizationId)
                .Join(this.DbContext.GroupUser, g => g.GroupID, gu => gu.GroupID, (g, gu) => new { g.OrgId, gu.GroupID, gu.UserId })
                .Join(this.DbContext.MLXUser, guf => guf.UserId, u => u.UserID, (guf, u) => new { groupOrgId = guf.OrgId, userOrgId = u.OrganizationID })
                .Where(entry => entry.groupOrgId != entry.userOrgId)
                .CountAsync();
        }

        /// <summary>
        /// Gets list of groups for an admin.
        /// </summary>
        /// <param name="adminId">The admin Id.</param>
        /// <param name="isSuperAdministrator">Boolean value defining whether the user is Super Administrator</param>
        /// <returns>List of Groups associated to the admin</returns>
        private List<GroupInfo> GetGroupsForAdmin(int adminId, bool isSuperAdministrator)
        {
            if (isSuperAdministrator)
            {
                var list = (from groups in this.DbContext.Group
                            join organization in this.DbContext.Organization on groups.OrgId equals organization.OrganizationID
                            select new GroupInfo()
                            {
                                GroupId = groups.GroupID,
                                GroupName = groups.GroupName,
                                GroupType = groups.GroupType.ToString(),
                                Rules = groups.Rules,
                                OrganizationId = groups.OrgId,
                                OrganizationName = organization.OrganizationName,
                            }).ToList();
                return list;
            }

            var groupList = (from groupadmin in this.DbContext.GroupAdmin
                             join groups in this.DbContext.Group
                             on groupadmin.GroupId equals groups.GroupID
                             join organization in this.DbContext.Organization on groups.OrgId equals organization.OrganizationID
                             join groupuser in this.DbContext.GroupUser
                             on groups.GroupID equals groupuser.GroupID into left
                             from x in left.DefaultIfEmpty()
                             where groupadmin.AdminId == adminId
                             group x by new { groups.GroupID, groups.GroupName, groups.Description, groups.GroupType, groups.Rules, groups.OrgId, organization.OrganizationName } into grouped
                             select new GroupInfo()
                             {
                                 GroupId = grouped.Key.GroupID,
                                 GroupName = grouped.Key.GroupName,
                                 GroupDescription = grouped.Key.Description,
                                 GroupType = grouped.Key.GroupType.ToString(),
                                 NumberOfUsers = grouped.Count(t => t.MLXUser1 != null),
                                 Rules = grouped.Key.Rules,
                                 OrganizationId = grouped.Key.OrgId,
                                 OrganizationName = grouped.Key.OrganizationName,
                             }).ToList();

            return groupList;
        }

        /// <summary>
        /// Filters the courses from restricted course group.
        /// </summary>
        /// <param name="courseIds">The course ids.</param>
        /// <param name="groupId">The group identifier.</param>
        /// <returns>Filtered course ids. </returns>
        private List<int> FilterCoursesFromRestrictedCourseGroup(List<int> courseIds, int groupId)
        {
            HashSet<int> courseIdSet = new HashSet<int>(courseIds);
            return (from restrictedcoursegroup in this.DbContext.RestrictedCourseGroup
                    where restrictedcoursegroup.GroupID == groupId
                    where courseIdSet.Contains(restrictedcoursegroup.CourseID)
                    select restrictedcoursegroup.CourseID).ToList();
        }

        /// <summary>
        /// Filters the courses for which user is category admin.
        /// </summary>
        /// <param name="courseIds">The course ids.</param>
        /// <param name="userId">The user identifier.</param>
        /// <returns>Filtered course ids. </returns>
        private List<int> FilterCoursesForWhichUserIsCategoryAdmin(List<int> courseIds, string userId)
        {
            HashSet<int> offerIds = new HashSet<int>();
            HashSet<int> courseIdSet = new HashSet<int>(courseIds);
            var administrableItemsForUser = this.GetAdministrableItemsForUser(userId);
            offerIds.UnionWith(administrableItemsForUser.Select(c => c.OfferId).ToList());

            return (from offer in this.DbContext.Offer
                    join offerProduct in this.DbContext.OfferProduct on offer.OfferID equals offerProduct.OfferID
                    join course in this.DbContext.Course on offerProduct.CourseID equals course.CourseID
                    where offerIds.Contains(offer.OfferID) && courseIdSet.Contains(course.CourseID)
                    select course.CourseID).ToList();
        }

        /// <summary>
        /// Filters the courses for which user is course admin.
        /// </summary>
        /// <param name="courseIds">The course ids.</param>
        /// <param name="userId">The user identifier.</param>
        /// <returns>Filtered course ids. </returns>
        private List<int> FilterCoursesForWhichUserIsCourseAdmin(List<int> courseIds, string userId)
        {
            var instructorcourses = this.DbContext.spGetCoursesForInstructor(userId);
            HashSet<int> courseIdSet = new HashSet<int>();
            courseIdSet.UnionWith(instructorcourses.Select(c => c.CourseID).ToList());
            List<int> instructorCourseItems = courseIds.Where(x => courseIdSet.Contains(x)).ToList();
            return instructorCourseItems;
        }

        /// <summary>
        /// Gets the administrable items for user.
        /// </summary>
        /// <param name="userId">The user identifier.</param>
        /// <returns>List Administrative Items.</returns>
        private List<AdministrableItems> GetAdministrableItemsForUser(string userId)
        {
            return this.DbContext.spGetAdministrableItemsForUser(userId)
                                .Select(c => new AdministrableItems
                                {
                                    ItemType = c.ItemType,
                                    OrganizationId = c.OrganizationId,
                                    OrganizationName = c.OrganizationName,
                                    OfferId = c.OfferId,
                                    OfferName = c.OfferName
                                }).ToList();
        }
    }
}
