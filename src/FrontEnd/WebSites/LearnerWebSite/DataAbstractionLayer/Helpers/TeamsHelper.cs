// ***********************************************************************
// <copyright file="TeamsHelper.cs" company="Microsoft Corporation">
// Copyright (c) Microsoft Corporation. All rights reserved.
// </copyright>
// <summary></summary>
// ***********************************************************************

namespace Microsoft.Learning.Mlx.DAL.Helpers
{
    using System;
    using System.Collections.Generic;
    using System.Linq;
    using System.Threading.Tasks;
    using Microsoft.Extensions.Logging;
    using Microsoft.Learning.Mlx.Commons;
    using Microsoft.Learning.Mlx.DAL;
    using Microsoft.Learning.Mlx.DAL.Contracts;
    using Microsoft.Learning.Mlx.DataAccess.Entities;
    using Microsoft.Learning.Mlx.Diagnostics;
    using Microsoft.Learning.Mlx.Models;
    using Serilog.Core;
    using static Microsoft.Learning.Mlx.Diagnostics.LoggingConstants;

    /// <summary>
    /// TeamsHelper Class
    /// </summary>
    public class TeamsHelper
    {
        /// <summary>
        /// Return queue name
        /// </summary>
        /// <param name="queue">Queue type</param>
        /// <returns>Queue name</returns>
        public static string GetQueueName(string queue)
        {
            if (string.IsNullOrWhiteSpace(queue))
            {
                return string.Empty;
            }

            if (queue.Equals(Commons.Constants.UserLoginQueueName, StringComparison.InvariantCultureIgnoreCase))
            {
                return Commons.Constants.UserLoginQueueName;
            }
            else if (queue.Equals(Commons.Constants.GroupActionQueueName, StringComparison.InvariantCultureIgnoreCase))
            {
                return Commons.Constants.GroupActionQueueName;
            }

            return string.Empty;
        }

        /// <summary>
        /// Instance of dataAccessFactory to  access data accessors.
        /// </summary>
        private readonly IDataAccessFactory dataAccessFactory;

        /// <summary>
        /// Logger.
        /// </summary>
        private readonly ILogger<TeamsHelper> logger;

        /// <summary>
        /// Initializes a new instance of the <see cref="TeamsHelper" /> class.
        /// </summary>
        /// <param name="logger">Logger.</param>
        /// <param name="dataAccessFactory"> Instance of dataAccessorFactory </param>
        public TeamsHelper(ILogger<TeamsHelper> logger, IDataAccessFactory dataAccessFactory)
        {
            this.logger = logger;
            this.dataAccessFactory = dataAccessFactory;
        }

        /// <summary>
        /// Imports the teams groups.
        /// </summary>
        public async Task SyncTeamsGroupsAsync()
        {
            try
            {
                await SyncUserOwnedADGroupsAsync();

                await SyncExistingADGroupsUsersAsync();
            }
            catch (Exception e)
            {
                logger.LogError(e, LoggerHelper.PrepareLogMessage(e, null, ScenarioTags.TeamsSync));
            }
        }

        /// <summary>
        /// Synchronizes the teams groups for a user.
        /// </summary>
        /// <param name="user">The user.</param>
        /// <param name="doUpdateStatus">if set to <c>true</c> [do update status].</param>
        public async Task SyncTeamsGroupsForAUserAsync(MLXUser user, bool doUpdateStatus)
        {
            try
            {
                await GraphAPIHelper.GetInstance().PopulateAccessTokenInHeaderAsync(logger, user.TenantId, true);
                int orgId = GetOrganizationIdFromTenantId(user.TenantId);

                await SyncSingleUserOwnedADGroupsAsync(user, orgId, doUpdateStatus);
            }
            catch (Exception e)
            {
                logger.LogError(e, LoggerHelper.PrepareLogMessage(e, null, ScenarioTags.TeamsSync));

                // Reset the status to NotProcessed in case of an exception
                IUserStatus userStatus = dataAccessFactory.GetUserStatusInstance();
                userStatus.UpdateUserStatus(user.UserID, Mlx.Models.UserStatus.NotProcessed);
            }
        }

