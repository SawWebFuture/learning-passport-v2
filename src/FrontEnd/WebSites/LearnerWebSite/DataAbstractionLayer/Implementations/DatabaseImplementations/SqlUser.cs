// ***********************************************************************
// <copyright file="SqlUser.cs" company="Microsoft Corporation">
// Copyright (c) Microsoft Corporation. All rights reserved.
// </copyright>
// <summary></summary>
// ***********************************************************************

namespace Microsoft.Learning.Mlx.DAL.Implementations.DatabaseImplementations
{
    using System;
    using System.Collections.Generic;
    using System.Data;
    using System.Data.Entity;
    using System.Data.Entity.Core.Objects;
    using System.Data.SqlClient;
    using System.Linq;
    using System.Net;
    using System.Threading.Tasks;
    using Microsoft.Extensions.Logging;
    using Microsoft.Learning.Mlx.Commons;
    using Microsoft.Learning.Mlx.Commons.Helpers;
    using Microsoft.Learning.Mlx.DAL.Contracts.DatabaseContracts;
    using Microsoft.Learning.Mlx.DAL.Helpers;
    using Microsoft.Learning.Mlx.DataAccess.Entities;
    using Microsoft.Learning.Mlx.Diagnostics;
    using Microsoft.Learning.Mlx.Models;
    using Microsoft.Learning.Mlx.Models.Users;

    using Newtonsoft.Json;
    using Newtonsoft.Json.Linq;

    using static Microsoft.Learning.Mlx.Diagnostics.LoggingConstants;

    /// <summary>
    /// SQL Implementation of IUser interface
    /// </summary>
    public class SqlUser : SqlCommonTask, IDBUser
    {
        /// <summary>
        /// The SQL command timeout of 3 minutes for user report download in seconds
        /// </summary>
        private const int UsersReportDownloadTimeout = 180;

        /// <summary>
        /// Gets or sets the availability of name
        /// </summary>
        /// <value>The availability of name.</value>
        private static readonly string Notavailable = "Not Available";

        /// <summary>
        /// Logger.
        /// </summary>
        private readonly ILogger<DataAccessFactory> logger;

