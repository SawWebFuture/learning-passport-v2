// <copyright file="UpsertUsersAsyncProcessor.cs" company="Microsoft Corporation">
// Copyright (c) Microsoft Corporation. All rights reserved.
// </copyright>

namespace Microsoft.Learning.Mlx.SAL.Async.Operations
{
    using System;
    using System.Collections.Concurrent;
    using System.Collections.Generic;
    using System.Diagnostics;
    using System.IO;
    using System.Linq;
    using System.Net;
    using System.Threading;
    using System.Threading.Tasks;

    using Microsoft.Extensions.Logging;
    using Microsoft.Learning.Mlx.Commons;
    using Microsoft.Learning.Mlx.Commons.Enums;
    using Microsoft.Learning.Mlx.Commons.Exception;
    using Microsoft.Learning.Mlx.DAL;
    using Microsoft.Learning.Mlx.DAL.Contracts;
    using Microsoft.Learning.Mlx.DataAccess.Entities;
    using Microsoft.Learning.Mlx.Models;
    using Microsoft.Learning.Mlx.Models.ProfileFields;
    using Microsoft.Learning.Mlx.Models.QueueContract;
    using Microsoft.Learning.Mlx.Models.Users;
    using Microsoft.Learning.Mlx.SAL.Helpers;
    using Microsoft.Learning.Mlx.StAL;

    using Newtonsoft.Json;
    using Newtonsoft.Json.Linq;

    using ProtoBuf;

    /// <summary>
    /// User Addition Async operation processor.
    /// </summary>
    public class UpsertUsersAsyncProcessor : AsyncOperationProcessor
    {
        /// <summary>
        /// Logger instance.
        /// </summary>
        private readonly ILogger<UpsertUsersAsyncProcessor> logger;

        /// <summary>
        /// Instance of dataAccessFactory to  access data accessors.
        /// </summary>
        private readonly IDataAccessFactory dataAccessFactory;

        /// <summary>
        /// Instance of BlobStore.
        /// </summary>
        private readonly CloudStorageHelper cloudStorage;

        /// <summary>
        /// Private instance of the injected AsyncOperationOrchestrator
        /// </summary>
        private readonly AsyncOperationOrchestrator asyncOrchestrator;

        /// <summary>
        /// Private instance of the injected smartGroupUserUpdationAsyncProcessor
        /// </summary>
        private readonly SmartGroupUserUpdationAsyncProcessor smartGroupUserUpdationAsyncProcessor;

        /// <summary>
        /// Initializes a new instance of the <see cref="UpsertUsersAsyncProcessor" /> class.
        /// </summary>
        /// <param name="logger">Logger.</param>
        /// <param name="dataAccessFactory">Instance of dataAccessFactory </param>
        /// <param name="cloudStorage">Cloud storage helper.</param>
        /// <param name="asyncOrchestrator">Async Operation Orchestrator</param>
        /// <param name="smartGroupUserUpdationAsyncProcessor">Instance of SmartGroupUserUpdationAsyncProcessor.</param>
        public UpsertUsersAsyncProcessor(
            ILogger<UpsertUsersAsyncProcessor> logger,
            IDataAccessFactory dataAccessFactory,
            CloudStorageHelper cloudStorage,
            AsyncOperationOrchestrator asyncOrchestrator,
            SmartGroupUserUpdationAsyncProcessor smartGroupUserUpdationAsyncProcessor)
        {
            this.logger = logger;
            this.dataAccessFactory = dataAccessFactory;
            this.cloudStorage = cloudStorage;
            this.asyncOrchestrator = asyncOrchestrator;
            this.smartGroupUserUpdationAsyncProcessor = smartGroupUserUpdationAsyncProcessor;
        }

        /// <summary>
        /// Add/Update users.
        /// </summary>
        /// <param name="message">Queue message object</param>
        public override async Task ExecuteAsync(AsyncTaskExecutorMessage message)
        {
            logger.LogInformation($"Executing {nameof(UpsertUsersAsyncProcessor)} at : {DateTime.UtcNow}.");
            try
            {
                UpsertUsersMessage msg = ReadMessage(message);
                logger.LogInformation($"Processing started. Message id : {msg.Id}.");

                var content = await cloudStorage.DownloadFileAsync(msg.ContainerName, msg.Id);
                logger.LogInformation($"File : {msg.Id}, downloaded from container : {msg.ContainerName}. Message id : {msg.Id}.");

                List<UserDto> users = ReadUsers(content);
                logger.LogInformation($"Finished reading users form downloaded file. Message id : {msg.Id}.");

                List<List<UserDto>> batches = CreatedBatches(users);
                logger.LogInformation($"Created {batches.Count} batches. Message id : {msg.Id}.");

                await ExecuteBatchesAsync(msg, batches);
                logger.LogInformation($"Batches execution completed. Message id : {msg.Id}");
            }
            catch (Exception exp)
            {
                throw new HttpException(
                    httpStatus: HttpStatusCode.InternalServerError,
                    code: "UpsertUsersFailed",
                    message: "Failed to add/update users.",
                    innerException: exp);
            }
        }

