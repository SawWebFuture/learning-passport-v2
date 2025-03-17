// ***********************************************************************
// <copyright file="IDBCourseItem.cs" company="Microsoft Corporation">
// Copyright (c) Microsoft Corporation. All rights reserved.
// </copyright>
// <summary></summary>
// ***********************************************************************

namespace Microsoft.Learning.Mlx.DAL.Contracts.DatabaseContracts
{
    using System.Collections.Generic;
    using System.Threading.Tasks;

    /// <summary>
    /// Interface for Database Course Items
    /// </summary>
    public interface IDBCourseItem
    {
        /// <summary>
        /// Delete course item
        /// </summary>
        /// <param name="courseId">Course Id</param>
        /// <param name="courseItemId">Course Item Id</param>
        /// <param name="title">Item Title</param>
        /// <param name="userId">User Id</param>
        void Delete(int courseId, int courseItemId, string title, int userId);

        /// <summary>
        /// Update items order
        /// </summary>
        /// <param name="courseId">Course Id</param>
        /// <param name="courseItemIdsCsv">Course Items CSV</param>
        /// <param name="userId">User Id</param>
        void UpdateItemsOrder(int courseId, string courseItemIdsCsv, int userId);

        /// <summary>
        /// Gets a mapping of all lesson ids with their corresponding course item details.
        /// </summary>
        /// <returns>A dictionary object for representing and retrieving from this mapping</returns>
        Dictionary<int, (int, int)> GetCourseItemsByLessonIds();

        /// <summary>
        /// Gets a mapping of all quiz ids with their corresponding course ids
        /// </summary>
        /// <returns>A dictionary object for representing and retrieving from this mapping</returns>
        Dictionary<int, int> GetCourseIdsForKCIds();

        /// <summary>
        /// Gets course ID
        /// </summary>
        /// <param name="courseItemId">The course item id to check</param>
        /// <returns>Course ID</returns>
        int GetCourseId(int courseItemId);

        /// <summary>
        /// Gets a binary value indicating whether the specified course item id is published or not
        /// </summary>
        /// <param name="courseItemId">The course item id to check</param>
        /// <returns>Flag indicating whether the course item was published or not</returns>
        bool IsPublished(int courseItemId);

        /// <summary>
        /// Checks the valid course item and user access.
        /// </summary>
        /// <param name="itemId">The item identifier.</param>
        /// <param name="isKC">if set to <c>true</c> [is KC].</param>
        /// <param name="userId">The user identifier.</param>
        /// <returns>True, if the learner can access the course item, else false</returns>
        Task<bool> CanPerformCourseItemLearnerOperationsAsync(int itemId, bool isKC, int userId);
    }
}