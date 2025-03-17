// ***********************************************************************
// <copyright file="AdminApiController.cs" company="Microsoft Corporation">
// Copyright (c) Microsoft Corporation. All rights reserved.
// </copyright>
// <summary></summary>
// ***********************************************************************

namespace Microsoft.Learning.Mlx.FrontEnd.API
{
    using System;
    using System.Linq;
    using System.Net;
    using System.Threading.Tasks;
    using Microsoft.AspNetCore.Authorization;
    using Microsoft.AspNetCore.Http;
    using Microsoft.AspNetCore.Mvc;
    using Microsoft.Extensions.Logging;
    using Microsoft.Learning.Mlx.Auth;
    using Microsoft.Learning.Mlx.Auth.Helpers;
    using Microsoft.Learning.Mlx.Commons;
    using Microsoft.Learning.Mlx.Commons.Enums;
    using Microsoft.Learning.Mlx.Commons.Exception;
    using Microsoft.Learning.Mlx.DAL.Models;
    using Microsoft.Learning.Mlx.FrontEnd.Controllers;
    using Microsoft.Learning.Mlx.FrontEnd.CustomFilter;
    using Microsoft.Learning.Mlx.Models;
    using Microsoft.Learning.Mlx.SAL.Helpers;
    using Microsoft.Learning.Mlx.SAL.Interfaces;
    using Microsoft.Learning.Mlx.SAL.Models;
    using Microsoft.Learning.Mlx.SAL.Models.DataHolder;
    using static Microsoft.Learning.Mlx.Diagnostics.LoggingConstants;

    /// <summary>
    /// Class Admin API Controller.
    /// </summary>
    /// <seealso cref="AdminApiController" />
    [ApiController]
    [ApiVersion("1.0")]
    [ApiVersion("2.0")]
    public class AdminApiController : BaseController
    {
        /// <summary>
        /// Page Size for All Users page in admin view
        /// </summary>
        private const int AllUsersPageSize = 1000;

        /// <summary>
        /// Injected in the constructor
        /// </summary>
        private readonly IAdminServiceInternal adminService;

        /// <summary>
        /// AuthorizationManager instance used for authorization.
        /// </summary>
        private readonly AuthorizationManager authorizationManager;

        /// <summary>
        /// ResourceValidationHelper instance used for validating resources.
        /// </summary>
        private readonly ResourceValidator resourceValidator;

        /// <summary>
        /// ConfigHelper instance.
        /// </summary>
        private readonly ConfigHelper configHelper;

        #region Constructor

        /// <summary>
        /// Initializes a new instance of the <see cref="AdminApiController" /> class.
        /// </summary>
        /// <param name="logger">Logger.</param>
        /// <param name="adminService">administrator service object by DI</param>
        /// <param name="authorizationManager">AuthorizationManager instance used for authorization.</param>
        /// <param name="resourceValidator">ResourceValidationHelper instance used for validating resources.</param>
        /// <param name="configHelper">ConfigHelper instance.</param>
        public AdminApiController(
            ILogger<AdminApiController> logger,
            IAdminServiceInternal adminService,
            AuthorizationManager authorizationManager,
            ResourceValidator resourceValidator,
            ConfigHelper configHelper)
            : base(logger)
        {
            this.adminService = adminService;
            this.authorizationManager = authorizationManager;
            this.resourceValidator = resourceValidator;
            this.configHelper = configHelper;
        }
        #endregion

        #region Public APIs

