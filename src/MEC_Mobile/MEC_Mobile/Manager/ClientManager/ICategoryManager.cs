// ***********************************************************************
// <copyright file="ICategoryManager.cs" 
//    company="Microsoft Corporation">
//    (c) © 2013 Microsoft Corporation. All rights reserved.
// </copyright>
// <summary></summary>
// ***********************************************************************;

namespace MEC_Mobile.Manager.ClientManager
{
    using System.Collections.Generic;

    /// <summary>
    /// Interface for ICategoryManager
    /// </summary>
    public interface ICategoryManager
    {
        /// <summary>
        /// Gets all categories.
        /// </summary>
        void GetAllCategories();

        /// <summary>
        /// Gets the category details.
        /// </summary>
        /// <param name="id">The identifier.</param>
        void GetCategoryDetails(int id);

        /// <summary>
        /// Sets the category details.
        /// </summary>
        /// <param name="category">The category.</param>
        void SetCategoryDetails(Model.Category category);

        /// <summary>
        /// Sets all category details.
        /// </summary>
        /// <param name="categoryList">The category list.</param>
        void SetAllCategoryDetails(List<Model.Category> categoryList);
    }
}