        /// <summary>
        /// Synchronizes the users for a teams group.
        /// </summary>
        /// <param name="group">The group.</param>
        /// <param name="doUpdateStatus">if set to <c>true</c> [do update status].</param>
        public async Task SyncUsersForATeamsGroupAsync(GroupMapping group, bool doUpdateStatus)
        {
            try
            {
                await GraphAPIHelper.GetInstance().PopulateAccessTokenInHeaderAsync(logger, group.TenantId, true);

                await SyncSingleADGroupsUsersAsync(group, doUpdateStatus);
            }
            catch (Exception e)
            {
                logger.LogError(e, LoggerHelper.PrepareLogMessage(e, null, ScenarioTags.TeamsSync));

                // Reset the status to NotProcessed in case of an exception
                IGroupMapping groupMapping = dataAccessFactory.GetGroupMappingInstance();
                groupMapping.UpdateGroupMappingStatus(group.GroupId, GroupStatus.NotProcessed);
            }
        }

        /// <summary>
        /// Synchronizes the single user owned AD groups.
        /// </summary>
        /// <param name="user">The user.</param>
        /// <param name="orgId">The org identifier.</param>
        /// <param name="doUpdateStatus">if set to <c>true</c> [do update status].</param>
        /// <returns>The Task</returns>
        private async Task SyncSingleUserOwnedADGroupsAsync(MLXUser user, int orgId, bool doUpdateStatus)
        {
            try
            {
                // Pass user object id to this call
                UserOwnedADGroupsResponseModel response = await GraphAPIHelper.GetInstance().GetADGroupsOwnedByUserAsync(logger, user.ObjectID, user.TenantId);
                if (response.Status != Mlx.Models.Status.Success)
                {
                    IUserStatus userStatus = dataAccessFactory.GetUserStatusInstance();
                    if (response.Status == Status.NotFound)
                    {
                        userStatus.UpdateUserStatus(user.UserID, Mlx.Models.UserStatus.Deleted);
                    }
                    else
                    {
                        userStatus.UpdateUserStatus(user.UserID, Mlx.Models.UserStatus.NotProcessed);
                    }

                    logger.LogInformation(LoggerHelper.PrepareLogMessage(System.Net.HttpStatusCode.InternalServerError, "Fetching AD groups owned by a user failed."));
                    return;
                }

                List<MappingGroupInfo> groupsFromAD = response.Groups;

                IGroupMapping groupMapping = dataAccessFactory.GetGroupMappingInstance();
                IGroup groupsInstance = dataAccessFactory.GetGroupInstance();

                List<GroupMapping> groupsFromDB = groupMapping.GetMappingGroupsForAdmin(user.UserID);

                // Create groups if there are any new ones
                foreach (MappingGroupInfo group in groupsFromAD.Where(x => !groupsFromDB.Select(x1 => x1.ObjectId).Contains(x.ObjectId)))
                {
                    groupMapping.CreateGroupWithMappingGroup(group.GroupName, group.GroupDescription, group.ObjectId, group.TenantId, (byte)GroupType.MicrosoftTeams, user.UserID, orgId);
                }

                // Update groups' details that already exists
                foreach (MappingGroupInfo group in groupsFromAD.Join(groupsFromDB, gAD => gAD.ObjectId, gDB => gDB.ObjectId, (gAD, gDB) => new { gAD, gDB })
                                                                .Select(x => new MappingGroupInfo
                                                                {
                                                                    GroupId = x.gDB.GroupId,
                                                                    GroupName = x.gAD.GroupName,
                                                                    GroupDescription = x.gAD.GroupDescription,
                                                                    TenantId = user.TenantId
                                                                }))
                {
                    groupsInstance.EditGroupDetails(group.GroupName, group.GroupDescription, group.GroupId, orgId);
                    await groupMapping.UpdateGroupMappingTenantIdAsync(group.GroupId, user.TenantId);
                }

                // Remove user as admin for groups that exists in DB and not in current response from AD
                foreach (GroupMapping group in groupsFromDB.Where(x => !groupsFromAD.Select(x1 => x1.ObjectId).Contains(x.ObjectId)))
                {
                    bool del = groupsInstance.DeleteGroupAdmin(user.UserID, group.GroupId);

                    //// Remove roletype of group admin only if he is no longer an admin of any group
                    if (!del)
                    {
                        IUser userDataAccess = dataAccessFactory.GetUserInstance();
                        await userDataAccess.RevokeSpecificRolePermissionsAsync(user.UserID, Roles.GroupAdministrator);
                    }
                }

                if (doUpdateStatus)
                {
                    IUserStatus userStatus = dataAccessFactory.GetUserStatusInstance();
                    userStatus.UpdateUserStatus(user.UserID, Mlx.Models.UserStatus.Processed);
                }
            }
            catch (Exception e)
            {
                logger.LogError(e, LoggerHelper.PrepareLogMessage(e, null, ScenarioTags.TeamsSync));

                // Reset the status to NotProcessed in case of an exception
                IUserStatus userStatus = dataAccessFactory.GetUserStatusInstance();
                userStatus.UpdateUserStatus(user.UserID, Mlx.Models.UserStatus.NotProcessed);
            }
        }