        /// <summary>
        /// Get hierarchical list of categories and courses that are accessible by the caller.
        /// </summary>
        /// <remarks>
        /// This api is called to list all the categories and courses API caller has access to.
        /// 
        /// Currently this api is being called on 'Categories' page.
        /// </remarks>
        /// <param name="publishedCourses">When the flag is enabled, only published courses are fetched.</param>
        /// <returns>Response Message with HTTP status code and hierarchical list of categories and courses if retrieved successfully</returns>
        /// <response code="200">Categories and courses retrieved successfully</response>
        [HttpGet]
        [ApiVersion("2.0", Deprecated = true)]
        [Route("api/v{version:apiVersion}/admin/categoriesAndCourses")]
        [Authorize(Roles = Roles.Instructor + "," + Roles.Administrator + Roles.SuperAdministrator)]
        [ProducesResponseType(typeof(HomeModel), StatusCodes.Status200OK)]
        public async Task<IActionResult> GetCategoriesAndCoursesV2Async([FromQuery] bool publishedCourses = false)
        {
            try
            {
                HomeModel homeModel = await this.adminService.GetCategoriesAndCoursesForAdminAsync(
                    this.HttpContext.GetCurrentUser(),
                    publishedCourses);

                homeModel.Offers.ForEach((offer) =>
                {
                    offer.Names = null;
                    offer.DefaultLanguageCode = null;
                });

                homeModel.CourseItems.ForEach((course) =>
                {
                    course.ParentNames = null;
                    course.ParentDefaultLanguageCode = null;
                });
 
                Response.Headers.Add(Constants.APIDeprecationHeader, string.Format(Constants.APIDeprecationNoticeTemplate, 2, "retrieving administrable categories & courses for super administrator", Constants.March23ReleaseAPIExpiryDate));
                return Ok(homeModel);
            }
            catch (Exception ex)
            {
                return this.HandleFaultResponse(ex, ScenarioTags.GetAllCourses);
            }
        }

        /// <summary>
        /// Get hierarchical list of categories and courses that are accessible by the caller
        /// Category data is localized
        /// </summary>
        /// <param name="publishedCourses">When the flag is enabled, only published courses are fetched.</param>
        /// <returns>Response Message with HTTP status code and hierarchical list of categories and courses if retrieved successfully</returns>
        /// <response code="200">Categories and courses retrieved successfully</response>
        [HttpGet]
        [MapToApiVersion("3.0")]
        [Route("api/v{version:apiVersion}/admin/categoriesAndCourses")]
        [Authorize(Roles = Roles.Instructor + "," + Roles.Administrator + "," + Roles.GroupAdministrator + "," + Roles.SuperAdministrator)]
        [ProducesResponseType(typeof(HomeModel), StatusCodes.Status200OK)]
        public async Task<IActionResult> GetCategoriesAndCoursesV3Async(bool publishedCourses = false)
        {
            try
            {
                HomeModel homeModel = await this.adminService.GetCategoriesAndCoursesForAdminAsync(
                    this.HttpContext.GetCurrentUser(),
                    publishedCourses);

                homeModel.Offers?.ForEach((offer) =>
                {
                    offer.Name = null;
                });

                homeModel.CourseItems?.ForEach((course) =>
                {
                    course.ParentName = null;
                });

                return Ok(homeModel);
            }
            catch (Exception ex)
            {
                return this.HandleFaultResponse(ex, ScenarioTags.GetAllCourses);
            }
        }

        /// <summary>
        /// Get list of organization administrators
        /// </summary>
        /// <returns>Response Message with HTTP status code and list of organization administrators if retrieved successfully</returns>
        /// <response code="200">Organization administrators retrieved successfully</response>
        [HttpGet]
        [Route("api/v{version:apiVersion}/admin/globaladministrators")]
        [Authorize(Roles = Roles.SuperAdministrator)]
        [ProducesResponseType(typeof(SuperAdminsModel), StatusCodes.Status200OK)]
        public IActionResult GetSuperAdmins()
        {
            try
            {
                SuperAdminsModel superAdmins = this.adminService.GetSuperAdmins();
                return Ok(superAdmins);
            }
            catch (Exception ex)
            {
                return this.HandleFaultResponse(ex, ScenarioTags.GetSuperAdmins);
            }
        }

