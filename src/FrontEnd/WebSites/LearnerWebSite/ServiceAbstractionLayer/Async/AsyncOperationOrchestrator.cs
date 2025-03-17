//-------------------------------------------------------------------------------------
// <copyright file="AsyncOperationOrchestrator.cs" company="Microsoft Corporation">
// Copyright (c) Microsoft Corporation. All rights reserved.
// </copyright>
//-------------------------------------------------------------------------------------

namespace Microsoft.Learning.Mlx.SAL.Async
{
    using System;
    using System.Collections.Generic;
    using System.IO;
    using System.Threading.Tasks;

    using Microsoft.Learning.Mlx.Commons;
    using Microsoft.Learning.Mlx.DAL;
    using Microsoft.Learning.Mlx.DAL.Contracts;
    using Microsoft.Learning.Mlx.DAL.Queues;
    using Microsoft.Learning.Mlx.Models;

    using Newtonsoft.Json;

    using ProtoBuf;

    /// <summary>
    /// Async Operation Orchestrator.
    /// </summary>
    /// <seealso cref="AsyncOperationOrchestrator" />
    public class AsyncOperationOrchestrator
    {
        /// <summary>
        /// Public static variable for correlating jobs
        /// </summary>
        public static Guid TrackingId;

        /// <summary>
        /// List of action types, which will be always async.
        /// </summary>
        private readonly List<AsyncTaskActionType> AlwayAsyncTasks = new List<AsyncTaskActionType>()
        {
            AsyncTaskActionType.CourseCertificateGeneration,
            AsyncTaskActionType.LearningPathCertificateGeneration,
            AsyncTaskActionType.SmartGroupUserUpdation,
            AsyncTaskActionType.CourseUpdate,
            AsyncTaskActionType.UserContentProgressDeletion,
            AsyncTaskActionType.SummaryGeneration,
            AsyncTaskActionType.IndexDocFiles,
            AsyncTaskActionType.IndexMediaFile
        };

        /// <summary>
        /// Instance of QueueServiceProvider.
        /// </summary>
        private readonly QueueServiceProvider queueServiceProvider;

        /// <summary>
        /// Instance of ConfigHelper
        /// </summary>
        private readonly ConfigHelper configHelper;

        /// <summary>
        /// Private instance of the injected DataAccessFactory
        /// </summary>
        private readonly IDataAccessFactory dataAccessFactory;

        /// <summary>
        /// Initializes a new instance of the <see cref="AsyncOperationOrchestrator" /> class.
        /// </summary>
        /// <param name="queueServiceProvider">Instance of QueueServiceProvider.</param>
        /// <param name="configHelper">Instance of the Config helper.</param>
        /// <param name="dataAccessFactory">Instance of IDataAccessFactory.</param>
        public AsyncOperationOrchestrator(
            QueueServiceProvider queueServiceProvider,
            ConfigHelper configHelper,
            IDataAccessFactory dataAccessFactory)
        {
            this.queueServiceProvider = queueServiceProvider;
            this.configHelper = configHelper;
            this.dataAccessFactory = dataAccessFactory;
        }

        /// <summary>
        /// Process Async operations.
        /// </summary>
        /// <param name="asyncOperator">The asynchronous operation processor.</param>
        /// <param name="content">queue message root content </param>
        /// <param name="actionType">Type of Async action.</param>
        /// <param name="forceSync">Flag for forcefully making an operation synchronous.</param>
        public virtual async Task<string> ProcessAsync(AsyncOperationProcessor asyncOperator, object content, AsyncTaskActionType actionType, bool forceSync = false)
        {
            AsyncTaskExecutorMessage queueMessage = new AsyncTaskExecutorMessage
            {
                AsyncTaskActionType = actionType,
                Content = JsonConvert.SerializeObject(content),
                MessageId = Guid.NewGuid().ToString()
            };

            if (IsSynchronousExecution(actionType, forceSync))
            {
                await asyncOperator.ExecuteAsync(queueMessage);
                return null;
            }
            else
            {
                IQueue queueService = queueServiceProvider.GetQueueService();
                queueService.InsertIntoQueue(GetQueueName(actionType), JsonConvert.SerializeObject(queueMessage));

                // Add entry in async Job progress table in database
                IAsyncJobProgress asyncJobProgressDao = this.dataAccessFactory.GetAsyncJobProgressInstance();
                await asyncJobProgressDao.AddJobAsync(queueMessage, TrackingId);

                return queueMessage.MessageId;
            }
        }

