// ***********************************************************************
// <copyright file="ICategoryServiceInternal.cs" company="Microsoft Corporation">
// Copyright (c) Microsoft Corporation. All rights reserved.
// </copyright>
// <summary></summary>
// ***********************************************************************

namespace Microsoft.Learning.Mlx.SAL.Interfaces
{
    using System.Collections.Generic;
    using System.Threading.Tasks;
    using Microsoft.Learning.Mlx.Models;
    using Microsoft.Learning.Mlx.SAL.Models.BulkContent;

    /// <summary>
    /// Interface for Category Service
    /// </summary>
    public interface ICategoryServiceInternal
    {
        /// <summary>
        /// Create new category.
        /// </summary>
        /// <param name="currentUser">The current user.</param>
        /// <param name="categoryMetadata">The category metadata.</param>
        /// <returns>The newly created category id.</returns>
        int AddCategory(MlxUser currentUser, CategoryMetadata categoryMetadata);

        /// <summary>
        /// Create new category.
        /// </summary>
        /// <param name="currentUser">The current user.</param>
        /// <param name="categoryLocalizedUIMetadata">The category metadata.</param>
        /// <returns>The newly created category id.</returns>
        int AddCategoryV2(MlxUser currentUser, CategoryLocalizedUIMetadata categoryLocalizedUIMetadata);

        /// <summary>
        /// Updates an existing category
        /// </summary>
        /// <param name="categoryId">Category Id for the update</param>
        /// <param name="userId">The user Id.</param>
        /// <param name="categoryMetadata">Category meta data</param>
        void UpdateCategory(int categoryId, int userId, CategoryMetadata categoryMetadata);

        /// <summary>
        /// Updates an existing category
        /// </summary>
        /// <param name="categoryId">Category Id for the update</param>
        /// <param name="userId">The user Id.</param>
        /// <param name="categoryLocalizedUIMetadata">Category meta data</param>
        void UpdateCategoryV2(int categoryId, int userId, CategoryLocalizedUIMetadata categoryLocalizedUIMetadata);

        /// <summary>
        /// Deletes the category for the specified category Id
        /// </summary>
        /// <param name="categoryId">Category Id</param>
        /// <param name="userId">The user Id.</param>
        void DeleteCategory(int categoryId, int userId);

        /// <summary>
        /// Adds category admins.
        /// </summary>
        /// <param name="categoryId">The category identifier.</param>
        /// <param name="adminsContactsToAdd">The admins to add.</param>
        /// <param name="userId">The user identifier.</param>
        void AddCategoryAdmins(int categoryId, List<string> adminsContactsToAdd, int userId);

        /// <summary>
        /// Removes category admins.
        /// </summary>
        /// <param name="categoryId">The category identifier.</param>
        /// <param name="adminsContactsToRemove">The admins to remove.</param>
        /// <param name="userId">The user identifier.</param>
        void RemoveCategoryAdmins(int categoryId, List<string> adminsContactsToRemove, int userId);

        /// <summary>
        /// Removes category admin.
        /// </summary>
        /// <param name="categoryId">The category identifier.</param>
        /// <param name="adminUserId">The user Id of admin to remove.</param>
        /// <param name="userId">The user identifier.</param>
        void RemoveCategoryAdmin(int categoryId, int adminUserId, int userId);

        /// <summary>
        /// Adds a new course in the specified category
        /// </summary>
        /// <param name="categoryId">The category id</param>
        /// <param name="userId">The user Id.</param>
        /// <param name="courseMetadata">The course meta data</param>
        /// <returns>The course Id</returns>
        int AddCourse(int categoryId, int userId, CourseMetadata courseMetadata);

        /// <summary>
        /// Bulk add courses in a category
        /// </summary>
        /// <param name="categoryId">The category id</param>
        /// <param name="userId">The user Id.</param>
        /// <param name="fileNames">File names (Zip/JSON) for bulk upload content.</param>
        Task AddCoursesAsync(int categoryId, int userId, List<string> fileNames);

        /// <summary>
        /// Bulk add courses in a category
        /// </summary>
        /// <param name="categoryId">The category Id.</param>
        /// <param name="userId">The user Id.</param>
        /// <param name="importContent">Import content.</param>
        /// <param name="requestBaseUrl">The request base URL</param>
        public Task AddCoursesAsync(int categoryId, int userId, ImportContent importContent, string requestBaseUrl);

        /// <summary>
        /// Adds or Updates the entire list of courses including all of their content. For Update, Course UUID is required.
        /// </summary>
        /// <param name="categoryId">The category id</param>
        /// <param name="userId">The user id</param>
        /// <param name="categoryBulk">The root object</param>
        /// <param name="contentSync">Content sync flag</param>
        Task AddUpdateCoursesAsync(int categoryId, int userId, CategoryBulk categoryBulk, bool contentSync = false);

        /// <summary>
        /// Get the category offer.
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
        /// <param name="categoryId">The category id to get</param>
        /// <returns>The corresponding category metadata</returns>
        Task<CategoryMetadata> GetAsync(int categoryId);

        /// <summary>
        /// Updates an existing category
        /// </summary>
        /// <param name="categoryId">Category Id for the update</param>
        /// <param name="fromOrgId">Current org of category.</param>
        /// <param name="toOrgId">Updated organization of category.</param>
        /// <param name="apiCaller">Api caller id.</param>
        /// <param name="isAsync">Run this operation asynchronously.</param>
        Task<CategoryMetadata> UpdateCategoryOrganizationAsync(
            int categoryId,
            int fromOrgId,
            int toOrgId,
            int apiCaller,
            bool isAsync);
    }
}
