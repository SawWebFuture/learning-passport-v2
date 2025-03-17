// ***********************************************************************
// <copyright file="AuthorizationManager.cs" company="Microsoft Corporation">
// Copyright (c) Microsoft Corporation. All rights reserved.
// </copyright>
// <summary></summary>
// ***********************************************************************

namespace Microsoft.Learning.Mlx.Auth
{
    using System;
    using System.Collections.Generic;
    using System.Net;
    using System.Threading.Tasks;
    using Microsoft.Learning.Mlx.Commons;
    using Microsoft.Learning.Mlx.Commons.Enums;
    using Microsoft.Learning.Mlx.Commons.Exception;
    using Microsoft.Learning.Mlx.DAL;
    using Microsoft.Learning.Mlx.Models;

    /// <summary>
    /// For all RBAC related access checks for authorization
    /// </summary>
    public class AuthorizationManager
    {
        /// <summary>
        /// The Role bitmask Dictionary.
        /// </summary>
        private static readonly Dictionary<string, int> RoleDictionary = new ()
                {
                    { Roles.AnonymousAuthenticatedUser, 1 },
                    { Roles.Learner, 2 },
                    { Roles.Instructor, 4 },
                    { Roles.LearningPathAdministrator, 8 },
                    { Roles.GroupAdministrator, 16 },
                    { Roles.Administrator, 32 },
                    { Roles.SuperAdministrator, 64 },
                };

        /// <summary>
        /// Instance of IDataAccessFactory
        /// </summary>
        private readonly IDataAccessFactory dataAccessFactory;

        /// <summary>
        /// Initializes a new instance of the <see cref="AuthorizationManager"/> class.
        /// </summary>
        /// <param name="dataAccessFactory">Instance of IDataAccessFactory.</param>
        public AuthorizationManager(IDataAccessFactory dataAccessFactory)
        {
            this.dataAccessFactory = dataAccessFactory;
        }

        /// <summary>
        /// Check whether an user have a specific access or not.
        /// </summary>
        /// <param name="roleBitMask">The role bit mask of the user.</param>
        /// <param name="role">The role.</param>
        /// <returns>Value indicating whether an user have a specific access or not.</returns>
        public bool IsUserInRole(long roleBitMask, string role)
        {
            bool isInRole = false;
            if (RoleDictionary.ContainsKey(role))
            {
                RoleDictionary.TryGetValue(role, out int andValue);
                isInRole = (roleBitMask & andValue) > 1;
            }

            return isInRole;
        }

        /// <summary>Gets all allowed roles for user.</summary>
        /// <param name="user">The user.</param>
        /// <returns> List of all roles.</returns>
        public virtual HashSet<string> ListRoles(MlxUser user)
        {
            HashSet<string> userRoles = new ();
            foreach (string role in Roles.AllRoles)
            {
                if (IsUserInRole(user.RoleBitmask, role))
                {
                    userRoles.Add(role);
                }
            }

            return userRoles;
        }

        /// <summary>
        /// Checks if the user can perform organization related operations on a particular organization
        /// </summary>
        /// <param name="orgId">Organization Identifier</param>
        /// <param name="userContact">User Contact</param>
        /// <param name="roles">The roles.</param>
        /// <returns>Whether the user can perform the operation</returns>
        public async virtual Task<bool> CanPerformOrganizationAdminOperationsAsync(int orgId, string userContact, HashSet<string> roles)
        {
            try
            {
                return roles.Contains(Roles.SuperAdministrator) || await dataAccessFactory.GetOrgAdminInstance().IsOrganizationAdminAsync(orgId, userContact);
            }
            catch (Exception ex)
            {
                throw new HttpException(
                    httpStatus: HttpStatusCode.InternalServerError,
                    code: ErrorCode.InternalServerError.ToString(),
                    message: ErrorResource.InternalServerError,
                    innerException: ex);
            }
        }

        /// <summary>
        /// Checks if the user can perform organization related operations on a particular organization
        /// </summary>
        /// <param name="orgName">The organization name.</param>
        /// <param name="userContact">User Contact</param>
        /// <param name="roles">The roles.</param>
        /// <returns>Whether the user can perform the operation</returns>
        public async virtual Task<bool> CanPerformOrganizationAdminOperationsAsync(string orgName, string userContact, HashSet<string> roles)
        {
            try
            {
                if (roles.Contains(Roles.SuperAdministrator))
                {
                    return true;
                }
                else
                {
                    int organizationId = dataAccessFactory.GetOrganizationInstance().GetOrganizationByName(orgName).Id;
                    return await dataAccessFactory.GetOrgAdminInstance().IsOrganizationAdminAsync(organizationId, userContact);
                }
            }
            catch (Exception ex)
            {
                throw new HttpException(
                    httpStatus: HttpStatusCode.InternalServerError,
                    code: ErrorCode.InternalServerError.ToString(),
                    message: ErrorResource.InternalServerError,
                    innerException: ex);
            }
        }

