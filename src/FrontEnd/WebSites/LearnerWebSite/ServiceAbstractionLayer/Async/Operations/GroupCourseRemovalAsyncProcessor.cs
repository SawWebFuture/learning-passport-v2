//-------------------------------------------------------------------------------------
// <copyright file="GroupCourseRemovalAsyncProcessor.cs" company="Microsoft Corporation">
// Copyright (c) Microsoft Corporation. All rights reserved.
// </copyright>
//-------------------------------------------------------------------------------------

namespace Microsoft.Learning.Mlx.SAL.Async.Operations
{
    using System;
    using System.Threading.Tasks;
    using Microsoft.Extensions.Logging;
    using Microsoft.Learning.Mlx.DAL;
    using Microsoft.Learning.Mlx.DAL.Helpers;
    using Microsoft.Learning.Mlx.DAL.Models;
    using Microsoft.Learning.Mlx.Diagnostics;
    using Microsoft.Learning.Mlx.Models;
    using Microsoft.Learning.Mlx.Models.Enums;
    using Microsoft.Learning.Mlx.Models.QueueContract;
    using Newtonsoft.Json;
    using static Microsoft.Learning.Mlx.Diagnostics.LoggingConstants;

    /// <summary>
    /// Removal of course from group Async operation processor.
    /// </summary>
    /// <seealso cref="GroupCourseRemovalAsyncProcessor" />
    public class GroupCourseRemovalAsyncProcessor : AsyncOperationProcessor
    {
        /// <summary>
        /// Logger.
        /// </summary>
        private readonly ILogger<GroupCourseRemovalAsyncProcessor> logger;

        /// <summary>
        /// Instance of dataAccessFactory to  access data accessors.
        /// </summary>
        private readonly IDataAccessFactory dataAccessFactory;

        /// <summary>
        /// Initializes a new instance of the <see cref="GroupCourseRemovalAsyncProcessor" /> class.
        /// </summary>
        /// <param name="logger">Logger.</param>
        /// <param name="dataAccessFactory">Instance of dataAccessFactory </param>
        public GroupCourseRemovalAsyncProcessor(ILogger<GroupCourseRemovalAsyncProcessor> logger, IDataAccessFactory dataAccessFactory)
        {
            this.logger = logger;
            this.dataAccessFactory = dataAccessFactory;
        }

        /// <summary>
        /// Execute the task defined as per message.
        /// </summary>
        /// <param name="message">Queue message object</param>
        public override Task ExecuteAsync(AsyncTaskExecutorMessage message)
        {
            try
            {
                GroupCourseRemovalMessage messageContent = JsonConvert.DeserializeObject<GroupCourseRemovalMessage>(message.Content);
                CourseUserDeassignmentModel groupCourseRemovalAsyncModel = new CourseUserDeassignmentModel()
                {
                    Message = messageContent,
                    UserCourseDeassignmentScenario = UserCourseDeassignmentScenario.GROUP_COURSE.ToString()
                };

                AsyncOperationsHelper.DeassignCoursesFromUser(logger, groupCourseRemovalAsyncModel, dataAccessFactory);
            }
            catch (Exception ex)
            {
                logger.LogError(ex, LoggerHelper.PrepareLogMessage(ex, null, ScenarioTags.GroupCourseRemoval));
                throw;
            }

            return Task.CompletedTask;
        }
    }
}