        /// <summary>
        /// Get analytics reports filtered for categories or courses
        /// </summary>
        /// <param name="organizationId">Optional identifier to filter reports for an organization</param>
        /// <param name="offerId">Optional identifier to filter reports for a category</param>
        /// <param name="courseId">Optional identifier to filter reports for a course</param>
        /// <param name="userId">Optional identifier to filter reports for a user</param>
        /// <param name="offerName">Optional category name, required when filtering reports for a category</param>
        /// <returns>Response Message with HTTP status code and filtered analytics reports if retrieved successfully</returns>
        /// <response code="200">Analytics reports retrieved successfully</response>
        /// <response code="404">Provided OfferId is invalid</response>
        /// <response code="403">Category Administrator doesn't have access to that category</response>
        [HttpGet]
        [ApiVersion("1.0", Deprecated = true)]
        [Route("api/v{version:apiVersion}/admin/analytics")]
        [Authorize(Roles = Roles.Administrator + "," + Roles.SuperAdministrator)]
        [ProducesResponseType(typeof(AccessibleUsersModel), StatusCodes.Status200OK)]
        public async Task<IActionResult> GetReportsAsync(
            [FromQuery] int organizationId = -1,
            [FromQuery] int offerId = -1, 
            [FromQuery] int courseId = -1, 
            [FromQuery] int userId = -1, 
            [FromQuery] string offerName = null)
        {            
            var callingUserId = HttpContext.GetCurrentUser().Id;
            Response.Headers.Add(Constants.APIDeprecationHeader, string.Format(Constants.APIDeprecationNoticeTemplate, 1, "getting analytics report", Constants.June23ReleaseAPIExpiryDate));

            if (offerId != -1)
            {
                if (!(await resourceValidator.DoesExistCategoryAsync(offerId)))
                {
                    throw new HttpException(
                        httpStatus: HttpStatusCode.NotFound,
                        code: ErrorCode.ResourseNotFound.ToString(),
                        message: string.Format(ErrorResource.ErrorResourceNotFound, nameof(offerId), offerId));
                }

                if (!authorizationManager.CanPerformCategoryAdminOperations(offerId, callingUserId))
                {
                    throw new HttpException(
                        httpStatus: HttpStatusCode.Forbidden,
                        code: ErrorCode.Forbidden.ToString(),
                        message: string.Format(ErrorResource.ErrorPermissionDeniedOnResource, nameof(offerId), offerId));
                }
            }

            try
            {
                if (offerId != -1)
                {
                    AccessibleCoursesModel accessibleCourses = this.adminService.GetAccessibleCourses(offerId);
                    return Ok(accessibleCourses);
                }
                else
                {
                    AccessibleCategoriesAndCoursesModel accessibleOffersAndCourses = await this.adminService.GetAccessibleOffersAndCoursesAsync(callingUserId);
                    return Ok(accessibleOffersAndCourses);
                }
            }
            catch (Exception ex)
            {
                return this.HandleFaultResponse(ex, ScenarioTags.GetAnalytics);
            }
        }

        /// <summary>
        /// Get analytics reports filtered for categories or courses
        /// </summary>
        /// <param name="categoryId">Optional identifier to filter reports for a category</param>
        /// <returns>Response Message with HTTP status code and filtered analytics reports if retrieved successfully</returns>
        /// <response code="200">Analytics reports retrieved successfully</response>
        /// <response code="404">Provided Category ID is invalid</response>
        /// <response code="403">Category Administrator doesn't have access to that category</response>
        [HttpGet]
        [MapToApiVersion("2.0")]
        [Route("api/v{version:apiVersion}/admin/analytics")]
        [Authorize(Roles = Roles.Administrator + "," + Roles.SuperAdministrator)]
        [ProducesResponseType(typeof(AccessibleUsersModel), StatusCodes.Status200OK)]
        public async Task<IActionResult> GetReportsV2Async([FromQuery] int categoryId = -1)
        {
            var userId = HttpContext.GetCurrentUser().Id;
            if (categoryId != -1)
            {
                if (!(await resourceValidator.DoesExistCategoryAsync(categoryId)))
                {
                    throw new HttpException(
                        httpStatus: HttpStatusCode.NotFound,
                        code: ErrorCode.ResourseNotFound.ToString(),
                        message: string.Format(ErrorResource.ErrorResourceNotFound, nameof(categoryId), categoryId));
                }

                if (!authorizationManager.CanPerformCategoryAdminOperations(categoryId, userId))
                {
                    throw new HttpException(
                        httpStatus: HttpStatusCode.Forbidden,
                        code: ErrorCode.Forbidden.ToString(),
                        message: string.Format(ErrorResource.ErrorPermissionDeniedOnResource, nameof(categoryId), categoryId));
                }
            }

            try
            {
                if (categoryId != -1)
                {
                    AccessibleCoursesModel accessibleCourses = this.adminService.GetAccessibleCourses(categoryId);
                    return Ok(accessibleCourses);
                }
                else
                {
                    AccessibleCategoriesAndCoursesModel accessibleOffersAndCourses = await this.adminService.GetAccessibleOffersAndCoursesAsync(userId);
                    return Ok(accessibleOffersAndCourses);
                }
            }
            catch (Exception ex)
            {
                return this.HandleFaultResponse(ex, ScenarioTags.GetAnalytics);
            }
        }