        private UpsertUsersMessage ReadMessage(AsyncTaskExecutorMessage message)
        {
            byte[] content = Convert.FromBase64String(message.Content);
            var ms = new MemoryStream(content);
            return Serializer.Deserialize<UpsertUsersMessage>(ms);
        }

        private List<UserDto> ReadUsers(byte[] content)
        {
            using var ms = new MemoryStream(content);
            return Serializer.Deserialize<List<UserDto>>(ms);
        }

        private List<List<UserDto>> CreatedBatches(List<UserDto> users)
        {
            var count = users.Count();
            var start = 0;
            var batchSize = 1000;
            var pick = batchSize;

            var usersBatches = new List<List<UserDto>>();
            while (start < count)
            {
                if (start + batchSize >= count)
                {
                    pick = count - start;
                }

                usersBatches.Add(users.GetRange(start, pick));
                start += batchSize;
            }

            return usersBatches;
        }

        private async Task ExecuteBatchesAsync(UpsertUsersMessage msg, List<List<UserDto>> batches)
        {
            int counter = 0;
            ConcurrentQueue<Exception> exceptions = new ConcurrentQueue<Exception>();

            ParallelOptions parallelOptions = new ParallelOptions()
            {
                MaxDegreeOfParallelism = ConfigHelper.MaxParallelismForAsync
            };

            await Parallel.ForEachAsync(batches, parallelOptions, async (batch, cancellationToken) =>
            {
                try
                {
                    Interlocked.Add(ref counter, 1);
                    await ExecuteBatchAsync(counter, msg, batch);
                }
                catch (Exception exp)
                {
                    exceptions.Enqueue(exp);
                }
            });

            if (exceptions.Count > 0)
            {
                throw new HttpAggregateException(exceptions);
            }
        }

        private async Task ExecuteBatchAsync(int batchId, UpsertUsersMessage msg, List<UserDto> users)
        {
            try
            {
                Stopwatch stopwatch = new Stopwatch();
                stopwatch.Start();

                logger.LogInformation($"Executing batch number {batchId}. Batch size {users.Count}. Message id : {msg.Id}.");
                List<string> usersIdentities = users.Select(updatedUsersBatch => updatedUsersBatch.Identity).ToList();

                // Load user from data base. Prepare a map for user identifiers to user objects.
                // This will help us in figuring out existing and new users.
                Dictionary<string, MLXUser> emailMLXUserMap = await EmailToMLXUserMapAsync(usersIdentities);

                // Divide current users list into 3 parts.
                // 1. Users to be added.
                // 2. Users which are being moved to new organization.
                // 3. Users to be updated.
                (List<MLXUser> toBeAdded, List<MLXUser> orgToBeUpdated, List<MLXUser> toBeUpdated) = await CreateUserListsByOperationAsync(msg, emailMLXUserMap, users);

                // Add new users.
                await AddUsersAsync(batchId, msg, toBeAdded);

                // Update users organization.
                await UpdateUsersOrganizationAsync(batchId, msg, orgToBeUpdated);

                // Update users.
                await UpdateUsersAsync(batchId, msg, toBeUpdated);

                List<string> newUsers = toBeAdded.Select(user => user.EmailAddress.ToString()).ToList();
                await ComputeSmartGroupsAsync(newUsers, msg.ApiCaller, true);

                List<string> existingUsers = toBeUpdated.Select(user => user.EmailAddress.ToString()).ToList();
                existingUsers.AddRange(orgToBeUpdated.Select(user => user.EmailAddress.ToString()).ToList().Except(existingUsers));
                await ComputeSmartGroupsAsync(existingUsers, msg.ApiCaller);

                stopwatch.Stop();
                TimeSpan ts = stopwatch.Elapsed;
                logger.LogInformation($"Executed batch number {batchId}. Batch size {users.Count}. Message id : {msg.Id}." +
                    $"Time taken : {ts.Hours}hr {ts.Minutes}min {ts.Seconds}sec {ts.Milliseconds}millis.");
            }
            catch (Exception exp)
            {
                throw new HttpException(
                    httpStatus: HttpStatusCode.InternalServerError,
                    code: "UpserUsersFailed",
                    message: $"Batch number {batchId} failed. Message id : {msg.Id}.",
                    innerException: exp);
            }
        }

