// ***********************************************************************
// <copyright file="CertificateGeneratorQueueConsumer.cs" company="Microsoft Corporation">
// Copyright (c) Microsoft Corporation. All rights reserved.
// </copyright>
// <summary></summary>
// ***********************************************************************

namespace CertificateGeneratorJob
{
    using System;
    using System.Collections.Generic;
    using System.Threading.Tasks;
    using Microsoft.Azure.WebJobs;
    using Microsoft.Extensions.Logging;
    using Microsoft.Learning.Mlx.Commons;
    using Microsoft.Learning.Mlx.DAL;
    using Microsoft.Learning.Mlx.DAL.Contracts;
    using Microsoft.Learning.Mlx.Diagnostics;
    using Microsoft.Learning.Mlx.Models;
    using Microsoft.Learning.Mlx.SAL.Async.Operations;
    using static Microsoft.Learning.Mlx.Diagnostics.LoggingConstants;

    /// <summary>
    /// Class CertificateGeneratorQueueConsumer
    /// </summary>
    public class CertificateGeneratorQueueConsumer
    {
        /// <summary>
        /// Operation not supported text for exception.
        /// </summary>
        private const string OperationNotSupportedText = "Operation not supported.";

        /// <summary>
        /// Logger.
        /// </summary>
        private readonly ILogger<CertificateGeneratorQueueConsumer> logger;

        /// <summary>
        /// Instance of CourseCertificateGenerationAsyncProcessor class.
        /// </summary>
        private readonly CourseCertificateGenerationAsyncProcessor courseCertificateGenerationAsyncProcessor;

        /// <summary>
        /// Instance of LearningPathCertificateGenerationAsyncProcessor class.
        /// </summary>
        private readonly LearningPathCertificateGenerationAsyncProcessor learningPathCertificateGenerationAsyncProcessor;

        /// <summary>
        /// Private instance of the injected DataAccessFactory
        /// </summary>
        private readonly IDataAccessFactory dataAccessFactory;

        /// <summary>
        /// Initializes a new instance of the <see cref="CertificateGeneratorQueueConsumer"/> class.
        /// </summary>
        /// <param name="logger">Logger.</param>
        /// <param name="courseCertificateGenerationAsyncProcessor">Instance of CourseCertificateGenerationAsyncProcessor class.</param>
        /// <param name="learningPathCertificateGenerationAsyncProcessor">Instance of LearningPathCertificateGenerationAsyncProcessor class.</param>
        /// <param name="dataAccessFactory">Instance of IDataAccessFactory.</param>
        public CertificateGeneratorQueueConsumer(
            ILogger<CertificateGeneratorQueueConsumer> logger, 
            CourseCertificateGenerationAsyncProcessor courseCertificateGenerationAsyncProcessor,
            LearningPathCertificateGenerationAsyncProcessor learningPathCertificateGenerationAsyncProcessor,
            IDataAccessFactory dataAccessFactory)
        {
            this.logger = logger;
            this.courseCertificateGenerationAsyncProcessor = courseCertificateGenerationAsyncProcessor;
            this.learningPathCertificateGenerationAsyncProcessor = learningPathCertificateGenerationAsyncProcessor;
            this.dataAccessFactory = dataAccessFactory;
        }

        /// <summary>
        /// Process messages in certificate generation task executor queue.
        /// </summary>
        /// <param name="asyncTaskExecutorMessage">The async task executor queue data.</param>
        public async Task ProcessQueueMessageAsync([QueueTrigger(Constants.CertificateGenerationQueue)] AsyncTaskExecutorMessage asyncTaskExecutorMessage)
        {
            try
            {
                if (asyncTaskExecutorMessage != null)
                {
                    logger.LogInformation("Received message from certificate queue of Action type: " + asyncTaskExecutorMessage.AsyncTaskActionType);
                    switch (asyncTaskExecutorMessage.AsyncTaskActionType)
                    {
                        case AsyncTaskActionType.CourseCertificateGeneration:
                            await courseCertificateGenerationAsyncProcessor.ExecuteAsync(asyncTaskExecutorMessage);
                            break;

                        case AsyncTaskActionType.LearningPathCertificateGeneration:
                            await learningPathCertificateGenerationAsyncProcessor.ExecuteAsync(asyncTaskExecutorMessage);
                            break;

                        default:
                            throw new Exception(OperationNotSupportedText);
                    }
                }

                // Save success status in database
                IAsyncJobProgress asyncJobProgressDao = this.dataAccessFactory.GetAsyncJobProgressInstance();
                await asyncJobProgressDao.UpdateJobStatusAsync(asyncTaskExecutorMessage.MessageId, 100.0d, AsyncJobStatus.Succeeded);
            }
            catch (Exception ex)
            {
                Dictionary<string, string> exceptionMetaData = new Dictionary<string, string>()
                {
                    { "Action Type",  asyncTaskExecutorMessage.AsyncTaskActionType.ToString() }
                };

                logger.LogError(ex, LoggerHelper.PrepareLogMessage(ex, exceptionMetaData, ScenarioTags.AsyncTaskExecutorJob));

                if (asyncTaskExecutorMessage != null)
                {
                    // Save failure status in database
                    IAsyncJobProgress asyncJobProgressDao = this.dataAccessFactory.GetAsyncJobProgressInstance();
                    await asyncJobProgressDao.UpdateJobStatusAsync(asyncTaskExecutorMessage.MessageId, 0.0d, AsyncJobStatus.Failed);
                }

                // throwing exception to trigger retry
                throw;
            }
        }
    }
}