        /// <summary>
        /// Get lesson analytics for course
        /// </summary>
        /// <param name="courseId">Identifier to filter reports for a course</param>
        /// <returns>Response Message with HTTP status code and lesson analytics reports for course.</returns>
        /// <response code="200">Analytics reports retrieved successfully</response>
        /// <response code="404">Provided CourseId is invalid</response>
        /// <response code="403">The Administrator doesn't have access to that course</response>
        [HttpGet]
        [Route("api/v{version:apiVersion}/admin/course/{courseId:int}/lessonAnalytics")]
        [Authorize(Roles = Roles.Instructor + "," + Roles.Administrator + "," + Roles.SuperAdministrator)]
        [ProducesResponseType(typeof(AccessibleUsersModel), StatusCodes.Status200OK)]
        public async Task<IActionResult> GetLessonAnalyticsReportForCourseAsync([FromRoute] int courseId)
        {
            if (!(await resourceValidator.DoesExistCourseAsync(courseId)))
            {
                throw new HttpException(
                    httpStatus: HttpStatusCode.NotFound,
                    code: ErrorCode.ResourseNotFound.ToString(),
                    message: string.Format(ErrorResource.ErrorResourceNotFound, nameof(courseId), courseId));
            }

            if (!authorizationManager.CanPerformCourseAdminOperations(courseId, HttpContext.GetCurrentUser().Id))
            {
                throw new HttpException(
                    httpStatus: HttpStatusCode.Forbidden,
                    code: ErrorCode.Forbidden.ToString(),
                    message: string.Format(ErrorResource.ErrorPermissionDeniedOnResource, nameof(courseId), courseId));
            }

            try
            {
                return Ok(this.adminService.GetLessonAnalyticsForCourse(courseId));
            }
            catch (Exception ex)
            {
                return this.HandleFaultResponse(ex, ScenarioTags.CourseAnalytics);
            }
        }

        /// <summary>
        /// Get quiz analytics for course
        /// </summary>
        /// <param name="courseId">Identifier to filter reports for a course</param>
        /// <returns>Response Message with HTTP status code and quiz analytics reports for course.</returns>
        /// <response code="200">Analytics reports retrieved successfully</response>
        /// <response code="404">Provided CourseId is invalid</response>
        /// <response code="403">The Administrator doesn't have access to that course</response>
        [HttpGet]
        [Route("api/v{version:apiVersion}/admin/course/{courseId:int}/quizAnalytics")]
        [Authorize(Roles = Roles.Instructor + "," + Roles.Administrator + "," + Roles.SuperAdministrator)]
        [ProducesResponseType(typeof(AccessibleUsersModel), StatusCodes.Status200OK)]
        public async Task<IActionResult> GetQuizAnalyticsReportForCourseAsync([FromRoute] int courseId)
        {
            if (!(await resourceValidator.DoesExistCourseAsync(courseId)))
            {
                throw new HttpException(
                    httpStatus: HttpStatusCode.NotFound,
                    code: ErrorCode.ResourseNotFound.ToString(),
                    message: string.Format(ErrorResource.ErrorResourceNotFound, nameof(courseId), courseId));
            }

            if (!authorizationManager.CanPerformCourseAdminOperations(courseId, HttpContext.GetCurrentUser().Id))
            {
                throw new HttpException(
                    httpStatus: HttpStatusCode.Forbidden,
                    code: ErrorCode.Forbidden.ToString(),
                    message: string.Format(ErrorResource.ErrorPermissionDeniedOnResource, nameof(courseId), courseId));
            }

            try 
            {    
                return Ok(this.adminService.GetQuizAnalyticsForCourse(courseId));
            }
            catch (Exception ex)
            {
                return this.HandleFaultResponse(ex, ScenarioTags.CourseAnalytics);
            }
        }

