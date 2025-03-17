//-------------------------------------------------------------------------------------
// <copyright file="LearningPathCourseAssignmentAsyncProcessor.cs" company="Microsoft Corporation">
// Copyright (c) Microsoft Corporation. All rights reserved.
// </copyright>
//-------------------------------------------------------------------------------------

namespace Microsoft.Learning.Mlx.SAL.Async.Operations
{
    using System;
    using System.Threading.Tasks;
    using Microsoft.Extensions.Logging;
    using Microsoft.Learning.Mlx.DAL;
    using Microsoft.Learning.Mlx.Diagnostics;
    using Microsoft.Learning.Mlx.Models;
    using Microsoft.Learning.Mlx.Models.QueueContract;
    using Newtonsoft.Json;
    using static Microsoft.Learning.Mlx.Diagnostics.LoggingConstants;

    /// <summary>
    /// Learning path Course Addition Async operation processor.
    /// </summary>
    /// <seealso cref="LearningPathCourseAssignmentAsyncProcessor" />
    public class LearningPathCourseAssignmentAsyncProcessor : AsyncOperationProcessor
    {
        /// <summary>
        /// Logger.
        /// </summary>
        private readonly ILogger<LearningPathCourseAssignmentAsyncProcessor> logger;

        /// <summary>
        /// Instance of dataAccessFactory to  access data accessors.
        /// </summary>
        private readonly IDataAccessFactory dataAccessFactory;

        /// <summary>
        /// Initializes a new instance of the <see cref="LearningPathCourseAssignmentAsyncProcessor" /> class.
        /// </summary>
        /// <param name="logger">Logger.</param>
        /// <param name="dataAccessFactory">Instance of dataAccessFactory </param>
        public LearningPathCourseAssignmentAsyncProcessor(ILogger<LearningPathCourseAssignmentAsyncProcessor> logger, IDataAccessFactory dataAccessFactory)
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
                LearningPathCourseAdditionMessage messageContent = JsonConvert.DeserializeObject<LearningPathCourseAdditionMessage>(message.Content);
                ILearningPathUser learningPathUserDAO = this.dataAccessFactory.GetLearningPathUserInstance(DbCommandTimeOut);
                learningPathUserDAO.AddCourseMappingForLearningPathUsers(messageContent.AdminUserId, messageContent.LearningPathId, messageContent.OrgId, messageContent.CourseIds);
            }
            catch (Exception ex)
            {
                logger.LogError(ex, LoggerHelper.PrepareLogMessage(ex, null, ScenarioTags.AddUpdateLearningPathCourse));
                throw;
            }

            return Task.CompletedTask;
        }
    }
}
