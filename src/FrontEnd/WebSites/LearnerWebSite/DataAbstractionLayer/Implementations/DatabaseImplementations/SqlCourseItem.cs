// ***********************************************************************
// <copyright file="SqlCourseItem.cs" company="Microsoft Corporation">
// Copyright (c) Microsoft Corporation. All rights reserved.
// </copyright>
// <summary></summary>
// ***********************************************************************

namespace Microsoft.Learning.Mlx.DAL.Implementations.DatabaseImplementations
{
    using System.Collections.Generic;
    using System.Data;
    using System.Data.SqlClient;
    using System.Linq;
    using System.Threading.Tasks;
    using Microsoft.Learning.Mlx.Commons;
    using Microsoft.Learning.Mlx.DAL.Contracts.DatabaseContracts;
    using Microsoft.Learning.Mlx.DataAccess.Entities;
    using Microsoft.Learning.Mlx.Diagnostics;

    /// <summary>
    /// Class SQL Course Item
    /// </summary>
    public class SqlCourseItem : SqlCommonTask, IDBCourseItem
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="SqlCourseItem"/> class.
        /// </summary>
        public SqlCourseItem(int? connectionTimeout = null)
        {
            this.Init(null, connectionTimeout);
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="SqlLesson" /> class.
        /// </summary>
        /// <param name="mlxContainer">The MLX container.</param>
        public SqlCourseItem(MlxContainer mlxContainer)
        {
            this.Init(mlxContainer);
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
            this.DbContext.Configuration.EnsureTransactionsForFunctionsAndCommands = false;
            this.DbContext.spDeleteCourseItem(courseId, courseItemId, title, userId);
        }

        /// <summary>
        /// Gets a mapping of all lesson ids with their corresponding course item details.
        /// </summary>
        /// <returns>A dictionary object for representing and retrieving from this mapping</returns>
        public Dictionary<int, (int, int)> GetCourseItemsByLessonIds()
        {
            return this.DbContext.CourseItems.Join(this.DbContext.Lesson, x => x.CourseItemId, y => y.CourseItemId, (ci, l) => new { ci.CourseId, ci.CourseItemId, l.LessonId })
                                             .ToDictionary(x => x.LessonId, y => (y.CourseItemId, y.CourseId));
        }

        /// <summary>
        /// Gets a mapping of all quiz ids with their corresponding course ids
        /// </summary>
        /// <returns>A dictionary object for representing and retrieving from this mapping</returns>
        public Dictionary<int, int> GetCourseIdsForKCIds()
        {
            return this.DbContext.CourseItems.Join(this.DbContext.KC, x => x.CourseItemId, y => y.CourseItemId, (ci, kc) => new { ci.CourseId, kc.KCId })
                                             .ToDictionary(x => x.KCId, y => y.CourseId);
        }

        /// <inheritdoc/>
        public int GetCourseId(int courseItemId)
        {
            return this.DbContext.CourseItems.FirstOrDefault(x => x.CourseItemId == courseItemId).CourseId;
        }

        /// <summary>
        /// Update items order
        /// </summary>
        /// <param name="courseId">Course Id</param>
        /// <param name="courseItemIdsCsv">Course Items CSV</param>
        /// <param name="userId">User Id</param>
        public void UpdateItemsOrder(int courseId, string courseItemIdsCsv, int userId)
        {
            this.DbContext.spUpdateItemsOrder(courseId, courseItemIdsCsv, userId);
        }

        /// <summary>
        /// Gets a binary value indicating whether the specified course item id is published or not
        /// </summary>
        /// <param name="courseItemId">The course item id to check</param>
        /// <returns>Flag indicating whether the course item was published or not</returns>
        public bool IsPublished(int courseItemId)
        {
            return this.DbContext.CourseItems.FirstOrDefault(x => x.CourseItemId == courseItemId).IsPublished;
        }

        /// <summary>
        /// Checks the valid course item and user access.
        /// </summary>
        /// <param name="itemId">The item identifier.</param>
        /// <param name="isKC">if set to <c>true</c> [is KC].</param>
        /// <param name="userId">The user identifier.</param>
        /// <returns>True, if the learner can access the course item, else false</returns>
        public async Task<bool> CanPerformCourseItemLearnerOperationsAsync(int itemId, bool isKC, int userId)
        {
            spCheckValidCourseItemAndUserAccess_Result result;
            SqlParameter enrollParam = new SqlParameter("@isKC", isKC) { SqlDbType = SqlDbType.Bit };
            result = await this.DbContext.Database.SqlQuery<spCheckValidCourseItemAndUserAccess_Result>(
                "EXEC [MSLCatalog].[spCheckValidCourseItemAndUserAccess] @itemId, @isKC, @userId",
                new SqlParameter("@itemId", itemId)
                {
                    SqlDbType = SqlDbType.Int
                },
                new SqlParameter("@isKC", isKC)
                {
                    SqlDbType = SqlDbType.Bit
                },
                new SqlParameter("@userId", userId)
                {
                    SqlDbType = SqlDbType.Int
                })
                .FirstOrDefaultAsync();          

            int errorCode = result.ErrorCode ?? ErrorResourceCode.ErrorUserCoursePermissionDenied;
            return errorCode == 0;
        }
    }
}