        /// <summary>
        /// Synchronizes the single AD groups' users.
        /// </summary>
        /// <param name="group">The group.</param>
        /// <param name="doUpdateStatus">if set to <c>true</c> [do update status].</param>
        /// <returns>The Task</returns>
        private async Task SyncSingleADGroupsUsersAsync(GroupMapping group, bool doUpdateStatus)
        {
            try
            {
                // Pass group object id to this call
                ADGroupMembersResponseModel response = await GraphAPIHelper.GetInstance().GetADGroupMembersAsync(logger, group.ObjectId, group.TenantId);

                IGroupMapping groupMapping = dataAccessFactory.GetGroupMappingInstance();

                if (response.Status != Status.Success)
                {
                    if (response.Status == Status.NotFound)
                    {
                        groupMapping.UpdateGroupMappingStatus(group.GroupId, GroupStatus.Deleted);
                    }
                    else
                    {
                        groupMapping.UpdateGroupMappingStatus(group.GroupId, GroupStatus.NotProcessed);
                    }

                    logger.LogInformation(LoggerHelper.PrepareLogMessage(System.Net.HttpStatusCode.InternalServerError, "Fetching AD group members failed."));
                    return;
                }

                List<CsvUserData> usersFromAD = response.Users;

                IGroup groupsInstance = dataAccessFactory.GetGroupInstance();

                List<MlxUser> userFromDB = groupMapping.GetMappingGroupUsers(group.GroupId);
                int orgId = GetOrganizationIdFromTenantId(group.TenantId);

                // Add users to group which are not already there
                List<CsvUserData> usersToImport = usersFromAD.Where(u => !userFromDB.Select(u1 => u1.EmailAddress).Contains(u.Contact)).ToList();

                // Select the uses whose OrgId needs to be updated
                userFromDB.Where(uDB => uDB.OrganizationId != orgId).Join(usersFromAD, uDB => uDB.EmailAddress, uAD => uAD.Contact, (uDB, uAD) => new { uDB, uAD })
                          .ToList().ForEach(x => { usersToImport.Add(x.uAD); });

                // Import users in batches of 1000                
                usersToImport = usersToImport.Distinct().ToList();
                int usersToImportCount = usersToImport.Count;
                int skip = 0;
                int batchSize = 1000;
                while (skip <= usersToImportCount)
                {
                    try
                    {
                        List<CsvUserData> usersToImportBatch = usersToImport.Skip(skip).Take(batchSize).ToList();
                        string userListXML = CommonHelper.GetXMLFromObject(usersToImportBatch);
                        groupsInstance.ImportUsersIntoGroup(Commons.Constants.DefaultUserId, userListXML, group.GroupId, orgId);
                    }
                    catch (Exception e)
                    {
                        logger.LogError(e, LoggerHelper.PrepareLogMessage(e, null, ScenarioTags.TeamsSync));
                    }
                    finally
                    {
                        skip += batchSize;
                    }
                }

                // Remove user from group that exists in DB and not in current response from AD
                List<int> userIdsToRemove = userFromDB.Where(u => !usersFromAD.Select(u1 => u1.Contact).Contains(u.EmailAddress)).Select(x => x.Id).ToList();
                int userIdsToRemoveCount = userIdsToRemove.Count;
                skip = 0;
                batchSize = 500;
                while (skip <= userIdsToRemoveCount)
                {
                    try
                    {
                        List<int> userIdsToRemoveBatch = userIdsToRemove.Skip(skip).Take(batchSize).ToList();
                        groupsInstance.DeleteUsersInGroup(userIdsToRemoveBatch, group.GroupId);
                    }
                    catch (Exception e)
                    {
                        logger.LogError(e, LoggerHelper.PrepareLogMessage(e, null, ScenarioTags.TeamsSync));
                    }
                    finally
                    {
                        skip += batchSize;
                    }
                }

                // Update Group Mapping status to processed
                if (doUpdateStatus)
                {
                    groupMapping.UpdateGroupMappingStatus(group.GroupId, GroupStatus.Processed);
                }
            }
            catch (Exception e)
            {
                logger.LogError(e, LoggerHelper.PrepareLogMessage(e, null, ScenarioTags.TeamsSync));

                // Reset the status to NotProcessed in case of an exception
                IGroupMapping groupMapping = dataAccessFactory.GetGroupMappingInstance();
                groupMapping.UpdateGroupMappingStatus(group.GroupId, GroupStatus.NotProcessed);
            }
        }

