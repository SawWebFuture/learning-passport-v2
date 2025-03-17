//-------------------------------------------------------------------------------------
// <copyright file="CourseCompletionUpdateAsyncProcessor.cs" company="Microsoft Corporation">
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
    /// Course completion status updation processor.
    /// </summary>
    /// <seealso cref="CourseCompletionUpdateAsyncProcessor" />
    public class CourseCompletionUpdateAsyncProcessor : AsyncOperationProcessor
    {
        /// <summary>
        /// Logger.
        /// </summary>
        private readonly ILogger<CourseCompletionUpdateAsyncProcessor> logger;

        /// <summary>
        /// Instance of dataAccessFactory to  access data accessors.
        /// </summary>
        private readonly IDataAccessFactory dataAccessFactory;

        /// <summary>
        /// Initializes a new instance of the <see cref="CourseCompletionUpdateAsyncProcessor" /> class.
        /// </summary>
        /// <param name="logger">Logger.</param>
        /// <param name="dataAccessFactory">Instance of dataAccessFactory </param>
        public CourseCompletionUpdateAsyncProcessor(ILogger<CourseCompletionUpdateAsyncProcessor> logger, IDataAccessFactory dataAccessFactory)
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
                UpdateCourseCompletionMessage messageContent = JsonConvert.DeserializeObject<UpdateCourseCompletionMessage>(message.Content);
                ILearnerCourseActivity learnerCourseActivityDAO = dataAccessFactory.GetLearnerCourseActivityInstance(DbCommandTimeOut);
                learnerCourseActivityDAO.UpdateCourseCompletionStatus(messageContent.CourseId, 0);
            }
            catch (Exception ex)
            {
                logger.LogError(ex, LoggerHelper.PrepareLogMessage(ex, null, ScenarioTags.CourseCompletionUpdateOnPublish));
                throw;
            }

            return Task.CompletedTask;
        }
    }
}