        /// <summary>
        /// Get analytics graph and course meta analytics for course
        /// </summary>
        /// <param name="courseId">Identifier to filter reports for a course</param>
        /// <param name="categoryId">Identifier to filter reports for a category</param>
        /// <returns>Response Message with HTTP status code and Get analytics graph and course meta analytics for course.</returns>
        /// <response code="200">Analytics reports retrieved successfully</response>
        /// <response code="404">Provided CategoryID or CourseId is invalid</response>
        /// <response code="403">The Administrator doesn't have access to that category or course</response>
        [HttpGet]
        [Route("api/v{version:apiVersion}/admin/category/{categoryId:int}/course/{courseId:int}/graphAnalytics")]
        [Authorize(Roles = Roles.Instructor + "," + Roles.Administrator + "," + Roles.SuperAdministrator)]
        [ProducesResponseType(typeof(AccessibleUsersModel), StatusCodes.Status200OK)]
        public async Task<IActionResult> GetGraphAnalyticsReportAndMetaForCourseAsync(
            [FromRoute] int courseId, 
            [FromRoute] int categoryId)
        {
            var userId = HttpContext.GetCurrentUser().Id;
            if (!(await resourceValidator.DoesExistCategoryAsync(categoryId)))
            {
                throw new HttpException(
                    httpStatus: HttpStatusCode.NotFound,
                    code: ErrorCode.ResourseNotFound.ToString(),
                    message: string.Format(ErrorResource.ErrorResourceNotFound, nameof(categoryId), categoryId));
            }

            if (!(await resourceValidator.DoesExistCourseAsync(courseId)))
            {
                throw new HttpException(
                    httpStatus: HttpStatusCode.NotFound,
                    code: ErrorCode.ResourseNotFound.ToString(),
                    message: string.Format(ErrorResource.ErrorResourceNotFound, nameof(courseId), courseId));
            }

            if (!authorizationManager.CanPerformCategoryAdminOperations(categoryId, userId))
            {
                throw new HttpException(
                    httpStatus: HttpStatusCode.Forbidden,
                    code: ErrorCode.Forbidden.ToString(),
                    message: string.Format(ErrorResource.ErrorPermissionDeniedOnResource, nameof(categoryId), categoryId));
            }

            if (!authorizationManager.CanPerformCourseAdminOperations(courseId, userId))
            {
                throw new HttpException(
                    httpStatus: HttpStatusCode.Forbidden,
                    code: ErrorCode.Forbidden.ToString(),
                    message: string.Format(ErrorResource.ErrorPermissionDeniedOnResource, nameof(courseId), courseId));
            }

            try
            {
                return Ok(await this.adminService.GetCourseUsersGraphAndCourseDataAsync(courseId, categoryId));
            }
            catch (Exception ex)
            {
                return this.HandleFaultResponse(ex, ScenarioTags.CourseAnalytics);
            }
        }

