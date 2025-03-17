//-------------------------------------------------------------------------------------
// <copyright file="LearningPathCourseUserAdditionAsyncProcessor.cs" company="Microsoft Corporation">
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
    using Microsoft.Learning.Mlx.SAL.Helpers;
    using Microsoft.Learning.Mlx.SAL.Interfaces;
    using Newtonsoft.Json;
    using static Microsoft.Learning.Mlx.Diagnostics.LoggingConstants;

    /// <summary>
    /// Learning path user's course addition processor.
    /// </summary>
    /// <seealso cref="LearningPathCourseUserAdditionAsyncProcessor" />
    public class LearningPathCourseUserAdditionAsyncProcessor : AsyncOperationProcessor
    {
        /// <summary>
        /// Logger.
        /// </summary>
        private readonly ILogger<LearningPathCourseUserAdditionAsyncProcessor> logger;

        /// <summary>
        /// Instance of dataAccessFactory to  access data accessors.
        /// </summary>
        private readonly IDataAccessFactory dataAccessFactory;

        /// <summary>
        /// Instance of EditCourseHelper
        /// </summary>
        private readonly EditCourseHelper editCourseHelper;

        /// <summary>
        /// Initializes a new instance of the <see cref="LearningPathCourseUserAdditionAsyncProcessor" /> class.
        /// </summary>
        /// <param name="logger">Logger.</param>
        /// <param name="dataAccessFactory">Instance of dataAccessFactory </param>
        /// <param name="editCourseHelper">Instance of EditCourseHelper </param>
        public LearningPathCourseUserAdditionAsyncProcessor(ILogger<LearningPathCourseUserAdditionAsyncProcessor> logger, IDataAccessFactory dataAccessFactory, EditCourseHelper editCourseHelper)
        {
            this.logger = logger;
            this.dataAccessFactory = dataAccessFactory;
            this.editCourseHelper = editCourseHelper;
        }

        /// <summary>
        /// execute the task defined as per message.
        /// </summary>
        /// <param name="message">Queue message object</param>
        public override async Task ExecuteAsync(AsyncTaskExecutorMessage message)
        {
            try
            {
                LearningPathCourseUserAdditionMessage messageContent = JsonConvert.DeserializeObject<LearningPathCourseUserAdditionMessage>(message.Content);

                ILearningPathUser learningpathUserDAO = dataAccessFactory.GetLearningPathUserInstance(DbCommandTimeOut);
                learningpathUserDAO.AddLearningPathUsers(messageContent.LearningPathId, messageContent.Contacts);
                
                foreach (int courseId in messageContent.CourseIds)
                {
                    this.editCourseHelper.AddUsersToCourse(courseId, JsonConvert.SerializeObject(messageContent.Contacts), messageContent.AdminUser.Id, DbCommandTimeOut);
                }
            }
            catch (Exception ex)
            {
                logger.LogError(ex, LoggerHelper.PrepareLogMessage(ex, null, ScenarioTags.LearningPathCourseUserAddition));
                throw;
            }
        }
    }
}
