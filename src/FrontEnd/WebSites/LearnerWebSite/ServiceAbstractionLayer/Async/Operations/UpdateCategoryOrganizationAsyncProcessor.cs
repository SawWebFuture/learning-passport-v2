// <copyright file="UpdateCategoryOrganizationAsyncProcessor.cs" company="Microsoft Corporation">
// Copyright (c) Microsoft Corporation. All rights reserved.
// </copyright>

namespace Microsoft.Learning.Mlx.SAL.Async.Operations
{
    using System;
    using System.Collections.Generic;
    using System.Linq;
    using System.Threading.Tasks;
    using Microsoft.Extensions.Logging;
    using Microsoft.Learning.Mlx.DAL;
    using Microsoft.Learning.Mlx.Diagnostics;
    using Microsoft.Learning.Mlx.Models;
    using Microsoft.Learning.Mlx.Models.QueueContract;
    using Newtonsoft.Json;
    using static Microsoft.Learning.Mlx.Diagnostics.LoggingConstants;

    /// <summary>
    /// User Deletion Async operation processor.
    /// </summary>
    /// <seealso cref="UserDeletionAsyncProcessor" />
    public class UpdateCategoryOrganizationAsyncProcessor : AsyncOperationProcessor
    {
        /// <summary>
        /// Batch size for remove course enrollments for each course in the category
        /// </summary>
        private const int CourseEnrollmentRemovalBatchSize = 50000;

        /// <summary>
        /// Logger.
        /// </summary>
        private readonly ILogger<UpdateCategoryOrganizationAsyncProcessor> logger;

        /// <summary>
        /// Instance of dataAccessFactory to  access data accessors.
        /// </summary>
        private readonly IDataAccessFactory dataAccessFactory;

        /// <summary>
        /// Initializes a new instance of the <see cref="UserDeletionAsyncProcessor" /> class.
        /// </summary>
        /// <param name="logger">Logger.</param>
        /// <param name="dataAccessFactory">Instance of dataAccessFactory </param>
        public UpdateCategoryOrganizationAsyncProcessor(ILogger<UpdateCategoryOrganizationAsyncProcessor> logger, IDataAccessFactory dataAccessFactory)
        {
            this.logger = logger;
            this.dataAccessFactory = dataAccessFactory;
        }

        /// <summary>
        /// execute the task defined as per message.
        /// </summary>
        /// <param name="message">Queue message object</param>
        public override async Task ExecuteAsync(AsyncTaskExecutorMessage message)
        {
            try
            {
                var msg = JsonConvert.DeserializeObject<UpdateCategoryOrganization>(message.Content);

                List<CourseInfo> courses = await this.dataAccessFactory.GetCategoryInstance().GetCategoryCoursesAsync(msg.CategoryId);
                if (courses == null || !courses.Any())
                {
                    logger.LogInformation(string.Format("No course found in category id:{0} to be moved to another org.", msg.CategoryId));
                    return;
                }

                List<int> courseIds = courses.Select(c => c.CourseIdKey).ToList();

                // 2. Remove course enrollments of all the courses within the
                // specified category in the current organization                
                await dataAccessFactory.GetCourseUserInstance().RemoveCourseEnrollmentsAsync(courseIds, CourseEnrollmentRemovalBatchSize);

                // 3.Remove category and its courses from learning paths in current org.
                // Remove all entries in 'LearningPathCourseMap' table of the courses present in current category.
                // [todo]: check if LP progress needs to be recalculated.
                await dataAccessFactory.GetLearningPathCourseInstance(dataAccessFactory).DeleteAsync(courseIds);

                // 4.Remove category and courses assigned to groups.
                // Remove all entries in 'CourseGroup' table of the courses present in current category.
                await dataAccessFactory.GetGroupInstance().DeleteAsync(courseIds);

                // 5. Remove old Org's Admins as Category Admins and Course Admins.
                //      Add new Org's Admins as Category Admins and Course Admins
                await dataAccessFactory.GetCategoryInstance().UpdateOrgAdminsForCategoryAsync(msg.CategoryId, msg.ToOrgId, msg.FromOrgId, msg.ByUserId);
            }
            catch (Exception ex)
            {
                logger.LogError(ex, LoggerHelper.PrepareLogMessage(ex, null, ScenarioTags.UpdateCategory));
                throw;
            }
        }
    }
}
