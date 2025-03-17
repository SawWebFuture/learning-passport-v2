// <copyright file="SqlCategory.cs" company="Microsoft Corporation">
// Copyright (c) Microsoft Corporation. All rights reserved.
// </copyright>
// <summary></summary>
// ***********************************************************************

namespace Microsoft.Learning.Mlx.DAL.Implementations.DatabaseImplementations
{
    using System;
    using System.Collections.Generic;
    using System.Data;
    using System.Data.Entity;
    using System.Data.Entity.Core.Objects;
    using System.Data.SqlClient;
    using System.Globalization;
    using System.Linq;
    using System.Net;
    using System.Threading.Tasks;

    using Microsoft.Learning.Mlx.Commons;
    using Microsoft.Learning.Mlx.Commons.Helpers;
    using Microsoft.Learning.Mlx.DAL.Contracts.DatabaseContracts;
    using Microsoft.Learning.Mlx.DataAccess.Entities;
    using Microsoft.Learning.Mlx.Diagnostics;
    using Microsoft.Learning.Mlx.Models;

    /// <summary>
    /// SQL Implementation for Category/Offer table
    /// </summary>
    public class SqlCategory : SqlCommonTask, IDBCategory
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="SqlCategory"/> class.
        /// </summary>
        public SqlCategory()
        {
            this.Init(null);
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="SqlCategory"/> class.
        /// </summary>
        /// <param name="mlxContainer">Database connection object.</param>
        /// <param name="connectionTimeout">Database connection timeout</param>
        public SqlCategory(MlxContainer mlxContainer, int? connectionTimeout = null)
        {
            this.Init(mlxContainer, connectionTimeout);
        }

        /// <summary>
        /// Adds a new category
        /// </summary>
        /// <param name="currentUser">The current User.</param>
        /// <param name="categoryLocalizedMetadata">The Category object</param>
        /// <returns>The new category id</returns>
        public int AddCategory(MlxUser currentUser, CategoryLocalizedMetadata categoryLocalizedMetadata)
        {
            ObjectParameter categoryId = new ObjectParameter("OfferId", 0);
            this.DbContext.spAddCollegeToOrganization(categoryLocalizedMetadata.OrganizationId, -1, categoryLocalizedMetadata.CategoryName, categoryLocalizedMetadata.LocalizedCategoryNames, categoryLocalizedMetadata.DefaultLanguageCode, currentUser.Id, categoryLocalizedMetadata.LogoUrl, categoryId, currentUser.EmailAddress, categoryLocalizedMetadata.Uuid);
            return Convert.ToInt32(categoryId.Value, CultureInfo.InvariantCulture);
        }

        /// <summary>
        /// Updates an existing category
        /// </summary>
        /// <param name="categoryId">The Category Id</param>
        /// <param name="userId">The User Id</param>
        /// <param name="categoryLocalizedMetadata">The Category object</param>
        public void UpdateCategory(int categoryId, int userId, CategoryLocalizedMetadata categoryLocalizedMetadata)
        {
            this.DbContext.spUpdateOffer(categoryId, userId, categoryLocalizedMetadata.CategoryName, categoryLocalizedMetadata.LocalizedCategoryNames, categoryLocalizedMetadata.DefaultLanguageCode, categoryLocalizedMetadata.LogoUrl);
        }

        /// <summary>
        /// Deletes an existing category
        /// </summary>
        /// <param name="categoryId">The category Id for the category to delete</param>
        /// <param name="userId">The User Id</param>
        /// <returns>The error code</returns>
        public int DeleteCategory(int categoryId, int userId)
        {
            ObjectParameter errorCodeParam = new ObjectParameter("errorCode", typeof(int));
            this.DbContext.spDeleteOffer(categoryId, userId, errorCodeParam);
            int errorCode = errorCodeParam != null ? (int)errorCodeParam.Value : ErrorResourceCode.ErrorUserCategoryPermissionDenied;
            return errorCode;
        }

        /// <summary>
        /// Gets the category metadata
        /// </summary>
        /// <param name="categoryId">The category id to get</param>
        /// <param name="userId">The user id</param>
        /// <returns>The corresponding category metadata</returns>
        public CategoryMetadata GetCategory(int categoryId, int userId)
        {
            ObjectParameter canAdminCategory = new ObjectParameter("canAdmin", false);
            this.DbContext.spCanAdminOffer(userId, categoryId, string.Empty, canAdminCategory);
            if (!Convert.ToBoolean(canAdminCategory.Value))
            {
                throw new SangamException(ErrorResource.ErrorUserCategoryPermissionDenied, ErrorResourceCode.ErrorUserCategoryPermissionDenied, HttpStatusCode.Forbidden, LoggingConstants.Severity.Minor);
            }

            Offer offer = this.DbContext.Offer.FirstOrDefault(x => x.OfferID == categoryId);
            return new CategoryMetadata { CategoryName = offer.OfferName, LogoUrl = ContentDeliveryHelper.GetAbsoluteContentUrl(offer.Logo) };
        }

        /// <summary>
        /// Gets the list of all categories
        /// </summary>
        /// <returns>The list of all categories</returns>
        public IEnumerable<CategoryLocalizedMetadata> ListCategories()
        {
            return this.DbContext.Offer.Select(
                                            o => new CategoryLocalizedMetadata
                                            {
                                                Id = o.OfferID,
                                                CategoryName = o.OfferName,
                                                LocalizedCategoryNames = o.LocalizedOfferNames,
                                                DefaultLanguageCode = o.DefaultLanguageCode,
                                                OrganizationId = o.OrgId,
                                                Uuid = o.Uuid.ToString(),
                                            });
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
            CoursesModel model = new CoursesModel
            {
                Admins = this.DbContext.OfferAdmins.Where(ca => ca.OfferId == offerId)
                                                    .Join(this.DbContext.MLXUser, ca => ca.AdminEmailId, u => u.EmailAddress, (ca, u) => new { ca, u })
                                                    .Where(uca => uca.u.IsActive)
                                                    .Join(this.DbContext.Offer, uca => uca.ca.OfferId, o => o.OfferID, (uca, o) => new { uca.ca, uca.u, o.OrgId })
                                                    .GroupJoin(
                                                                this.DbContext.OrganizationAdmins,
                                                                uoca => new { contact = uoca.ca.AdminEmailId, orgId = uoca.OrgId },
                                                                oa => new { contact = oa.AdminEmailId, orgId = oa.OrganizationId },
                                                                (uoca, oa) => new { addDate = uoca.ca.AddedDate, user = uoca.u, orga = oa })
                                                    .SelectMany(
                                                                join => join.orga.DefaultIfEmpty(),
                                                                (u, oa) => new { addDate = u.addDate, u.user, oa })
                                                    .Where(el => el.oa == null)
                                                    .Select(res => new Admin
                                                    {
                                                        Id = res.user.UserID,
                                                        AdminEmailId = res.user.EmailAddress,
                                                        RoleType = res.user.RoleTypeBitMaskList.ToString(),
                                                        AddedDate = res.addDate
                                                    })
                                                    .ToList()
            };

            var currentUserroles = Roles.GetRolesForBitmask(roleBitmask).ToList();

            foreach (var item in model.Admins)
            {
                var roles = Roles.GetRolesForBitmask(Convert.ToInt64(item.RoleType)).ToList();
                item.RoleName = roles[roles.Count - 1];
            }

            return new CategoryOfferEntity
            {
                AdminModel = model,
                CurrentUserRole = currentUserroles[currentUserroles.Count - 1]
            };
        }

        /// <summary>
        /// Gets the category metadata
        /// </summary>
        /// <param name="categoryUUID">The category UUID to get</param>
        /// <returns>The corresponding category metadata</returns>
        public Task<CategoryListInfo> GetCategoryByUUIDAsync(string categoryUUID)
        {
            Guid categoryGUID = Guid.Parse(categoryUUID);
            return this.DbContext.Offer.Where(x => x.Uuid == categoryGUID).Select(offer => new CategoryListInfo { Id = offer.OfferID, Name = offer.OfferName, OrganizationId = offer.OrgId, OrganizationName = offer.Organization.OrganizationName, Uuid = offer.Uuid.ToString() }).FirstOrDefaultAsync();
        }

        /// <inheritdoc/>
        public async Task<CategoryMetadata> GetAsync(int categoryId)
        {
            Offer category = await this.DbContext.Offer.FirstOrDefaultAsync(x => x.OfferID == categoryId);

            if (category == null)
            {
                return null;
            }

            return new CategoryMetadata
            {
                CategoryName = category.OfferName,
                LogoUrl = ContentDeliveryHelper.GetAbsoluteContentUrl(category.Logo),
                OrganizationId = category.OrgId,
            };
        }

        /// <inheritdoc/>
        public async Task<OfferAdmins> GetCategoryAdminAsync(int categoryId, string userIdentity)
        {
            return await this.DbContext.OfferAdmins.FirstOrDefaultAsync(o => o.OfferId == categoryId && o.AdminEmailId == userIdentity);
        }

        /// <inheritdoc/>
        public async Task<List<CourseInfo>> GetCategoryCoursesAsync(int categoryId)
        {
            List<OfferProduct> categoryCourses = await this.DbContext.OfferProduct.Where(oc => oc.OfferID == categoryId).ToListAsync();

            var courses = new List<CourseInfo>();
            foreach (var categoryCourse in categoryCourses)
            {
                courses.Add(new CourseInfo
                {
                    CourseIdKey = categoryCourse.CourseID,
                });
            }

            return courses;
        }

        /// <inheritdoc/>
        public async Task<CategoryMetadata> UpdateOrganizationAsync(int categoryId, int orgId, int updatedBy)
        {
            Offer category = await this.DbContext.Offer.FindAsync(categoryId);

            category.OrgId = orgId;
            category.UpdatedBy = updatedBy.ToString();
            category.ChangeDatetime = DateTime.UtcNow;
            
            await this.DbContext.SaveChangesAsync();

            return new CategoryMetadata
            {
                CategoryName = category.OfferName,
                LogoUrl = ContentDeliveryHelper.GetAbsoluteContentUrl(category.Logo),
                OrganizationId = category.OrgId,
            };
        }

        /// <inheritdoc/>
        public async Task UpdateOrgAdminsForCategoryAsync(int categoryId, int toOrgId, int fromOrgId, int updatedBy)
        {
            var isGlobalContentEnabled = ConfigHelper.IsGlobalContentEnabled;
            await this.DbContext.Database.ExecuteSqlCommandAsync(
                "EXEC [MSLCatalog].[spUpdateOrgAdminsForCategory] @offerId, @toOrgId, @fromOrgId, @isGlobalContentEnabledFlag, @byUserId",
                new SqlParameter("@offerId", categoryId)
                {
                    SqlDbType = SqlDbType.Int
                },
                new SqlParameter("@toOrgId", toOrgId)
                {
                    SqlDbType = SqlDbType.Int
                },
                new SqlParameter("@fromOrgId", fromOrgId)
                {
                    SqlDbType = SqlDbType.Int
                },
                new SqlParameter("@isGlobalContentEnabledFlag", isGlobalContentEnabled)
                {
                    SqlDbType = SqlDbType.Bit
                },
                new SqlParameter("@byUserId", updatedBy)
                {
                    SqlDbType = SqlDbType.Int
                });
        }
    }
}