        private async Task<Dictionary<string, MLXUser>> EmailToMLXUserMapAsync(List<string> usersIdentities)
        {
            IUser userInstance = dataAccessFactory.GetUserInstance(DbCommandTimeOut);
            List<MLXUser> existingUsers = await userInstance.ListUsersAsync(usersIdentities);

            var emailMLXUserMap = new Dictionary<string, MLXUser>();
            foreach (var existingUser in existingUsers)
            {
                emailMLXUserMap.Add(existingUser.EmailAddress, existingUser);
            }

            return emailMLXUserMap;
        }

        private async Task<(List<MLXUser>, List<MLXUser>, List<MLXUser>)> CreateUserListsByOperationAsync(
            UpsertUsersMessage msg,
            Dictionary<string, MLXUser> emailMLXUserMap,
            List<UserDto> users)
        {
            // Users entities to be created.
            var toBeAdded = new List<MLXUser>();

            // User entities for which org needs to be updated.
            var orgToBeUpdated = new List<MLXUser>();

            // User entities to be updated.
            var toBeUpdated = new List<MLXUser>();

            Dictionary<int, ProfileFieldTypes> cpfMappingIdTypeDictionary = await this.dataAccessFactory.GetOrganizationConfigNewInstance().GetProfileFieldsTypeMappingAsync(Constants.DefaultOrganizationId, ServiceHelper.GetUniqueIdName());

            // Find list of users to be.
            // 1. Added
            // 2. Updated
            //  a. First name and last updates.
            //  b. Organization update.
            foreach (var updatedUser in users)
            {
                emailMLXUserMap.TryGetValue(updatedUser.Identity, out MLXUser existingUser);

                // 1
                if (existingUser == null)
                {
                    toBeAdded.Add(await UserDtoToNewMLXUserAsync(updatedUser, msg.OrganizationId, msg.ApiCaller, cpfMappingIdTypeDictionary));
                }
                else
                {
                    await UserDtoToUpdatedUserAsync(updatedUser, existingUser, msg.ApiCaller);

                    // 2.b
                    if (existingUser.OrganizationID != msg.OrganizationId)
                    {
                        orgToBeUpdated.Add(existingUser);
                    }

                    // 2.a
                    toBeUpdated.Add(existingUser);
                }
            }

            return (toBeAdded, orgToBeUpdated, toBeUpdated);
        }

        private async Task<MLXUser> UserDtoToNewMLXUserAsync(UserDto user, int orgId, int apiCaller, Dictionary<int, ProfileFieldTypes> cpfMappingIdTypeDictionary)
        {
            var cpfs = new JObject();
            ProfileServiceHelper.ParseCustomProfileFields(cpfs, user.CustomProfileFields, cpfMappingIdTypeDictionary);

            return new MLXUser
            {
                EmailAddress = user.Identity,
                FirstName = user.FirstName,
                LastName = user.LastName,
                OrganizationID = orgId,
                CustomProfileFields = JsonConvert.SerializeObject(cpfs),
                IsActive = true,
                RoleTypeBitMaskList = UserRoleBitMask.Learner,
                CreateDatetime = DateTime.UtcNow,
                ChangeDatetime = DateTime.UtcNow,
                CreatedBy = apiCaller,
                UpdatedBy = apiCaller,
            };
        }

        private async Task UserDtoToUpdatedUserAsync(UserDto updatedUser, MLXUser existingUser, int apiCaller)
        {
            PopulateFirstandLastName(updatedUser, existingUser);
            Dictionary<int, ProfileFieldTypes> cpfMappingIdTypeDictionary = await this.dataAccessFactory.GetOrganizationConfigNewInstance().GetProfileFieldsTypeMappingAsync(Constants.DefaultOrganizationId, ServiceHelper.GetUniqueIdName());

            // If user has custom profile fields. Do selective update to preserve the existing custom profile fields.
            // Else add the new ones.
            var cpfs = new JObject();
            if (!string.IsNullOrWhiteSpace(existingUser.CustomProfileFields))
            {
                cpfs = JObject.Parse(existingUser.CustomProfileFields);
            }

            ProfileServiceHelper.ParseCustomProfileFields(cpfs, updatedUser.CustomProfileFields, cpfMappingIdTypeDictionary);
            existingUser.CustomProfileFields = JsonConvert.SerializeObject(cpfs);
            existingUser.ChangeDatetime = DateTime.UtcNow;
            existingUser.UpdatedBy = apiCaller;
        }

        private void PopulateFirstandLastName(UserDto updatedUser, MLXUser existingUser)
        {
            if (!string.IsNullOrWhiteSpace(updatedUser.FirstName))
            {
                existingUser.FirstName = updatedUser.FirstName;
            }

            if (!string.IsNullOrWhiteSpace(updatedUser.LastName))
            {
                existingUser.LastName = updatedUser.LastName;
            }
        }

