// <copyright file="IOfferAdmin.cs" company="Microsoft Corporation">
// Copyright (c) Microsoft Corporation. All rights reserved.
// </copyright>
// <summary></summary>
// ***********************************************************************

namespace Microsoft.Learning.Mlx.DAL.Contracts
{
    using System.Collections.Generic;
    using System.Threading.Tasks;

    using Microsoft.Learning.Mlx.DataAccess.Entities;
    using Microsoft.Learning.Mlx.Models;

    /// <summary>
    /// Interface IOfferAdmin
    /// </summary>
    public interface IOfferAdmin
    {
        /// <summary>
        /// Gets the offer names for offer admin.
        /// </summary>
        /// <param name="userId">The user identifier.</param>
        /// <returns>List of offer names</returns>
        List<string> GetOfferNamesForOfferAdmin(int userId);

        /// <summary>
        /// Gets the offer by admin email Id.
        /// </summary>
        /// <param name="adminEmail">The admin email address.</param>
        /// <returns>List of offer details.</returns>
        IEnumerable<OfferAdmins> GetOfferForAdminEmail(string adminEmail);

        /// <summary>
        /// Gets categories and courses in an org.
        /// </summary>
        /// <param name="org">Organization.</param>
        /// <param name="fetchPublishedCourses">Fetch only published courses flag.</param>
        /// <returns>HomeModel which contain courses and categories.</returns>
        public Task<HomeModelLocalized> GetOrganizationCategoriesAndCoursesAsync(OrganizationDTO org, bool fetchPublishedCourses = true);

        /// <summary>
        /// Gets courses and category data.
        /// </summary>
        /// <param name="fetchPublishedCourses">Fetch only published courses flag.</param>
        /// <returns>HomeModel which contain courses and categories.</returns>
        public HomeModelLocalized GetL2sAndL3sForAdmin(bool fetchPublishedCourses);

        /// <summary>
        /// Gets courses and category data for restricted group.
        /// </summary>
        /// <param name="groupId">The group identifier.</param>
        /// <returns>HomeModel which contain courses and categories.</returns>
        public Task<List<CourseCategoryLocalizedInfo>> GetRestrictedCoursesAsync(int groupId);

        /// <summary>
        /// Gets all category admins for the required category
        /// </summary>
        /// <param name="categoryId">The category id</param>
        /// <returns>List of category admins</returns>
        IEnumerable<string> GetCategoryAdmins(int categoryId);

        /// <summary>
        /// Determines whether the user can perform category operations for the specified category.
        /// </summary>
        /// <param name="categoryId">The category identifier.</param>
        /// <param name="userId">The user identifier.</param>
        /// <param name="action">Name of the action.</param>
        /// <returns><c>true</c> if the user can perform category operations on the specified category; otherwise, <c>false</c>.</returns>
        bool CanAdminCategory(int categoryId, int userId, string action = "");

        /// <summary>
        /// Add new category admin
        /// </summary>
        /// <param name="adminEmailId">The admin email address</param>
        /// <param name="categoryId">The category id</param>
        /// <param name="currentUserId">The current user identifier.</param>
        void AddCategoryAdmin(string adminEmailId, int categoryId, int currentUserId);

        /// <summary>
        /// Removes the category admin.
        /// </summary>
        /// <param name="adminEmailId">The admin email identifier.</param>
        /// <param name="categoryId">The category identifier.</param>
        /// <param name="currentUserId">The current user identifier.</param>
        void RemoveCategoryAdmin(string adminEmailId, int categoryId, int currentUserId);

        /// <summary>
        /// Gets category admin entry by category id and user email address.
        /// </summary>
        /// <param name="categoryId">Category id.</param>
        /// <param name="emailAddress">User email address.</param>
        OfferAdmins GetCategoryAdmin(int categoryId, string emailAddress);
    }
}
