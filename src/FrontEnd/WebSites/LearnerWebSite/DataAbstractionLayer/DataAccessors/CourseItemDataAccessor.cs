// ***********************************************************************
// <copyright file="CourseItemDataAccessor.cs" company="Microsoft Corporation">
// Copyright (c) Microsoft Corporation. All rights reserved.
// </copyright>
// <summary></summary>
// ***********************************************************************

namespace Microsoft.Learning.Mlx.DAL.DataAccessors
{
    using System.Collections.Generic;
    using System.Threading.Tasks;
    using Microsoft.Extensions.Logging;
    using Microsoft.Learning.Mlx.DAL.Cache;
    using Microsoft.Learning.Mlx.DAL.Contracts;
    using Microsoft.Learning.Mlx.DAL.Contracts.CacheContracts;
    using Microsoft.Learning.Mlx.DAL.Contracts.DatabaseContracts;
    using Microsoft.Learning.Mlx.DAL.Implementations.CacheImplementations;
    using Microsoft.Learning.Mlx.DAL.Implementations.DatabaseImplementations;

    /// <summary>
    /// Class SQL Course Item
    /// </summary>
    public class CourseItemDataAccessor : ICourseItem
    {
        /// <summary>
        /// Instance of DB CourseItem service
        /// </summary>
        private readonly IDBCourseItem databaseCourseItem;

        /// <summary>
        /// Instance of Cache Course service
        /// </summary>
        private readonly ICCourse cacheCourse;

        /// <summary>
        /// Initializes a new instance of the <see cref="CourseItemDataAccessor"/> class.
        /// </summary>
        /// <param name="logger">Logger.</param>
        /// <param name="connectionTimeout"> Connection timeout value for the DB connection.</param>
        /// <param name="type">Database type</param>
        public CourseItemDataAccessor(ILogger logger, int? connectionTimeout = null, DatabaseType type = DatabaseType.MSSQL)
        {
            if (type == DatabaseType.MSSQL)
            {
                this.databaseCourseItem = new SqlCourseItem(connectionTimeout);
            }

            this.cacheCourse = new CacheCourse(logger, CacheFactory.GetCacheInstance());
        }

        /// <summary>
        /// Delete course item
        /// </summary>
        /// <param name="courseId">Course Id</param>
        /// <param name="courseItemId">Course Item Id</param>
        /// <param name="title">Item Title</param>
        /// <param name="userId">User Id</param>
        public void Delete(int courseId, int courseItemId, string title, int userId)
        {
            this.databaseCourseItem.Delete(courseId, courseItemId, title, userId);

            // clearing cache after deletion as there is a chance that if the cache gets repopulated during deletion it will have stale data.
            this.cacheCourse.RemoveCourseMetaData(courseId);
        }

        /// <summary>
        /// Gets a mapping of all lesson ids with their corresponding course item details.
        /// </summary>
        /// <returns>A dictionary object for representing and retrieving from this mapping</returns>
        public Dictionary<int, (int, int)> GetCourseItemsByLessonIds()
        {
            return this.databaseCourseItem.GetCourseItemsByLessonIds();
        }

        /// <summary>
        /// Gets a mapping of all quiz ids with their corresponding course ids
        /// </summary>
        /// <returns>A dictionary object for representing and retrieving from this mapping</returns>
        public Dictionary<int, int> GetCourseIdsForKCIds()
        {
            return this.databaseCourseItem.GetCourseIdsForKCIds();
        }

        /// <inheritdoc/>
        public int GetCourseIdByCourseItemId(int courseItemId)
        {
            return this.databaseCourseItem.GetCourseId(courseItemId);
        }

        /// <summary>
        /// Update items order
        /// </summary>
        /// <param name="courseId">Course Id</param>
        /// <param name="courseItemIdsCsv">Course Items CSV</param>
        /// <param name="userId">User Id</param>
        public void UpdateItemsOrder(int courseId, string courseItemIdsCsv, int userId)
        {
            this.cacheCourse.RemoveCourseMetaData(courseId);
            this.databaseCourseItem.UpdateItemsOrder(courseId, courseItemIdsCsv, userId);
        }

        /// <summary>
        /// Gets a binary value indicating whether the specified course item id is published or not
        /// </summary>
        /// <param name="courseItemId">The course item id to check</param>
        /// <returns>Flag indicating whether the course item was published or not</returns>
        public bool IsPublished(int courseItemId)
        {
            return this.databaseCourseItem.IsPublished(courseItemId);
        }

        /// <summary>
        /// Checks the valid course item and user access.
        /// </summary>
        /// <param name="itemId">The item identifier.</param>
        /// <param name="isKC">if set to <c>true</c> [is KC].</param>
        /// <param name="userId">The user identifier.</param>
        /// <returns>True, if the learner can access the course item, else false</returns>
        public Task<bool> CanPerformCourseItemLearnerOperationsAsync(int itemId, bool isKC, int userId)
        {
            return this.databaseCourseItem.CanPerformCourseItemLearnerOperationsAsync(itemId, isKC, userId);
        }
    }
}