        /// <summary>
        /// Synchronizes the user owned AD groups.
        /// </summary>
        /// <returns>The Task</returns>
        private async Task SyncUserOwnedADGroupsAsync()
        {
            List<MLXUser> users;

            IUserStatus userStatus = dataAccessFactory.GetUserStatusInstance();

            // Change status of all the users with Processing status to Processed and process them now
            userStatus.UpdateUserStatus(Mlx.Models.UserStatus.Processing, Mlx.Models.UserStatus.Processed);

            // Fetch users for whom owned AD groups are to be sync
            users = await userStatus.GetUsersListAsync(Mlx.Models.UserStatus.Processed);

            foreach (MLXUser user in users)
            {
                int orgId = user.OrganizationID;
                await GraphAPIHelper.GetInstance().PopulateAccessTokenInHeaderAsync(logger, user.TenantId);
                await SyncSingleUserOwnedADGroupsAsync(user, orgId, false);
            }
        }

        /// <summary>
        /// Synchronizes the existing AD groups' users.
        /// </summary>
        /// <returns>The Task</returns>
        private async Task SyncExistingADGroupsUsersAsync()
        {
            List<GroupMapping> groups;

            IGroupMapping groupMapping = dataAccessFactory.GetGroupMappingInstance();

            // Change status of all the groups with Processing status to Processed and process them now
            groupMapping.UpdateGroupMappingStatus(GroupStatus.Processing, GroupStatus.Processed);

            // Fetch existing AD groups from DB which are needed to be sync
            groups = groupMapping.GetMappingGroups(GroupStatus.Processed);

            foreach (GroupMapping group in groups)
            {
                await GraphAPIHelper.GetInstance().PopulateAccessTokenInHeaderAsync(logger, group.TenantId);
                await SyncSingleADGroupsUsersAsync(group, false);
            }
        }

        /// <summary>
        /// Gets the organization identifier from tenant identifier.
        /// </summary>
        /// <param name="tenantId">The tenant identifier.</param>
        /// <returns>The organization identifier</returns>
        private int GetOrganizationIdFromTenantId(string tenantId)
        {
            // Return the Default Org in case of SingleOrg Deployment.
            int orgId = Commons.Constants.DefaultOrganizationId;
            if (ConfigHelper.IsMultiOrgDeployment)
            {
                // Fetch the OrgId corresponding to the Tenant
                orgId = this.dataAccessFactory.GetOrganizationInstance().GetOrganizationByTenantId(tenantId).OrganizationID;
            }

            return orgId;
        }
    }
}