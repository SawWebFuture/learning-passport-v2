// <copyright file="SqlOfferAdmin.cs" company="Microsoft Corporation">
// Copyright (c) Microsoft Corporation. All rights reserved.
// </copyright>
// <summary></summary>
// ***********************************************************************

namespace Microsoft.Learning.Mlx.DAL.Implementations
{
    using System.Collections.Generic;
    using System.Data.Entity;
    using System.Data.Entity.Core.Objects;
    using System.Linq;
    using System.Threading.Tasks;
    using Microsoft.Extensions.Logging;
    using Microsoft.Learning.Mlx.Commons;
    using Microsoft.Learning.Mlx.Commons.Helpers;
    using Microsoft.Learning.Mlx.DAL.Cache;
    using Microsoft.Learning.Mlx.DAL.Contracts;
    using Microsoft.Learning.Mlx.DAL.Contracts.CacheContracts;
    using Microsoft.Learning.Mlx.DAL.Implementations.CacheImplementations;
    using Microsoft.Learning.Mlx.DAL.Implementations.DatabaseImplementations;
    using Microsoft.Learning.Mlx.DataAccess.Entities;
    using Microsoft.Learning.Mlx.Models;
    using Microsoft.Learning.Mlx.Models.Enums;

    /// <summary>
    /// SQL implementation for OfferAdmin schema
    /// </summary>
    public class SqlOfferAdmin : SqlCommonTask, IOfferAdmin
    {
        /// <summary>
        /// Private instance of user data cache
        /// </summary>
        private readonly ICUser cacheUser;

