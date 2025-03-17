//-------------------------------------------------------------------------------------
// <copyright file="CourseDeletionAsyncProcessor.cs" company="Microsoft Corporation">
// Copyright (c) Microsoft Corporation. All rights reserved.
// </copyright>
//-------------------------------------------------------------------------------------

namespace Microsoft.Learning.Mlx.SAL.Async.Operations
{
    using System;
    using System.Collections.Generic;
    using System.Diagnostics.CodeAnalysis;
    using System.Linq;
    using System.Threading.Tasks;
    using Microsoft.Extensions.Logging;
    using Microsoft.Learning.Mlx.DAL;
    using Microsoft.Learning.Mlx.DAL.Contracts;
    using Microsoft.Learning.Mlx.Diagnostics;
    using Microsoft.Learning.Mlx.Models;
    using Microsoft.Learning.Mlx.Models.QueueContract;
    using Microsoft.Learning.Mlx.SeAL;
    using Newtonsoft.Json;
    using static Microsoft.Learning.Mlx.Diagnostics.LoggingConstants;

    /// <summary>
    /// Course deletion Async operation processor.
    /// </summary>
    /// <seealso cref="CourseDeletionAsyncProcessor" />
    public class CourseDeletionAsyncProcessor : AsyncOperationProcessor
    {
        /// <summary>
        /// Logger.
        /// </summary>
        private readonly ILogger<CourseDeletionAsyncProcessor> logger;

        /// <summary>
        /// Instance of dataAccessFactory to  access data accessors.
        /// </summary>
        private readonly IDataAccessFactory dataAccessFactory;

        /// <summary>
        /// Initializes a new instance of the <see cref="CourseDeletionAsyncProcessor" /> class.
        /// </summary>
        /// <param name="logger">Logger.</param>
        /// <param name="dataAccessFactory">Instance of dataAccessFactory </param>
        [ExcludeFromCodeCoverage]
        public CourseDeletionAsyncProcessor(ILogger<CourseDeletionAsyncProcessor> logger, IDataAccessFactory dataAccessFactory)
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
                DeleteCourseMessage messageContent = JsonConvert.DeserializeObject<DeleteCourseMessage>(message.Content);
                ICourse courseDAO = dataAccessFactory.GetCourseInstance(DbCommandTimeOut);
                ILesson lessonDAO = dataAccessFactory.GetLessonInstance();
                List<CourseCategoryInfo> courseCategoryInfoList = courseDAO.GetChildCourses(messageContent.CourseId);

                courseCategoryInfoList.ForEach(childCourse =>
                {
                    courseDAO.Delete(childCourse.Id, messageContent.AdminUserId);
                    List<int> lessonsInCourse = lessonDAO.GetPublishedLessonsInCourse(childCourse.Id);
                    SearchServiceFactory.GetContentKnowledgeBase().DeleteDocumentsFromCKBIndex(lessonsInCourse.Select(x => x.ToString()));
                });

                courseDAO.Delete(messageContent.CourseId, messageContent.AdminUserId);
                List<int> lessonsInCourse = lessonDAO.GetPublishedLessonsInCourse(messageContent.CourseId);

                // Remove documents or lessons of this course from the search index
                SearchServiceFactory.GetContentKnowledgeBase().DeleteDocumentsFromCKBIndex(lessonsInCourse.Select(x => x.ToString()));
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