        /// <summary>
        /// Checks if the user can perform organization related operations
        /// </summary>
        /// <param name="userContact">User Contact</param>
        /// <param name="roles">The roles.</param>
        /// <returns>Whether the user can perform the operation</returns>
        public virtual bool CanPerformOrganizationAdminOperations(string userContact, HashSet<string> roles)
        {
            try
            {
                if (roles.Contains(Roles.SuperAdministrator))
                {
                    return true;
                }
                else
                {
                    return this.dataAccessFactory.GetOrgAdminInstance().IsUserOrganizationAdmin(userContact);
                }
            }
            catch (Exception ex)
            {
                throw new HttpException(
                    httpStatus: HttpStatusCode.InternalServerError,
                    code: ErrorCode.InternalServerError.ToString(),
                    message: ErrorResource.InternalServerError,
                    innerException: ex);
            }
        }

        /// <summary>
        /// Checks if the user can perform learning path related operations on a particular learning path
        /// </summary>
        /// <param name="learningPathId">Learning Path Identifier</param>
        /// <param name="userId">User Identifier</param>
        /// <param name="roles">The roles.</param>
        /// <returns>Whether the user can perform the operation</returns>
        public virtual bool CanPerformLearningPathAdminOperations(int learningPathId, int userId, HashSet<string> roles)
        {
            try
            {
                return roles.Contains(Roles.SuperAdministrator) || dataAccessFactory.GetLearningPathAdminInstance(this.dataAccessFactory).IsLearningPathAdmin(learningPathId, userId);
            }
            catch (Exception ex)
            {
                throw new HttpException(
                    httpStatus: HttpStatusCode.InternalServerError,
                    code: ErrorCode.InternalServerError.ToString(),
                    message: ErrorResource.InternalServerError,
                    innerException: ex);
            }
        }

        /// <summary>
        /// Checks if the user can perform learning path related operations on a particular learning path
        /// </summary>
        /// <param name="learningPathId">Learning Path Identifier</param>
        /// <param name="userId">User Identifier</param>
        /// <param name="roles">The roles.</param>
        /// <returns>Whether the user can perform the operation</returns>
        public virtual async Task<bool> CanPerformLearningPathLearnerOperationsAsync(int learningPathId, int userId, HashSet<string> roles)
        {
            try
            {
                return CanPerformLearningPathAdminOperations(learningPathId, userId, roles) || ((await dataAccessFactory.GetLearningPathUserInstance().GetLearningPathUserActivityAsync(userId, learningPathId)) != default);
            }
            catch (Exception ex)
            {
                throw new HttpException(
                    httpStatus: HttpStatusCode.InternalServerError,
                    code: ErrorCode.InternalServerError.ToString(),
                    message: ErrorResource.InternalServerError,
                    innerException: ex);
            }
        }

        /// <summary>
        /// Determines whether the user can perform category operations for the specified category.
        /// </summary>
        /// <param name="categoryId">The category identifier.</param>
        /// <param name="userId">The user identifier.</param>
        /// <returns><c>true</c> if the user can perform category operations on the specified category; otherwise, <c>false</c>.</returns>
        public virtual bool CanPerformCategoryAdminOperations(int categoryId, int userId)
        {
            try
            {
                return dataAccessFactory.GetOfferAdminInstance().CanAdminCategory(categoryId, userId);
            }
            catch (Exception ex)
            {
                throw new HttpException(
                    httpStatus: HttpStatusCode.InternalServerError,
                    code: ErrorCode.InternalServerError.ToString(),
                    message: ErrorResource.InternalServerError,
                    innerException: ex);
            }
        }

        /// <summary>
        /// Checks if the user can perform course related operations for the given course
        /// </summary>
        /// <param name="courseId">course Id</param>
        /// <param name="userId">The user identifier.</param>
        /// <returns>True-if it is a course admin can perform operation or false</returns>
        public virtual bool CanPerformCourseAdminOperations(int courseId, int userId)
        {
            try
            {
                return dataAccessFactory.GetCourseAdminInstance().CanAdminCourse(courseId, userId);
            }
            catch (Exception ex)
            {
                throw new HttpException(
                    httpStatus: HttpStatusCode.InternalServerError,
                    code: ErrorCode.InternalServerError.ToString(),
                    message: ErrorResource.InternalServerError,
                    innerException: ex);
            }
        }