        /// <summary>
        /// Initializes a new instance of the <see cref="SqlUser"/> class.
        /// </summary>
        /// <param name="logger">Logger.</param>
        /// <param name="connectionTimeout">Database connection timeout</param>
        public SqlUser(ILogger<DataAccessFactory> logger, int? connectionTimeout)
            : this(logger, null, connectionTimeout)
        {
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="SqlUser"/> class.
        /// </summary>
        /// <param name="logger">Logger.</param>
        /// <param name="context">Container context</param>
        /// <param name="connectionTimeout">Database connection timeout</param>
        public SqlUser(ILogger<DataAccessFactory> logger, MlxContainer context, int? connectionTimeout)
        {
            this.logger = logger;
            this.Init(context, connectionTimeout);
        }

        /// <summary>
        /// Manages the super administrators.
        /// </summary>
        /// <returns>Returns list of Super administrators</returns>
        public User[] GetSuperAdmins()
        {
            return this.DbContext.MLXUser
                .Where(u => (u.RoleTypeBitMaskList & 64) == 64)
                .Where(CommonHelper.GetValidUserFilter())
                .Select(u => new User()
                {
                    EmailAddress = u.EmailAddress,
                    FirstName = u.FirstName,
                    LastName = u.LastName,
                    Name = (u.FirstName != null && u.LastName != null) ? (u.FirstName + " " + u.LastName) : string.Empty
                }).ToArray();
        }

        /// <inheritdoc/>
        public (List<MlxUser>, int) GetOrganizationUsers(int orgId, int skip, int pageSize)
        {
            // Query look for active users in an org.
            var query = this.DbContext.MLXUser.Where(u => u.OrganizationID == orgId && u.UserID > 0 && u.ObjectType == (short)ObjectType.User && u.IsActive);
            int totalNumberOfUsers = query.Count();
            var users = query
                .Select(user => new MlxUser
                {
                    Id = user.UserID,
                    FirstName = user.FirstName,
                    LastName = user.LastName,
                    ProfilePicUrl = user.ProfilePicUrl,
                    EmailAddress = user.EmailAddress,
                    Phone = user.Phone,
                    OrganizationId = user.OrganizationID,
                    IsComplete = user.IsComplete
                })
                .OrderByDescending(x => x.IsComplete)
                .ThenBy(x => (x.FirstName + x.LastName))
                .Skip(skip)
                .Take(pageSize)
                .ToList();

            return (users, totalNumberOfUsers);
        }

        /// <inheritdoc/>
        public int GetOrganizationUsersCount(int orgId)
        {
            // Query look for active users in an org.
            return this.DbContext.MLXUser.Where(u => u.OrganizationID == orgId && u.UserID > 0 && u.ObjectType == (short)ObjectType.User && u.IsActive).Count();
        }

        /// <inheritdoc/>
        public List<UserInfo> GetOrganizationSelectedUsersInfo(int orgId, List<string> contacts)
        {
            var userInfo = this.DbContext.spGetOrganizationSelectedUserInfo(orgId, string.Join(",", contacts)).ToList();

            return userInfo.Select(u => new UserInfo()
            {
                Id = u.UserId,
                FirstName = !string.IsNullOrEmpty(u.FirstName) ? u.FirstName : Notavailable,
                LastName = !string.IsNullOrEmpty(u.LastName) ? u.LastName : Notavailable,
                ContactInfo = u.EmailAddress,
                CustomProfileFields = u.CustomProfileFields,
                UserGroups = !string.IsNullOrEmpty(u.GroupNames) ? u.GroupNames : Notavailable
            }).ToList();
        }

        /// <inheritdoc/>
        public List<UserInfo> GetOrganizationUsersInfo(int orgId, int skip, int take)
        {
            var userInfo = this.DbContext.spGetOrganizationUserInfo(orgId, skip, take).ToList();

            return userInfo.Select(u => new UserInfo()
            {
                Id = u.UserId,
                FirstName = !string.IsNullOrEmpty(u.FirstName) ? u.FirstName : Notavailable,
                LastName = !string.IsNullOrEmpty(u.LastName) ? u.LastName : Notavailable,
                ContactInfo = u.EmailAddress,
                CustomProfileFields = u.CustomProfileFields,
                UserGroups = !string.IsNullOrEmpty(u.GroupNames) ? u.GroupNames : Notavailable
            }).ToList();
        }

        /// <inheritdoc/>
        public List<UserInfo> GetSelectedUsersInfo(List<string> contacts)
        {
            var userInfo = this.DbContext.spGetSelectedUserInfo(string.Join(",", contacts)).ToList();

            return userInfo.Select(u => new UserInfo()
            {
                Id = u.UserId,
                FirstName = !string.IsNullOrEmpty(u.FirstName) ? u.FirstName : Notavailable,
                LastName = !string.IsNullOrEmpty(u.LastName) ? u.LastName : Notavailable,
                ContactInfo = u.EmailAddress,
                CustomProfileFields = u.CustomProfileFields,
                UserGroups = !string.IsNullOrEmpty(u.GroupNames) ? u.GroupNames : Notavailable
            }).ToList();
        }

        /// <inheritdoc/>
        public (List<MlxUser>, int) GetAllUsers(int skip, int pageSize)
        {
            // Query look for active users in an org.
            var query = this.DbContext.MLXUser.Where(u => u.UserID > 0 && u.ObjectType == (short)ObjectType.User && u.IsActive);
            int totalNumberOfUsers = query.Count();
            var users = query
                .Select(user => new MlxUser
                {
                    Id = user.UserID,
                    FirstName = user.FirstName,
                    LastName = user.LastName,
                    ProfilePicUrl = user.ProfilePicUrl,
                    EmailAddress = user.EmailAddress,
                    Phone = user.Phone,
                    OrganizationId = user.OrganizationID,
                    IsComplete = user.IsComplete
                })
                .OrderByDescending(x => x.IsComplete)
                .ThenBy(x => (x.FirstName + x.LastName))
                .Skip(skip)
                .Take(pageSize)
                .ToList();

            return (users, totalNumberOfUsers);
        }

        /// <summary>
        /// Update the current contact of user.
        /// </summary>
        /// <param name="currentContact">Current contact of user.</param>
        /// <param name="newContact">Contact which is supposed to replace the current contact of the user.</param>
        /// <returns>The error code.</returns>
        public int UpdateUserContact(string currentContact, string newContact)
        {
            ObjectParameter errorCodeParam = new ObjectParameter("errorCode", typeof(int));
            this.DbContext.spUpdateUserContact(currentContact, newContact, errorCodeParam);
            int errorCode = errorCodeParam != null ? (int)errorCodeParam.Value : ErrorResourceCode.ErrorUserContactUpdateGeneric;
            return errorCode;
        }

        /// <summary>
        /// Gets ordered list of users.
        /// </summary>
        /// <param name="orgId">The organization identifier.</param>
        /// <param name="firstRowIndex">The first row index.</param>
        /// <param name="pageSize">The page size.</param>
        /// <returns>Ordered list of users.</returns>
        public List<ExtendedGroupUser> GetOrderedUsers(int orgId, int firstRowIndex, int pageSize)
        {
            return this.DbContext.MLXUser.Where(CommonHelper.GetValidUserFilter())
                                    .Where(u => u.OrganizationID == orgId)
                                    .Select(x => new ExtendedGroupUser
                                    {
                                        Id = x.UserID,
                                        CustomProfileFields = x.CustomProfileFields
                                    })
                                    .OrderBy(x => x.Id)
                                    .Skip(firstRowIndex)
                                    .Take(pageSize)
                                    .ToList();
        }

        /// <summary>
        /// Filters list of users based on rules.
        /// </summary>
        /// <param name="usersProfile">The user profile list.</param>
        /// <param name="rulesJsonString">The rules JSON string.</param>
        /// <returns>The filtered list of users.</returns>
        public List<ExtendedGroupUser> RuleBasedUserFiltration(List<ExtendedGroupUser> usersProfile, string rulesJsonString)
        {
            if (!string.IsNullOrWhiteSpace(rulesJsonString) && usersProfile != null && usersProfile.Any())
            {
                Dictionary<string, List<string>> rulesDict = new Dictionary<string, List<string>>(this.PopulateRulesDictionary(rulesJsonString));

                List<string> ruleFieldsList = new List<string>();

                if (rulesDict != null && rulesDict.Count != 0)
                {
                    ruleFieldsList = new List<string>(rulesDict.Keys);

                    usersProfile = usersProfile.Where(x => !string.IsNullOrWhiteSpace(x.CustomProfileFields)).ToList();

                    if (usersProfile != null && usersProfile.Any() && ruleFieldsList != null && ruleFieldsList.Any())
                    {
                        //// Deserialize the custom profile field string into jobject for each user. Populate the list of custom profile fields for each user. This will be used to optimize filtration.
                        usersProfile.ForEach(x =>
                        {
                            x.CustomProfile = JsonConvert.DeserializeObject<JObject>(x.CustomProfileFields);
                            x.CustomProfileKeys = this.PopulateCustomFieldList(x.CustomProfile);
                        });

                        //// Remove those users which have at least ONE custom profile field from rulesjson missing.
                        usersProfile = usersProfile.Where(x => !ruleFieldsList.Except(x.CustomProfileKeys).Any()).ToList();

                        if (usersProfile != null && usersProfile.Any() && ruleFieldsList != null && ruleFieldsList.Any())
                        {
                            //// Iterate over each custom profile field in rule body and remove those users whose custom profile field value does not match that of rules.
                            foreach (var prop in ruleFieldsList)
                            {
                                usersProfile = usersProfile.Where(x => x.CustomProfile[prop] != null)
                                                           .Where(x => rulesDict[prop].Any(s => this.IsUserValueEqualsRuleValue(s, x.CustomProfile, prop)))
                                                           .ToList();
                            }

                            return usersProfile;
                        }
                    }
                }
            }

            return null;
        }

        /// <summary>
        /// Filter smart groups based on user's eligibility
        /// </summary>
        /// <param name="ruleBasedGroups">The list of smart groups.</param>
        /// <param name="customProfileFields">The user's custom profile field string</param>
        /// <returns>List of the eligible group Ids.</returns>
        public List<int> FilterSmartGroupsForUser(List<GroupInfo> ruleBasedGroups, string customProfileFields)
        {
            List<int> eligibleGroupIds = new List<int>();

            // user has not yet registered to the instance
            if (string.IsNullOrWhiteSpace(customProfileFields))
            {
                return eligibleGroupIds;
            }

            JObject userProfileObject = JObject.Parse(customProfileFields);
            List<string> customProfileKeys = this.PopulateCustomFieldList(userProfileObject);

            if (userProfileObject != null)
            {
                // iterate over each group and check eligibility
                foreach (var g in ruleBasedGroups)
                {
                    Dictionary<string, List<string>> rulesDict = this.PopulateRulesDictionary(g.Rules);

                    List<string> ruleFieldsList;
                    if (rulesDict != null && rulesDict.Count != 0)
                    {
                        ruleFieldsList = new List<string>(rulesDict.Keys);
                        bool isEligible = true;

                        // if any of the fields present in smart group rules is absent from user's profile, skip that group
                        if (ruleFieldsList.Except(customProfileKeys).Any())
                        {
                            continue;
                        }

                        // iterate over every field and check if user profile value falls in accepted values
                        foreach (var property in ruleFieldsList)
                        {
                            // if even 1 property values don't match truncate comparision and check for next group
                            if (!rulesDict[property].Any(s => this.IsUserValueEqualsRuleValue(s, userProfileObject, property)))
                            {
                                isEligible = false;
                                break;
                            }
                        }

                        if (isEligible)
                        {
                            eligibleGroupIds.Add(g.GroupId);
                        }
                    }
                }
            }

            return eligibleGroupIds;
        }

        /// <summary>
        /// Check if the user has field value that is present in the group rule.
        /// </summary>
        /// <param name="groupRuleFieldValue">Group field value</param>
        /// <param name="customProfile">User custom profile</param>
        /// <param name="property">Group field property identifier</param>
        /// <returns>true; if rule is satisfied for the custom profile. false; otherwise.</returns>
        public bool IsUserValueEqualsRuleValue(string groupRuleFieldValue, JObject customProfile, string property)
        {
            var cpfValue = customProfile[property];

            if (cpfValue == null || cpfValue.Type == JTokenType.Null)
            {
                return false;
            }

            // TODO Qasim: Combine this logic with the one present in profile service.
            if (cpfValue.Type == JTokenType.Array)
            {
                JArray multiValues = cpfValue as JArray;

                foreach (var item in multiValues.Children())
                {
                    if (groupRuleFieldValue.Equals(item.ToString(), StringComparison.OrdinalIgnoreCase))
                    {
                        return true;
                    }
                }
            }
            else
            {
                return groupRuleFieldValue.Equals(cpfValue.ToString(), StringComparison.OrdinalIgnoreCase);
            }

            return false;
        }

        /// <summary>
        /// Get an instance of the MLX User
        /// </summary>
        /// <param name="uniqueIdentifier">Unique identifier</param>
        /// <returns>MLX User object</returns>
        public async Task<MLXUser> GetAsync(string uniqueIdentifier)
        {
            MLXUser databaseUser = await this.DbContext.MLXUser.Where(u => u.EmailAddress == uniqueIdentifier && u.IsActive).FirstOrDefaultAsync();
            if (databaseUser != null)
            {
                databaseUser.ProfilePicUrl = ContentDeliveryHelper.GetAbsoluteContentUrl(databaseUser.ProfilePicUrl);
            }

            return databaseUser;
        }

        /// <inheritdoc/>
        public async Task<MLXUser> GetAsync(int orgId, string uniqueIdentifier)
        {
            return await this.DbContext.MLXUser.FirstOrDefaultAsync(u => u.EmailAddress == uniqueIdentifier && u.OrganizationID == orgId && u.IsActive);
        }

        /// <summary>
        /// Get an instance of the MLX User
        /// </summary>
        /// <param name="uniqueIdentifier">Unique identifier</param>
        /// <returns>MLX User object</returns>
        public async Task<MLXUser> GetUserBasedOnContactAsync(string uniqueIdentifier)
        {
            MLXUser databaseUser = await this.DbContext.MLXUser.FirstOrDefaultAsync(u => u.EmailAddress == uniqueIdentifier && u.IsActive);
            if (databaseUser != null)
            {
                databaseUser.ProfilePicUrl = ContentDeliveryHelper.GetAbsoluteContentUrl(databaseUser.ProfilePicUrl);
            }

            return databaseUser;
        }

        /// <summary>
        /// Get an instance of the MLX User based on ObjectID
        /// </summary>
        /// <param name="uniqueIdentifier">Unique identifier</param>
        /// <returns>MLX User object</returns>
        public async Task<MLXUser> GetUserBasedOnObjectIDAsync(string uniqueIdentifier)
        {
            // For more details on UseDatabaseNullSemantics property, refer to this link
            // https://docs.microsoft.com/en-us/dotnet/api/system.data.entity.infrastructure.dbcontextconfiguration.usedatabasenullsemantics?view=entity-framework-6.2.0
            this.DbContext.Configuration.UseDatabaseNullSemantics = true;
            MLXUser databaseUser = await this.DbContext.MLXUser.FirstOrDefaultAsync(u => u.ObjectID == uniqueIdentifier && u.IsActive);
            if (databaseUser != null)
            {
                databaseUser.ProfilePicUrl = ContentDeliveryHelper.GetAbsoluteContentUrl(databaseUser.ProfilePicUrl);
            }

            return databaseUser;
        }

        /// <summary>
        /// Get an instance of the MLX User
        /// </summary>
        /// <param name="userId">User Id</param>
        /// <returns>MLXUser object</returns>
        public MLXUser Get(int userId)
        {
            MLXUser databaseUser = this.DbContext.MLXUser.Where(u => u.UserID == userId && u.IsActive).FirstOrDefault();
            if (databaseUser == null)
            {
                throw new SangamException(ErrorResource.ErrorUserNotFound, ErrorResourceCode.ErrorUserNotFound, HttpStatusCode.PreconditionFailed, LoggingConstants.Severity.Ordinary);
            }

            databaseUser.ProfilePicUrl = ContentDeliveryHelper.GetAbsoluteContentUrl(databaseUser.ProfilePicUrl);
            return databaseUser;
        }

        /// <inheritdoc/>
        public async Task<List<string>> GetUserContactsFromUserIDsAsync(List<int> userIDs)
        {
            return await this.DbContext.MLXUser.Join(userIDs, u => u.UserID, userID => userID, (user, userID) => user.EmailAddress).ToListAsync();
        }

        /// <inheritdoc/>
        public MLXUser Get(int orgId, int userId)
        {
            return this.DbContext.MLXUser.Where(u => u.UserID == userId && u.OrganizationID == orgId && u.IsActive).FirstOrDefault();
        }

        /// <summary>
        /// Gets list of Users based on list of contacts.
        /// </summary>
        /// <param name="userContactList">List of user contacts.</param>
        /// <returns>List of Users</returns>
        public List<MLXUser> GetUsersList(List<string> userContactList)
        {
            return this.DbContext.MLXUser.Join(userContactList, u => u.EmailAddress, emailAddress => emailAddress, (user, emailAddress) => user)
                                         .Where(CommonHelper.GetValidUserFilter()).ToList();
        }

        /// <summary>
        /// Gets list of LARGE number of Users based on list of contacts in batches.
        /// </summary>
        /// <param name="userContactList">List of user contacts.</param>
        /// <returns>List of Users</returns>
        public List<MLXUser> GetBulkUsersList(List<string> userContactList)
        {
            List<MLXUser> result = new List<MLXUser>();

            //// Fetch users in batches with each batch (except the last at times) being of size 5000
            if (userContactList.Count() > 0)
            {
                int listsize = userContactList.Count();
                int startindex = 0;
                int batchsize = 5000;
                int countOfUsers = batchsize;

                while (startindex < listsize)
                {
                    if (startindex + batchsize >= listsize)
                    {
                        countOfUsers = listsize - startindex;
                    }

                    try
                    {
                        List<string> userContactSublist = userContactList.GetRange(startindex, countOfUsers);
                        string userContacts = string.Join(",", userContactSublist);
                        result.AddRange(this.DbContext.spGetUsersByContact(userContacts).Select(x => new MLXUser()
                        {
                            UserID = x.UserID,
                            EmailAddress = x.EmailAddress,
                            CustomProfileFields = x.CustomProfileFields
                        }).ToList());
                    }
                    catch (Exception ex)
                    {
                        //// Log Exception
                        logger.LogError(ex, LoggerHelper.PrepareLogMessage(ex, null, ScenarioTags.GetBulkUsers));
                    }

                    startindex += batchsize;
                }
            }

            return result;
        }

        /// <summary>
        /// Gets list of all UserIds in the system.
        /// </summary>
        /// <returns>List of UserIds of all users</returns>
        public List<int> GetAllUserIds()
        {
            return this.DbContext.MLXUser.Where(CommonHelper.GetValidUserFilter()).Select(x => x.UserID).ToList();
        }

        /// <summary>
        /// Get list of info of users.
        /// </summary>
        /// <param name="courseId">The course Id.</param>
        /// <param name="skipRows">The skip rows.</param>
        /// <param name="takeRows">The take rows.</param>
        /// <param name="contact">Admin contact</param>
        /// <returns>
        /// List of user info object
        /// </returns>
        public List<UserInfo> GetUsersReport(int courseId, int skipRows, int takeRows, string contact = null)
        {
            this.DbContext.Database.CommandTimeout = UsersReportDownloadTimeout;
            List<MLXUser> usersData = new List<MLXUser>();
            var courseUserDetails = this.DbContext.spGetAllUserInfoForCourse(courseId, skipRows, takeRows, contact).ToList();

            return courseUserDetails.Select(x => new UserInfo()
            {
                Name = !string.IsNullOrEmpty(x.FirstName + x.LastName) ? x.FirstName + " " + x.LastName : Notavailable,
                FirstName = !string.IsNullOrEmpty(x.FirstName) ? x.FirstName : Notavailable,
                LastName = !string.IsNullOrEmpty(x.LastName) ? x.LastName : Notavailable,
                ContactInfo = x.EmailAddress,
                State = x.StateName,
                CustomProfileFields = x.CustomProfileFields,
                UserGroups = !string.IsNullOrEmpty(x.GroupNames) ? x.GroupNames : Notavailable
            }).ToList();
        }

        /// <summary>
        /// Set an instance of the MLX User
        /// </summary>
        /// <param name="user">User object</param>
        /// <returns>Whether updated successfully</returns>
        public bool Update(MlxUser user)
        {
            MLXUser currentUser = this.Get(user.Id);

            currentUser.FirstName = user.FirstName;
            currentUser.LastName = user.LastName;
            currentUser.Phone = user.Phone;
            //// Add code for Email address
            currentUser.IsComplete = true;
            currentUser.ProfilePicUrl = user.ProfilePicUrl;

            this.DbContext.SaveChanges();
            return true;
        }

        /// <inheritdoc/>
        public MLXUser UpdateProfile(MlxUser newUser, string customProfileField)
        {
            MLXUser currentUser = this.Get(newUser.Id);

            if (currentUser == null)
            {
                throw new SangamException(ErrorResource.ErrorUserNotFound, ErrorResourceCode.ErrorUserNotFound, HttpStatusCode.PreconditionFailed, Severity.Ordinary);
            }

            currentUser.FirstName = newUser.FirstName;
            currentUser.LastName = newUser.LastName;
            currentUser.EmailAddress = newUser.EmailAddress;
            currentUser.CustomProfileFields = customProfileField;
            currentUser.IsComplete = true;

            this.DbContext.SaveChanges();
            return currentUser;
        }

        /// <inheritdoc/>
        public async Task<MLXUser> AddAsync(string emailAddress, string firstName, string lastName, int orgId, string customProfileField, int apiCaller)
        {
            // TODO Qasim: Check learner role bit mask value.
            MLXUser user = new MLXUser()
            {
                EmailAddress = emailAddress,
                FirstName = firstName,
                LastName = lastName,
                OrganizationID = orgId,
                CustomProfileFields = customProfileField,
                CreatedBy = apiCaller,
                UpdatedBy = apiCaller,
                CreateDatetime = DateTime.UtcNow,
                ChangeDatetime = DateTime.UtcNow,
                IsActive = true,
            };

            this.DbContext.MLXUser.Add(user);
            await this.DbContext.SaveChangesAsync();

            return user;
        }

        /// <inheritdoc/>
        public async Task<MLXUser> UpdateAsync(int userId, string firstName, string lastName, string customProfileField)
        {
            // Note: Incase we are moving user to new org. We are keeping its role for now.
            MLXUser user = this.Get(userId);
            if (user == null)
            {
                throw new SangamException(ErrorResource.ErrorUserNotFound, ErrorResourceCode.ErrorUserNotFound, HttpStatusCode.PreconditionFailed, Severity.Ordinary);
            }

            user.FirstName = firstName;
            user.LastName = lastName;
            user.CustomProfileFields = customProfileField;

            await this.DbContext.SaveChangesAsync();

            return user;
        }

        /// <inheritdoc/>
        public async Task ChangeUsersOrganizationAsync(List<int> userIds, int toOrgId, bool isGlobalContentEnabled)
        {
            var userIdsStr = string.Join(",", userIds);

            await this.DbContext.Database.ExecuteSqlCommandAsync(
                "EXEC [MSLCatalog].[spUpdateUsersOrganization] @userIds, @toOrgId, @isGlobalContent",
                new SqlParameter("@userIds", userIdsStr)
                {
                    SqlDbType = SqlDbType.VarChar
                },
                new SqlParameter("@toOrgId", toOrgId)
                {
                    SqlDbType = SqlDbType.Int
                },
                new SqlParameter("@isGlobalContent", isGlobalContentEnabled)
                {
                    SqlDbType = SqlDbType.Bit
                });
        }

        /// <summary>
        /// Updates the role type for the given user revoking the permissions for the given role
        /// </summary>
        /// <param name="userId">User identifier</param>
        /// <param name="roleType">Role type to revoke</param>
        /// <returns>Returns if the operation was successful, and corresponding email address of user for cache invalidation.</returns>
        public (bool, string) RevokeSpecificRolePermissions(int userId, string roleType)
        {
            try
            {
                long roleTypeBitmask = Roles.GetBitmaskForRoles(roleType);

                MLXUser mlxUser = this.DbContext.MLXUser.Where(user => user.UserID == userId).FirstOrDefault();

                mlxUser.RoleTypeBitMaskList &= ~roleTypeBitmask;
                this.DbContext.SaveChanges();

                return (true, mlxUser.EmailAddress);
            }
            catch (Exception ex)
            {
                logger.LogError(ex, LoggerHelper.PrepareLogMessage(ex, null, ScenarioTags.RevokePermissions));
                return (false, string.Empty);
            }
        }

        /// <summary>
        /// Search the users based on email, first name or last name.
        /// </summary>
        /// <param name="searchTerm">The search term.</param>
        /// <param name="user">The user object.</param>
        /// <returns>List of Users.</returns>
        public List<MlxUser> SearchUsers(string searchTerm, MlxUser user = null)
        {
            var usersQuery = this.DbContext.MLXUser.Where(CommonHelper.GetValidUserFilter());

            // if the user is organization admin
            if (user != null)
            {
                HashSet<int> orgIds = this.DbContext.OrganizationAdmins.Where(oa => oa.AdminEmailId == user.EmailAddress)
                                                                       .Select(oa => oa.OrganizationId).ToHashSet();
                usersQuery = this.DbContext.MLXUser.Where(u => u.IsActive && u.UserID > 0 && u.ObjectType == (short)ObjectType.User && orgIds.Contains(u.OrganizationID));
            }

            var users = usersQuery
                        .Where(u => u.FirstName.Contains(searchTerm) || u.LastName.Contains(searchTerm) || u.EmailAddress.Contains(searchTerm)
                        || (!string.IsNullOrEmpty(u.FirstName) && !string.IsNullOrEmpty(u.LastName) && (u.FirstName + " " + u.LastName).Contains(searchTerm)))
                        .Select(x => new MlxUser
                        {
                            Id = x.UserID,
                            OrganizationId = x.OrganizationID,
                            FirstName = x.FirstName,
                            LastName = x.LastName,
                            EmailAddress = x.EmailAddress,
                            Phone = x.Phone,
                            ProfilePicUrl = x.ProfilePicUrl,
                            IsComplete = x.IsComplete ?? false
                        }).OrderBy(x => (x.FirstName + x.LastName))
                        .ToList();

            users.ForEach(x => x.ProfilePicUrl = ContentDeliveryHelper.GetAbsoluteContentUrl(x.ProfilePicUrl));
            return users;
        }

        /// <inheritdoc/>
        public List<MlxUser> SearchUsersInAnOrganization(int orgId, string searchTerm)
        {
            var usersQuery = this.DbContext.MLXUser.Where(CommonHelper.GetValidUserFilter());

            var users = usersQuery
                        .Where(u =>
                        u.OrganizationID == orgId &&
                        (u.FirstName.Contains(searchTerm) || u.LastName.Contains(searchTerm) || u.EmailAddress.Contains(searchTerm) ||
                            (!string.IsNullOrEmpty(u.FirstName) && !string.IsNullOrEmpty(u.LastName) && (u.FirstName + " " + u.LastName).Contains(searchTerm))))
                        .Select(x => new MlxUser
                        {
                            Id = x.UserID,
                            OrganizationId = x.OrganizationID,
                            FirstName = x.FirstName,
                            LastName = x.LastName,
                            EmailAddress = x.EmailAddress,
                            Phone = x.Phone,
                            ProfilePicUrl = x.ProfilePicUrl,
                            IsComplete = x.IsComplete ?? false,
                        }).OrderBy(x => (x.FirstName + x.LastName))
                        .ToList();

            users.ForEach(x => x.ProfilePicUrl = ContentDeliveryHelper.GetAbsoluteContentUrl(x.ProfilePicUrl));
            return users;
        }

        /// <summary>
        /// Search the users based on email, first name or last name for a given course.
        /// </summary>
        /// <param name="searchTerm">The search term.</param>
        /// <param name="courseId">Course id.</param>
        /// <returns>List of Users.</returns>
        public List<User> SearchCourseUsers(string searchTerm, int courseId)
        {
            var users = this.DbContext.CourseUsers.Join(this.DbContext.MLXUser, cu => cu.UserId, u => u.UserID, (cu, u) => new { cu, u })
                           .Where(x => x.u.IsActive && x.cu.CourseId == courseId && (x.u.FirstName.Contains(searchTerm)
                           || x.u.LastName.Contains(searchTerm) || x.u.EmailAddress.Contains(searchTerm)
                           || (!string.IsNullOrEmpty(x.u.FirstName) && !string.IsNullOrEmpty(x.u.LastName) && (x.u.FirstName + " " + x.u.LastName).Contains(searchTerm))))
                           .Select(x => new User
                           {
                               Id = x.u.UserID,
                               FirstName = x.u.FirstName,
                               LastName = x.u.LastName,
                               EmailAddress = x.u.EmailAddress,
                               Phone = x.u.Phone,
                               CreatedDateTime = x.u.CreateDatetime,
                               ProfilePictureUrl = x.u.ProfilePicUrl,
                               IsComplete = x.u.IsComplete ?? false
                           }).OrderBy(x => (x.FirstName + x.LastName))
                           .ToList();

            users.ForEach(x => x.ProfilePictureUrl = ContentDeliveryHelper.GetAbsoluteContentUrl(x.ProfilePictureUrl));
            return users;
        }

        /// <summary>
        /// Gets user profile image of all the users for which we have passed userIds
        /// </summary>
        /// <param name="userIds">User Ids</param>
        /// <returns>List of user profile image</returns>
        public List<UserProfileImage> GetUserProfilePic(List<int> userIds)
        {
            List<UserProfileImage> userProfileImages = this.DbContext.MLXUser.Where(u => userIds.Contains(u.UserID))
                                                        .Select(u => new UserProfileImage
                                                        {
                                                            UserId = u.UserID,
                                                            ProfileImage = u.ProfilePicUrl
                                                        })
                                                        .ToList();

            userProfileImages.ForEach(x => x.ProfileImage = ContentDeliveryHelper.GetAbsoluteContentUrl(x.ProfileImage));
            return userProfileImages;
        }

        /// <summary>
        /// Get number of users
        /// </summary>
        /// <returns>Number of users</returns>
        public int GetUsersCount()
        {
            return this.DbContext.MLXUser.Where(CommonHelper.GetValidUserFilter()).Count();
        }

        /// <summary>
        /// Gets the size of the MLX table.
        /// </summary>
        /// <returns>
        /// MLX Table Size
        /// </returns>
        public int GetMLXUserTableSize()
        {
            return this.DbContext.MLXUser.Count();
        }

        /// <summary>
        /// Deletes the users.
        /// </summary>
        /// <param name="adminUserId">The admin user identifier.</param>
        /// <param name="usersToBeDeleted">The users to be deleted.</param>
        /// <param name="soft">Soft Delete flag. False by default.</param>
        public async Task DeleteUsersAsync(int adminUserId, string usersToBeDeleted, bool soft = false)
        {
            if (soft)
            {
                await this.DbContext.Database.ExecuteSqlCommandAsync(
                    "EXEC [MSLCatalog].[spDeleteUsersSoft] @userIds",
                    new SqlParameter("@userIds", usersToBeDeleted)
                    {
                        SqlDbType = SqlDbType.VarChar
                    });
            } 
            else
            {
                await this.DbContext.Database.ExecuteSqlCommandAsync(
                    "EXEC [MSLCatalog].[spDeleteUsersFromDB] @AdminUserId, @UserIdToBeDeletedString",
                    new SqlParameter("@AdminUserId", adminUserId)
                    {
                        SqlDbType = SqlDbType.Int
                    },
                    new SqlParameter("@UserIdToBeDeletedString", usersToBeDeleted)
                    {
                        SqlDbType = SqlDbType.VarChar
                    });
            }
        }

        /// <summary>
        /// Adds the super admin.
        /// </summary>
        /// <param name="adminContact">The admin contact.</param>
        /// <param name="currentUserId">The current user identifier.</param>
        public void AddSuperAdmin(string adminContact, int currentUserId)
        {
            this.DbContext.spAddSuperAdmin(adminContact, currentUserId);
        }

        /// <summary>
        /// Deletes the super admin.
        /// </summary>
        /// <param name="adminContact">The admin contact.</param>
        /// <param name="currentUserId">The current user identifier.</param>
        public void DeleteSuperAdmin(string adminContact, int currentUserId)
        {
            this.DbContext.spRemoveSuperAdmin(adminContact, currentUserId);
        }

        /// <summary>
        /// Add or update bulk users
        /// </summary>
        /// <param name="userListXml">Bulk user data in XML</param>
        /// <param name="currentUserId">User id who is doing the upload</param>
        /// <param name="orgId">The org identifier.</param>
        public void AddOrUpdateUsers(string userListXml, int currentUserId, int orgId = 1)
        {
            this.DbContext.spAddOrUpdateUsers(userListXml, currentUserId, orgId);
        }

        /// <summary>
        /// Gets mapping of user ids with metadata unique to sync
        /// </summary>
        /// <returns>A list of tuples that represents this mapping</returns>
        public List<(int, string)> GetAllUsersMappingMetadata()
        {
            return this.DbContext.MLXUser.Select(x => new { x.UserID, x.EmailAddress, x.FirstName, x.LastName })
                                         .AsEnumerable()
                                         .Select(x => (x.UserID, string.Concat(x.EmailAddress, Constants.ProgressSyncMetadataDelimiter, x.FirstName, Constants.ProgressSyncMetadataDelimiter, x.LastName)))
                                         .ToList();
        }

        /// <summary>
        /// Add or update user from sign in claims
        /// </summary>
        /// <param name="email">The email address</param>
        /// <param name="firstName">The first name</param>
        /// <param name="lastName">The last name</param>
        /// <param name="objectID">The object id</param>
        /// <param name="profileImage">The profile picture URL</param>
        /// <param name="updateIfExists">Flag indicating whether to update existing entry</param>
        /// <param name="objectType">Object type of the entity being added</param>
        public void AddUpdateUser(string email, string firstName, string lastName, string objectID, string profileImage, bool updateIfExists, ObjectType objectType)
        {
            this.DbContext.spAddUpdateUser(email, firstName, lastName, objectID, profileImage, updateIfExists, (short)objectType, new ObjectParameter("UserID", typeof(int)));
        }

        /// <summary>
        /// Update the Organization Identifier for the user
        /// </summary>
        /// <param name="userId">The User's identifier.</param>
        /// <param name="organizationId">The new organization's identifier.</param>
        public void UpdateUserOrganization(int userId, int organizationId)
        {
            MLXUser user = this.DbContext.MLXUser.Find(userId);
            user.OrganizationID = organizationId;
            this.DbContext.SaveChanges();
        }

        /// <summary>
        /// Gets Groups for the User
        /// </summary>
        /// <param name="userId">The User's identifier.</param>
        /// <returns>The user groups.</returns>
        public Task<List<GroupInfo>> GetUserGroupsAsync(int userId)
        {
            return this.DbContext.GroupUser
                    .Where(gu => gu.UserId == userId)
                    .Join(this.DbContext.Group, gu => gu.GroupID, g => g.GroupID, (gu, g) => new { g.GroupID, g.GroupName, g.Rules, gu.UserId })
                    .Select(g => new GroupInfo
                    {
                        GroupId = g.GroupID,
                        GroupName = g.GroupName,
                        Rules = g.Rules
                    })
                    .ToListAsync();
        }

        /// <summary>
        /// Gets Learning Paths for the User
        /// </summary>
        /// <param name="userId">The User's identifier.</param>
        /// <returns>The user learning paths.</returns>
        public Task<List<LearningPathMetadataResponseEntity>> GetUserLearningPathsAsync(int userId)
        {
            return this.DbContext.GroupUser
                    .Where(u => u.UserId == userId)
                    .Join(this.DbContext.LearningPathGroupAssignment, gu => gu.GroupID, lpga => lpga.GroupID, (gu, lpga) => new { gu.GroupID, lpga.LearningPathID })
                    .Join(this.DbContext.LearningPath, lpm => lpm.LearningPathID, lp => lp.LearningPathID, (lpm, lp) => new { lpm.LearningPathID, lp.IconFileURL, lp.Name })
                    .Select(lpm => new LearningPathMetadataResponseEntity
                    {
                        Id = lpm.LearningPathID,
                        Name = lpm.Name,
                        IconFileUrl = lpm.IconFileURL
                    })
                    .Distinct()
                    .ToListAsync();
        }

        /// <inheritdoc/>
        public async Task<List<MLXUser>> ListUsersAsync(List<string> userContacts)
        {
            List<MLXUser> result = new List<MLXUser>();

            if (userContacts.Count() > 0)
            {
                int count = userContacts.Count();
                int skip = 0;

                // Fetch users in batches with each batch of size 10000
                int batchSize = 10000;
                int take = batchSize;

                while (skip < count)
                {
                    if (skip + batchSize >= count)
                    {
                        take = count - skip;
                    }

                    var users = await this.DbContext.MLXUser.AsNoTracking()
                        .Where(u => userContacts.Contains(u.EmailAddress))
                        .OrderBy(u => u.UserID)
                        .Skip(skip)
                        .Take(take)
                        .ToListAsync();

                    result.AddRange(users);

                    skip += batchSize;
                }
            }

            return result;
        }

        /// <inheritdoc/>
        public async Task AddUsersAsync(List<MLXUser> users)
        {
            this.DbContext.Configuration.AutoDetectChangesEnabled = false;
            this.DbContext.Configuration.ValidateOnSaveEnabled = false;

            this.DbContext.MLXUser.AddRange(users);

            await this.DbContext.SaveChangesAsync();
        }

        /// <inheritdoc/>
        public async Task UpdateUsersAsync(List<MLXUser> users)
        {
            foreach (var user in users)
            {
                var dbUser = await this.DbContext.MLXUser.FindAsync(user.UserID);
                dbUser.FirstName = user.FirstName;
                dbUser.LastName = user.LastName;
                dbUser.CustomProfileFields = user.CustomProfileFields;
                dbUser.ChangeDatetime = user.ChangeDatetime;
                dbUser.UpdatedBy = user.UpdatedBy;
            }

            await this.DbContext.SaveChangesAsync();
        }

        /// <inheritdoc/>
        public bool IsUserRegisteredOnDevice(string username)
        {
            username = username.ToLower();
            return this.DbContext.AspNetUsers.Any(u => u.UserName == username);
        }

        /// <inheritdoc/>
        public async Task<List<ContactMigrationMapping>> GetContactMigrationMappingsAsync(int offset, int batchSize)
        {
            return await this.DbContext.ContactMigrationMapping.Where(m => m.MappingId > offset && m.MappingId <= (offset + batchSize) && m.MigrationStatus == 0).ToListAsync();
        }

        /// <inheritdoc/>
        public async Task<int> GetContactsToBeMigratedCountAsync()
        {
            return await this.DbContext.ContactMigrationMapping.CountAsync();
        }

        /// <inheritdoc/>
        public async Task UpdateContactMigrationStatusAsync(ContactMigrationMapping contactMigrationMapping)
        {
            ContactMigrationMapping user = await this.DbContext.ContactMigrationMapping.FirstOrDefaultAsync(
                c => c.NewContact == contactMigrationMapping.NewContact && c.OldContact == contactMigrationMapping.OldContact);
            if (user != null)
            {
                user.MigrationStatus = contactMigrationMapping.MigrationStatus;
                if (string.IsNullOrWhiteSpace(contactMigrationMapping.ErrorMessage))
                {
                    user.ErrorMessage = contactMigrationMapping.ErrorMessage;
                }

                await this.DbContext.SaveChangesAsync();
            }
        }

        /// <inheritdoc/>
        public async Task<ContactMigrationMapping> GetContactMigrationStatusAsync(string email)
        {
            return await this.DbContext.ContactMigrationMapping.FirstOrDefaultAsync(u => u.NewContact == email);
        }

        /// <inheritdoc/>
        public async Task<int> MigrateUserContactAsync(string currentContact, string newContact)
        {
            var spReturnValueParameter = new SqlParameter()
            {
                ParameterName = "@errorCode",
                SqlDbType = SqlDbType.Int,
                Direction = ParameterDirection.Output
            };

            await this.DbContext.Database.ExecuteSqlCommandAsync(
                "EXEC @errorCode = [MSLCatalog].[spMigrateUserContact] @currentContact, @newContact",
                new SqlParameter("@currentContact", currentContact),
                new SqlParameter("@newContact", newContact),
                spReturnValueParameter);

            return (int)spReturnValueParameter.Value;
        }

        /// <inheritdoc/>
        public async Task<ContactMigrationMapping> AddContactMigrationMappingAsync(ContactMigrationMapping mapping, int userId)
        {
            ContactMigrationMapping contactMigrationMapping = new ContactMigrationMapping()
            {
                OldContact = mapping.OldContact,
                NewContact = mapping.NewContact,
                MigrationStatus = (mapping.OldContact == mapping.NewContact) ? (byte)1 : (byte)0,
                MigrationTriggeredBy = userId,
                CreateDateTime = DateTime.UtcNow
            };

            this.DbContext.ContactMigrationMapping.Add(contactMigrationMapping);
            await this.DbContext.SaveChangesAsync();
            return contactMigrationMapping;
        }

        /// <inheritdoc/>
        public async Task SubmitContactMigrationAsync(List<UserContactMigrationDto> contactMappings)
        {
            List<ContactMigrationMapping> mappings = new List<ContactMigrationMapping>();
            foreach (var item in contactMappings)
            {
                mappings.Add(new ContactMigrationMapping() { OldContact = item.OldContact, NewContact = item.NewContact, CreateDateTime = DateTime.UtcNow });
            }

            this.DbContext.ContactMigrationMapping.AddRange(mappings);
            await this.DbContext.SaveChangesAsync();
        }

        /// <summary>
        /// Populates a list with all profile fields in custom profile field JSON of user.
        /// </summary>
        /// <param name="customFieldObject">The custom field object.</param>
        /// <returns>The list of custom fields.</returns>
        private List<string> PopulateCustomFieldList(JObject customFieldObject)
        {
            List<string> keyList = new List<string>();
            if (customFieldObject != null)
            {
                keyList = customFieldObject.Properties().Select(p => p.Name).ToList();
            }

            return keyList;
        }

        /// <summary>
        /// Populates a dictionary from the rules.
        /// </summary>
        /// <param name="rulesJsonString">The rules JSON string.</param>
        /// <returns> Rules Dictionary. </returns>
        private Dictionary<string, List<string>> PopulateRulesDictionary(string rulesJsonString)
        {
            Dictionary<string, List<string>> rulesDict = new Dictionary<string, List<string>>();
            if (!string.IsNullOrWhiteSpace(rulesJsonString))
            {
                var rulesModel = JsonConvert.DeserializeObject<RulesObject>(rulesJsonString);
                if (rulesModel != null && rulesModel.Query != null)
                {
                    foreach (var prop in rulesModel.Query)
                    {
                        if (prop != null && prop.Expr != null && prop.FieldKey != null)
                        {
                            rulesDict[prop.FieldKey] = prop.Expr.Operands;
                        }
                    }
                }
            }

            return rulesDict;
        }
    }
}