        /// <summary>
        /// Get learner analytics for course
        /// </summary>
        /// <param name="courseId">Identifier to filter reports for a course</param>
        /// <param name="searchTerm">Optional search term</param>
        /// <returns>Response Message with HTTP status code and learner analytics reports for course with optional search.</returns>
        /// <response code="200">Analytics reports retrieved successfully</response>
        /// <response code="404">Provided CourseId is invalid</response>
        /// <response code="403">The Administrator doesn't have access to that course</response>
        [HttpGet]
        [Route("api/v{version:apiVersion}/admin/course/{courseId:int}/learnerAnalytics")]
        [Authorize(Roles = Roles.Instructor + "," + Roles.Administrator + "," + Roles.SuperAdministrator)]
        [ProducesResponseType(typeof(AccessibleUsersModel), StatusCodes.Status200OK)]
        public async Task<IActionResult> GetLearnerAnalyticsReportForCourseAsync(
            [FromRoute] int courseId,
            [FromQuery] string searchTerm = null)
        {            
            if (!(await resourceValidator.DoesExistCourseAsync(courseId)))
            {
                throw new HttpException(
                    httpStatus: HttpStatusCode.NotFound,
                    code: ErrorCode.ResourseNotFound.ToString(),
                    message: string.Format(ErrorResource.ErrorResourceNotFound, nameof(courseId), courseId));
            }

            if (!authorizationManager.CanPerformCourseAdminOperations(courseId, HttpContext.GetCurrentUser().Id))
            {
                throw new HttpException(
                    httpStatus: HttpStatusCode.Forbidden,
                    code: ErrorCode.Forbidden.ToString(),
                    message: string.Format(ErrorResource.ErrorPermissionDeniedOnResource, nameof(courseId), courseId));
            }

            try
            {
                return Ok(this.adminService.GetLearnerAnalyticsForCourse(courseId, searchTerm));
            }
            catch (Exception ex)
            {
                return this.HandleFaultResponse(ex, ScenarioTags.CourseAnalytics);
            }
        }

        /// <summary>
        /// Get paginated list of all users.
        /// </summary>
        /// <remarks>
        /// Changes
        /// 
        ///   1. This api now accepts 2 additional query parameters 'orgId' and 'orgName'. 
        ///   
        ///       1.1. Pass these parameter to search users in the organization identified by 'orgId' or by 'orgName'.
        ///       
        ///       1.2. In case both 'orgId' and 'orgName' are passed.Preference will be given to 'orgId'.
        ///       
        ///       1.3. In case both 'orgId' and 'orgName' are missing. User will be listed from all organizations.
        ///       
        ///   2. Only super admins listed users from all the organizations.
        ///   3. Organization admin can listed users from the organizations where they have admin rights.
        /// </remarks>
        /// <param name="orgId">Optional Parameter: Organization id.</param>
        /// <param name="orgName">Optional Parameter: Organization name.</param>
        /// <param name="skip">Number of user entries to skip</param>
        /// <param name="pageSize">Number of user entries to retrieve after the skipped entries</param>
        /// <returns>Response Message with HTTP status code and paginated list of users if retrieved successfully</returns>
        /// <response code="200">Users retrieved successfully</response>
        /// <response code="404">Provided OrgId/ OrgName is invalid</response>
        /// <response code="403">The Administrator doesn't have access to fetch users</response>
        [HttpGet]
        [Route("api/v{version:apiVersion}/admin/users")]
        [ProducesResponseType(typeof(AllUsersModel), StatusCodes.Status200OK)]
        public async Task<IActionResult> GetAllUsersAsync(
            [FromQuery] int? orgId,
            [FromQuery] string orgName,
            [FromQuery] int skip = 0,
            [FromQuery] int pageSize = AllUsersPageSize)
        {
            var currentUser = HttpContext.GetCurrentUser();
            var isSuperAdmin = authorizationManager.IsUserInRole(currentUser.RoleBitmask, Roles.SuperAdministrator);

            if (!orgId.HasValue && string.IsNullOrWhiteSpace(orgName))
            {
                // Only super admin can make this call.
                if (!isSuperAdmin)
                {
                    throw new HttpException(
                        httpStatus: HttpStatusCode.Forbidden,
                        code: ErrorCode.Forbidden.ToString(),
                        message: ErrorResource.ErrorPermissionDeniedForOperation);
                }
            }

            if (orgId.HasValue && !resourceValidator.DoesExistOrganization(orgId.Value))
            {
                throw new HttpException(
                    httpStatus: HttpStatusCode.NotFound,
                    code: ErrorCode.ResourseNotFound.ToString(),
                    message: string.Format(ErrorResource.ErrorResourceNotFound, nameof(orgId), orgId.Value));
            }

            if (!orgId.HasValue && !string.IsNullOrWhiteSpace(orgName) && !resourceValidator.DoesExistOrganization(orgName))
            {
                throw new HttpException(
                    httpStatus: HttpStatusCode.NotFound,
                    code: ErrorCode.ResourseNotFound.ToString(),
                    message: string.Format(ErrorResource.ErrorResourceNotFound, nameof(orgName), orgName));
            }

            // Check if user can call this api.
            // Allowed roles: SuperAdmin or OrgAdmin
            if (orgId.HasValue && !(await authorizationManager.CanPerformOrganizationAdminOperationsAsync(orgId.Value, currentUser.EmailAddress, HttpContext.GetCurrentUserRoles())))
            {
                throw new HttpException(
                    httpStatus: HttpStatusCode.Forbidden,
                    code: ErrorCode.Forbidden.ToString(),
                    message: string.Format(ErrorResource.ErrorPermissionDeniedOnResource, nameof(orgId), orgId.Value));
            }

            if (!orgId.HasValue && !string.IsNullOrWhiteSpace(orgName) && !(await authorizationManager.CanPerformOrganizationAdminOperationsAsync(orgName, currentUser.EmailAddress, HttpContext.GetCurrentUserRoles())))
            {
                throw new HttpException(
                    httpStatus: HttpStatusCode.Forbidden,
                    code: ErrorCode.Forbidden.ToString(),
                    message: string.Format(ErrorResource.ErrorPermissionDeniedOnResource, nameof(orgName), orgName));
            }

            try
            {
                if (!orgId.HasValue && string.IsNullOrWhiteSpace(orgName) && isSuperAdmin)
                {
                    return Ok(this.adminService.GetAll(skip, pageSize));
                }
                else
                {
                    return Ok(this.adminService.GetOrganizationUsers(orgId, orgName, skip, pageSize));
                }
            }
            catch (Exception ex)
            {
                return this.HandleFaultResponse(ex, ScenarioTags.GetAllUsers);
            }
        }

