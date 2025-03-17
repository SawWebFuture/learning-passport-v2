// ***********************************************************************
// <copyright file="DBCourseItemManager.cs" 
//    company="Microsoft Corporation">
//    (c) © 2013 Microsoft Corporation. All rights reserved.
// </copyright>
// <summary></summary>
// ***********************************************************************;

namespace MEC_Mobile.Manager.DBManager
{
    using System;
    using System.Collections.Generic;
    using MEC_Mobile.Model;
    using static MEC_Mobile.Helpers.EnumHelper;

    /// <summary>
    /// Defines the <see cref="DBCourseItemManager" />
    /// </summary>
    public class DBCourseItemManager : IDBCourseItemManager
    {
        /// <summary>
        /// Gets or sets the dbAccessLayer
        /// </summary>
        public DBAccessLayer dbAccessLayer { get; set; }

        /// <summary>
        /// Lazy instance
        /// </summary>
        private static readonly Lazy<DBCourseItemManager> DBCourseItem =
            new Lazy<DBCourseItemManager>(() => new DBCourseItemManager());

        /// <summary>
        /// Prevents a default instance of the <see cref="DBCourseItemManager"/> class from being created.
        /// </summary>
        private DBCourseItemManager()
        {
            this.dbAccessLayer = DBAccessLayer.Instance;
        }

        /// <summary>
        /// Gets the Instance
        /// </summary>
        public static DBCourseItemManager Instance => DBCourseItem.Value;

        /// <summary>
        /// The SetCourseItemDetails
        /// </summary>
        /// <param name="insertList">The insertList<see cref="List{CourseItem}"/></param>
        /// <param name="updateList">The updateList<see cref="List{CourseItem}"/></param>
        /// <param name="deleteList">The deleteList<see cref="List{CourseItem}"/></param>
        /// <param name="courseObj">The courseObj<see cref="Course"/></param>
        public void SetCourseItemDetails(List<CourseItem> insertList, List<CourseItem> updateList, List<CourseItem> deleteList, Course courseObj)
        {

            this.dbAccessLayer.InsertAllCourseItems(insertList, updateList, deleteList, courseObj);
        }

        /// <summary>
        /// The GetCourseContent
        /// </summary>
        /// <param name="courseObj">The courseObj<see cref="Course"/></param>
        /// <returns>The <see cref="List{CourseItem}"/></returns>
        public CourseContent GetCourseContent(Course courseObj)
        {
            return this.dbAccessLayer.GetCourseContent(courseObj);
        }

        /// <summary>
        /// The GetDownloadedCourseItemLessons
        /// </summary>
        /// <returns>The <see cref="List{CourseItem}"/></returns>
        public List<CourseItem> GetDownloadedCourseItemLessons()
        {
            return this.dbAccessLayer.GetDownloadedCourseItemLessons();
        }

        /// <summary>
        /// Clears the state of the synchronize.
        /// </summary>
        /// <param name="list">The list.</param>
        /// <param name="type">The type<see cref="CourseItemType"/></param>
        public void ClearSyncState(List<int> list, CourseItemType type)
        {
            this.dbAccessLayer.ClearSyncState(list, type);
        }

        /// <summary>
        /// Gets all not synced course lessons.
        /// </summary>
        /// <returns>List of not synced course lessons</returns>
        public List<CourseItem> GetAllNotSyncedCourseItems()
        {
            return this.dbAccessLayer.GetAllNotSyncedCourseItems();
        }

        /// <summary>
        /// Updates course module status
        /// </summary>
        /// <param name="courseItemId"></param>
        /// <param name="completionPercentage"></param>
        /// <param name="syncState"></param>
        /// <param name="type"></param>
        /// <returns>Completion Percentage of course after update</returns>
        public double UpdateCourseModuleStatus(int courseItemId, double completionPercentage, int syncState, CourseItemType type)
        {
            return this.dbAccessLayer.UpdateCourseModuleStatus(courseItemId, completionPercentage, syncState, type);
        }
    }
}