        private async Task AddUsersAsync(int batchId, UpsertUsersMessage msg, List<MLXUser> toBeAdded)
        {
            try
            {
                IUser userInstance = dataAccessFactory.GetUserInstance(DbCommandTimeOut);
                if (toBeAdded.Count > 0)
                {
                    logger.LogInformation($"Adding users. MessageId : {msg.Id}, Batch id : {batchId}, Count {toBeAdded.Count}.");

                    // Incase offline - id check and password check
                    // service validation
                    await userInstance.AddUsersAsync(toBeAdded);
                }
            }
            catch (Exception exp)
            {
                throw new HttpException(
                    httpStatus: HttpStatusCode.InternalServerError,
                    code: ErrorResourceCode.DbOperationFailed.ToString(),
                    message: $"User addition failed. MessageId : {msg.Id}, Batch id : {batchId}, Count {toBeAdded.Count}.",
                    innerException: exp);
            }
        }

        private async Task UpdateUsersOrganizationAsync(int batchId, UpsertUsersMessage msg, List<MLXUser> orgToBeUpdated)
        {
            IUser userInstance = dataAccessFactory.GetUserInstance(DbCommandTimeOut);
            try
            {
                if (orgToBeUpdated.Count > 0)
                {
                    logger.LogInformation($"Updating users organization to {msg.OrganizationId}. " +
                        $"MessageId : {msg.Id}, " +
                        $"Batch id : {batchId}, " +
                        $"Count {orgToBeUpdated.Count}.");

                    await userInstance.ChangeUsersOrganizationAsync(
                        userIds: orgToBeUpdated.Select(orgUpdatedUsers => orgUpdatedUsers.UserID).ToList(),
                        emails: orgToBeUpdated.Select(orgUpdatedUsers => orgUpdatedUsers.EmailAddress).ToList(),
                        toOrgId: msg.OrganizationId,
                        isGlobalContentEnabled: ConfigHelper.IsGlobalContentEnabled);
                }
            }
            catch (Exception exp)
            {
                // Failed to add user at row number: '{0}'
                throw new HttpException(
                    httpStatus: HttpStatusCode.InternalServerError,
                    code: ErrorResourceCode.DbOperationFailed.ToString(),
                    message: $"Updating users organization to {msg.OrganizationId} failed. " +
                    $"MessageId : {msg.Id}, " +
                    $"Batch id : {batchId}, " +
                    $"Count {orgToBeUpdated.Count}.",
                    innerException: exp);
            }
        }

        private async Task UpdateUsersAsync(int batchId, UpsertUsersMessage msg, List<MLXUser> toBeUpdated)
        {
            try
            {
                IUser userInstance = dataAccessFactory.GetUserInstance(DbCommandTimeOut);
                if (toBeUpdated.Count > 0)
                {
                    logger.LogInformation($"Updating users. " +
                        $"MessageId : {msg.Id}, " +
                        $"Batch id : {batchId}, " +
                        $"Count {toBeUpdated.Count}.");
                    await userInstance.UpdateUsersAsync(toBeUpdated);
                }
            }
            catch (Exception exp)
            {
                // Failed to add user at row number: '{0}'
                throw new HttpException(
                    httpStatus: HttpStatusCode.InternalServerError,
                    code: ErrorResourceCode.DbOperationFailed.ToString(),
                    message: $"Updating users failed. " +
                    $"MessageId : {msg.Id}, " +
                    $"Batch id : {batchId}, " +
                    $"Count {toBeUpdated.Count}.",
                    innerException: exp);
            }
        }

        private async Task ComputeSmartGroupsAsync(List<string> usersIdentities, int apiCaller, bool isNewAddition = false)
        {
            if (usersIdentities?.Any() == true)
            {
                // Add and remove the user in the smart group accordingly
                SmartGroupUserAdditionDeletionMessage smartGroupUserAdditionMessage = new SmartGroupUserAdditionDeletionMessage
                {
                    CreatorId = apiCaller,
                    UserContacts = usersIdentities,
                    IsNewAddition = isNewAddition,
                };

                AsyncTaskExecutorMessage queueMessage = new AsyncTaskExecutorMessage
                {
                    AsyncTaskActionType = AsyncTaskActionType.SmartGroupUserUpdation,
                    Content = JsonConvert.SerializeObject(smartGroupUserAdditionMessage),
                    MessageId = Guid.NewGuid().ToString()
                };

                await smartGroupUserUpdationAsyncProcessor.ExecuteAsync(queueMessage);
            }
        }
    }
}
