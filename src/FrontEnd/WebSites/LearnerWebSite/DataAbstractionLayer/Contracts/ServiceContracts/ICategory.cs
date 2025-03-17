// ***********************************************************************
// <copyright file="ICategory.cs" company="Microsoft Corporation">
// Copyright (c) Microsoft Corporation. All rights reserved.
// </copyright>
// <summary></summary>
// ***********************************************************************

namespace Microsoft.Learning.Mlx.DAL
{
    using System.Collections.Generic;
    using System.Threading.Tasks;

    using Microsoft.Learning.Mlx.DataAccess.Entities;
    using Microsoft.Learning.Mlx.Models;

    /// <summary>
    /// Interface ICategory
    /// </summary>
    public interface ICategory
    {
        /// <summary>
        /// Adds a new category
        /// </summary>
        /// <param name="currentUser">The current user.</param>
        /// <param name="categoryLocalizedMetadata">The Category object</param>
        /// <returns>The new category id</returns>
        int AddCategory(MlxUser currentUser, CategoryLocalizedMetadata categoryLocalizedMetadata);

        /// <summary>
        /// Updates an existing category
        /// </summary>
        /// <param name="categoryId">The Category Id</param>
        /// <param name="userId">The User Id</param>
        /// <param name="categoryLocalizedMetadata">The Category object</param>
        void UpdateCategory(int categoryId, int userId, CategoryLocalizedMetadata categoryLocalizedMetadata);

        /// <summary>
        /// Deletes an existing category
        /// </summary>
        /// <param name="categoryId">The category Id for the category to delete</param>
        /// <param name="userId">The User Id</param>
        /// <returns>The error code</returns>
        int DeleteCategory(int categoryId, int userId);

        /// <summary>
        /// Gets the category metadata
        /// </summary>
        /// <param name="categoryId">The category id to get</param>
        /// <param name="userId">The user id</param>
        /// <returns>The corresponding category metadata</returns>
        CategoryMetadata GetCategory(int categoryId, int userId);

        /// <summary>
        /// Gets the list of all category localized metadata
        /// </summary>
        /// <returns>The list of category localized metadata</returns>
        IEnumerable<CategoryLocalizedMetadata> ListCategories();

        /// <summary>
        /// Get the category administrators.
        /// </summary>
        /// <param name="userId">The user identifier.</param>
        /// <param name="roleBitmask">Role bitmask.</param>
        /// <param name="offerId">The offer identifier.</param>
        /// <param name="organizationId">The organization identifier.</param>
        /// <returns>category admin details</returns>
        CategoryOfferEntity GetCategoryAdmins(int userId, long roleBitmask, int offerId, int organizationId);

        /// <summary>
        /// Gets the category metadata
        /// </summary>
        /// <param name="categoryUUID">The category UUID to get</param>
        /// <returns>The corresponding category metadata</returns>
        Task<CategoryListInfo> GetCategoryByUUIDAsync(string categoryUUID);

        /// <summary>
        /// Check if category exists using Uuid. If not, create new category.
        /// </summary>
        /// <param name="categoryMetadata">Metadata of the category</param>
        /// <param name="user">User object</param>
        /// <returns>Id of the category</returns>
        Task<int> FindOrCreateCategoryAsync(CategoryLocalizedMetadata categoryMetadata, MlxUser user);

        /// <summary>
        /// Gets the category metadata
        /// </summary>
        /// <param name="categoryId">The category id to get</param>
        /// <returns>The corresponding category metadata</returns>
        Task<CategoryMetadata> GetAsync(int categoryId);

        /// <summary>
        /// Gets the category admin.
        /// </summary>
        /// <param name="categoryId">The category id to get.</param>
        /// <param name="userIdentity">Admin user identity.</param>
        /// <returns>The corresponding category metadata</returns>
        Task<OfferAdmins> GetCategoryAdminAsync(int categoryId, string userIdentity);

        /// <summary>
        /// Gets list of course ids for a given category.
        /// </summary>
        /// <param name="categoryId">The category id to get.</param>
        /// <returns>The corresponding category metadata</returns>
        Task<List<CourseInfo>> GetCategoryCoursesAsync(int categoryId);

        /// <summary>
        /// Updates category organization.
        /// </summary>
        /// <param name="categoryId">Category identifier.</param>
        /// <param name="orgId">Organization identifier.</param>
        /// <param name="updatedBy">User identifier.</param>
        Task<CategoryMetadata> UpdateOrganizationAsync(int categoryId, int orgId, int updatedBy);

        /// <summary>
        /// Updates category from old org's admins to new org's admins.
        /// </summary>
        /// <param name="categoryId">Category identifier.</param>
        /// <param name="toOrgId">Organization identifier.</param>
        /// <param name="fromOrgId">Organization identifier.</param>
        /// <param name="updatedBy">User identifier.</param>
        Task UpdateOrgAdminsForCategoryAsync(int categoryId, int toOrgId, int fromOrgId, int updatedBy);
    }
}
