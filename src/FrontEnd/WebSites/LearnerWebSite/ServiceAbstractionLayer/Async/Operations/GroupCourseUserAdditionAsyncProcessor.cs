//-------------------------------------------------------------------------------------
// <copyright file="GroupCourseUserAdditionAsyncProcessor.cs" company="Microsoft Corporation">
// Copyright (c) Microsoft Corporation. All rights reserved.
// </copyright>
//-------------------------------------------------------------------------------------

namespace Microsoft.Learning.Mlx.SAL.Async.Operations
{
    using System;
    using System.Threading.Tasks;
    using Microsoft.Extensions.Logging;
    using Microsoft.Learning.Mlx.DAL;
    using Microsoft.Learning.Mlx.DAL.Contracts;
    using Microsoft.Learning.Mlx.Diagnostics;
    using Microsoft.Learning.Mlx.Models;
    using Microsoft.Learning.Mlx.Models.QueueContract;
    using Newtonsoft.Json;
    using static Microsoft.Learning.Mlx.Diagnostics.LoggingConstants;

    /// <summary>
    /// Group Course Addition Async operation processor.
    /// </summary>
    /// <seealso cref="GroupCourseUserAdditionAsyncProcessor" />
    public class GroupCourseUserAdditionAsyncProcessor : AsyncOperationProcessor
    {
        /// <summary>
        /// Logger.
        /// </summary>
        private readonly ILogger<GroupCourseUserAdditionAsyncProcessor> logger;

        /// <summary>
        /// Instance of dataAccessFactory to  access data accessors.
        /// </summary>
        private readonly IDataAccessFactory dataAccessFactory;

        /// <summary>
        /// Initializes a new instance of the <see cref="GroupCourseUserAdditionAsyncProcessor" /> class.
        /// </summary>
        /// <param name="logger">Logger.</param>
        /// <param name="dataAccessFactory">Instance of dataAccessFactory </param>
        public GroupCourseUserAdditionAsyncProcessor(ILogger<GroupCourseUserAdditionAsyncProcessor> logger, IDataAccessFactory dataAccessFactory)
        {
            this.logger = logger;
            this.dataAccessFactory = dataAccessFactory;
        }

        /// <summary>
        /// execute the task defined as per message.
        /// </summary>
        /// <param name="message">Queue message object</param>
        public override Task ExecuteAsync(AsyncTaskExecutorMessage message)
        {
            try
            {
                GroupCourseUserAdditionMessage messageContent = JsonConvert.DeserializeObject<GroupCourseUserAdditionMessage>(message.Content);
                IGroup group = dataAccessFactory.GetGroupInstance(DbCommandTimeOut);
                group.AssignCoursesToGroupUsers(messageContent.AdminUserId, string.Join(",", messageContent.CourseIds), messageContent.GroupId);
            }
            catch (Exception ex)
            {
                logger.LogError(ex, LoggerHelper.PrepareLogMessage(ex, null, ScenarioTags.AddCoursesToGroup));
                throw;
            }

            return Task.CompletedTask;
        }
    }
}
