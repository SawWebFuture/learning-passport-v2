// ***********************************************************************
// <copyright file="DBCategoryManager.cs" 
//    company="Microsoft Corporation">
//    (c) © 2013 Microsoft Corporation. All rights reserved.
// </copyright>
// <summary></summary>
// ***********************************************************************;

namespace MEC_Mobile.Manager.DBManager
{
    using System;
    using System.Collections.Generic;
    using System.Diagnostics;
    using MEC_Mobile.Model;

    /// <summary>
    /// Defines the <see cref="DBCategoryManager" />
    /// </summary>
    internal class DBCategoryManager : IDBCategoryManager
    {
        /// <summary>
        /// The log tag
        /// </summary>
        internal const string LOG_TAG = "DBCategoryManager ";

        /// <summary>
        /// Lazy instance
        /// </summary>
        private static readonly Lazy<DBCategoryManager> DBCategory =
            new Lazy<DBCategoryManager>(() => new DBCategoryManager());

        /// <summary>
        /// Gets or sets the database access layer.
        /// </summary>
        public DBAccessLayer dbAccessLayer { get; set; }

        /// <summary>
        /// Prevents a default instance of the <see cref="DBCategoryManager"/> class from being created.
        /// </summary>
        private DBCategoryManager()
        {
            this.dbAccessLayer = DBAccessLayer.Instance;
        }

        /// <summary>
        /// Gets the Instance
        /// </summary>
        public static DBCategoryManager Instance => DBCategory.Value;

        /// <summary>
        /// Sets the category details.
        /// </summary>
        /// <param name="category">The organization.</param>
        public void SetCategoryDetails(Category category)
        {
            try
            {
                this.dbAccessLayer.insert(DatabaseConstants.TABLE_CATEGORY, category);
            }
            catch (ErrorManager.DBManagerError ex)
            {
                Debug.WriteLine(LOG_TAG + "Error SetOrganizationDetails " + ex.Message);
                throw;
            }
        }

        /// <summary>
        /// Gets all categories.
        /// </summary>
        public void GetAllCategories()
        {
            throw new NotImplementedException();
        }

        /// <summary>
        /// Gets the category details.
        /// </summary>
        /// <param name="Id">The identifier.</param>
        public void GetCategoryDetails(int Id)
        {
            throw new NotImplementedException();
        }

        /// <summary>
        /// Sets all category details.
        /// </summary>
        /// <param name="categoryList">The category list.</param>
        public void SetAllCategoryDetails(List<Model.Category> categoryList)
        {
            try
            {
                this.dbAccessLayer.InsertAllCategories(DatabaseConstants.TABLE_CATEGORY, categoryList);
            }
            catch (ErrorManager.DBManagerError ex)
            {
                Debug.WriteLine(LOG_TAG + "Error SetOrganizationDetails " + ex.Message);
                throw;
            }
        }

        /// <summary>
        /// Sets the category details.
        /// </summary>
        /// <param name="insertList">The insert list.</param>
        /// <param name="updateList">The update list.</param>
        /// <param name="deleteList">The delete list.</param>
        /// <param name="deleteCategoryCourseList">The deleteCategoryCourseList<see cref="List{CategoryCourse}"/></param>
        public void SetCategoryDetails(List<Category> insertList, List<Category> updateList, List<Category> deleteList, List<CategoryCourse> deleteCategoryCourseList)
        {
            this.dbAccessLayer.InsertAllCategoryDetails(insertList, updateList, deleteList, deleteCategoryCourseList);
        }
    }
}
