//-------------------------------------------------------------------------------------
// <copyright file="LearningPathCompletionUpdateAsyncProcessor.cs" company="Microsoft Corporation">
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
    using Microsoft.Learning.Mlx.SAL.Interfaces;
    using Newtonsoft.Json;
    using static Microsoft.Learning.Mlx.Diagnostics.LoggingConstants;

    /// <summary>
    /// Learning path completion status updation processor.
    /// </summary>
    /// <seealso cref="LearningPathCompletionUpdateAsyncProcessor" />
    public class LearningPathCompletionUpdateAsyncProcessor : AsyncOperationProcessor
    {
        /// <summary>
        /// Logger.
        /// </summary>
        private readonly ILogger<LearningPathCompletionUpdateAsyncProcessor> logger;

        /// <summary>
        /// Instance of dataAccessFactory to  access data accessors.
        /// </summary>
        private readonly IDataAccessFactory dataAccessFactory;

        /// <summary>
        /// Instance of ILearningPathLearnerServiceInternal to access learning path learner service.
        /// </summary>
        private readonly ILearningPathLearnerServiceInternal learningPathLearnerService;

        /// <summary>
        /// Initializes a new instance of the <see cref="LearningPathCompletionUpdateAsyncProcessor" /> class.
        /// </summary>
        /// <param name="logger">Logger.</param>
        /// <param name="dataAccessFactory">Instance of dataAccessFactory </param>
        /// <param name="learningPathLearnerService">Instance of ILearningPathLearnerServiceInternal </param>
        public LearningPathCompletionUpdateAsyncProcessor(ILogger<LearningPathCompletionUpdateAsyncProcessor> logger, IDataAccessFactory dataAccessFactory, ILearningPathLearnerServiceInternal learningPathLearnerService)
        {
            this.logger = logger;
            this.dataAccessFactory = dataAccessFactory;
            this.learningPathLearnerService = learningPathLearnerService;
        }

        /// <summary>
        /// execute the task defined as per message.
        /// </summary>
        /// <param name="message">Queue message object</param>
        public override async Task ExecuteAsync(AsyncTaskExecutorMessage message)
        {
            try
            {
                UpdateLearningPathCompletionMessage messageContent = JsonConvert.DeserializeObject<UpdateLearningPathCompletionMessage>(message.Content);
                ICourse courseDAO = dataAccessFactory.GetCourseInstance(DbCommandTimeOut);
                courseDAO.UpdateLearningPathCompletionStatus(messageContent.UserId, messageContent.ParentCourseId);
                await learningPathLearnerService.EnsureCompletionAndUpdateAllCertificatesApplicableAsync(messageContent.UserId, messageContent.EmailAddress, messageContent.ParentCourseId, messageContent.CurrentLanguageCode, DbCommandTimeOut);
            }
            catch (Exception ex)
            {
                logger.LogError(ex, LoggerHelper.PrepareLogMessage(ex, null, ScenarioTags.LearningPathCompletionUpdate));
                throw;
            }
        }
    }
}
