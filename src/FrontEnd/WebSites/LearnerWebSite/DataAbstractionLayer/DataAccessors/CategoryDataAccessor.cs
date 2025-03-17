// <copyright file="CategoryDataAccessor.cs" company="Microsoft Corporation">
// Copyright (c) Microsoft Corporation. All rights reserved.
// </copyright>
// <summary></summary>
// ***********************************************************************

namespace Microsoft.Learning.Mlx.DAL.DataAccessors
{
    using System.Collections.Generic;
    using System.Threading.Tasks;
    using Microsoft.Extensions.Logging;
    using Microsoft.Learning.Mlx.DAL.Cache;
    using Microsoft.Learning.Mlx.DAL.Contracts.CacheContracts;
    using Microsoft.Learning.Mlx.DAL.Contracts.DatabaseContracts;
    using Microsoft.Learning.Mlx.DAL.Implementations.CacheImplementations;
    using Microsoft.Learning.Mlx.DAL.Implementations.DatabaseImplementations;
    using Microsoft.Learning.Mlx.DataAccess.Entities;
    using Microsoft.Learning.Mlx.Diagnostics;
    using Microsoft.Learning.Mlx.Models;
    using Newtonsoft.Json;
    using Serilog.Core;

    /// <summary>
    /// SQL Implementation for Category/Offer table
    /// </summary>
    public class CategoryDataAccessor : ICategory
    {
        /// <summary>
        /// Instance of Ilogger
        /// </summary>
        private static readonly ILogger<CategoryDataAccessor> Logger = LoggerHelper.LoggerFactory.CreateLogger<CategoryDataAccessor>();

        /// <summary>
        /// Instance of DB Category service
        /// </summary>
        private readonly IDBCategory databaseCategory;

        /// <summary>
        /// Instance of Cache Course service
        /// </summary>
        private readonly ICCourse cacheCourse;

        /// <summary>
        /// Initializes a new instance of the <see cref="CategoryDataAccessor"/> class.
        /// </summary>
        /// <param name="logger">Logger.</param>
        /// <param name="type">Database type</param>
        public CategoryDataAccessor(ILogger logger, DatabaseType type = DatabaseType.MSSQL)
        {
            this.cacheCourse = new CacheCourse(logger, CacheFactory.GetCacheInstance());
            if (type == DatabaseType.MSSQL)
            {
                this.databaseCategory = new SqlCategory();
            }
        }

        /// <summary>
        /// Adds a new category
        /// </summary>
        /// <param name="currentUser">The Current User.</param>
        /// <param name="categoryLocalizedMetadata">The Category object</param>
        /// <returns>The new category id</returns>
        public int AddCategory(MlxUser currentUser, CategoryLocalizedMetadata categoryLocalizedMetadata)
        {
            return this.databaseCategory.AddCategory(currentUser, categoryLocalizedMetadata);
        }

        /// <summary>
        /// Updates an existing category
        /// </summary>
        /// <param name="categoryId">The Category Id</param>
        /// <param name="userId">The User Id</param>
        /// <param name="categoryLocalizedMetadata">The Category object</param>
        public void UpdateCategory(int categoryId, int userId, CategoryLocalizedMetadata categoryLocalizedMetadata)
        {
            this.databaseCategory.UpdateCategory(categoryId, userId, categoryLocalizedMetadata);
        }

        /// <summary>
        /// Deletes an existing category
        /// </summary>
        /// <param name="categoryId">The category Id for the category to delete</param>
        /// <param name="userId">The User Id</param>
        /// <returns>The error code</returns>
        public int DeleteCategory(int categoryId, int userId)
        {
            this.cacheCourse.RemoveSelfAndAutoEnrolledCourses();
            return this.databaseCategory.DeleteCategory(categoryId, userId);
        }

        /// <summary>
        /// Gets the category metadata
        /// </summary>
        /// <param name="categoryId">The category id to get</param>
        /// <param name="userId">The user id</param>
        /// <returns>The corresponding category metadata</returns>
        public CategoryMetadata GetCategory(int categoryId, int userId)
        {
            return this.databaseCategory.GetCategory(categoryId, userId);
        }

        /// <summary>
        /// Gets the list of category localized metadata
        /// </summary>
        /// <returns>The list of category localized metadata</returns>
        public IEnumerable<CategoryLocalizedMetadata> ListCategories()
        {
            return this.databaseCategory.ListCategories();
        }

        /// <summary>
        /// Get the category administrators.
        /// </summary>
        /// <param name="userId">The user identifier.</param>
        /// <param name="roleBitmask">Role bitmask.</param>
        /// <param name="offerId">The offer identifier.</param>
        /// <param name="organizationId">The organization identifier.</param>
        /// <returns>category admin details</returns>
        public CategoryOfferEntity GetCategoryAdmins(int userId, long roleBitmask, int offerId, int organizationId)
        {
            return this.databaseCategory.GetCategoryAdmins(userId, roleBitmask, offerId, organizationId);
        }

        /// <summary>
        /// Gets the category metadata
        /// </summary>
        /// <param name="categoryUUID">The category UUID to get</param>
        /// <returns>The corresponding category metadata</returns>
        public async Task<CategoryListInfo> GetCategoryByUUIDAsync(string categoryUUID)
        {
            return await this.databaseCategory.GetCategoryByUUIDAsync(categoryUUID);
        }

        /// <summary>
        /// Check if category exists using Uuid. If not, create new category.
        /// </summary>
        /// <param name="categoryLocalizedMetadata">Metadata of the category</param>
        /// <param name="user">User object</param>
        /// <returns>Id of the category</returns>
        public async Task<int> FindOrCreateCategoryAsync(CategoryLocalizedMetadata categoryLocalizedMetadata, MlxUser user)
        {
            Logger.LogDebug($"FindOrCreateCategoryAsync CategoryUUID: {categoryLocalizedMetadata.Uuid}");

            // Check if category exists and retrieve from DB using UUID
            CategoryListInfo categoryInfo = null;

            if (!string.IsNullOrWhiteSpace(categoryLocalizedMetadata.Uuid))
            {
                categoryInfo = await GetCategoryByUUIDAsync(categoryLocalizedMetadata.Uuid);
            }

            if (categoryInfo == null)
            {
                categoryInfo = new CategoryListInfo()
                {
                    Id = AddCategory(user, categoryLocalizedMetadata)
                };
            }

            return categoryInfo.Id;
        }

        /// <inheritdoc/>
        public async Task<CategoryMetadata> GetAsync(int categoryId)
        {
            return await this.databaseCategory.GetAsync(categoryId);
        }

        /// <inheritdoc/>
        public async Task<OfferAdmins> GetCategoryAdminAsync(int categoryId, string userIdentity)
        {
            return await this.databaseCategory.GetCategoryAdminAsync(categoryId, userIdentity);
        }

        /// <inheritdoc/>
        public async Task<List<CourseInfo>> GetCategoryCoursesAsync(int categoryId)
        {
            return await this.databaseCategory.GetCategoryCoursesAsync(categoryId);
        }

        /// <inheritdoc/>
        public async Task<CategoryMetadata> UpdateOrganizationAsync(int categoryId, int orgId, int updatedBy)
        {
            return await this.databaseCategory.UpdateOrganizationAsync(categoryId, orgId, updatedBy);
        }

        /// <inheritdoc/>
        public Task UpdateOrgAdminsForCategoryAsync(int categoryId, int toOrgId, int fromOrgId, int updatedBy)
        {
            return this.databaseCategory.UpdateOrgAdminsForCategoryAsync(categoryId, toOrgId, fromOrgId, updatedBy);
        }
    }
}
