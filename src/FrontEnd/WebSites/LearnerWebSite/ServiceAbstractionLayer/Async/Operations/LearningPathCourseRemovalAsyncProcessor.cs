//-------------------------------------------------------------------------------------
// <copyright file="LearningPathCourseRemovalAsyncProcessor.cs" company="Microsoft Corporation">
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
    /// Learning path Course Addition Async operation processor.
    /// </summary>
    /// <seealso cref="LearningPathCourseRemovalAsyncProcessor" />
    public class LearningPathCourseRemovalAsyncProcessor : AsyncOperationProcessor
    {
        /// <summary>
        /// Logger.
        /// </summary>
        private readonly ILogger<LearningPathCourseRemovalAsyncProcessor> logger;

        /// <summary>
        /// Instance of dataAccessFactory to  access data accessors.
        /// </summary>
        private readonly IDataAccessFactory dataAccessFactory;

        /// <summary>
        /// Initializes a new instance of the <see cref="IDataAccessFactory" /> class.
        /// </summary>
        /// <param name="logger">Logger.</param>
        /// <param name="dataAccessFactory">Instance of dataAccessFactory </param>
        public LearningPathCourseRemovalAsyncProcessor(ILogger<LearningPathCourseRemovalAsyncProcessor> logger, IDataAccessFactory dataAccessFactory)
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
                LearningPathCourseRemovalMessage messageContent = JsonConvert.DeserializeObject<LearningPathCourseRemovalMessage>(message.Content);
                CourseUserDeassignmentModel lpCourseRemovalAsyncModel = new CourseUserDeassignmentModel()
                {
                    LPMessage = messageContent,
                    UserCourseDeassignmentScenario = UserCourseDeassignmentScenario.LEARNINGPATH_COURSE.ToString()
                };

                AsyncOperationsHelper.DeassignCoursesFromUser(logger, lpCourseRemovalAsyncModel, dataAccessFactory);
            }
            catch (Exception ex)
            {
                logger.LogError(ex, LoggerHelper.PrepareLogMessage(ex, null, ScenarioTags.LearningPathCourseRemoval));
                throw;
            }

            return Task.CompletedTask;
        }
    }
}