        /// <summary>
        /// Process Async operations.
        /// </summary>
        /// <param name="content">queue message root content </param>
        /// <param name="actionType">Type of Async action.</param>
        public virtual async Task<string> ProcessAsync(object content, AsyncTaskActionType actionType)
        {
            AsyncTaskExecutorMessage queueMessage = new AsyncTaskExecutorMessage
            {
                AsyncTaskActionType = actionType,
                Content = JsonConvert.SerializeObject(content),
                MessageId = Guid.NewGuid().ToString()
            };
   
            IQueue queueService = queueServiceProvider.GetQueueService();
            queueService.InsertIntoQueue(GetQueueName(actionType), JsonConvert.SerializeObject(queueMessage));

            // Add entry in async Job progress table in database
            IAsyncJobProgress asyncJobProgressDao = this.dataAccessFactory.GetAsyncJobProgressInstance();
            await asyncJobProgressDao.AddJobAsync(queueMessage, TrackingId);

            return queueMessage.MessageId;
        }

        /// <summary>
        /// Process Async operations. This version uses proto buf format to serialize objects.
        /// </summary>
        /// <param name="asyncOperator">The asynchronous operation processor.</param>
        /// <param name="content">queue message root content </param>
        /// <param name="actionType">Type of Async action.</param>
        /// <param name="forceSync">Flag for forcefully making an operation synchronous.</param>
        public virtual async Task<string> ProcessV2Async(AsyncOperationProcessor asyncOperator, object content, AsyncTaskActionType actionType, bool forceSync = false)
        {
            var ms = new MemoryStream();
            Serializer.Serialize(ms, content);

            AsyncTaskExecutorMessage queueMessage = new AsyncTaskExecutorMessage
            {
                AsyncTaskActionType = actionType,
                Content = Convert.ToBase64String(ms.ToArray()),
                MessageId = Guid.NewGuid().ToString()
            };

            if (IsSynchronousExecution(actionType, forceSync))
            {
                await asyncOperator.ExecuteAsync(queueMessage);
                return null;
            }
            else
            {
                IQueue queueService = queueServiceProvider.GetQueueService();
                queueService.InsertIntoQueue(GetQueueName(actionType), JsonConvert.SerializeObject(queueMessage));

                // Add entry in async Job progress table in database
                IAsyncJobProgress asyncJobProgressDao = this.dataAccessFactory.GetAsyncJobProgressInstance();
                await asyncJobProgressDao.AddJobAsync(queueMessage, TrackingId);

                return queueMessage.MessageId;
            }
        }

        /// <summary>
        /// Get the queue name based on message type.
        /// </summary>
        /// <param name="actionType">Type of Async action.</param>
        private string GetQueueName(AsyncTaskActionType actionType)
        {
            switch (actionType)
            {
                case AsyncTaskActionType.CourseCertificateGeneration:
                case AsyncTaskActionType.LearningPathCertificateGeneration:
                    return Commons.Constants.CertificateGenerationQueue;
                case AsyncTaskActionType.LessonVectorizeUsingOpenAI:
                    return Commons.Constants.OpenAIQueueName;
                default:
                    return Commons.Constants.AsyncTaskExecutorQueue;
            }
        }

        /// <summary>
        /// Determine whether the message should be processed synchronously or asynchronously.
        /// </summary>
        /// <param name="actionType">Type of Async action.</param>
        /// <param name="forceSync">Flag for forcefully making an operation synchronous.</param>
        private bool IsSynchronousExecution(AsyncTaskActionType actionType, bool forceSync)
        {
            bool isSynchronous = false;

            // In case of Hub device, directly execute
            if (configHelper.IsHubDevice())
            {
                isSynchronous = true;
            }
            else if (!AlwayAsyncTasks.Contains(actionType))
            {
                // If the Async flag is disabled, directly execute
                isSynchronous = configHelper.GetAsyncDisabled() || forceSync == true;
            }

            return isSynchronous;
        }
    }
}