        /// <summary>
        /// Add super administrators.
        /// </summary>
        /// <param name="adminContacts">Contacts to be added as Super Administrators.</param>
        /// <returns>IActionResult indicating status.</returns>
        /// <response code="204">Successful addition of Super Administrators.</response>
        /// <response code="404">Requested Super Administrator not found.</response>
        [HttpPost]
        [ApiVersion("1.0", Deprecated = true)]
        [Route("api/v{version:apiVersion}/organizations/Administrators")]
        [Authorize(Roles = Roles.SuperAdministrator)]
        [ProducesResponseType(typeof(OrganizationModel), StatusCodes.Status204NoContent)]
        public async Task<IActionResult> AddGlobalAdminsV1Async([FromBody] ContactsDataHolder adminContacts)
        {
            Response.Headers.Add(Constants.APIDeprecationHeader, string.Format(Constants.APIDeprecationNoticeTemplate, 1, "adding global administrator", Constants.June23ReleaseAPIExpiryDate));
            return await this.AddGlobalAdminsAsync(adminContacts);
        }

        /// <summary>
        /// Add super administrators.
        /// </summary>
        /// <param name="adminContacts">Contacts to be added as Super Administrators.</param>
        /// <returns>IActionResult indicating status.</returns>
        /// <response code="204">Successful addition of Super Administrators.</response>
        /// <response code="404">Requested Super Administrator not found.</response>
        [HttpPost]
        [MapToApiVersion("2.0")]
        [Route("api/v{version:apiVersion}/admin/globaladministrators")]
        [Authorize(Roles = Roles.SuperAdministrator)]
        [ProducesResponseType(typeof(OrganizationModel), StatusCodes.Status204NoContent)]
        public async Task<IActionResult> AddGlobalAdminsV2Async([FromBody] ContactsDataHolder adminContacts)
        {
            return await this.AddGlobalAdminsAsync(adminContacts);
        }

        /// <summary>
        /// Delete super administrators.
        /// </summary>
        /// <param name="adminContacts">List of Super Administrator contacts to be removed.</param>
        /// <returns>IActionResult indicating status.</returns>
        /// <response code="204">Successful deletion.</response>
        /// <response code="403">If trying to remove self from the list.</response>
        [HttpDelete]
        [ApiVersion("1.0", Deprecated = true)]
        [Route("api/v{version:apiVersion}/organizations/Administrators")]
        [Authorize(Roles = Roles.SuperAdministrator)]
        [ProducesResponseType(typeof(OrganizationModel), StatusCodes.Status204NoContent)]
        public async Task<IActionResult> DeleteGlobalAdminsV1Async([FromBody] ContactsDataHolder adminContacts)
        {
            Response.Headers.Add(Constants.APIDeprecationHeader, string.Format(Constants.APIDeprecationNoticeTemplate, 1, "deleting global administrator", Constants.June23ReleaseAPIExpiryDate));
            return await this.DeleteGlobalAdminsAsync(adminContacts);
        }

