// ***********************************************************************
// <copyright file="NotificationProcessorFactory.cs" company="Microsoft Corporation">
// Copyright (c) Microsoft Corporation. All rights reserved.
// </copyright>
// <summary>Implemenation of Notification Processor Factory</summary>
// ***********************************************************************

namespace Microsoft.Learning.Mlx.SAL.NotificationLayer.Implementation
{
    using System.Data.Entity;
    using Microsoft.Extensions.Logging;
    using Microsoft.Learning.Mlx.Commons;
    using Microsoft.Learning.Mlx.DAL;
    using Microsoft.Learning.Mlx.Models;
    using Microsoft.Learning.Mlx.SAL.NotificationLayer.Interfaces;

    /// <summary>
    /// Factory for retrieving notification factory instance
    /// </summary>
    public class NotificationProcessorFactory
    {
        /// <summary>
        /// Logger.
        /// </summary>
        private readonly ILogger<NotificationProcessorFactory> logger;

        /// <summary>
        /// Private instance of the injected DataAccessFactory
        /// </summary>
        private readonly IDataAccessFactory dataAccessFactory;

        /// <summary>
        /// ConfigHelper instance.
        /// </summary>
        private readonly ConfigHelper configHelper;

        /// <summary>
        /// Initializes a new instance of the <see cref="NotificationProcessorFactory"/> class.
        /// </summary>
        /// <param name="logger">Logger.</param>
        /// <param name="dataAccessFactory">Instance of IDataAccessFactory</param>
        /// <param name="configHelper">ConfigHelper instance.</param>
        public NotificationProcessorFactory(ILogger<NotificationProcessorFactory> logger, IDataAccessFactory dataAccessFactory, ConfigHelper configHelper)
        {
            this.logger = logger;
            this.dataAccessFactory = dataAccessFactory;
            this.configHelper = configHelper;
        }

        /// <summary>
        /// Get an instance of the Notification Processor
        /// </summary>
        /// <param name="entity">Entity enumerator</param>
        /// <returns>Returns an instance of the Notification Processor</returns>
        public INotificationProcessor GetNotificationProcessorInstance(NotificationDataStructures.Entity entity)
        {
            switch (entity)
            {
                case NotificationDataStructures.Entity.Analytics:
                    {
                        return new AnalyticsNotificationProcessor();
                    }

                case NotificationDataStructures.Entity.Course:
                    {
                        return new CourseNotificationProcessor(dataAccessFactory, configHelper);
                    }

                case NotificationDataStructures.Entity.Forum:
                    {
                        return new ForumNotificationProcessor(dataAccessFactory, configHelper);
                    }

                case NotificationDataStructures.Entity.Group:
                    {
                        return new GroupNotificationProcessor(logger, dataAccessFactory, configHelper);
                    }

                case NotificationDataStructures.Entity.Jobs:
                    {
                        return new JobsNotificationProcessor();
                    }

                case NotificationDataStructures.Entity.Lesson:
                    {
                        return new LessonNotificationProcessor();
                    }

                case NotificationDataStructures.Entity.Quiz:
                    {
                        return new QuizNotificationProcessor();
                    }

                default:
                    {
                        return new DefaultNotificationProcessor();
                    }
            }
        }
    }
}