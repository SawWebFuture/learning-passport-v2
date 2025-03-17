//-------------------------------------------------------------------------------------
// <copyright file="AdministrationController.cs" company="Microsoft Corporation">
// Copyright (c) Microsoft Corporation. All rights reserved.
// </copyright>
//-------------------------------------------------------------------------------------

[module: System.Diagnostics.CodeAnalysis.SuppressMessage("StyleCop.CSharp.ReadabilityRules", "*", Justification = "Suppression is OK here.")]

namespace Microsoft.Learning.Mlx.FrontEnd.Controllers
{
    using System;
    using System.Threading.Tasks;
    using Microsoft.AspNetCore.Authorization;
    using Microsoft.AspNetCore.Mvc;
    using Microsoft.Learning.Mlx.Auth.Helpers;
    using Microsoft.Learning.Mlx.Commons;
    using Microsoft.Learning.Mlx.Commons.Helpers;
    using Microsoft.Learning.Mlx.DAL;
    using Microsoft.Learning.Mlx.DAL.Contracts.ServiceContracts;
    using Microsoft.Learning.Mlx.Models;
    using Microsoft.Learning.Mlx.SAL.Helpers;
    using Microsoft.Learning.Mlx.SAL.Offline;

    /// <summary>
    /// Administration controller
    /// </summary>
    /// <seealso cref="Controller" />
    [RequireHttps]
    public class AdministrationController : Controller
    {
        /// <summary>
        /// The Role Permissions Attributes
        /// </summary>
        private const string RolePermissionsAttributes = Roles.Instructor + "," + Roles.Administrator + "," + Roles.LearningPathAdministrator + "," + Roles.GroupAdministrator + "," + Roles.SuperAdministrator;

        /// <summary>
        /// Instance of class to get offline device details.
        /// </summary>
        private readonly OfflineDeviceDetails offlineDeviceDetails;

        /// <summary>
        /// Instance of DataAccessFactory
        /// </summary>
        private readonly IDataAccessFactory dataAccessFactory;

        /// <summary>
        /// Instance of OrganizationHelper.
        /// </summary>
        private readonly OrganizationHelper organizationHelper;

        /// <summary>
        /// Instance of BackgroundJobsHelper.
        /// </summary>
        private readonly BackgroundJobsHelper backgroundJobsHelper;

        /// <summary>
        /// Initializes a new instance of the <see cref="AdministrationController"/> class.
        /// </summary>
        /// <param name="dataAccessFactory">Instance of DataAccessFactory.</param>
        /// <param name="organizationHelper">Instance of OrganizationHelper.</param>
        /// <param name="backgroundJobsHelper">Instance of BackgroundJobsHelper.</param>
        /// <param name="offlineDeviceDetails">Injected instance of OfflineDeviceDetails class.</param>
        public AdministrationController(IDataAccessFactory dataAccessFactory, OrganizationHelper organizationHelper, BackgroundJobsHelper backgroundJobsHelper, OfflineDeviceDetails offlineDeviceDetails)
        {
            this.dataAccessFactory = dataAccessFactory;
            this.organizationHelper = organizationHelper;
            this.backgroundJobsHelper = backgroundJobsHelper;
            this.offlineDeviceDetails = offlineDeviceDetails;
        }

        /// <summary>
        /// Shows the administrator home page.
        /// </summary>
        /// <param name="courseId">Course identifier</param>
        /// <param name="groupId">Group identifier</param>
        /// <returns>Returns view result</returns>
        [Authorize(Roles = RolePermissionsAttributes)]
        [HttpGet]
        [Route("Administration/Home")]
        [Route("category/import/{id}")]
        [Route("course/{id}")]
        [Route("learningpath/home")]
        [Route("learningpath/{id}")]
        [Route("analytics")]
        [Route("analytics/{section}")]
        [Route("users/{section}")]
        [Route("settings")]
        [Route("settings/{section}")]
        [Route("meeting")]
        public async Task<ActionResult> Home(int? courseId, int? groupId)
        {
            if (!ConfigHelper.HubDevice)
            {
                // Initialize background media services job, if not already done
                await this.backgroundJobsHelper.InitializeBackgroundJobsAsync();
            }

            ConfigHelper.FillInstitutionNamesMap(ViewBag);
            ViewBag.Layout = "Admin";
       
            var currentContext = HttpContext;
            if (currentContext.User.Identity.IsAuthenticated && (currentContext.User.IsInRole(Roles.SuperAdministrator) || currentContext.User.IsInRole(Roles.LearningPathAdministrator) || currentContext.User.IsInRole(Roles.Administrator) || currentContext.User.IsInRole(Roles.GroupAdministrator) || currentContext.User.IsInRole(Roles.Instructor)))
            {
                var organizationId = currentContext.GetCurrentUser().OrganizationId;
                IOrganization orgDAO = dataAccessFactory.GetOrganizationInstance();
                OrganizationSetting orgSettings = orgDAO.GetOrganizationSettings(organizationId);
                IGlobalConfig globalConfigDAO = dataAccessFactory.GetGlobalConfigInstance();
                GlobalSettings globalSettings = await globalConfigDAO.GetGlobalSettingsAsync();

                ViewBag.OrgId = organizationId;
                ViewBag.SuperAdministrator = currentContext.User.IsInRole(Roles.SuperAdministrator);
                ViewBag.OrganizationAdministrator = dataAccessFactory.GetOrgAdminInstance().IsUserOrganizationAdmin(currentContext.GetCurrentUser().EmailAddress);
                ViewBag.Administrator = currentContext.User.IsInRole(Roles.Administrator);
                ViewBag.GroupAdministrator = currentContext.User.IsInRole(Roles.GroupAdministrator);
                ViewBag.LearningPathAdministrator = currentContext.User.IsInRole(Roles.LearningPathAdministrator);
                ViewBag.Instructor = currentContext.User.IsInRole(Roles.Instructor);
                ViewBag.AppInsightsInstrumentationKey = ConfigHelper.AppInsightsInstrumentationKey;
                ViewBag.BlockedCountriesList = ConfigHelper.BlockedCountriesList;
                ViewBag.IdpType = ConfigHelper.HubDevice ? AuthenticationIdentity.Phone : (AuthenticationIdentity)Enum.ToObject(typeof(AuthenticationIdentity), ConfigHelper.IdpSelection);
                ViewBag.isRestrictedGroupCourseEnabled = globalSettings.RestrictedGroup;
                ViewBag.AppTitle = orgSettings.AppTitle;
                ViewBag.LogoUrl = !string.IsNullOrWhiteSpace(orgSettings.LogoUrl) ? string.Format(ManifestBlobStorageHelper.GetManifestBlobApiPath(orgSettings.LogoUrl), string.Concat(HttpContext.Request.Scheme, Uri.SchemeDelimiter, HttpContext.Request.Host.Value)) : string.Empty;
                ViewBag.CurrentOrganizationId = organizationId;
                ViewBag.LanguagesEnabled = orgSettings.LanguagesEnabled;
                ViewBag.IsGlobalContentEnabled = ConfigHelper.IsGlobalContentEnabled;

                if (ConfigHelper.HubDevice)
                {
                    ViewBag.DevicePrefix = await offlineDeviceDetails.GetDevicePrefixAsync();
                }

                return View("AdminHome");
            }
            else
            {
                return Redirect("/");
            }
        }
    }
}