        /// <summary>
        /// Initializes a new instance of the <see cref="SqlOfferAdmin"/> class.
        /// </summary>
        /// <param name="logger">Logger.</param>
        public SqlOfferAdmin(ILogger logger)
            : this(logger, null)
        {
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="SqlOfferAdmin"/> class.
        /// </summary>
        /// <param name="logger">Logger.</param>
        /// <param name="context">The context.</param>
        public SqlOfferAdmin(ILogger logger, MlxContainer context)
        {
            this.cacheUser = new CacheUser(logger, CacheFactory.GetCacheInstance());
            this.Init(context);
        }

        /// <summary>
        /// Gets the offer names for offer admin.
        /// </summary>
        /// <param name="userId">The user identifier.</param>
        /// <returns>List of offer names</returns>
        public List<string> GetOfferNamesForOfferAdmin(int userId)
        {
            return (from user in this.DbContext.MLXUser.Where(u => u.UserID == userId)
                    join offerAdmin in this.DbContext.OfferAdmins on user.EmailAddress equals offerAdmin.AdminEmailId
                    join offer in this.DbContext.Offer on offerAdmin.OfferId equals offer.OfferID
                    select offer.OfferName).ToList();
        }

        /// <summary>
        /// Gets the offer by admin email Id.
        /// </summary>
        /// <param name="adminEmail">The admin email address.</param>
        /// <returns>List of offer details.</returns>
        public IEnumerable<OfferAdmins> GetOfferForAdminEmail(string adminEmail)
        {
            return DbContext.OfferAdmins.Where(oa => oa.AdminEmailId.Equals(adminEmail));
        }

        /// <inheritdoc/>
        public async Task<HomeModelLocalized> GetOrganizationCategoriesAndCoursesAsync(OrganizationDTO org, bool fetchPublishedCourses = true)
        {
            var homeModel = new HomeModelLocalized
            {
                Offers = await this.DbContext.Offer.Where(category => category.OrgId == org.Id)
                .Select(category => new CategoryListLocalizedInfo
                {
                    Id = category.OfferID,
                    Name = category.OfferName,
                    LocalizedNames = category.LocalizedOfferNames,
                    DefaultLanguageCode = category.DefaultLanguageCode,
                    Logo = category.Logo,
                    OrganizationId = category.OrgId,
                    OrganizationName = org.Name,
                }).OrderBy(category => category.Name).ToListAsync()
            };

            if (homeModel.Offers == null)
            {
                return homeModel;
            }

            var offerIds = homeModel.Offers.Select(o => o.Id).ToList();

            // This should be a separate function in OfferProduct sql implementation.
            var courses = await (from offer in this.DbContext.Offer
                                 where offer.OrgId == org.Id
                                 join offerProduct in this.DbContext.OfferProduct on offer.OfferID equals offerProduct.OfferID
                                 join course in this.DbContext.Course on offerProduct.CourseID equals course.CourseID
                                 where !fetchPublishedCourses || course.IsPublished == true
                                 select new CourseCategoryModel()
                                 {
                                     Id = course.CourseID,
                                     ParentId = offerProduct.OfferID,
                                     Name = course.CourseName,
                                     ParentName = offerProduct.Offer.OfferName,
                                     LocalizedParentNames = offerProduct.Offer.LocalizedOfferNames,
                                     ParentDefaultLanguageCode = offerProduct.Offer.DefaultLanguageCode,
                                     Description = course.Description,
                                     Logo = course.CourseIconFileURL,
                                     OrganizationId = course.OrgId,
                                     OrganizationName = org.Name,
                                     EnrollmentType = course.CourseRegistrationFlow,
                                     IsCertificate = course.CertificateStatus == 0 ? false : true,
                                     ContentLanguage = course.ContentLanguage,
                                     ParentCourseId = course.ParentCourseId,
                                     LearningFlowType = course.LearningFlowType == 0 ? false : true,
                                     CertificateTemplateId = course.CertificateStatus != 0 ? course.CertificateTemplateId : 0,
                                     NumPublishedLessons = course.NumPublishedLessons,
                                     NumPublishedKCs = course.NumPublishedKCs,
                                     FeedbackFormUrl = course.FeedbackFormURL,
                                     ImportContentType = course.ImportContentType,
                                     ImportContentURL = course.ImportContentURL,
                                     OfflineSync = course.OfflineSync
                                 }).Where(x => x.ParentCourseId == x.Id).OrderBy(x => x.ParentName).ThenBy(x => x.Name).ToListAsync();

            // Convert DB object to the DTO
            homeModel.CourseItems = CourseCategoryModelToCourseCategoryInfo(courses);

            return homeModel;
        }

        /// <summary>
        /// Gets courses and category data.
        /// </summary>
        /// <param name="fetchPublishedCourses">Fetch only published courses flag.</param>
        /// <returns>HomeModel which contain courses and categories.</returns>
        public HomeModelLocalized GetL2sAndL3sForAdmin(bool fetchPublishedCourses)
        {
            var homeModel = new HomeModelLocalized();

            var categories = this.DbContext.Offer.Join(this.DbContext.Organization, c => c.OrgId, o => o.OrganizationID, (c, o) => new CategoryListLocalizedInfo
            {
                Id = c.OfferID,
                Name = c.OfferName,
                LocalizedNames = c.LocalizedOfferNames,
                DefaultLanguageCode = c.DefaultLanguageCode,
                Logo = c.Logo,
                OrganizationId = c.OrgId,
                OrganizationName = o.OrganizationName,
            }).OrderBy(x => x.Name).ToList();

            categories.ForEach(x => x.Logo = ContentDeliveryHelper.GetAbsoluteContentUrl(x.Logo));
            homeModel.Offers = categories;

            var courses = (from offerProduct in this.DbContext.OfferProduct
                           join course in this.DbContext.Course on offerProduct.CourseID equals course.CourseID
                           join organization in this.DbContext.Organization on course.OrgId equals organization.OrganizationID
                           where !fetchPublishedCourses || course.IsPublished == true
                           select new CourseCategoryModel()
                           {
                               Id = course.CourseID,
                               ParentId = offerProduct.OfferID,
                               Name = course.CourseName,
                               ParentName = offerProduct.Offer.OfferName,
                               LocalizedParentNames = offerProduct.Offer.LocalizedOfferNames,
                               ParentDefaultLanguageCode = offerProduct.Offer.DefaultLanguageCode,
                               Description = course.Description,
                               Logo = course.CourseIconFileURL,
                               OrganizationId = course.OrgId,
                               OrganizationName = organization.OrganizationName,
                               EnrollmentType = course.CourseRegistrationFlow,
                               IsCertificate = course.CertificateStatus == 0 ? false : true,
                               ContentLanguage = course.ContentLanguage,
                               ParentCourseId = course.ParentCourseId,
                               LearningFlowType = course.LearningFlowType == 0 ? false : true,
                               CertificateTemplateId = course.CertificateStatus != 0 ? course.CertificateTemplateId : 0,
                               NumPublishedLessons = course.NumPublishedLessons,
                               NumPublishedKCs = course.NumPublishedKCs,
                               FeedbackFormUrl = course.FeedbackFormURL,
                               ImportContentType = course.ImportContentType,
                               ImportContentURL = course.ImportContentURL,
                               OfflineSync = course.OfflineSync,
                               SummaryGenerationStatus = ((SummaryGenerationStatus)course.SummaryGenerationStatus).ToString(),
                           }).Where(x => x.ParentCourseId == x.Id).OrderBy(x => x.ParentName).ThenBy(x => x.Name).ToList();
            courses.ForEach(x => x.Logo = ContentDeliveryHelper.GetAbsoluteContentUrl(x.Logo));

            // Convert DB object to the DTO
            homeModel.CourseItems = CourseCategoryModelToCourseCategoryInfo(courses);

            return homeModel;
        }

        /// <inheritdoc/>
        public async Task<List<CourseCategoryLocalizedInfo>> GetRestrictedCoursesAsync(int groupId)
        {
            var courses = await (from offerProduct in this.DbContext.OfferProduct
                                 join restrictedCourseGroup in this.DbContext.RestrictedCourseGroup on offerProduct.CourseID equals restrictedCourseGroup.CourseID
                                 join course in this.DbContext.Course on restrictedCourseGroup.CourseID equals course.CourseID
                                 join organization in this.DbContext.Organization on course.OrgId equals organization.OrganizationID
                                 where course.IsPublished == true && restrictedCourseGroup.GroupID == groupId
                                 select new CourseCategoryModel()
                                 {
                                     Id = course.CourseID,
                                     ParentId = offerProduct.OfferID,
                                     Name = course.CourseName,
                                     ParentName = offerProduct.Offer.OfferName,
                                     LocalizedParentNames = offerProduct.Offer.LocalizedOfferNames,
                                     ParentDefaultLanguageCode = offerProduct.Offer.DefaultLanguageCode,
                                     Description = course.Description,
                                     Logo = course.CourseIconFileURL,
                                     OrganizationId = course.OrgId,
                                     OrganizationName = organization.OrganizationName,
                                     EnrollmentType = course.CourseRegistrationFlow,
                                     IsCertificate = course.CertificateStatus == 0 ? false : true,
                                     ContentLanguage = course.ContentLanguage,
                                     ParentCourseId = course.ParentCourseId,
                                     LearningFlowType = course.LearningFlowType == 0 ? false : true,
                                     NumPublishedLessons = course.NumPublishedLessons,
                                     NumPublishedKCs = course.NumPublishedKCs,
                                     FeedbackFormUrl = course.FeedbackFormURL,
                                     ImportContentType = course.ImportContentType,
                                     ImportContentURL = course.ImportContentURL,
                                     OfflineSync = course.OfflineSync
                                 }).Where(x => x.ParentCourseId == x.Id).OrderBy(x => x.ParentName).ThenBy(x => x.Name).ToListAsync();

            // Convert DB object to the DTO
            return CourseCategoryModelToCourseCategoryInfo(courses);
        }

        /// <summary>
        /// Gets all category admins for the required category
        /// </summary>
        /// <param name="categoryId">The category id</param>
        /// <returns>List of category admins</returns>
        public IEnumerable<string> GetCategoryAdmins(int categoryId)
        {
            return this.DbContext.OfferAdmins.Where(item => item.OfferId == categoryId).Select(oa => oa.AdminEmailId);
        }

        /// <summary>
        /// Determines whether the user can perform category operations for the specified category.
        /// </summary>
        /// <param name="categoryId">The category identifier.</param>
        /// <param name="userId">The user identifier.</param>
        /// <param name="action">Name of the action.</param>
        /// <returns><c>true</c> if the user can perform category operations on the specified category; otherwise, <c>false</c>.</returns>
        public bool CanAdminCategory(int categoryId, int userId, string action = "")
        {
            var canAdmin = new ObjectParameter("canAdmin", false);
            this.DbContext.spCanAdminOffer(userId, categoryId, action, canAdmin);
            return (bool)canAdmin.Value;
        }

        /// <summary>
        /// Add new category admin
        /// </summary>
        /// <param name="adminEmailId">The admin email address</param>
        /// <param name="categoryId">The category id</param>
        /// <param name="currentUserId">The current user identifier.</param>
        public void AddCategoryAdmin(string adminEmailId, int categoryId, int currentUserId)
        {
            this.DbContext.spAddOfferAdmin(adminEmailId, categoryId, currentUserId);
            if (this.DbContext.OfferProduct.Any(x => x.Offer.OfferID == categoryId))
            {
                this.DbContext.spAddAdminsToExistingLevel2Course(adminEmailId, categoryId, currentUserId);
            }

            // TODO: Find a way to avoid this explicit call. Need to see why user cache object with ObjectID as key is being created in offline.
            if (ConfigHelper.HubDevice)
            {
                MLXUser user = this.DbContext.MLXUser.Where(u => u.EmailAddress == adminEmailId).FirstOrDefault();
                this.cacheUser.RemoveUserBasedOnContact(user.ObjectID);
            }

            this.cacheUser.RemoveUserBasedOnContact(adminEmailId);
        }

        /// <summary>
        /// Removes the category admin.
        /// </summary>
        /// <param name="adminEmailId">The admin email identifier.</param>
        /// <param name="categoryId">The category identifier.</param>
        /// <param name="currentUserId">The current user identifier.</param>
        public void RemoveCategoryAdmin(string adminEmailId, int categoryId, int currentUserId)
        {
            this.DbContext.spRemoveOfferAdmin(adminEmailId, categoryId, currentUserId);
            
            // TODO: Find a way to avoid this explicit call. Need to see why user cache object with ObjectID as key is being created in offline.
            if (ConfigHelper.HubDevice)
            {
                MLXUser user = this.DbContext.MLXUser.Where(u => u.EmailAddress == adminEmailId).FirstOrDefault();
                this.cacheUser.RemoveUserBasedOnContact(user.ObjectID);
            }

            this.cacheUser.RemoveUserBasedOnContact(adminEmailId);
        }

        /// <inheritdoc/>
        public OfferAdmins GetCategoryAdmin(int categoryId, string emailAddress)
        {
            return this.DbContext.OfferAdmins.Where(ca => ca.OfferId == categoryId && ca.AdminEmailId == emailAddress).FirstOrDefault();
        }

        // Convert DB object to the DTO
        private List<CourseCategoryLocalizedInfo> CourseCategoryModelToCourseCategoryInfo(List<CourseCategoryModel> courses)
        {
            var courseCategoryInfoList = new List<CourseCategoryLocalizedInfo>();
            courses.ForEach(course =>
            {
                var courseCategoryInfo = new CourseCategoryLocalizedInfo
                {
                    Id = course.Id,
                    ParentId = course.ParentId,
                    Name = course.Name,
                    ParentName = course.ParentName,
                    Description = course.Description,
                    LocalizedParentNames = course.LocalizedParentNames,
                    ParentDefaultLanguageCode = course.ParentDefaultLanguageCode,
                    Logo = course.Logo,
                    OrganizationId = course.OrganizationId,
                    OrganizationName = course.OrganizationName,
                    EnrollmentType = course.EnrollmentType,
                    IsCertificate = course.IsCertificate,
                    ContentLanguage = ((ContentLanguage)course.ContentLanguage).ToString().Replace("_", "-"),
                    ParentCourseId = course.ParentCourseId,
                    LearningFlowType = course.LearningFlowType,
                    CertificateTemplateId = course.CertificateTemplateId,
                    NumPublishedLessons = course.NumPublishedLessons,
                    NumPublishedKCs = course.NumPublishedKCs,
                    FeedbackFormUrl = course.FeedbackFormUrl,
                    ImportContentType = (ImportContentType)course.ImportContentType,
                    ImportContentURL = course.ImportContentURL,
                    OfflineSync = course.OfflineSync,
                    SummaryGenerationStatus = course.SummaryGenerationStatus,
                };
                courseCategoryInfoList.Add(courseCategoryInfo);
            });

            return courseCategoryInfoList;
        }
    }
}
