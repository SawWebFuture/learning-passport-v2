//-------------------------------------------------------------------------------------
// <copyright file="CourseNotificationGenerationAsyncProcessor.cs" company="Microsoft Corporation">
// Copyright (c) Microsoft Corporation. All rights reserved.
// </copyright>
//-------------------------------------------------------------------------------------

namespace Microsoft.Learning.Mlx.SAL.Async.Operations
{
    using System;
    using System.Threading.Tasks;
    using Microsoft.Extensions.Logging;
    using Microsoft.Learning.Mlx.Diagnostics;
    using Microsoft.Learning.Mlx.Models;
    using Microsoft.Learning.Mlx.Models.QueueContract;
    using Microsoft.Learning.Mlx.SAL.Helpers;
    using Newtonsoft.Json;
    using static Microsoft.Learning.Mlx.Diagnostics.LoggingConstants;

    /// <summary>
    /// Course notification generation Async operation processor.
    /// </summary>
    /// <seealso cref="CourseNotificationGenerationAsyncProcessor" />
    public class CourseNotificationGenerationAsyncProcessor : AsyncOperationProcessor
    {
        /// <summary>
        /// Logger.
        /// </summary>
        private readonly ILogger<CourseNotificationGenerationAsyncProcessor> logger;

        /// <summary>
        /// Notification helper instance used to publish notifications.
        /// </summary>
        private readonly NotificationHelper notificationHelper;

        /// <summary>
        /// Initializes a new instance of the <see cref="CourseNotificationGenerationAsyncProcessor" /> class.
        /// </summary>
        /// <param name="logger">Logger.</param>
        /// <param name="notificationHelper">Instance of NotificationHelper </param>
        public CourseNotificationGenerationAsyncProcessor(ILogger<CourseNotificationGenerationAsyncProcessor> logger, NotificationHelper notificationHelper)
        {
            this.logger = logger;
            this.notificationHelper = notificationHelper;
        }

        /// <summary>
        /// execute the task defined as per message.
        /// </summary>
        /// <param name="message">Queue message object</param>
        public override Task ExecuteAsync(AsyncTaskExecutorMessage message)
        {
            try
            {
                CourseNotificationGenerationMessage messageContent = JsonConvert.DeserializeObject<CourseNotificationGenerationMessage>(message.Content);

                //// TODO Mayukh: pass timeout in the next PR
                notificationHelper.GenerateCourseNotification(messageContent.Courses, messageContent.CallerId, messageContent.UserIds, messageContent.Message, messageContent.CourseRegistrationFlow);
            }
            catch (Exception ex)
            {
                logger.LogError(ex, LoggerHelper.PrepareLogMessage(ex, null, ScenarioTags.CourseNotificationGeneration));
                throw;
            }

            return Task.CompletedTask;
        }
    }
}
