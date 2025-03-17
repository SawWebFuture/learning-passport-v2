//-------------------------------------------------------------------------------------
// <copyright file="RestrictedCourseGroupCopyAsyncProcessor.cs" company="Microsoft Corporation">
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
    /// Copy courses for restricting courses in group Async operation processor.
    /// </summary>
    /// <seealso cref="RestrictedCourseGroupCopyAsyncProcessor" />
    public class RestrictedCourseGroupCopyAsyncProcessor : AsyncOperationProcessor
    {
        /// <summary>
        /// Logger.
        /// </summary>
        private readonly ILogger<RestrictedCourseGroupCopyAsyncProcessor> logger;

        /// <summary>
        /// Instance of dataAccessFactory to  access data accessors.
        /// </summary>
        private readonly IDataAccessFactory dataAccessFactory;

        /// <summary>
        /// Initializes a new instance of the <see cref="RestrictedCourseGroupCopyAsyncProcessor" /> class.
        /// </summary>
        /// <param name="logger">Logger.</param>
        /// <param name="dataAccessFactory">Instance of dataAccessFactory </param>
        public RestrictedCourseGroupCopyAsyncProcessor(ILogger<RestrictedCourseGroupCopyAsyncProcessor> logger, IDataAccessFactory dataAccessFactory)
        {
            this.logger = logger;
            this.dataAccessFactory = dataAccessFactory;
        }

        /// <inheritdoc/>
        public override Task ExecuteAsync(AsyncTaskExecutorMessage message)
        {
            try
            {
                RestrictCourseInGroupMessage messageContent = JsonConvert.DeserializeObject<RestrictCourseInGroupMessage>(message.Content);
                IGroup group = dataAccessFactory.GetGroupInstance(DbCommandTimeOut);
                group.CopyCourseFromCourseGroupToRestrictedCourseGroup(messageContent.AdminUserId);
            }
            catch (Exception ex)
            {
                logger.LogError(ex, LoggerHelper.PrepareLogMessage(ex, null, ScenarioTags.RestrictedCourseGroupCopy));
                throw;
            }

            return Task.CompletedTask;
        }
    }
}