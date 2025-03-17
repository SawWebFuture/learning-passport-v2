// ***********************************************************************
// <copyright file="ClientCategoryManager.cs" 
//    company="Microsoft Corporation">
//    (c) © 2013 Microsoft Corporation. All rights reserved.
// </copyright>
// <summary></summary>
// ***********************************************************************;

namespace MEC_Mobile.Manager.ClientManager
{
    using System;
    using System.Collections.Generic;
    using System.Diagnostics;
    using MEC_Mobile.Model;

    /// <summary>
    /// This class is for category related methods.
    /// </summary>
    internal class ClientCategoryManager : ICategoryManager
    {
        /// <summary>
        /// Lazy instance
        /// </summary>
        private static readonly Lazy<ClientCategoryManager> CCategoryManager =
            new Lazy<ClientCategoryManager>(() => new ClientCategoryManager());

        /// <summary>
        /// Prevents a default instance of the <see cref="ClientCategoryManager"/> class from being created.
        /// </summary>
        private ClientCategoryManager()
        {
        }

        /// <summary>
        /// Gets the Instance
        /// </summary>
        public static ClientCategoryManager Instance => CCategoryManager.Value;

        /// <summary>
        /// Sets the category details.
        /// </summary>
        /// <param name="category">The category.</param>
        public void SetCategoryDetails(Category category)
        {
            try
            {
                DBAbstractionLayer.Instance().GetDefaultDB().SetCategoryDetails(category);
            }
            catch (ErrorManager.DBManagerError)
            {
                throw;
            }
        }

        /// <summary>
        /// Gets all categories.
        /// </summary>
        public void GetAllCategories()
        {
            Debug.WriteLine("GetAllCategories");
        }

        /// <summary>
        /// Gets the category details.
        /// </summary>
        /// <param name="id">The identifier.</param>
        public void GetCategoryDetails(int id)
        {
            Debug.WriteLine("GetCategoryDetails");
        }

        /// <summary>
        /// Sets all category details.
        /// </summary>
        /// <param name="categoryList">The category list.</param>
        public void SetAllCategoryDetails(List<Category> categoryList)
        {
            try
            {
                /**
                 * Job is sent to Thread pool to save course details 
                 */
                DBAbstractionLayer.Instance().GetDefaultDB().SetAllCategoryDetails(categoryList);
            }
            catch (ErrorManager.DBManagerError)
            {
                throw;
            }
        }
    }
}
