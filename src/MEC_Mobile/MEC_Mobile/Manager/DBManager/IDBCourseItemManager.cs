// ***********************************************************************
// <copyright file="IDBCourseItemManager.cs" 
//    company="Microsoft Corporation">
//    (c) © 2013 Microsoft Corporation. All rights reserved.
// </copyright>
// <summary></summary>
// ***********************************************************************;

namespace MEC_Mobile.Manager.DBManager
{
    using System.Collections.Generic;
    using MEC_Mobile.Model;
    using static MEC_Mobile.Helpers.EnumHelper;

    /// <summary>
    /// Defines the <see cref="IDBCourseItemManager" />
    /// </summary>
    public interface IDBCourseItemManager
    {
        /// <summary>
        /// The SetCourseItemDetails
        /// </summary>
        /// <param name="insertList">The insertList<see cref="List{CourseItem}"/></param>
        /// <param name="updateList">The updateList<see cref="List{CourseItem}"/></param>
        /// <param name="deleteList">The deleteList<see cref="List{CourseItem}"/></param>
        /// <param name="courseObj">The courseObj<see cref="Course"/></param>
        void SetCourseItemDetails(List<CourseItem> insertList, List<CourseItem> updateList, List<CourseItem> deleteList, Course courseObj);

        /// <summary>
        /// The GetCourseContent
        /// </summary>
        /// <param name="courseObj">The courseObj<see cref="Course"/></param>
        /// <returns>The CourseContent<see cref="CourseContent"/></returns>
        CourseContent GetCourseContent(Course courseObj);

        /// <summary>
        /// The GetDownloadedCourseItemLessons
        /// </summary>
        /// <returns>The <see cref="List{CourseItem}"/></returns>
        List<CourseItem> GetDownloadedCourseItemLessons();

        /// <summary>
        /// Clears the state of the synchronize.
        /// </summary>
        /// <param name="list">The list.</param>
        /// <param name="type">The type<see cref="CourseItemType"/></param>
        void ClearSyncState(List<int> list, CourseItemType type);

        /// <summary>
        /// Gets all not synced course lessons.
        /// </summary>
        /// <returns>list of not synced course lessons</returns>
        List<CourseItem> GetAllNotSyncedCourseItems();

        /// <summary>
        /// Updates course module status
        /// </summary>
        /// <param name="courseItemId"></param>
        /// <param name="completionPercentage"></param>
        /// <param name="syncState"></param>
        /// <param name="type"></param>
        /// <returns>Completion Percentage of course after update</returns>
        double UpdateCourseModuleStatus(int courseItemId, double completionPercentage, int syncState, CourseItemType type);
    }
}