        /// <summary>
        /// Delete super administrators.
        /// </summary>
        /// <param name="adminContacts">List of Super Administrator contacts to be removed.</param>
        /// <returns>IActionResult indicating status.</returns>
        /// <response code="204">Successful deletion.</response>
        /// <response code="403">If trying to remove self from the list.</response>
        [HttpDelete]
        [Route("api/v{version:apiVersion}/admin/globaladministrators")]
        [Authorize(Roles = Roles.SuperAdministrator)]
        [ProducesResponseType(typeof(OrganizationModel), StatusCodes.Status204NoContent)]
        public async Task<IActionResult> DeleteGlobalAdminsV2Async([FromBody] ContactsDataHolder adminContacts)
        {
            return await this.DeleteGlobalAdminsAsync(adminContacts);
        }

        /// <summary>
        /// Add super administrators.
        /// </summary>
        /// <param name="adminContacts">Contacts to be added as Super Administrators.</param>
        private async Task<IActionResult> AddGlobalAdminsAsync(ContactsDataHolder adminContacts)
        {
            if (adminContacts.Contacts?.Any() != true)
            {
                throw new HttpException(
                    httpStatus: HttpStatusCode.BadRequest,
                    code: ErrorCode.InvalidRequest.ToString(),
                    message: string.Format(ErrorResource.ErrorInvalidRequestBodyAttribute, nameof(adminContacts.Contacts)));
            }

            foreach (string adminContact in adminContacts.Contacts)
            {
                if (configHelper.IsHubDevice() && !resourceValidator.IsUserRegisteredOnDevice(adminContact))
                {
                    throw new HttpException(
                        httpStatus: HttpStatusCode.NotFound,
                        code: ErrorCode.ResourseNotFound.ToString(),
                        message: string.Format(ErrorResource.ErrorResourceNotFound, nameof(adminContact), adminContact));
                }
            }

            try
            {
                await this.adminService.AddGlobalAdminsAsync(adminContacts, HttpContext.GetCurrentUser().Id);
                return this.NoContent();
            }
            catch (Exception ex)
            {
                return this.HandleFaultResponse(ex, ScenarioTags.AddSuperAdmins);
            }
        }

        /// <summary>
        /// Delete super administrators.
        /// </summary>
        /// <param name="adminContacts">List of Super Administrator contacts to be removed.</param>
        private async Task<IActionResult> DeleteGlobalAdminsAsync(ContactsDataHolder adminContacts)
        {
            var currentUser = this.HttpContext.GetCurrentUser();
            if (adminContacts.Contacts.Any(contact => contact.Equals(currentUser.EmailAddress) || contact.Equals(currentUser.SignInEmailAddress)))
            {
                throw new HttpException(
                    httpStatus: HttpStatusCode.Forbidden,
                    code: ErrorCode.Forbidden.ToString(),
                    message: ErrorResource.ErrorSelfRemovalFromAdminListNotAllowed);
            }

            foreach (string adminContact in adminContacts.Contacts)
            {
                if (!(await resourceValidator.DoesExistUserAsync(adminContact)))
                {
                    throw new HttpException(
                        httpStatus: HttpStatusCode.NotFound,
                        code: ErrorCode.ResourseNotFound.ToString(),
                        message: string.Format(ErrorResource.ErrorResourceNotFound, nameof(adminContact), adminContact));
                }
            }

            try
            {
                await this.adminService.DeleteGlobalAdminsAsync(adminContacts, currentUser.Id);
                return this.NoContent();
            }
            catch (Exception ex)
            {
                return this.HandleFaultResponse(ex, ScenarioTags.DeleteSuperAdmins);
            }
        }

        #endregion
    }
}
