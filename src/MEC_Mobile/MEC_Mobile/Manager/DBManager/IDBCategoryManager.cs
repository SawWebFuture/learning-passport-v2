// ***********************************************************************
// <copyright file="IDBCategoryManager.cs" 
//    company="Microsoft Corporation">
//    (c) © 2013 Microsoft Corporation. All rights reserved.
// </copyright>
// <summary></summary>
// ***********************************************************************;

namespace MEC_Mobile.Manager.DBManager
{
    using System.Collections.Generic;
    using MEC_Mobile.Model;

    /// <summary>
    /// Defines the <see cref="IDBCategoryManager" />
    /// </summary>
    public interface IDBCategoryManager
    {
        /// <summary>
        /// The GetAllCategories
        /// </summary>
        void GetAllCategories();

        /// <summary>
        /// The GetCategoryDetails
        /// </summary>
        /// <param name="Id">The Id<see cref="int"/></param>
        void GetCategoryDetails(int Id);

        /// <summary>
        /// The SetCategoryDetails
        /// </summary>
        /// <param name="category">The category<see cref="Category"/></param>
        void SetCategoryDetails(Category category);

        /// <summary>
        /// The SetAllCategoryDetails
        /// </summary>
        /// <param name="categoryList">The categoryList<see cref="List{Category}"/></param>
        void SetAllCategoryDetails(List<Category> categoryList);

        /// <summary>
        /// The SetCategoryDetails
        /// </summary>
        /// <param name="insertList">The insertList<see cref="List{Category}"/></param>
        /// <param name="updateList">The updateList<see cref="List{Category}"/></param>
        /// <param name="deleteList">The deleteList<see cref="List{Category}"/></param>
        /// <param name="deleteCategoryCourseList">The deleteCategoryCourseList<see cref="List{CategoryCourse}"/></param>
        void SetCategoryDetails(List<Category> insertList, List<Category> updateList, List<Category> deleteList, List<CategoryCourse> deleteCategoryCourseList);
    }
}