        /// <summary>
        /// Checks if the user can perform course related operations for the given course
        /// </summary>
        /// <param name="courseId">course Id</param>
        /// <param name="userId">The user identifier.</param>
        /// <returns>True-if it is a learner can perform operation or false</returns>
        public async virtual Task<bool> CanPerformCourseLearnerOperationsAsync(int courseId, int userId)
        {
            try
            {
                return await this.dataAccessFactory.GetCourseInstance().CanPerformCourseLearnerOperationsAsync(courseId, userId);
            }
            catch (Exception ex)
            {
                throw new HttpException(
                    httpStatus: HttpStatusCode.InternalServerError,
                    code: ErrorCode.InternalServerError.ToString(),
                    message: ErrorResource.InternalServerError,
                    innerException: ex);
            }
        }

        /// <summary>
        /// Checks if the user can perform group related operations on a particular group
        /// </summary>
        /// <param name="userId">User Identifier</param>
        /// <param name="groupId">Group Identifier</param>
        /// <param name="roles">The roles.</param>
        /// <returns>Whether the user can perform the operation</returns>
        public virtual bool CanPerformGroupAdminOperations(int userId, int groupId, HashSet<string> roles)
        {
            try
            {
                return roles.Contains(Roles.SuperAdministrator) || dataAccessFactory.GetGroupAdminInstance().IsGroupAdmin(userId, groupId);
            }
            catch (Exception ex)
            {
                throw new HttpException(
                    httpStatus: HttpStatusCode.InternalServerError,
                    code: ErrorCode.InternalServerError.ToString(),
                    message: ErrorResource.InternalServerError,
                    innerException: ex);
            }
        }

        /// <summary>
        /// Determines whether this instance [can perform restricted course group operation].
        /// </summary>
        /// <param name="roles">The roles.</param>
        /// <returns>
        ///   <c>true</c> if this instance [can perform restricted course group operation]; otherwise, <c>false</c>.
        /// </returns>
        public virtual bool CanPerformRestrictedCourseGroupAdminOperations(HashSet<string> roles)
        {
            try
            {
                RestrictedGroupType restrictedGroupType = dataAccessFactory.GetGlobalConfigInstance().IsRestrictGroupCourseFlagEnabled();
                if (roles.Contains(Roles.SuperAdministrator) && RestrictedGroupType.Enabled.Equals(restrictedGroupType))
                {
                    return true;
                }

                return false;
            }
            catch (Exception ex)
            {
                throw new HttpException(
                    httpStatus: HttpStatusCode.InternalServerError,
                    code: ErrorCode.InternalServerError.ToString(),
                    message: ErrorResource.InternalServerError,
                    innerException: ex);
            }
        }

        /// <summary>
        /// Checks if calling user can access the user profile or not.
        /// </summary>
        /// <param name="userId">The user identifier.</param>
        /// <param name="callingUserId">The calling user identifier.</param>
        /// <param name="callingUserRoleBitmask">The calling user role bit mask.</param>
        public virtual bool CanAccessUserProfile(int userId, int callingUserId, long callingUserRoleBitmask)
        {
            if (userId == callingUserId || IsUserInRole(callingUserRoleBitmask, Roles.SuperAdministrator) || IsUserInRole(callingUserRoleBitmask, Roles.GroupAdministrator))
            {
                return true;
            }

            return false;
        }

        /// <summary>
        /// Checks the valid course item and user access.
        /// </summary>
        /// <param name="itemId">The item identifier.</param>
        /// <param name="isKC">if set to <c>true</c> [is KC].</param>
        /// <param name="userId">The user identifier.</param>
        /// <returns>True, if the learner can access the course item, else false</returns>
        public virtual async Task<bool> CanPerformCourseItemLearnerOperationsAsync(int itemId, bool isKC, int userId)
        {
            try
            {
                return await this.dataAccessFactory.GetCourseItemInstance().CanPerformCourseItemLearnerOperationsAsync(itemId, isKC, userId);
            }
            catch (Exception ex)
            {
                throw new HttpException(
                    httpStatus: HttpStatusCode.InternalServerError,
                    code: ErrorCode.InternalServerError.ToString(),
                    message: ErrorResource.InternalServerError,
                    innerException: ex);
            }
        }
    }
}
